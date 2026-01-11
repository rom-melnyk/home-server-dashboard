using System.Diagnostics;
using DashboardServer.Models;

namespace DashboardServer.Services;

public class SystemStatusService
{
    private readonly ILogger<SystemStatusService> _logger;
    private readonly IConfiguration _configuration;

    private readonly Dictionary<string, string> _defaultCommands = new()
    {
        ["disk"] = "df -h",
        ["memory"] = "free -h",
        ["mounts"] = "mount",
        ["storage"] = "ls /mnt/UG2Tb/",
    };

    public SystemStatusService(ILogger<SystemStatusService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<StatusResponse> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        var response = new StatusResponse
        {
            ServerVersion = _configuration["ServerVersion"] ?? "1.0.0",
            Timestamp = DateTime.UtcNow,
            Data = new Dictionary<string, CommandResult>()
        };

        var commands = _configuration.GetSection("StatusCommands").Get<Dictionary<string, string>>()
            ?? _defaultCommands;

        foreach (var (key, command) in commands)
        {
            response.Data[key] = await ExecuteCommandAsync(command, cancellationToken);
        }

        return response;
    }

    public async Task<CommandResult> ExecuteCommandAsync(string command, CancellationToken cancellationToken = default)
    {
        var result = new CommandResult { Command = command };
        var timeout = TimeSpan.FromSeconds(5);

        try
        {
            using var timeoutCts = new CancellationTokenSource(timeout);
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "/bin/bash",
                    Arguments = $"-c \"{command}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync(linkedCts.Token);
            var errorTask = process.StandardError.ReadToEndAsync(linkedCts.Token);

            await process.WaitForExitAsync(linkedCts.Token);

            result.Output = await outputTask;
            result.Error = await errorTask;
            result.ExitCode = process.ExitCode;

            _logger.LogDebug("Executed command '{Command}' with exit code {ExitCode}", command, result.ExitCode);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("Command '{Command}' timed out after {Timeout}s", command, timeout.TotalSeconds);
            result.Error = $"Command timed out after {timeout.TotalSeconds}s";
            result.ExitCode = -1;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to execute command: {Command}", command);
            result.Error = ex.Message;
            result.ExitCode = -1;
        }

        return result;
    }

    public async Task<CommandResult> GetServiceStatusAsync(string serviceName, CancellationToken cancellationToken = default)
    {
        return await ExecuteCommandAsync($"systemctl status {serviceName}", cancellationToken);
    }
}
