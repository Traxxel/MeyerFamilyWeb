#Requires -Version 5.1
# Startet zuerst die API (localhost:5002), nach kurzer Wartezeit das Web-Frontend (localhost:5000).
# Ausführung im Repo-Root:  .\start-api-and-web.ps1

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

[string] $repoRoot = $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($repoRoot)) {
    $repoRoot = (Get-Location).Path
}

Set-Location -LiteralPath $repoRoot

[string] $apiProject = Join-Path $repoRoot "src\XXXYYYZZZ.Api\XXXYYYZZZ.Api.csproj"
[string] $webProject = Join-Path $repoRoot "src\XXXYYYZZZ.Web\XXXYYYZZZ.Web.csproj"

if (-not (Test-Path -LiteralPath $apiProject)) {
    Write-Error "API-Projekt nicht gefunden: $apiProject"
}

if (-not (Test-Path -LiteralPath $webProject)) {
    Write-Error "Web-Projekt nicht gefunden: $webProject"
}

[string] $apiCommand = "Set-Location -LiteralPath '$repoRoot'; dotnet run --project '$apiProject' --launch-profile http"
[string] $webCommand = "Set-Location -LiteralPath '$repoRoot'; dotnet run --project '$webProject' --launch-profile http"

Start-Process -FilePath "powershell.exe" -ArgumentList @("-NoExit", "-Command", $apiCommand)

# API kurz hochfahren lassen, bevor das Web startet (bei Bedarf Wert erhöhen).
[int] $waitSeconds = 5
Start-Sleep -Seconds $waitSeconds

Start-Process -FilePath "powershell.exe" -ArgumentList @("-NoExit", "-Command", $webCommand)

Write-Host "API- und Web-Fenster wurden geöffnet (API zuerst, dann Web nach ${waitSeconds}s)."
