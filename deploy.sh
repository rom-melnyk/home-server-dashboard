#!/bin/bash
set -e

APP_NAME="home-server-dashboard"
REMOTE_HOST="home-server"
REMOTE_APP_DIR="/opt/$APP_NAME/bin"

echo "=== Building Client ==="
cd client
npm run build
cd ..

echo "=== Building Server ==="
rm -rf ./release
dotnet publish server/DashboardServer/DashboardServer.csproj -c Release -r linux-x64 -o ./release

echo "=== Creating release.zip ==="
cd release
zip -r -9 ../release.zip .
cd ..

echo "=== Uploading to $REMOTE_HOST ==="
scp release.zip "$REMOTE_HOST:$REMOTE_APP_DIR/"

echo "=== Deploying on $REMOTE_HOST ==="
ssh "$REMOTE_HOST" "cd $REMOTE_APP_DIR && sudo -S systemctl stop $APP_NAME && unzip -o release.zip && rm release.zip && sudo -S systemctl start $APP_NAME"

echo "=== Deployment complete ==="
