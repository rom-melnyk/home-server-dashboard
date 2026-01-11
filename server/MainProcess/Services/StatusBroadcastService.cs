using MainProcess.WebSockets;

namespace MainProcess.Services;

public class StatusBroadcastService : BackgroundService
{
    private readonly ILogger<StatusBroadcastService> _logger;
    private readonly WebSocketHandler _webSocketHandler;
    private readonly IConfiguration _configuration;

    public StatusBroadcastService(
        ILogger<StatusBroadcastService> logger,
        WebSocketHandler webSocketHandler,
        IConfiguration configuration)
    {
        _logger = logger;
        _webSocketHandler = webSocketHandler;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var intervalSeconds = _configuration.GetValue("BroadcastIntervalSeconds", 30);
        _logger.LogInformation("Status broadcast service started with {Interval}s interval", intervalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), stoppingToken);

            if (_webSocketHandler.ConnectionCount > 0)
            {
                _logger.LogDebug("Broadcasting status to {Count} clients", _webSocketHandler.ConnectionCount);
                await _webSocketHandler.BroadcastStatusAsync(stoppingToken);
            }
        }
    }
}
