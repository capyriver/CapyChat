param(
  [Parameter(Mandatory)][string]$Source,
  [string]$OutDir = (Join-Path $PSScriptRoot '..\src')
)
# Builds the CapyChat AI avatar assets from the supplied artwork:
#   capychat-logo.png (256 px, transparent rounded corners) and capychat.ico (16-256 px).
# The artwork tile is cropped out of its flat background and its corners are masked.
Add-Type -AssemblyName System.Drawing
$src = New-Object System.Drawing.Bitmap $Source
# Tile bounds measured on the supplied 165x167 artwork (dark background outside the bevel).
$tile = New-Object System.Drawing.Rectangle 5, 1, 153, 165
if ($src.Width -ne 165 -or $src.Height -ne 167) { $tile = New-Object System.Drawing.Rectangle 0, 0, $src.Width, $src.Height }

function New-Avatar([int]$size) {
  $bmp = New-Object System.Drawing.Bitmap $size, $size, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.Clear([System.Drawing.Color]::Transparent)
  $g.SmoothingMode = 'AntiAlias'; $g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'; $g.CompositingQuality = 'HighQuality'
  $scale = $size / [Math]::Max($tile.Width, $tile.Height)
  $w = $tile.Width * $scale; $h = $tile.Height * $scale
  $x = ($size - $w) / 2; $y = ($size - $h) / 2
  $r = [Math]::Min($w, $h) * 0.2; $d = 2 * $r
  $path = New-Object System.Drawing.Drawing2D.GraphicsPath
  $path.AddArc($x, $y, $d, $d, 180, 90); $path.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
  $path.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90); $path.AddArc($x, $y + $h - $d, $d, $d, 90, 90); $path.CloseFigure()
  $g.SetClip($path)
  $dest = New-Object System.Drawing.RectangleF ([single]$x), ([single]$y), ([single]$w), ([single]$h)
  $g.DrawImage($src, $dest, [System.Drawing.RectangleF]$tile, [System.Drawing.GraphicsUnit]::Pixel)
  $g.Dispose(); $bmp
}

$png = Join-Path $OutDir 'capychat-logo.png'
$big = New-Avatar 256; $big.Save($png, [System.Drawing.Imaging.ImageFormat]::Png); $big.Dispose()

$sizes = 16, 20, 24, 32, 40, 48, 64, 128, 256
$frames = foreach ($s in $sizes) { $b = New-Avatar $s; $ms = New-Object IO.MemoryStream; $b.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png); $b.Dispose(); , $ms.ToArray() }
$ico = Join-Path $OutDir 'capychat.ico'
$fs = [IO.File]::Create($ico); $w = New-Object IO.BinaryWriter $fs
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
  $s = $sizes[$i]; $data = $frames[$i]; $dim = $(if ($s -ge 256) { 0 } else { $s })
  $w.Write([byte]$dim); $w.Write([byte]$dim); $w.Write([byte]0); $w.Write([byte]0)
  $w.Write([uint16]1); $w.Write([uint16]32); $w.Write([uint32]$data.Length); $w.Write([uint32]$offset); $offset += $data.Length
}
foreach ($data in $frames) { $w.Write($data) }
$w.Close(); $src.Dispose()
"png: $((Get-Item $png).Length) bytes, ico: $((Get-Item $ico).Length) bytes"
