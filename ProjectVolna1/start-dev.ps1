$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

$apiOut = Join-Path $root 'api_out.log'
$apiErr = Join-Path $root 'api_err.log'
$frontOut = Join-Path $root 'front_out.log'
$frontErr = Join-Path $root 'front_err.log'
$pidFile = Join-Path $root '.dev-pids.json'

Get-Process dotnet -ErrorAction SilentlyContinue | ForEach-Object {
  try { Stop-Process -Id $_.Id -Force -ErrorAction Stop } catch {}
}

foreach ($f in @($apiOut,$apiErr,$frontOut,$frontErr,$pidFile)) {
  if (Test-Path $f) { Remove-Item $f -Force }
}

$api = Start-Process dotnet -ArgumentList 'run --project WebApi --no-launch-profile --urls http://localhost:5289' -WorkingDirectory $root -RedirectStandardOutput $apiOut -RedirectStandardError $apiErr -PassThru
Start-Sleep -Seconds 6
$front = Start-Process dotnet -ArgumentList 'run --project Volna.Storefront --no-launch-profile --urls http://localhost:5290' -WorkingDirectory $root -RedirectStandardOutput $frontOut -RedirectStandardError $frontErr -PassThru
Start-Sleep -Seconds 6

$pids = @{ api = $api.Id; front = $front.Id } | ConvertTo-Json
Set-Content -Path $pidFile -Value $pids -Encoding UTF8

Write-Host "API:    http://localhost:5289/swagger"
Write-Host "Front:  http://localhost:5290"
Write-Host "PIDs:   api=$($api.Id), front=$($front.Id)"
