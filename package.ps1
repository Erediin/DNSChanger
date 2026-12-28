$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot\dist"
Compress-Archive -LiteralPath Setup.exe -DestinationPath DNSChanger-Setup.zip -Force
$sha=[System.Security.Cryptography.SHA256]::Create()
'DNSChanger.exe','Setup.exe','DNSChanger-Setup.zip' | ForEach-Object {
    $hash=$sha.ComputeHash([IO.File]::ReadAllBytes((Resolve-Path $_).Path))
    [BitConverter]::ToString($hash).Replace('-','').ToLowerInvariant()+'  '+$_
} | Set-Content SHA256SUMS.txt -Encoding ascii
$sha.Dispose()
