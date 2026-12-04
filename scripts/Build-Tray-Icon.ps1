# Builds the notification-area (tray) icon: Bowlby One "VI" with the Vice Nights cyan-to-pink gradient.
# Writes src/AmericasLauncher/assets/simp-loader-vi-tray.png (1024 px master) and simp-loader-vi-tray.ico (8 sizes).
# The app/taskbar icon (simp-loader-vi.ico) is built separately by Build-Icon.ps1.
param([string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot))
$ErrorActionPreference = 'Stop'
$OutputDirectory = Join-Path $ProjectRoot 'src\AmericasLauncher\assets'
Add-Type -AssemblyName PresentationCore,WindowsBase
$fontPath = Join-Path $OutputDirectory 'fonts\BowlbyOne-Regular.ttf'
$face = [Windows.Media.GlyphTypeface]::new([Uri]$fontPath)
$group = [Windows.Media.GeometryGroup]::new()
$x = 0.0
foreach ($character in 'VI'.ToCharArray()) {
    $index = $face.CharacterToGlyphMap[[int]$character]
    $glyph = $face.GetGlyphOutline($index,1000,1000).Clone()
    $glyph.Transform = [Windows.Media.TranslateTransform]::new($x,0)
    $group.Children.Add($glyph)
    $x += $face.AdvanceWidths[$index] * 1000
}
$bounds = $group.Bounds
$cyan = [Windows.Media.ColorConverter]::ConvertFromString('#4FF0F5')
$pink = [Windows.Media.ColorConverter]::ConvertFromString('#FF4FAE')
$navy = [Windows.Media.SolidColorBrush]::new([Windows.Media.ColorConverter]::ConvertFromString('#120822'))
$gradient = [Windows.Media.LinearGradientBrush]::new($cyan,$pink,[Windows.Point]::new(0,0),[Windows.Point]::new(0,1))
$frames = @()
foreach ($size in @(16,20,24,32,48,64,128,256,1024)) {
    $stroke = [Math]::Max(0.8,$size * 0.012)
    $padding = [Math]::Max(0.4,$size * 0.012)
    $scale = [Math]::Min(($size-2*$padding-$stroke)/$bounds.Width,($size-2*$padding-$stroke)/$bounds.Height)
    $tx = ($size-$bounds.Width*$scale)/2-$bounds.X*$scale
    $ty = ($size-$bounds.Height*$scale)/2-$bounds.Y*$scale
    $geometry = $group.Clone()
    $geometry.Transform = [Windows.Media.MatrixTransform]::new($scale,0,0,$scale,$tx,$ty)
    $visual = [Windows.Media.DrawingVisual]::new()
    $context = $visual.RenderOpen()
    $context.DrawGeometry($gradient,[Windows.Media.Pen]::new($navy,$stroke),$geometry)
    $context.Close()
    $bitmap = [Windows.Media.Imaging.RenderTargetBitmap]::new($size,$size,96,96,[Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($visual)
    $encoder = [Windows.Media.Imaging.PngBitmapEncoder]::new()
    $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
    $memory = [IO.MemoryStream]::new()
    $encoder.Save($memory)
    $bytes = $memory.ToArray()
    $memory.Dispose()
    $name = if ($size -eq 1024) { 'simp-loader-vi-tray.png' } else { "simp-loader-vi-tray-$size.png" }
    if ($size -eq 1024) { [IO.File]::WriteAllBytes((Join-Path $OutputDirectory $name),$bytes) }
    if ($size -le 256) { $frames += [pscustomobject]@{Size=$size;Bytes=$bytes} }
}
$file = [IO.File]::Create((Join-Path $OutputDirectory 'simp-loader-vi-tray.ico'))
$writer = [IO.BinaryWriter]::new($file)
try {
    $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$frames.Count)
    $offset = 6+16*$frames.Count
    foreach ($frame in $frames) {
        $dimension = if ($frame.Size -eq 256) {0} else {$frame.Size}
        $writer.Write([byte]$dimension);$writer.Write([byte]$dimension)
        $writer.Write([byte]0);$writer.Write([byte]0)
        $writer.Write([uint16]1);$writer.Write([uint16]32)
        $writer.Write([uint32]$frame.Bytes.Length);$writer.Write([uint32]$offset)
        $offset += $frame.Bytes.Length
    }
    foreach ($frame in $frames) { $writer.Write([byte[]]$frame.Bytes) }
} finally { $writer.Dispose() }
Write-Output 'Built the Bowlby One VI tray icon: 1024px PNG and eight-size Windows ICO.'
