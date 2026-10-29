# File role: Run locked restore, release build, backend tests, frontend assertions and frontend build.
[CmdletBinding()]
param([switch]$RequireDatabase)
$ErrorActionPreference = 'Stop'
$taskRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
Push-Location $taskRoot
try {
    if ($RequireDatabase -and [string]::IsNullOrWhiteSpace($env:GARAGEX_TEST_CONNECTION)) { throw 'GARAGEX_TEST_CONNECTION is required; database verification cannot be skipped.' }
    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw 'Tool restore failed' }
    dotnet restore GarageX.slnx --locked-mode
    if ($LASTEXITCODE -ne 0) { throw 'Locked restore failed' }
    dotnet build GarageX.slnx --no-restore -c Release -warnaserror
    if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
    dotnet test GarageX.slnx --no-build -c Release --logger trx --results-directory docs/evidence/backend
    if ($LASTEXITCODE -ne 0) { throw 'Tests failed' }
    npm ci --prefix frontend/garagex-web
    if ($LASTEXITCODE -ne 0) { throw 'npm ci failed' }
    Get-ChildItem tests/frontend/*.test.cjs | Sort-Object Name | ForEach-Object {
        node $_.FullName
        if ($LASTEXITCODE -ne 0) { throw "Frontend test failed: $($_.Name)" }
    }
    npm run build --prefix frontend/garagex-web
    if ($LASTEXITCODE -ne 0) { throw 'Frontend verification failed' }
    if (!$env:GARAGEX_TEST_CONNECTION) { Write-Warning 'Database spike skipped. This is not a full compatibility pass.' }
}
finally { Pop-Location }
