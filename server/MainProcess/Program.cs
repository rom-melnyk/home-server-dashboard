using MainProcess.Services;
using MainProcess.WebSockets;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddSingleton<SystemStatusService>();
builder.Services.AddSingleton<WebSocketHandler>();
builder.Services.AddHostedService<StatusBroadcastService>();

var app = builder.Build();

// Serve static files (SPA) on port 8080
app.UseDefaultFiles();
app.UseStaticFiles();

// WebSocket endpoint
app.UseWebSockets();

app.Map("/ws", async (HttpContext context, WebSocketHandler handler) =>
{
    if (context.WebSockets.IsWebSocketRequest)
    {
        var webSocket = await context.WebSockets.AcceptWebSocketAsync();
        await handler.HandleAsync(webSocket, context.RequestAborted);
    }
    else
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
    }
});

// API endpoint to get status via HTTP
app.MapGet("/api/status", async (SystemStatusService service, CancellationToken ct) =>
{
    return await service.GetStatusAsync(ct);
});

// Health check endpoint
app.MapGet("/api/health", () => new { Status = "Healthy", Timestamp = DateTime.UtcNow });

// SPA fallback - serve index.html for client-side routing
app.MapFallbackToFile("index.html");

app.Run();
