# SideKod-u Windows-da yığır və quraşdırır (macOS üçün: qur-mac.sh): %LOCALAPPDATA%\Programs\SideKod, Start menyusunda və iş masasında "SideKod".
# Köhnə ad (Köməkçi) ilə quraşdırılmış proqram və qısayolları silinir; ayarlar və məlumat proqramın özü ilk açılışda köçürür.
# İşlətmə: powershell -NoProfile -ExecutionPolicy Bypass -File qur.ps1
$ErrorActionPreference = 'Stop'
$yer = Join-Path $env:LOCALAPPDATA 'Programs\SideKod'
Get-Process SideKod, Komekci -ErrorAction SilentlyContinue | Stop-Process
Start-Sleep 1
dotnet publish "$PSScriptRoot\SideKod.csproj" -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -o $yer --nologo -v q
if ($LASTEXITCODE -ne 0) { throw 'Yığılmadı' }
$kohne = Join-Path $env:LOCALAPPDATA 'Programs\Komekci'
if (Test-Path $kohne) { Remove-Item -Recurse -Force $kohne }
$shell = New-Object -ComObject WScript.Shell
foreach ($qovluq in @([Environment]::GetFolderPath('Programs'), [Environment]::GetFolderPath('Desktop'))) {
  Get-ChildItem $qovluq -Filter 'K*.lnk' | Where-Object { $_.Name -in 'Komekci.lnk', "K$([char]0xF6)m$([char]0x259)k$([char]0xE7)i.lnk" } | Remove-Item -Force
  $l = $shell.CreateShortcut((Join-Path $qovluq 'SideKod.lnk'))
  $l.TargetPath = Join-Path $yer 'SideKod.exe'; $l.WorkingDirectory = $yer; $l.Description = 'SideKod'
  $l.Save()
}
Start-Process (Join-Path $yer 'SideKod.exe')
"Quraşdırıldı: $yer"
