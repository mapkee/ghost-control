$ErrorActionPreference = 'Stop'
$destination = Join-Path $env:LOCALAPPDATA 'Programs\GhostControl'
New-Item -ItemType Directory -Force -Path $destination | Out-Null
foreach ($file in @('GhostControl.exe', 'ViGEmClient.dll', 'GhostControl.ico', 'THIRD-PARTY-NOTICES.txt')) {
    Copy-Item -LiteralPath (Join-Path $PSScriptRoot $file) -Destination $destination -Force
}
$exe = Join-Path $destination 'GhostControl.exe'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
New-ItemProperty -Path $runKey -Name GhostControl -Value ('"' + $exe + '" --minimized') -PropertyType String -Force | Out-Null
$shortcutShell = New-Object -ComObject WScript.Shell
foreach ($folder in @([Environment]::GetFolderPath('DesktopDirectory'), [Environment]::GetFolderPath('Programs'))) {
    $shortcut = $shortcutShell.CreateShortcut((Join-Path $folder 'Ghost Control.lnk'))
    $shortcut.TargetPath = $exe
    $shortcut.WorkingDirectory = $destination
    $shortcut.Description = 'Magic Ghost P4: Xbox-режим, подсветка, диагностика'
    $shortcut.Save()
}
Write-Output "Installed: $exe"

