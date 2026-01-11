namespace DashboardServer.Models;

public class StatusResponse
{
    public string ServerVersion { get; set; } = "1.0.0";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public Dictionary<string, CommandResult> Data { get; set; } = new();
}

public class CommandResult
{
    public string Command { get; set; } = string.Empty;
    public string Output { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;
    public int ExitCode { get; set; }
    public bool Success => ExitCode == 0;
}
