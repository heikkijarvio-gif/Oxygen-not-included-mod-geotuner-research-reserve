$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$bitmap = [System.Drawing.Bitmap]::new(512, 512)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$color = { param($hex) [System.Drawing.ColorTranslator]::FromHtml($hex) }
$brush = { param($hex) [System.Drawing.SolidBrush]::new((& $color $hex)) }
$pen = { param($hex, $width) [System.Drawing.Pen]::new((& $color $hex), $width) }
$font = { param($size, $style) [System.Drawing.Font]::new('Segoe UI', $size, $style, [System.Drawing.GraphicsUnit]::Pixel) }

$background = [System.Drawing.Drawing2D.LinearGradientBrush]::new(
    [System.Drawing.Rectangle]::new(0, 0, 512, 512), (& $color '#122538'),
    (& $color '#172E3B'), 45)
$graphics.FillRectangle($background, 0, 0, 512, 512)
$grid = & $pen '#203B4C' 1
for ($i = 16; $i -lt 512; $i += 24) {
    $graphics.DrawLine($grid, $i, 0, $i, 512)
    $graphics.DrawLine($grid, 0, $i, 512, $i)
}
$ring = & $pen '#294B5A' 16
$ring.StartCap = $ring.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$graphics.DrawArc($ring, 108, 108, 296, 296, 135, 270)
$accent = & $pen '#55D8C1' 16
$accent.StartCap = $accent.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$graphics.DrawArc($accent, 108, 108, 296, 296, 135, 240)
$inner = & $pen '#327183' 2
$graphics.DrawEllipse($inner, 128, 128, 256, 256)
$white = & $brush '#EAF8F5'
$mint = & $brush '#55D8C1'
$muted = & $brush '#A7C9D0'
$bold = [System.Drawing.FontStyle]::Bold
$regular = [System.Drawing.FontStyle]::Regular
$center = [System.Drawing.StringFormat]::new()
$center.Alignment = [System.Drawing.StringAlignment]::Center
$graphics.DrawString('GEOTUNER', (& $font 34 $bold), $white, 256, 20, $center)
$graphics.DrawString('200%', (& $font 67 $bold), $white, 256, 196, $center)
$graphics.DrawString('DATA RESERVE', (& $font 17 $bold), $mint, 256, 273, $center)
$graphics.DrawString('RESEARCH RESERVE', (& $font 28 $bold), $white, 256, 420, $center)
$graphics.DrawString('OXYGEN NOT INCLUDED', (& $font 15 $regular), $muted, 256, 462, $center)

$output = Join-Path $PSScriptRoot 'mod\preview.png'
$bitmap.Save($output, [System.Drawing.Imaging.ImageFormat]::Png)
$graphics.Dispose()
$bitmap.Dispose()
Write-Output "Created $output"
