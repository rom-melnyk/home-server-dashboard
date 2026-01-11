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

**Client (Vue.js + Vite + TypeScript):**
```bash
cd client

# Install dependencies
npm install

# Run in development (proxies /api to localhost:8080)
npm run dev

# Build for production (outputs to server/DashboardServer/wwwroot/)
npm run build
```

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

### Client

The Client is a VueJS/Typescript SPA built by Vite. It's adapted for main browsers and does not support old clinets with limited JS/ECMA compatibility.
The `package.json` uses latest stable version of packages with strict versions (no semver masks; prefer `2.0.0` over `^2.0.0`).
The CSS is generated as PostCSS on top of Tailwind. The app uses sans-serif thin font from GoogleFonts library; the background is light (with a shade of teal); the foreground color is dark-teal.
The visuals use panels (rectangular with `rounded-1` and border). The panels are put together in a flexbox: if display-width > 600px, they are put in 2 columns, otherwise in 1 column. Each panel uses margins `m-4` and paddings `p-4`.
The SPA page acts in following way:
- Upon loading, it starts 30s interval timer which runs the `GET /api/status` request.
- The data is parsed and put to the HTML.
- Each section of the response is displayed in a separate panel. The panel shows command name as title/header, command execution status and output. The output is wrapped in the `<code>` and styled as fixed-width font of .75rem size.

### Deployment

The Dashboard application runs on a server named `home-server`. Consider the dev machine has pre-configures SSH access to the `home-server`.
Home server runs the `DashboardServer` as a Linux `systemd` service. The `DashboardServer` code is located in one of Linux standars places for 3rd-party apps.

The Deployment consists of 2 parts.

**On the `home-server`** (AKA Production machine):
There is a `systemd` service running the `DashboardServer`.

**Deployment script** on the dev machine:
1. Build the Client for Production into `./server/DashboardServer/wwwroot`.
1. Build the Server for Production into `./release`.
1. Zip the release into a `release.zip` using `-9`.
1. `scp` the `release.zip` to the app directory on the `home-server`.
1. Run the `"service stop; unzip; service start"` on the `home-server` via SSH.
