namespace MQTTPlus.Management;

public sealed record BrokerHealthResponse(
    string InstanceId,
    string InstanceName,
    bool BrokerStarted,
    int MqttPort,
    DateTimeOffset? StartedAt,
    long UptimeSeconds);

public sealed record BrokerOverviewResponse(
    BrokerHealthResponse Health,
    int ConnectedClients,
    int Sessions,
    int RetainedMessages,
    long PublishedMessages,
    long ConnectedEvents,
    long DisconnectedEvents,
    long SubscriptionEvents,
    DateTimeOffset? LastEventAt);

public sealed record ClientResponse(
    string ClientId,
    string ProtocolVersion,
    string RemoteEndPoint,
    DateTime ConnectedAt,
    long ReceivedApplicationMessages,
    long SentApplicationMessages,
    long BytesReceived,
    long BytesSent,
    long PendingApplicationMessages);

public sealed record RetainedMessageResponse(
    string Topic,
    string QualityOfService,
    long PayloadBytes,
    uint MessageExpiryInterval,
    string? ContentType);

public sealed record PublishMessageRequest(
    string Topic,
    string? Payload,
    int QualityOfService = 0,
    bool Retain = false);

public sealed record OperationResponse(
    bool Succeeded,
    string Operation,
    string Target,
    string Message);

public sealed record LoginRequest(string UserName, string Password);

public sealed record RegisterRequest(
    string UserName,
    string Email,
    string Password,
    string? DisplayName = null);

public sealed record TrafficQuotaResponse(
    long QuotaBytes,
    long UsedBytes,
    long RemainingBytes,
    bool Available,
    string PurchaseStatus);

public sealed record CreateUserRequest(
    string UserName,
    string Email,
    string Password,
    string? DisplayName = null);

public sealed record BrokerRegistrationRequest(
    string Id,
    string Name,
    string Kind,
    string? ManagementEndpoint,
    string? CredentialReference,
    string GroupId = "default",
    int Weight = 1,
    bool Enabled = true);

public sealed record BrokerRegistrationResponse(
    string Id,
    string Name,
    string Kind,
    string? ManagementEndpoint,
    string? CredentialReference,
    string GroupId,
    int Weight,
    bool Enabled,
    DateTimeOffset CreatedAtUtc);

public sealed record CredentialRequest(
    string Name,
    string Scheme,
    string? UserName,
    string SecretReference);

public sealed record CredentialResponse(
    string Id,
    string Name,
    string Scheme,
    string? UserName,
    string SecretReference,
    bool Enabled,
    DateTimeOffset CreatedAtUtc);

public sealed record BrokerSelectionResponse(
    string GroupId,
    string BrokerId,
    string Strategy,
    int Weight);
