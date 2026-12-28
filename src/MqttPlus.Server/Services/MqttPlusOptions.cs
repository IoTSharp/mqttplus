namespace MQTTPlus.Server.Services;

public sealed class MqttPlusOptions
{
    public const string SectionName = "MqttPlus";

    public string InstanceId { get; set; } = "mqttplus-local";

    public string InstanceName { get; set; } = "Local MQTTnet";

    public int MqttPort { get; set; } = 1883;

    public string AdminToken { get; set; } = string.Empty;

    public bool EnableBroker { get; set; } = true;
}
