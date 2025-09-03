#!/bin/bash

echo "🚀 Starting Local Development Proxy..."
echo ""
echo "This proxy will forward requests from localhost:5000 to your remote server"
echo "Frontend developers should point their apps to: http://localhost:5000"
echo ""
echo "Press Ctrl+C to stop the proxy"
echo ""

# Check if .NET 8 is installed
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET 8 is not installed or not in PATH"
    echo "Please install .NET 8 SDK from: https://dotnet.microsoft.com/download/dotnet/8.0"
    exit 1
fi

# Run the proxy
dotnet run --project LocalDevProxy.csproj
