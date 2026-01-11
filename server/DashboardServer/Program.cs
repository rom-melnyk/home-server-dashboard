using DashboardServer.Services;

var builder = WebApplication.CreateBuilder(args);

// Add optional runtime configuration from /etc/home-server-dashboard/
builder.Configuration.AddJsonFile(
    "/etc/home-server-dashboard/appsettings.json",
    optional: true,
    reloadOnChange: true);

// Add services
builder.Services.AddSingleton<SystemStatusService>();

var app = builder.Build();

// Serve static files (SPA)
app.UseDefaultFiles();
app.UseStaticFiles();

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
