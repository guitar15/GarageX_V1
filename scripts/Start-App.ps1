# File role: Launch the locally published GarageX application.
$ErrorActionPreference = 'Stop'
$taskRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$taskArtifact = Join-Path $taskRoot '.local/publish'
$taskPreviousConnection = $env:ConnectionStrings__GarageX
$taskPreviousEnvironment = $env:ASPNETCORE_ENVIRONMENT
if (!(Test-Path -LiteralPath (Join-Path $taskArtifact 'GarageX.Api.dll'))) { throw 'Run Build-App.ps1 first.' }
if (!$env:ConnectionStrings__GarageX) {
    $taskCredentials = Join-Path $taskRoot '.local/database.json'
    if (!(Test-Path -LiteralPath $taskCredentials)) { throw 'Start the local database or provide ConnectionStrings__GarageX.' }
    $env:ConnectionStrings__GarageX = (Get-Content -LiteralPath $taskCredentials -Raw | ConvertFrom-Json).ConnectionString
}
& (Join-Path $PSScriptRoot 'Initialize-LocalAuth.ps1')
$env:ASPNETCORE_ENVIRONMENT = 'Development'
Push-Location $taskArtifact
try {
    dotnet GarageX.Api.dll --urls http://127.0.0.1:5180
    if ($LASTEXITCODE -ne 0) { throw 'Local application exited with an error' }
}
finally {
    Pop-Location
    $env:ConnectionStrings__GarageX = $taskPreviousConnection
    $env:ASPNETCORE_ENVIRONMENT = $taskPreviousEnvironment
}