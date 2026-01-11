# Home Server Dashboard

A lightweight dashboard for monitoring Ubuntu Server system metrics. Built with ASP.NET 8.0 backend and Vue.js frontend.

## Architecture

```
┌─────────────────────────────────────────────────────┐
│                    Client (SPA)                     │
│              Vue.js + TypeScript + Vite             │
│         Polls /api/status every 30 seconds          │
└───────────────────────┬─────────────────────────────┘
                        │ HTTP
┌───────────────────────▼─────────────────────────────┐
│                 DashboardServer                     │
│                  ASP.NET 8.0                        │
│    Serves SPA + REST API on port 8080              │
├─────────────────────────────────────────────────────┤
│              SystemStatusService                    │
│    Executes configured shell commands              │
│         (df -h, free -h, mount, etc.)              │
└─────────────────────────────────────────────────────┘
```

## Development

### Prerequisites

- .NET 8.0 SDK
- Node.js 18+
- npm

### Client

```bash
cd client
npm install
npm run dev    # Starts dev server with proxy to localhost:8080
```

### Server

```bash
dotnet run --project server/DashboardServer/DashboardServer.csproj
```

The server runs on port 8080 and serves both the API and static files.

## Configuration

Configuration is in `server/DashboardServer/appsettings.json`:

```json
{
  "ServerVersion": "1.0.0",
  "Kestrel": {
    "Endpoints": {
      "Http": { "Url": "http://*:8080" }
    }
  },
  "StatusCommands": {
    "disk": "df -h",
    "memory": "free -h",
    "mounts": "mount",
    "storage": "ls /mnt/UG2Tb/"
  }
}
```

**Runtime override:** Place a custom `appsettings.json` at `/etc/home-server-dashboard/appsettings.json` on the production server. Changes are picked up automatically without restart.

## Production Deployment

### First-Time Server Setup

1. **Install .NET 8.0 Runtime on Ubuntu Server:**

```bash
# Add Microsoft package repository
wget https://packages.microsoft.com/config/ubuntu/$(lsb_release -rs)/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
rm packages-microsoft-prod.deb

# Install ASP.NET Core runtime
sudo apt-get update
sudo apt-get install -y aspnetcore-runtime-8.0
```

2. **Create application directory:**

```bash
sudo mkdir -p /opt/home-server-dashboard
sudo chown www-data:www-data /opt/home-server-dashboard
```

3. **Install systemd service:**

```bash
sudo cp home-server-dashboard.service /etc/systemd/system/
sudo systemctl daemon-reload
sudo systemctl enable home-server-dashboard
```

4. **Configure SSH access** from your dev machine to `home-server` (passwordless for automated deployment).

### Deploying Updates

From the dev machine, run:

```bash
./deploy.sh
```

This script:
1. Builds the Vue.js client into `server/DashboardServer/wwwroot/`
2. Publishes the .NET server as self-contained for `linux-x64`
3. Creates `release.zip`
4. Uploads to `home-server:/opt/home-server-dashboard/`
5. Stops service, extracts files, starts service

### Manual Service Control

```bash
ssh home-server
sudo systemctl status home-server-dashboard
sudo systemctl restart home-server-dashboard
sudo journalctl -u home-server-dashboard -f    # View logs
```

## API

**GET /api/status**

Returns system metrics:

```json
{
  "serverVersion": "1.0.0",
  "timestamp": "2024-01-15T10:30:00Z",
  "data": {
    "disk": { "status": "ok", "output": "..." },
    "memory": { "status": "ok", "output": "..." },
    "mounts": { "status": "ok", "output": "..." }
  }
}
```

## Project Structure

```
home-server-dashboard/
├── client/                     # Vue.js SPA
│   ├── src/
│   └── package.json
├── server/
│   └── DashboardServer/
│       ├── Program.cs          # API setup
│       ├── Services/           # SystemStatusService
│       ├── Models/             # Response DTOs
│       ├── wwwroot/            # Built client (generated)
│       └── appsettings.json
├── deploy.sh                   # Deployment script
├── home-server-dashboard.service  # systemd unit file
└── README.md
```
