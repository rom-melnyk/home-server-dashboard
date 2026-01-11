# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Run Commands

**Server (ASP.NET 8.0):**
```bash
# Build
dotnet build server/MainProcess/MainProcess.csproj

# Run in development
dotnet run --project server/MainProcess/MainProcess.csproj

# Publish for Linux deployment
dotnet publish server/MainProcess/MainProcess.csproj -c Release -r linux-x64
```

**Client (Vue.js):**
The client folder is currently empty. When set up, it will use Vue.js + Tailwind + Vite + TypeScript. Build output should be placed in `server/MainProcess/wwwroot/` for static file serving.

## Architecture

This is a home server dashboard with a client-server architecture designed to run on Ubuntu Server.

### Server (`server/MainProcess/`)

ASP.NET 8.0 Web API that:
- Serves SPA static files from `wwwroot/` on port 8080
- Exposes HTTP endpoint at `/api/status` for polling (client determines refresh frequency)
- Executes shell commands (`df -h`, `free -h`, `mount`, etc.) to gather system metrics

**Key components:**
- `Program.cs` - Minimal API setup with SPA fallback routing
- `Services/SystemStatusService.cs` - Executes shell commands and returns structured results. Commands are configurable via `appsettings.json` under `StatusCommands`
- `Models/StatusResponse.cs` - Response DTOs wrapping command output with `serverVersion`, `timestamp`, and `data` containing command results

### Configuration

`appsettings.json` configures:
- `StatusCommands` - Dictionary of named shell commands to execute
- `ServerVersion` - Version string included in responses
- Kestrel endpoint on port 8080

**Runtime override:** `/etc/home-server-dashboard/appsettings.json` (optional) can override any settings. Changes are picked up automatically without restart.

### Deployment

Both server processes run as Linux `systemd` services. The planned Updater process will handle `git pull` for automatic updates.

Deployment script:
1. Build the client for Prroduction into `./server/MainProcess/wwwroot` (to be done later).