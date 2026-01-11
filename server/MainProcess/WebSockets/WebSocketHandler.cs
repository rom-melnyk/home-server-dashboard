using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using MainProcess.Services;

namespace MainProcess.WebSockets;

public class WebSocketHandler
{
    private readonly ILogger<WebSocketHandler> _logger;
    private readonly SystemStatusService _statusService;
    private readonly ConcurrentDictionary<string, WebSocket> _connections = new();
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public WebSocketHandler(ILogger<WebSocketHandler> logger, SystemStatusService statusService)
    {
        _logger = logger;
        _statusService = statusService;
    }

    public async Task HandleAsync(WebSocket webSocket, CancellationToken cancellationToken)
    {
        var connectionId = Guid.NewGuid().ToString();
        _connections.TryAdd(connectionId, webSocket);
        _logger.LogInformation("WebSocket connected: {ConnectionId}", connectionId);

        try
        {
            // Send initial status
            await SendStatusAsync(webSocket, cancellationToken);

            // Listen for messages
            var buffer = new byte[1024 * 4];
            while (webSocket.State == WebSocketState.Open && !cancellationToken.IsCancellationRequested)
            {
                var result = await webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", cancellationToken);
                    break;
                }

                if (result.MessageType == WebSocketMessageType.Text)
                {
                    var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    await HandleMessageAsync(webSocket, message, cancellationToken);
                }
            }
        }
        catch (WebSocketException ex)
        {
            _logger.LogWarning(ex, "WebSocket error for connection {ConnectionId}", connectionId);
        }
        finally
        {
            _connections.TryRemove(connectionId, out _);
            _logger.LogInformation("WebSocket disconnected: {ConnectionId}", connectionId);
        }
    }

    private async Task HandleMessageAsync(WebSocket webSocket, string message, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Received message: {Message}", message);

        // Handle "refresh" command
        if (message.Trim().Equals("refresh", StringComparison.OrdinalIgnoreCase))
        {
            await SendStatusAsync(webSocket, cancellationToken);
        }
    }

    private async Task SendStatusAsync(WebSocket webSocket, CancellationToken cancellationToken)
    {
        var status = await _statusService.GetStatusAsync(cancellationToken);
        var json = JsonSerializer.Serialize(status, _jsonOptions);
        var bytes = Encoding.UTF8.GetBytes(json);

        await webSocket.SendAsync(
            new ArraySegment<byte>(bytes),
            WebSocketMessageType.Text,
            true,
            cancellationToken);
    }

    public async Task BroadcastStatusAsync(CancellationToken cancellationToken)
    {
        var status = await _statusService.GetStatusAsync(cancellationToken);
        var json = JsonSerializer.Serialize(status, _jsonOptions);
        var bytes = Encoding.UTF8.GetBytes(json);

        foreach (var (id, socket) in _connections)
        {
            if (socket.State == WebSocketState.Open)
            {
                try
                {
                    await socket.SendAsync(
                        new ArraySegment<byte>(bytes),
                        WebSocketMessageType.Text,
                        true,
                        cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Failed to send to connection {ConnectionId}", id);
                }
            }
        }
    }

    public int ConnectionCount => _connections.Count;
}
