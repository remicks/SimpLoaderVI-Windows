# Builds the "Sad Puppy" window background (Settings > Appearance > Background): the text-free HD puppy
# (art/simp-loader-vi-puppy-hd.png) on a Vice Nights night sky with pink and cyan glows and a faint horizon grid.
# Writes src/AmericasLauncher/assets/backgrounds/13-sad-puppy.jpg at 1920x1080, like the other backgrounds.
param([string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot))
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore,WindowsBase
$source = Join-Path $ProjectRoot 'art\simp-loader-vi-puppy-hd.png'
$output = Join-Path $ProjectRoot 'src\AmericasLauncher\assets\backgrounds\13-sad-puppy.jpg'
function Color([string]$hex, [byte]$alpha = 255) { $c = [Windows.Media.ColorConverter]::ConvertFromString($hex); $c.A = $alpha; $c }
function Glow([string]$hex, [byte]$alpha) {
    $brush = [Windows.Media.RadialGradientBrush]::new()
    $brush.GradientStops.Add([Windows.Media.GradientStop]::new((Color $hex $alpha), 0))
    $brush.GradientStops.Add([Windows.Media.GradientStop]::new((Color $hex 0), 1))
    $brush
}

$puppy = [Windows.Media.Imaging.BitmapImage]::new()
$puppy.BeginInit(); $puppy.CacheOption = [Windows.Media.Imaging.BitmapCacheOption]::OnLoad; $puppy.UriSource = [Uri]$source; $puppy.EndInit()

$width = 1920; $height = 1080
$visual = [Windows.Media.DrawingVisual]::new()
[Windows.Media.RenderOptions]::SetBitmapScalingMode($visual, [Windows.Media.BitmapScalingMode]::HighQuality)
$dc = $visual.RenderOpen()

# Night sky: deep violet at the top to a magenta haze at the horizon.
$sky = [Windows.Media.LinearGradientBrush]::new()
$sky.StartPoint = [Windows.Point]::new(0, 0); $sky.EndPoint = [Windows.Point]::new(0, 1)
$sky.GradientStops.Add([Windows.Media.GradientStop]::new((Color '#0E0620'), 0))
$sky.GradientStops.Add([Windows.Media.GradientStop]::new((Color '#24093A'), 0.55))
$sky.GradientStops.Add([Windows.Media.GradientStop]::new((Color '#4A0D4E'), 0.78))
$sky.GradientStops.Add([Windows.Media.GradientStop]::new((Color '#14061F'), 1))
$dc.DrawRectangle($sky, $null, [Windows.Rect]::new(0, 0, $width, $height))

# The puppy sits right of centre (the sidebar covers the left), with a pink glow on its pink side and a cyan one on its blue side.
$size = 900.0
$cx = 1120.0; $cy = 540.0
$dc.DrawEllipse((Glow '#FF4FAE' 110), $null, [Windows.Point]::new($cx - 230, $cy), 620, 560)
$dc.DrawEllipse((Glow '#4FF0F5' 90), $null, [Windows.Point]::new($cx + 230, $cy), 620, 560)

# Faint horizon grid under the puppy, in the Sunset Grid style.
$gridPen = [Windows.Media.Pen]::new([Windows.Media.SolidColorBrush]::new((Color '#FF4FAE' 46)), 1.5)
$horizon = 840.0
for ($i = 0; $i -lt 9; $i++) { $y = $horizon + [Math]::Pow($i / 8.0, 1.8) * ($height - $horizon); $dc.DrawLine($gridPen, [Windows.Point]::new(0, $y), [Windows.Point]::new($width, $y)) }
for ($i = -14; $i -le 14; $i++) { $dc.DrawLine($gridPen, [Windows.Point]::new($cx + $i * 40, $horizon), [Windows.Point]::new($cx + $i * 260, $height)) }

$dc.DrawImage($puppy, [Windows.Rect]::new($cx - $size / 2, $cy - $size / 2 - 10, $size, $size))
$dc.Close()

$bitmap = [Windows.Media.Imaging.RenderTargetBitmap]::new($width, $height, 96, 96, [Windows.Media.PixelFormats]::Pbgra32)
$bitmap.Render($visual)
$encoder = [Windows.Media.Imaging.JpegBitmapEncoder]::new()
$encoder.QualityLevel = 88
$encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
$file = [IO.File]::Create($output)
try { $encoder.Save($file) } finally { $file.Dispose() }
Write-Output "Built the Sad Puppy background: $output"
