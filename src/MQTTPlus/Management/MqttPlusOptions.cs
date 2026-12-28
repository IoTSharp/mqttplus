namespace MQTTPlus.Management;

public sealed class MqttPlusOptions
{
    public const string SectionName = "MqttPlus";

    public string InstanceId { get; set; } = "mqttplus-local";

    public string InstanceName { get; set; } = "Local MQTTnet";

    public int MqttPort { get; set; } = 1883;

    public bool EnableBroker { get; set; } = true;

    public string ManagementPath { get; set; } = "/mqttplus";

    public string DatabasePath { get; set; } = "data/mqttplus.db";

    public int MaxPageSize { get; set; } = 200;

    public string BootstrapAdminUserName { get; set; } = string.Empty;

    public string BootstrapAdminPassword { get; set; } = string.Empty;
}
