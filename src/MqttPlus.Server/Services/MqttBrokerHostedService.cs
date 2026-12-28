using Microsoft.Extensions.Options;
using MQTTnet.Server;

namespace MQTTPlus.Server.Services;

public sealed class MqttBrokerHostedService : BackgroundService
{
    private readonly MqttBrokerRuntime _runtime;
    private readonly MqttPlusOptions _options;
    private readonly ILogger<MqttBrokerHostedService> _logger;

    public MqttBrokerHostedService(
        MqttBrokerRuntime runtime,
        IOptions<MqttPlusOptions> options,
        ILogger<MqttBrokerHostedService> logger)
    {
        _runtime = runtime;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.EnableBroker)
        {
            _logger.LogWarning("MQTTnet Broker is disabled by configuration.");
            return;
        }

        var factory = new MqttServerFactory();
        var serverOptions = factory
            .CreateServerOptionsBuilder()
            .WithDefaultEndpoint()
            .WithDefaultEndpointPort(_options.MqttPort)
            .Build();

        using var server = factory.CreateMqttServer(serverOptions);
        _runtime.Attach(server);

        try
        {
            await server.StartAsync();
            _logger.LogInformation(
                "MQTTnet Broker started. InstanceId={InstanceId}, Port={Port}",
                _options.InstanceId,
                _options.MqttPort);

            await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("MQTTnet Broker stopping.");
        }
        finally
        {
            await server.StopAsync();
            _runtime.Detach(server);
            _logger.LogInformation("MQTTnet Broker stopped.");
        }
    }
}
