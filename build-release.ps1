$ErrorActionPreference='Stop'
Push-Location $PSScriptRoot
try{
 .\build.ps1
 New-Item -ItemType Directory -Force dist | Out-Null
 $driver=Join-Path $env:USERPROFILE 'Downloads\ViGEmBus_1.22.0_x64_x86_arm64.exe'
 if(!(Test-Path -LiteralPath $driver)){
  $driver=Join-Path $PWD 'dist\ViGEmBus_1.22.0_x64_x86_arm64.exe'
  Invoke-WebRequest 'https://github.com/nefarius/ViGEmBus/releases/download/v1.22.0/ViGEmBus_1.22.0_x64_x86_arm64.exe' -OutFile $driver
 }
 $sig=Get-AuthenticodeSignature -LiteralPath $driver
 if($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Subject -notlike '*Nefarius*'){throw 'Invalid driver signature'}
 Compress-Archive -LiteralPath GhostControl.exe,ViGEmClient.dll,GhostControl.ico,install.ps1,THIRD-PARTY-NOTICES.txt,README.md,$driver -DestinationPath dist\payload.zip -Force
 & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /platform:x64 /win32icon:GhostControl.ico /out:dist\GhostControl-Setup.exe /resource:dist\payload.zip,payload /reference:System.Windows.Forms.dll /reference:System.IO.Compression.dll /reference:System.IO.Compression.FileSystem.dll Setup.cs
 if($LASTEXITCODE -ne 0){throw 'Setup compilation failed'}
}finally{Pop-Location}
