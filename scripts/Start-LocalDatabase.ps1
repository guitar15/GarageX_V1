# File role: Prepare or start a loopback MariaDB instance and local-only credentials.
[CmdletBinding()]
param([switch]$Stop)
$ErrorActionPreference = 'Stop'
$taskRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$taskLocal = Join-Path $taskRoot '.local'
$taskBase = Join-Path $taskLocal 'mariadb-11.4.13-winx64'
$taskData = Join-Path $taskLocal 'mariadb-data'
$taskCredentials = Join-Path $taskLocal 'database.json'
$taskOldPassword = $env:MYSQL_PWD
try {
    if ($Stop) {
        if (!(Test-Path -LiteralPath $taskCredentials)) { throw 'No local database credentials' }
        $taskSaved = Get-Content -LiteralPath $taskCredentials -Raw | ConvertFrom-Json
        $env:MYSQL_PWD = $taskSaved.RootPassword
        & (Join-Path $taskBase 'bin/mariadb-admin.exe') --no-defaults --host=127.0.0.1 --port=3307 --user=root shutdown
        if ($LASTEXITCODE -ne 0) { throw 'Local database shutdown failed' }
        return
    }
    [IO.Directory]::CreateDirectory($taskLocal) | Out-Null
    if (!(Test-Path -LiteralPath (Join-Path $taskBase 'bin/mariadbd.exe'))) {
        $taskArchive = Join-Path $taskLocal 'mariadb-11.4.13-winx64.zip'
        Invoke-WebRequest 'https://downloads.mariadb.org/rest-api/mariadb/11.4.13/mariadb-11.4.13-winx64.zip' -OutFile $taskArchive
        $taskExpected = 'd62986d433eeebfde218560b276103831604a61e929e87f1a17f5aebd80257e2'
        if ((Get-FileHash -LiteralPath $taskArchive -Algorithm SHA256).Hash.ToLowerInvariant() -ne $taskExpected) { throw 'Archive checksum mismatch' }
        Expand-Archive -LiteralPath $taskArchive -DestinationPath $taskLocal
    }
    if (!(Test-Path -LiteralPath $taskCredentials)) {
        if (Test-Path -LiteralPath $taskData) { throw 'Existing data without credentials: manual recovery required' }
        $taskRootPassword = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
        $taskAppPassword = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
        $taskSaved = [pscustomobject]@{
            RootPassword = $taskRootPassword
            AppPassword = $taskAppPassword
            ConnectionString = "Server=127.0.0.1;Port=3307;Database=garagex_dev;User=garagex;Password=$taskAppPassword"
            TestConnectionString = "Server=127.0.0.1;Port=3307;User=root;Password=$taskRootPassword"
        }
        $taskSaved | ConvertTo-Json | Set-Content -LiteralPath $taskCredentials -Encoding utf8
        $taskIdentity = [Security.Principal.WindowsIdentity]::GetCurrent().Name
        & icacls $taskCredentials /inheritance:r /grant:r "${taskIdentity}:(F)" | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'Cannot restrict local database credential permissions.' }
        & (Join-Path $taskBase 'bin/mariadb-install-db.exe') "--datadir=$taskData" "--password=$taskRootPassword" --port=3307 --silent
        if ($LASTEXITCODE -ne 0) { throw 'Database initialization failed; inspect .local before retry' }
    }
    $taskSaved = Get-Content -LiteralPath $taskCredentials -Raw | ConvertFrom-Json
    $env:MYSQL_PWD = $taskSaved.RootPassword
    & (Join-Path $taskBase 'bin/mariadb-admin.exe') --no-defaults --host=127.0.0.1 --port=3307 --user=root ping 2>$null | Out-Null
    if ($LASTEXITCODE -ne 0) {
        $taskArguments = @('--no-defaults',"--basedir=$taskBase","--datadir=$taskData",'--port=3307','--bind-address=127.0.0.1','--console')
        Start-Process -FilePath (Join-Path $taskBase 'bin/mariadbd.exe') -ArgumentList $taskArguments -WindowStyle Hidden -RedirectStandardOutput (Join-Path $taskLocal 'mariadb.stdout.log') -RedirectStandardError (Join-Path $taskLocal 'mariadb.stderr.log') | Out-Null
    }
    $taskReady = $false
    for ($taskAttempt = 0; $taskAttempt -lt 30; $taskAttempt++) {
        & (Join-Path $taskBase 'bin/mariadb-admin.exe') --no-defaults --host=127.0.0.1 --port=3307 --user=root ping 2>$null | Out-Null
        if ($LASTEXITCODE -eq 0) { $taskReady = $true; break }
        Start-Sleep -Milliseconds 500
    }
    if (!$taskReady) { throw 'Local MariaDB did not become ready; inspect .local logs' }
    $taskSql = "CREATE DATABASE IF NOT EXISTS garagex_dev CHARACTER SET utf8mb4; CREATE USER IF NOT EXISTS 'garagex'@'127.0.0.1' IDENTIFIED BY '$($taskSaved.AppPassword)'; GRANT SELECT, INSERT, UPDATE, DELETE ON garagex_dev.* TO 'garagex'@'127.0.0.1';"
    $taskSql | & (Join-Path $taskBase 'bin/mariadb.exe') --no-defaults --host=127.0.0.1 --port=3307 --user=root
    if ($LASTEXITCODE -ne 0) { throw 'Local application database/user setup failed' }
    $env:ConnectionStrings__GarageX = $taskSaved.ConnectionString
    $env:GARAGEX_TEST_CONNECTION = $taskSaved.TestConnectionString
    Write-Output 'MariaDB 11.4.13 ready on loopback:3307. Local credentials stay in ignored .local/database.json. Process environment configured.'
}
finally { $env:MYSQL_PWD = $taskOldPassword }

