using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MQTTPlus.Broker;

using Management;

public sealed class MqttPlusBrokerHostedService : BackgroundService
{
    private readonly MqttPlusBroker _broker;
    private readonly ILogger<MqttPlusBrokerHostedService> _logger;

    public MqttPlusBrokerHostedService(
        MqttPlusBroker broker,
        ILogger<MqttPlusBrokerHostedService> logger)
    {
        _broker = broker;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await _broker.StartAsync(stoppingToken);
            _logger.LogInformation("MQTTPlus Broker started.");
            await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("MQTTPlus Broker stopping.");
        }
        finally
        {
            await _broker.StopAsync();
            _logger.LogInformation("MQTTPlus Broker stopped.");
        }
    }
}
