# Siçanı sağ kənar xəttinə aparıb açılışın kadrlarını çəkir (ms siyahısı aşağıda; xətt x=-2 üçün, ekrana görə dəyiş). Şəkillər %TEMP%\sidekod-h<ms>.png
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
Add-Type @"
using System; using System.Runtime.InteropServices;
public static class M { [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y); }
"@
[M]::SetCursorPos(400, 600) | Out-Null; Start-Sleep -Milliseconds 400
$t = [Diagnostics.Stopwatch]::StartNew()
[M]::SetCursorPos(-2, 600) | Out-Null
foreach ($ms in 50,75,100,125) { while ($t.ElapsedMilliseconds -lt $ms) {}
  $b = New-Object System.Drawing.Bitmap 330, 80; [System.Drawing.Graphics]::FromImage($b).CopyFromScreen(-330, 560, 0, 0, $b.Size); $b.Save("$env:TEMP\sidekod-h$ms.png") }
[M]::SetCursorPos(400, 600) | Out-Null
