# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Run Commands

**Server (ASP.NET 8.0):**
```bash
# Build
dotnet build server/DashboardServer/DashboardServer.csproj

# Run in development
dotnet run --project server/DashboardServer/DashboardServer.csproj

# Publish for Linux deployment
dotnet publish server/DashboardServer/DashboardServer.csproj -c Release -r linux-x64
```

**Client (Vue.js):**
The client folder is currently empty. When set up, it will use Vue.js + Tailwind + Vite + TypeScript. Build output should be placed in `server/DashboardServer/wwwroot/` for static file serving.

## Architecture

This is a home server dashboard with a client-server architecture designed to run on Ubuntu Server.

### Server (`server/DashboardServer/`)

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

Server runs as a Linux `systemd` service.

Deployment script:
1. Build the Client for Production into `./server/DashboardServer/wwwroot` (to be done later).
1. Build the Server for Production into `./release`
