namespace MQTTPlus.Management;

public sealed record TopicSummaryResponse(
    string Topic,
    long PublishedMessages,
    long PayloadBytes,
    int Publishers,
    int Subscribers,
    string QualityOfService,
    bool Retained,
    DateTimeOffset LastMessageAt,
    string BrokerId);

public sealed record TopicMessageResponse(
    DateTimeOffset Time,
    string Topic,
    string ClientId,
    string? UserName,
    string Direction,
    int QualityOfService,
    bool Retained,
    long PayloadBytes,
    string? ContentType,
    string Payload,
    bool PayloadTruncated);

public sealed record TraceStateResponse(
    bool Active,
    DateTimeOffset? EndsAtUtc,
    int EventCount,
    int MaxEvents,
    string? ClientId,
    string? TopicFilter);

public sealed record TraceStartRequest(
    int DurationSeconds = 60,
    int MaxEvents = 10000,
    string? ClientId = null,
    string? TopicFilter = null);
