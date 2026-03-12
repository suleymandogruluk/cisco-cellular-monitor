# Cisco Cellular Monitor

Simple Windows Forms GUI tool to monitor Cisco LTE cellular interfaces via SSH.

## Features

- Detect cellular interface (Cellular0/2/0, Cellular0/0/0)
- Check if cellular IP is up
- Check IP SLA 12 status
- Verify route to 6.6.6.6 via cellular
- Reset cellular modem if SLA timeout
- Ping test 6.6.6.6

## Requirements

- Visual Studio 2019/2022
- .NET Framework 4.8
- SSH.NET NuGet package

## Usage

1. Open `CiscoCellularMonitor.sln` in Visual Studio
2. Install SSH.NET via NuGet
3. Enter Router IP, Username, Password in GUI
4. Click **Check** to monitor cellular interface
