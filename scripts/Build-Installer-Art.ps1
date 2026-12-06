# Rebuilds precise installer branding from the existing approved VI master and bundled Bowlby One font.
param([string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot))
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationCore,WindowsBase
$out = Join-Path $ProjectRoot 'installer\assets'
New-Item -ItemType Directory -Path $out -Force | Out-Null
function Brush([string]$hex) { [Windows.Media.SolidColorBrush]::new([Windows.Media.ColorConverter]::ConvertFromString($hex)) }
function Write-Png($visual, [int]$width, [int]$height, [string]$name) {
    $bitmap = [Windows.Media.Imaging.RenderTargetBitmap]::new($width,$height,96,96,[Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($visual)
    $encoder = [Windows.Media.Imaging.PngBitmapEncoder]::new()
    $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
    $file = [IO.File]::Create((Join-Path $out $name))
    try { $encoder.Save($file) } finally { $file.Dispose() }
}
$visual = [Windows.Media.DrawingVisual]::new(); $dc = $visual.RenderOpen()
$gradient = [Windows.Media.LinearGradientBrush]::new()
$gradient.StartPoint = [Windows.Point]::new(0,0); $gradient.EndPoint = [Windows.Point]::new(1,0)
foreach ($stop in @(@('#4FF0F5',0.0),@('#B65CFF',0.4),@('#FF4FAE',0.72),@('#FFB66B',1.0))) {
    $gradient.GradientStops.Add([Windows.Media.GradientStop]::new([Windows.Media.ColorConverter]::ConvertFromString($stop[0]),$stop[1]))
}
$dc.DrawRectangle($gradient,$null,[Windows.Rect]::new(0,0,1600,8)); $dc.Close()
Write-Png $visual 1600 8 'sunset-stripe.png'
$visual = [Windows.Media.DrawingVisual]::new(); $dc = $visual.RenderOpen()
$dc.DrawRectangle((Brush '#1B0F2E'),$null,[Windows.Rect]::new(0,0,420,1200))
$glow = [Windows.Media.RadialGradientBrush]::new([Windows.Media.ColorConverter]::ConvertFromString('#55254C'),[Windows.Media.ColorConverter]::ConvertFromString('#1B0F2E'))
$dc.DrawEllipse($glow,$null,[Windows.Point]::new(260,1130),500,320)
$line = [Windows.Media.Pen]::new((Brush '#412052'),1)
foreach ($y in @(980,1020,1070,1130,1195)) { $dc.DrawLine($line,[Windows.Point]::new(0,$y),[Windows.Point]::new(420,$y)) }
foreach ($x in @(-600,-300,0,210,420,720,1020)) { $dc.DrawLine($line,[Windows.Point]::new(210,940),[Windows.Point]::new($x,1200)) }
$dc.Close(); Write-Png $visual 420 1200 'vice-rail.png'
$visual = [Windows.Media.DrawingVisual]::new(); $dc = $visual.RenderOpen()
$fontFolder = Join-Path $ProjectRoot 'src\SimpLoaderVI\assets\fonts\'
$face = [Windows.Media.Typeface]::new([Windows.Media.FontFamily]::new([Uri]$fontFolder,'./#Bowlby One'),[Windows.FontStyles]::Normal,[Windows.FontWeights]::Normal,[Windows.FontStretches]::Normal)
$text = [Windows.Media.FormattedText]::new('SimpLoaderVI',[Globalization.CultureInfo]::InvariantCulture,[Windows.FlowDirection]::LeftToRight,$face,42,$gradient,1.0)
$dc.DrawText($text,[Windows.Point]::new(0,0)); $dc.Close()
Write-Png $visual 420 64 'brand-wordmark.png'
Write-Output 'Installer branding rebuilt from approved artwork and font.'
