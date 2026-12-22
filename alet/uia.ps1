# UI Automation: -ad "<düymənin adı>" basır (Invoke/Toggle), pəncərələri sadalayır; -sekil <ad>: böyük pəncərənin şəkli; $env:EN=470: eni dəyişib şəkil (dar.png). Şəkillər %TEMP%\sidekod-*.png
param([string]$ad, [string]$pencere = '', [string]$sekil = '')
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Drawing
$p = (Get-Process SideKod).Id
$kok = [System.Windows.Automation.AutomationElement]::RootElement
$sert = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ProcessIdProperty, $p)
$pencereler = $kok.FindAll([System.Windows.Automation.TreeScope]::Children, $sert)
foreach ($w in $pencereler) {
  $r = $w.Current.BoundingRectangle
  if ($ad) {
    $c = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, $ad)
    $el = $w.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $c)
    if ($el) {
      $pat = $null
      if ($el.TryGetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern, [ref]$pat)) { $pat.Invoke(); "invoke $ad" }
      elseif ($el.TryGetCurrentPattern([System.Windows.Automation.TogglePattern]::Pattern, [ref]$pat)) { $pat.Toggle(); "toggle $ad" }
      $ad = ''
    }
  }
  "$($w.Current.Name) | $r"
}
Start-Sleep -Milliseconds 700
if ($sekil) {
  foreach ($w in $kok.FindAll([System.Windows.Automation.TreeScope]::Children, $sert)) {
    $r = $w.Current.BoundingRectangle
    if ($r.Width -gt 360) {
      $b = New-Object System.Drawing.Bitmap ([int]$r.Width), ([int]$r.Height)
      [System.Drawing.Graphics]::FromImage($b).CopyFromScreen([int]$r.X, [int]$r.Y, 0, 0, $b.Size)
      $b.Save("$env:TEMP\sidekod-$sekil.png"); "sekil $r"
    }
  }
}
if ($env:EN) {
  foreach ($w in $kok.FindAll([System.Windows.Automation.TreeScope]::Children, $sert)) {
    if ($w.Current.BoundingRectangle.Width -gt 360) { $t=$w.GetCurrentPattern([System.Windows.Automation.TransformPattern]::Pattern); $t.Resize([int]$env:EN, 600); Start-Sleep -Milliseconds 800
      $r = $w.Current.BoundingRectangle; $b = New-Object System.Drawing.Bitmap ([int]$r.Width), ([int]$r.Height)
      [System.Drawing.Graphics]::FromImage($b).CopyFromScreen([int]$r.X, [int]$r.Y, 0, 0, $b.Size); $b.Save("$env:TEMP\sidekod-dar.png"); "dar $r" }
  }
}
