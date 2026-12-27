# Builds, signs and packs the portable folder.
# With a purchased certificate:  .\package.ps1 -Thumbprint <its thumbprint>   (also adds a timestamp)
# On CI, after SignPath has already signed dist\ShuddhoLipi.exe:  .\package.ps1 -SkipSign
param([string]$Thumbprint, [switch]$SkipSign)
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
if (-not $SkipSign) {
  & .\build.ps1
  $name = 'CN=ShuddhoLipi (self-signed)'
  if ($Thumbprint) { $c = Get-Item "Cert:\CurrentUser\My\$Thumbprint" }
  else { $c = Get-ChildItem Cert:\CurrentUser\My -CodeSigningCert | Where-Object { $_.Subject -eq $name -and $_.NotAfter -gt (Get-Date).AddDays(30) } | Select-Object -First 1 }
  if (-not $c) { $c = New-SelfSignedCertificate -Type CodeSigningCert -Subject $name -CertStoreLocation Cert:\CurrentUser\My -NotAfter (Get-Date).AddYears(10) -HashAlgorithm SHA256 }
  if ($Thumbprint) { $s = Set-AuthenticodeSignature dist\ShuddhoLipi.exe $c -HashAlgorithm SHA256 -TimestampServer http://timestamp.digicert.com }
  else { $s = Set-AuthenticodeSignature dist\ShuddhoLipi.exe $c -HashAlgorithm SHA256 }
  "Signed by: $($s.SignerCertificate.Subject)  status: $($s.Status)"
}
$out = 'dist\ShuddhoLipi-1.2'
New-Item -ItemType Directory -Force $out | Out-Null
Copy-Item dist\ShuddhoLipi.exe $out -Force
Copy-Item data\readme.txt "$out\README.txt" -Force
Copy-Item data\it-guide.txt "$out\IT-GUIDE.txt" -Force
if ($SkipSign) { Remove-Item "$out\ShuddhoLipi.cer" -ErrorAction SilentlyContinue }
if (-not $SkipSign) { Export-Certificate -Cert $c -FilePath "$out\ShuddhoLipi.cer" | Out-Null }
"$((Get-FileHash $out\ShuddhoLipi.exe -Algorithm SHA256).Hash)  ShuddhoLipi.exe" | Set-Content "$out\SHA256.txt"
$src = Join-Path $env:TEMP ('sl-src-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory "$src\tests" | Out-Null
Copy-Item src, data, app.ico, app.manifest, build.ps1, package.ps1 $src -Recurse
Copy-Item tests\Tests.cs, tests\E2E.cs, tests\words.txt, tests\word.ps1, tests\Spell.cs "$src\tests"
Compress-Archive "$src\*" "$out\source.zip" -Force
Remove-Item $src -Recurse -Force
Compress-Archive $out dist\ShuddhoLipi-1.2.zip -Force
Get-ChildItem $out, dist\ShuddhoLipi-1.2.zip | Select-Object Name, Length
