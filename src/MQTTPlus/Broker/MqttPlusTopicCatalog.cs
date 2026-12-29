using System.Collections.Concurrent;
using System.Buffers;
using System.Text;
using MQTTnet;
using MQTTnet.Server;
using MQTTPlus.Management;

namespace MQTTPlus.Broker;

public sealed class MqttPlusTopicCatalog
{
    private const int DefaultHistoryLimit = 200;
    private const int MaxPayloadPreviewBytes = 4096;
    private readonly MqttPlusOptions _options;
    private readonly ConcurrentDictionary<string, TopicState> _topics = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, byte>> _subscriptions = new(StringComparer.Ordinal);
    private readonly object _traceGate = new();
    private readonly List<TopicMessageResponse> _traceEvents = [];
    private DateTimeOffset? _traceEndsAtUtc;
    private int _traceMaxEvents = 10000;
    private string? _traceClientId;
    private string? _traceTopicFilter;

    public MqttPlusTopicCatalog(MqttPlusOptions options)
    {
        _options = options;
    }

    public void RecordPublish(InterceptingPublishEventArgs args)
    {
        var message = args.ApplicationMessage;
        var topic = message.Topic ?? string.Empty;
        if (string.IsNullOrWhiteSpace(topic))
        {
            return;
        }

        var payload = message.Payload.ToArray();
        var state = _topics.GetOrAdd(topic, _ => new TopicState(topic));
        state.Record(args.ClientId ?? string.Empty, message, payload);
        RecordTrace(ToMessage(args.ClientId, args.UserName, message, payload));
    }

    public void RecordSubscription(ClientSubscribedTopicEventArgs args)
    {
        var filter = args.TopicFilter?.Topic;
        if (string.IsNullOrWhiteSpace(filter))
        {
            return;
        }

        var clients = _subscriptions.GetOrAdd(
            filter,
            _ => new ConcurrentDictionary<string, byte>(StringComparer.Ordinal));
        clients[args.ClientId ?? string.Empty] = 0;
    }

    public void RecordUnsubscription(ClientUnsubscribedTopicEventArgs args)
    {
        var filter = args.TopicFilter;
        if (string.IsNullOrWhiteSpace(filter))
        {
            return;
        }

        if (_subscriptions.TryGetValue(filter, out var clients))
        {
            clients.TryRemove(args.ClientId ?? string.Empty, out _);
            if (clients.IsEmpty)
            {
                _subscriptions.TryRemove(filter, out _);
            }
        }
    }

    public IReadOnlyList<TopicSummaryResponse> GetTopics(string? query, int limit)
    {
        var boundedLimit = Math.Clamp(limit, 1, _options.MaxPageSize);
        return _topics.Values
            .Where(topic => string.IsNullOrWhiteSpace(query) ||
                            topic.Topic.Contains(query, StringComparison.Ordinal))
            .Select(ToSummary)
            .OrderByDescending(topic => topic.PublishedMessages)
            .ThenBy(topic => topic.Topic, StringComparer.Ordinal)
            .Take(boundedLimit)
            .ToArray();
    }

    public TopicSummaryResponse? GetTopic(string topic)
    {
        return _topics.TryGetValue(topic, out var state) ? ToSummary(state) : null;
    }

    public IReadOnlyList<TopicMessageResponse> GetMessages(string topic, int limit)
    {
        var boundedLimit = Math.Clamp(limit, 1, _options.MaxPageSize);
        return _topics.TryGetValue(topic, out var state)
            ? state.GetMessages(boundedLimit)
            : [];
    }

    public TraceStateResponse GetTraceState()
    {
        lock (_traceGate)
        {
            ExpireTraceIfNeeded();
            return new(
                _traceEndsAtUtc is not null,
                _traceEndsAtUtc,
                _traceEvents.Count,
                _traceMaxEvents,
                _traceClientId,
                _traceTopicFilter);
        }
    }

    public TraceStateResponse StartTrace(TraceStartRequest request)
    {
        lock (_traceGate)
        {
            var duration = Math.Clamp(request.DurationSeconds, 1, 60);
            _traceMaxEvents = Math.Clamp(request.MaxEvents, 1, 10000);
            _traceClientId = string.IsNullOrWhiteSpace(request.ClientId) ? null : request.ClientId;
            _traceTopicFilter = string.IsNullOrWhiteSpace(request.TopicFilter) ? null : request.TopicFilter;
            _traceEvents.Clear();
            _traceEndsAtUtc = DateTimeOffset.UtcNow.AddSeconds(duration);
            return new(true, _traceEndsAtUtc, 0, _traceMaxEvents, _traceClientId, _traceTopicFilter);
        }
    }

    public TraceStateResponse StopTrace()
    {
        lock (_traceGate)
        {
            _traceEndsAtUtc = null;
            return new(false, null, _traceEvents.Count, _traceMaxEvents, _traceClientId, _traceTopicFilter);
        }
    }

    public IReadOnlyList<TopicMessageResponse> GetTraceEvents(int limit)
    {
        lock (_traceGate)
        {
            ExpireTraceIfNeeded();
            return _traceEvents
                .TakeLast(Math.Clamp(limit, 1, _options.MaxPageSize))
                .Reverse()
                .ToArray();
        }
    }

    private TopicSummaryResponse ToSummary(TopicState state)
    {
        var subscribers = _subscriptions
            .Where(pair => TopicMatches(pair.Key, state.Topic))
            .SelectMany(pair => pair.Value.Keys)
            .Distinct(StringComparer.Ordinal)
            .Count();

        return new(
            state.Topic,
            state.PublishedMessages,
            state.PayloadBytes,
            state.Publishers,
            subscribers,
            state.QualityOfService,
            state.Retained,
            state.LastMessageAt,
            _options.InstanceId);
    }

    private void RecordTrace(TopicMessageResponse item)
    {
        lock (_traceGate)
        {
            ExpireTraceIfNeeded();
            if (_traceEndsAtUtc is null ||
                (_traceClientId is not null &&
                 !string.Equals(_traceClientId, item.ClientId, StringComparison.Ordinal)) ||
                (_traceTopicFilter is not null && !TopicMatches(_traceTopicFilter, item.Topic)))
            {
                return;
            }

            if (_traceEvents.Count >= _traceMaxEvents)
            {
                _traceEvents.RemoveAt(0);
            }

            _traceEvents.Add(item);
        }
    }

    private void ExpireTraceIfNeeded()
    {
        if (_traceEndsAtUtc is not null && _traceEndsAtUtc <= DateTimeOffset.UtcNow)
        {
            _traceEndsAtUtc = null;
        }
    }

    private static TopicMessageResponse ToMessage(
        string? clientId,
        string? userName,
        MqttApplicationMessage message,
        byte[] payload)
    {
        var previewBytes = payload.Length > MaxPayloadPreviewBytes
            ? payload[..MaxPayloadPreviewBytes]
            : payload;
        return new(
            DateTimeOffset.UtcNow,
            message.Topic,
            clientId ?? string.Empty,
            userName,
            "IN",
            (int)message.QualityOfServiceLevel,
            message.Retain,
            payload.LongLength,
            message.ContentType,
            Encoding.UTF8.GetString(previewBytes),
            payload.Length > MaxPayloadPreviewBytes);
    }

    private static bool TopicMatches(string filter, string topic)
    {
        var filterLevels = filter.Split('/');
        var topicLevels = topic.Split('/');
        for (var index = 0; index < filterLevels.Length; index++)
        {
            var filterLevel = filterLevels[index];
            if (filterLevel == "#")
            {
                return index == filterLevels.Length - 1;
            }

            if (index >= topicLevels.Length)
            {
                return false;
            }

            if (filterLevel != "+" &&
                !string.Equals(filterLevel, topicLevels[index], StringComparison.Ordinal))
            {
                return false;
            }
        }

        return filterLevels.Length == topicLevels.Length;
    }

    private sealed class TopicState
    {
        private readonly object _gate = new();
        private readonly Queue<TopicMessageResponse> _messages = new();
        private readonly ConcurrentDictionary<string, byte> _publisherIds = new(StringComparer.Ordinal);

        public TopicState(string topic) => Topic = topic;

        public string Topic { get; }

        public long PublishedMessages { get; private set; }

        public long PayloadBytes { get; private set; }

        public int Publishers => _publisherIds.Count;

        public string QualityOfService { get; private set; } = "0";

        public bool Retained { get; private set; }

        public DateTimeOffset LastMessageAt { get; private set; }

        public void Record(string clientId, MqttApplicationMessage message, byte[] payload)
        {
            lock (_gate)
            {
                PublishedMessages++;
                PayloadBytes += payload.LongLength;
                QualityOfService = message.QualityOfServiceLevel.ToString();
                Retained = message.Retain;
                LastMessageAt = DateTimeOffset.UtcNow;
                _publisherIds[clientId] = 0;
                var item = ToMessage(clientId, null, message, payload);
                if (_messages.Count >= DefaultHistoryLimit)
                {
                    _messages.Dequeue();
                }
                _messages.Enqueue(item);
            }
        }

        public IReadOnlyList<TopicMessageResponse> GetMessages(int limit)
        {
            lock (_gate)
            {
                return _messages.TakeLast(limit).Reverse().ToArray();
            }
        }
    }
}
