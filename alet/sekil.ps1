# Ekran şəkli (bütün ekranlar və ya -x -y -w -h hissəsi), -qisayol: əvvəl Ctrl+Alt+K basır. Şəkil: %TEMP%\sidekod-<ad>.png
param([string]$ad, [int]$x=0, [int]$y=0, [int]$w=0, [int]$h=0, [switch]$qisayol)
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class K { [DllImport("user32.dll")] public static extern void keybd_event(byte k, byte s, uint f, UIntPtr e); }
"@
if ($qisayol) { [K]::keybd_event(0x11,0,0,[UIntPtr]::Zero); [K]::keybd_event(0x12,0,0,[UIntPtr]::Zero); [K]::keybd_event(0x4B,0,0,[UIntPtr]::Zero); [K]::keybd_event(0x4B,0,2,[UIntPtr]::Zero); [K]::keybd_event(0x12,0,2,[UIntPtr]::Zero); [K]::keybd_event(0x11,0,2,[UIntPtr]::Zero); Start-Sleep -Milliseconds 900 }
$v = [System.Windows.Forms.SystemInformation]::VirtualScreen
if ($w -eq 0) { $x=$v.X; $y=$v.Y; $w=$v.Width; $h=$v.Height }
$b = New-Object System.Drawing.Bitmap $w, $h
$g = [System.Drawing.Graphics]::FromImage($b); $g.CopyFromScreen($x, $y, 0, 0, $b.Size)
$b.Save("$env:TEMP\sidekod-$ad.png"); "$($v.X),$($v.Y) $($v.Width)x$($v.Height)"
[System.Windows.Forms.Screen]::AllScreens | % { "$($_.DeviceName) $($_.Bounds) WA=$($_.WorkingArea) primary=$($_.Primary)" }
