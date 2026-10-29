# File role: Apply database migrations deliberately to the configured local database.
$ErrorActionPreference = 'Stop'
$taskRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$taskPreviousConnection = $env:ConnectionStrings__GarageX
Push-Location $taskRoot
try {
    if (!(Test-Path -LiteralPath '.local/database.json')) { throw 'Run Start-LocalDatabase.ps1 first.' }
    $taskCredentials = Get-Content .local/database.json -Raw | ConvertFrom-Json
    # This helper targets only the local development database created by our bootstrap script.
    $env:ConnectionStrings__GarageX = "Server=127.0.0.1;Port=3307;Database=garagex_dev;User=root;Password=$($taskCredentials.RootPassword)"
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'Tool restore failed' }
    dotnet ef database update --project src/GarageX.Api
    if ($LASTEXITCODE -ne 0) { throw 'Local migration failed' }
}
finally {
    $env:ConnectionStrings__GarageX = $taskPreviousConnection
    Pop-Location
}