using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Server;

namespace MQTTPlus.Broker;

using Management;

public sealed class MqttPlusBroker : IAsyncDisposable
{
    private readonly MqttPlusOptions _options;
    private readonly MqttPlusTopicCatalog _topicCatalog;
    private readonly MqttPlusTrafficQuota _quota;
    private readonly object _gate = new();
    private MqttServer? _server;
    private DateTimeOffset? _startedAt;
    private long _publishedMessages;
    private long _connectedEvents;
    private long _disconnectedEvents;
    private long _subscriptionEvents;
    private DateTimeOffset? _lastEventAt;

    public MqttPlusBroker(
        MqttPlusOptions options,
        MqttPlusTopicCatalog topicCatalog,
        MqttPlusTrafficQuota quota)
    {
        _options = options;
        _topicCatalog = topicCatalog;
        _quota = quota;
    }

    public bool IsStarted
    {
        get
        {
            lock (_gate)
            {
                return _server?.IsStarted == true;
            }
        }
    }

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            if (_server is not null)
            {
                return;
            }
        }

        if (!_options.EnableBroker)
        {
            return;
        }

        var factory = new MqttServerFactory();
        var serverOptions = factory
            .CreateServerOptionsBuilder()
            .WithDefaultEndpoint()
            .WithDefaultEndpointPort(_options.MqttPort)
            .Build();

        var server = factory.CreateMqttServer(serverOptions);
        Attach(server);

        try
        {
            await server.StartAsync().WaitAsync(cancellationToken);
        }
        catch
        {
            Detach(server);
            server.Dispose();
            throw;
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        MqttServer? server;

        lock (_gate)
        {
            server = _server;
        }

        if (server is null)
        {
            return;
        }

        await server.StopAsync().WaitAsync(cancellationToken);
        Detach(server);
        server.Dispose();
    }

    public BrokerHealthResponse GetHealth()
    {
        lock (_gate)
        {
            return BuildHealth(_server?.IsStarted == true);
        }
    }

    public async Task<BrokerOverviewResponse> GetOverviewAsync(CancellationToken cancellationToken)
    {
        var server = GetServer();
        var clients = await server.GetClientsAsync().WaitAsync(cancellationToken);
        var sessions = await server.GetSessionsAsync().WaitAsync(cancellationToken);
        var retained = await server.GetRetainedMessagesAsync().WaitAsync(cancellationToken);

        lock (_gate)
        {
            return new BrokerOverviewResponse(
                BuildHealth(server.IsStarted),
                clients.Count,
                sessions.Count,
                retained.Count,
                Interlocked.Read(ref _publishedMessages),
                Interlocked.Read(ref _connectedEvents),
                Interlocked.Read(ref _disconnectedEvents),
                Interlocked.Read(ref _subscriptionEvents),
                _lastEventAt);
        }
    }

    public async Task<IReadOnlyList<ClientResponse>> GetClientsAsync(CancellationToken cancellationToken)
    {
        var clients = await GetServer().GetClientsAsync().WaitAsync(cancellationToken);

        return clients
            .OrderBy(client => client.Id, StringComparer.Ordinal)
            .Select(client => new ClientResponse(
                client.Id,
                client.ProtocolVersion.ToString(),
                client.RemoteEndPoint?.ToString() ?? "unknown",
                client.ConnectedTimestamp,
                client.ReceivedApplicationMessagesCount,
                client.SentApplicationMessagesCount,
                client.BytesReceived,
                client.BytesSent,
                client.Session?.PendingApplicationMessagesCount ?? 0))
            .ToArray();
    }

    public async Task<IReadOnlyList<RetainedMessageResponse>> GetRetainedMessagesAsync(CancellationToken cancellationToken)
    {
        var messages = await GetServer().GetRetainedMessagesAsync().WaitAsync(cancellationToken);

        return messages
            .OrderBy(message => message.Topic, StringComparer.Ordinal)
            .Select(message => new RetainedMessageResponse(
                message.Topic,
                message.QualityOfServiceLevel.ToString(),
                message.Payload.Length,
                message.MessageExpiryInterval,
                message.ContentType))
            .ToArray();
    }

    public async Task<OperationResponse> DisconnectClientAsync(string clientId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(clientId))
        {
            return new OperationResponse(false, "disconnect_client", clientId, "Client ID is required.");
        }

        var server = GetServer();
        var clients = await server.GetClientsAsync().WaitAsync(cancellationToken);
        var client = clients.FirstOrDefault(candidate =>
            string.Equals(candidate.Id, clientId, StringComparison.Ordinal));

        if (client is null)
        {
            return new OperationResponse(false, "disconnect_client", clientId, "Client was not found.");
        }

        await client.DisconnectAsync();
        return new OperationResponse(true, "disconnect_client", clientId, "Client disconnect requested.");
    }

    public async Task<OperationResponse> PublishAsync(PublishMessageRequest request, CancellationToken cancellationToken)
    {
        if (request is null || string.IsNullOrWhiteSpace(request.Topic))
        {
            return new OperationResponse(false, "publish_message", request?.Topic ?? string.Empty, "Topic is required.");
        }

        if (request.QualityOfService is < 0 or > 2)
        {
            return new OperationResponse(false, "publish_message", request.Topic, "Quality of service must be 0, 1 or 2.");
        }

        var message = new MqttApplicationMessageBuilder()
            .WithTopic(request.Topic)
            .WithPayload(request.Payload ?? string.Empty)
            .WithQualityOfServiceLevel((MqttQualityOfServiceLevel)request.QualityOfService)
            .WithRetainFlag(request.Retain)
            .Build();

        await GetServer().InjectApplicationMessage(
            new InjectedMqttApplicationMessage(message)
            {
                SenderClientId = "mqttplus-console",
                SenderUserName = "mqttplus-console"
            },
            cancellationToken);

        return new OperationResponse(true, "publish_message", request.Topic, "Message injected into the Broker.");
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync();
    }

    private void Attach(MqttServer server)
    {
        lock (_gate)
        {
            if (_server is not null)
            {
                throw new InvalidOperationException("A MQTTnet server is already attached.");
            }

            _server = server;
            _startedAt = DateTimeOffset.UtcNow;
            ResetCounters();

            server.ClientConnectedAsync += HandleClientConnectedAsync;
            server.ClientDisconnectedAsync += HandleClientDisconnectedAsync;
            server.ClientSubscribedTopicAsync += HandleClientSubscribedAsync;
            server.ClientUnsubscribedTopicAsync += HandleClientUnsubscribedAsync;
            server.InterceptingPublishAsync += HandleInterceptingPublishAsync;
            server.ValidatingConnectionAsync += HandleValidatingConnectionAsync;
        }
    }

    private void Detach(MqttServer server)
    {
        lock (_gate)
        {
            if (!ReferenceEquals(_server, server))
            {
                return;
            }

            server.ClientConnectedAsync -= HandleClientConnectedAsync;
            server.ClientDisconnectedAsync -= HandleClientDisconnectedAsync;
            server.ClientSubscribedTopicAsync -= HandleClientSubscribedAsync;
            server.ClientUnsubscribedTopicAsync -= HandleClientUnsubscribedAsync;
            server.InterceptingPublishAsync -= HandleInterceptingPublishAsync;
            server.ValidatingConnectionAsync -= HandleValidatingConnectionAsync;
            _server = null;
        }
    }

    private MqttServer GetServer()
    {
        lock (_gate)
        {
            return _server ?? throw new InvalidOperationException("The MQTTnet server is not ready.");
        }
    }

    private BrokerHealthResponse BuildHealth(bool started)
    {
        var startedAt = _startedAt;
        var uptime = startedAt is null ? 0 : Math.Max(0, (long)(DateTimeOffset.UtcNow - startedAt.Value).TotalSeconds);

        return new BrokerHealthResponse(
            _options.InstanceId,
            _options.InstanceName,
            started,
            _options.MqttPort,
            startedAt,
            uptime);
    }

    private void ResetCounters()
    {
        Interlocked.Exchange(ref _publishedMessages, 0);
        Interlocked.Exchange(ref _connectedEvents, 0);
        Interlocked.Exchange(ref _disconnectedEvents, 0);
        Interlocked.Exchange(ref _subscriptionEvents, 0);
        _lastEventAt = null;
    }

    private Task HandleClientConnectedAsync(ClientConnectedEventArgs _)
    {
        Interlocked.Increment(ref _connectedEvents);
        _lastEventAt = DateTimeOffset.UtcNow;
        return Task.CompletedTask;
    }

    private Task HandleClientDisconnectedAsync(ClientDisconnectedEventArgs _)
    {
        Interlocked.Increment(ref _disconnectedEvents);
        _lastEventAt = DateTimeOffset.UtcNow;
        return Task.CompletedTask;
    }

    private Task HandleClientSubscribedAsync(ClientSubscribedTopicEventArgs args)
    {
        Interlocked.Increment(ref _subscriptionEvents);
        _lastEventAt = DateTimeOffset.UtcNow;
        _topicCatalog.RecordSubscription(args);
        return Task.CompletedTask;
    }

    private Task HandleClientUnsubscribedAsync(ClientUnsubscribedTopicEventArgs args)
    {
        _topicCatalog.RecordUnsubscription(args);
        return Task.CompletedTask;
    }

    private async Task HandleValidatingConnectionAsync(ValidatingConnectionEventArgs args)
    {
        args.ReasonCode = MqttConnectReasonCode.NotAuthorized;
        if (string.IsNullOrWhiteSpace(args.UserName) || string.IsNullOrWhiteSpace(args.Password))
        {
            args.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
            return;
        }

        var user = await _quota.AuthenticateAsync(args.UserName, args.Password);
        if (user is null)
        {
            args.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
            return;
        }

        args.SessionItems["MqttPlusUserId"] = user.Id;
        args.ReasonCode = MqttConnectReasonCode.Success;
    }

    private async Task HandleInterceptingPublishAsync(InterceptingPublishEventArgs args)
    {
        if (args.SessionItems["MqttPlusUserId"] is string userId &&
            !await _quota.TryConsumeAsync(userId, args.ApplicationMessage.Payload.Length, args.CancellationToken))
        {
            args.ProcessPublish = false;
            return;
        }

        Interlocked.Increment(ref _publishedMessages);
        _lastEventAt = DateTimeOffset.UtcNow;
        _topicCatalog.RecordPublish(args);
    }
}
