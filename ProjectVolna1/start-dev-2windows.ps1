$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host "Starting API in a new window..."
Start-Process powershell -ArgumentList @(
  '-NoExit',
  '-Command',
  "cd `"$root`"; dotnet run --project WebApi --urls http://127.0.0.1:5289"
)

Start-Sleep -Seconds 2

Write-Host "Starting Frontend in a new window..."
Start-Process powershell -ArgumentList @(
  '-NoExit',
  '-Command',
  "cd `"$root`"; dotnet run --project Volna.Storefront --urls http://127.0.0.1:5290"
)

Write-Host ""
Write-Host "Open these URLs in browser:"
Write-Host "API Swagger: http://127.0.0.1:5289/swagger"
Write-Host "Frontend:    http://127.0.0.1:5290"
