# Fezra Keyboard Piano - Interactive Installer Script

Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "  FEZRA KEYBOARD PIANO - KURULUM SIHIRBAZI  " -ForegroundColor White -BackgroundColor Blue
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

# Default Local AppData Programs path (ideal for non-admin user installs!)
$defaultPath = "$env:USERPROFILE\AppData\Local\Programs\FezraKeyboardPiano"
Write-Host "Kurulum dizini: $defaultPath" -ForegroundColor Gray

# Create installation directory if not exists
if (!(Test-Path $defaultPath)) {
    New-Item -ItemType Directory -Path $defaultPath | Out-Null
}

# Resolve release executable location
$exeSource = "$PSScriptRoot\bin\Release\net9.0-windows\win-x64\publish\FezraKeyboardPiano.exe"
if (!(Test-Path $exeSource)) {
    $exeSource = "$PSScriptRoot\FezraKeyboardPiano.exe"
}

if (Test-Path $exeSource) {
    Copy-Item $exeSource -Destination "$defaultPath\FezraKeyboardPiano.exe" -Force
    Write-Host "[OK] Uygulama dosyalari basariyla kopyalandi." -ForegroundColor Green
} else {
    Write-Host "[ERROR] FezraKeyboardPiano.exe derleme ciktisi bulunamadi!" -ForegroundColor Red
    Write-Host "Lutfi, lutfen kurucuyu calistirmadan once projeyi derleyin." -ForegroundColor Yellow
    Exit
}

# Create desktop shortcut using WScript.Shell COM object
$WshShell = New-Object -ComObject WScript.Shell
$Shortcut = $WshShell.CreateShortcut("$env:USERPROFILE\Desktop\Fezra Keyboard Piano.lnk")
$Shortcut.TargetPath = "$defaultPath\FezraKeyboardPiano.exe"
$Shortcut.WorkingDirectory = $defaultPath
$Shortcut.Description = "Fezra Keyboard Piano - Roblox Auto Piano Player"
$Shortcut.Save()
Write-Host "[OK] Masaustu kisayolu olusturuldu." -ForegroundColor Green

# Create Start Menu program entry
$StartMenuPath = "$env:APPDATA\Microsoft\Windows\Start Menu\Programs"
if (Test-Path $StartMenuPath) {
    $ShortcutSM = $WshShell.CreateShortcut("$StartMenuPath\Fezra Keyboard Piano.lnk")
    $ShortcutSM.TargetPath = "$defaultPath\FezraKeyboardPiano.exe"
    $ShortcutSM.WorkingDirectory = $defaultPath
    $ShortcutSM.Description = "Fezra Keyboard Piano - Roblox Auto Piano Player"
    $ShortcutSM.Save()
    Write-Host "[OK] Baslangic Menusu kisayolu olusturuldu." -ForegroundColor Green
}

Write-Host ""
Write-Host "Tebrikler! Kurulum basariyla tamamlandi!" -ForegroundColor Green
Write-Host "Fezra Keyboard Piano'yu artik masaustundeki kisayoldan veya Baslangic Menusunden baslatabilirsiniz." -ForegroundColor White
Write-Host ""

$launch = Read-Host "Uygulama simdi baslatilsin mi? (E/H)"
if ($launch -eq 'E' -or $launch -eq 'e' -or $launch -eq 'y' -or $launch -eq 'yes') {
    Start-Process "$defaultPath\FezraKeyboardPiano.exe"
}
