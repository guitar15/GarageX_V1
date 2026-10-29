# File role: Start the local API with the configured development environment.
$ErrorActionPreference = 'Stop'
$taskRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
Push-Location $taskRoot
try {
    if (!$env:ConnectionStrings__GarageX) {
        if (!(Test-Path -LiteralPath '.local/database.json')) { throw 'Start local database first or provide ConnectionStrings__GarageX.' }
        $env:ConnectionStrings__GarageX = (Get-Content .local/database.json -Raw | ConvertFrom-Json).ConnectionString
    }
    & (Join-Path $PSScriptRoot 'Initialize-LocalAuth.ps1')
$env:ASPNETCORE_ENVIRONMENT = 'Development'
    dotnet run --project src/GarageX.Api --urls http://127.0.0.1:5180
    if ($LASTEXITCODE -ne 0) { throw 'API stopped with an error' }
}
finally { Pop-Location }