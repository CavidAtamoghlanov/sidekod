param([string]$Cixis)
Add-Type -AssemblyName System.Drawing
function Yumru($g, $x, $y, $w, $h, $r, $firca) {
  $p = New-Object System.Drawing.Drawing2D.GraphicsPath
  $d = 2 * $r
  $p.AddArc($x, $y, $d, $d, 180, 90); $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
  $p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90); $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
  $p.CloseFigure(); $g.FillPath($firca, $p)
}
function Ciz([int]$s) {
  $k = $s / 64.0
  $bmp = New-Object System.Drawing.Bitmap $s, $s, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.SmoothingMode = 'AntiAlias'; $g.PixelOffsetMode = 'HighQuality'; $g.Clear([System.Drawing.Color]::Transparent)
  $fon = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#16233B'))
  Yumru $g (2*$k) (2*$k) (60*$k) (60*$k) (14*$k) $fon
  $qelem = New-Object System.Drawing.Pen ([System.Drawing.Color]::White), (7*$k)
  $qelem.StartCap = 'Round'; $qelem.EndCap = 'Round'; $qelem.LineJoin = 'Round'
  # "Gövdə": K-nın gövdəsi yaşıl kənar xəttidir (Side), qolları ağdır (Kod)
  $yasil = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#22C55E'))
  Yumru $g (15*$k) (9*$k) (7*$k) (46*$k) (3.5*$k) $yasil
  $g.DrawLines($qelem, [System.Drawing.PointF[]]@((New-Object System.Drawing.PointF (44*$k), (13*$k)), (New-Object System.Drawing.PointF (26*$k), (32*$k)), (New-Object System.Drawing.PointF (44*$k), (51*$k))))
  $g.Dispose(); return $bmp
}
$olculer = 16, 24, 32, 48, 64, 128, 256
$pngler = @()
foreach ($o in $olculer) {
  $b = Ciz $o; $m = New-Object System.IO.MemoryStream; $b.Save($m, [System.Drawing.Imaging.ImageFormat]::Png); $pngler += ,($m.ToArray())
  if ($o -eq 256) { $b.Save("$Cixis.png", [System.Drawing.Imaging.ImageFormat]::Png) }
}
$f = [System.IO.File]::Create($Cixis); $w = New-Object System.IO.BinaryWriter $f
$w.Write([UInt16]0); $w.Write([UInt16]1); $w.Write([UInt16]$olculer.Count)
$yer = 6 + 16 * $olculer.Count
for ($i = 0; $i -lt $olculer.Count; $i++) {
  $o = $olculer[$i]; $b = if ($o -ge 256) { 0 } else { $o }
  $w.Write([byte]$b); $w.Write([byte]$b); $w.Write([byte]0); $w.Write([byte]0)
  $w.Write([UInt16]1); $w.Write([UInt16]32); $w.Write([UInt32]$pngler[$i].Length); $w.Write([UInt32]$yer)
  $yer += $pngler[$i].Length
}
foreach ($p in $pngler) { $w.Write($p) }
$w.Close()
"ok"
