$ErrorActionPreference = 'SilentlyContinue'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$pidFile = Join-Path $root '.dev-pids.json'

if (Test-Path $pidFile) {
  $p = Get-Content $pidFile | ConvertFrom-Json
  if ($p.api) { Stop-Process -Id $p.api -Force }
  if ($p.front) { Stop-Process -Id $p.front -Force }
  Remove-Item $pidFile -Force
}

Get-Process dotnet | ForEach-Object {
  try { Stop-Process -Id $_.Id -Force } catch {}
}

Write-Host 'Stopped.'
