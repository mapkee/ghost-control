$ErrorActionPreference = 'Stop'
$existing=Get-Process GhostControl -ErrorAction SilentlyContinue
foreach($p in $existing){if($p.Path -and $p.Path -like '*GhostControl*'){$p | Stop-Process}}
if(-not (Get-Service ViGEmBus -ErrorAction SilentlyContinue)){
    $driver=Join-Path $PSScriptRoot 'ViGEmBus_1.22.0_x64_x86_arm64.exe'
    if(-not (Test-Path -LiteralPath $driver)){throw 'Bundled ViGEmBus installer is missing'}
    $signature=Get-AuthenticodeSignature -LiteralPath $driver
    if($signature.Status -ne 'Valid' -or $signature.SignerCertificate.Subject -notlike '*Nefarius*'){throw 'Invalid driver signature'}
    $driverProcess=Start-Process -FilePath $driver -ArgumentList '/quiet /norestart' -Verb RunAs -Wait -PassThru -WindowStyle Hidden
    if($driverProcess.ExitCode -notin @(0,3010)){throw "Driver installation failed: $($driverProcess.ExitCode)"}
}

$destination = Join-Path $env:LOCALAPPDATA 'Programs\GhostControl'
New-Item -ItemType Directory -Force -Path $destination | Out-Null
foreach ($file in @('GhostControl.exe', 'ViGEmClient.dll', 'GhostControl.ico', 'THIRD-PARTY-NOTICES.txt')) {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot $file) -Destination $destination -Force
}
Copy-Item -LiteralPath (Join-Path $PSScriptRoot "GhostControl.ico") -Destination (Join-Path $destination "GhostControl-shell.ico") -Force
$exe = Join-Path $destination 'GhostControl.exe'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
New-ItemProperty -Path $runKey -Name GhostControl -Value ('"' + $exe + '" --minimized') -PropertyType String -Force | Out-Null
$shortcutShell = New-Object -ComObject WScript.Shell
foreach ($folder in @([Environment]::GetFolderPath('DesktopDirectory'), [Environment]::GetFolderPath('Programs'))) {
    $shortcut = $shortcutShell.CreateShortcut((Join-Path $folder 'Ghost Control.lnk'))
    $shortcut.TargetPath = $exe
    $shortcut.WorkingDirectory = $destination
    $shortcut.IconLocation = (Join-Path $destination "GhostControl-shell.ico")
    $shortcut.Description = 'Magic Ghost P4: Xbox-режим, подсветка, диагностика'
    $shortcut.Save()
}
Write-Output "Installed: $exe"


Start-Process -FilePath $exe
