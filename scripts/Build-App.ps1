# File role: Restore, build and publish the local frontend and API artifacts.
$ErrorActionPreference = 'Stop'
$taskRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
Push-Location $taskRoot
try {
    npm ci --prefix frontend/garagex-web
    if ($LASTEXITCODE -ne 0) { throw 'Frontend restore failed' }
    npm run build --prefix frontend/garagex-web
    if ($LASTEXITCODE -ne 0) { throw 'Frontend build failed' }
    Copy-Item -Path frontend/garagex-web/dist/* -Destination src/GarageX.Api/wwwroot -Recurse -Force
    dotnet restore GarageX.slnx --locked-mode
    if ($LASTEXITCODE -ne 0) { throw 'Locked restore failed' }
    dotnet publish src/GarageX.Api -c Release --no-restore -o .local/publish
    if ($LASTEXITCODE -ne 0) { throw 'API publish failed' }
    Write-Output 'Local build artifact: .local/publish. Nothing deployed.'
}
finally { Pop-Location }