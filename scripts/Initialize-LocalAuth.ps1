# File role: Initialize local development authentication under explicit operator control.
$ErrorActionPreference = 'Stop'
$taskRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$taskLocal = Join-Path $taskRoot '.local'
[IO.Directory]::CreateDirectory($taskLocal) | Out-Null
$taskAuthPath = Join-Path $taskLocal 'auth.json'
$taskSetupPath = Join-Path $taskLocal 'setup-code.txt'
if (!(Test-Path -LiteralPath $taskAuthPath)) {
    $taskSetupCode = [Convert]::ToHexString([Security.Cryptography.RandomNumberGenerator]::GetBytes(24))
    $taskAuth = [pscustomobject]@{
        SigningKey = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
        SetupTokenHash = [Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($taskSetupCode)))
    }
    $taskAuth | ConvertTo-Json | Set-Content -LiteralPath $taskAuthPath -Encoding utf8
    Set-Content -LiteralPath $taskSetupPath -Value $taskSetupCode -Encoding utf8
}
foreach ($taskSecretPath in @($taskAuthPath,$taskSetupPath)) {
    if (Test-Path -LiteralPath $taskSecretPath) {
        $taskIdentity = [Security.Principal.WindowsIdentity]::GetCurrent().Name
        & icacls $taskSecretPath /inheritance:r /grant:r "${taskIdentity}:(F)" | Out-Null
        if ($LASTEXITCODE -ne 0) { throw 'Cannot restrict local authentication file permissions.' }
    }
}
$taskAuth = Get-Content -LiteralPath $taskAuthPath -Raw | ConvertFrom-Json
$env:Auth__SigningKey = $taskAuth.SigningKey
$env:Auth__SetupTokenHash = $taskAuth.SetupTokenHash
Write-Output 'Local authentication key loaded. First-install code is in ignored .local/setup-code.txt; never share auth.json.'

