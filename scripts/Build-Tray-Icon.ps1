# Builds the clean VI icon family from art/vi-logo.json vector geometry.
# Writes 1024px app PNGs, a 2048px circle-safe Discord avatar, SVG and 4096px HD master;
# simp-loader-vi-tray.ico (tray, 8 sizes)
# and simp-loader-vi.ico (window, taskbar, exe and installer; 11 sizes, with the 40/72/96 px frames that 125-200 %
# display scaling picks, so the taskbar never shows a stretched frame).
param([string]$ProjectRoot = (Split-Path -Parent $PSScriptRoot))
$ErrorActionPreference = 'Stop'
$OutputDirectory = Join-Path $ProjectRoot 'src\SimpLoaderVI\assets'
Add-Type -AssemblyName PresentationCore,WindowsBase
$design = Get-Content -LiteralPath (Join-Path $ProjectRoot 'art\vi-logo.json') -Raw | ConvertFrom-Json
$group = [Windows.Media.GeometryGroup]::new()
foreach ($data in $design.paths) { $group.Children.Add([Windows.Media.Geometry]::Parse($data)) }
$bounds = $group.Bounds
$navy = [Windows.Media.SolidColorBrush]::new([Windows.Media.ColorConverter]::ConvertFromString($design.keyline))
$gradient = [Windows.Media.LinearGradientBrush]::new()
$gradient.StartPoint = [Windows.Point]::new(0,0)
$gradient.EndPoint = [Windows.Point]::new(0,1)
foreach ($stop in $design.stops) { $gradient.GradientStops.Add([Windows.Media.GradientStop]::new([Windows.Media.ColorConverter]::ConvertFromString($stop.color),$stop.offset)) }
$frames = @()
$traySizes = @(16,20,24,32,48,64,128,256)
$appSizes = @(16,20,24,32,40,48,64,72,96,128,256)
# Every size is rasterized from vector geometry, never enlarged from a smaller PNG.
$exports = @()
foreach ($size in @(16,20,24,32,40,48,64,72,96,128,256,1024,4096)) { $exports += [pscustomobject]@{ Size=$size; Avatar=$false } }
$exports += [pscustomobject]@{ Size=2048; Avatar=$true }
foreach ($export in $exports) {
    $size = $export.Size
    $stroke = [Math]::Max(0.6,$size * 0.012)
    $padding = $size * $(if ($export.Avatar) {0.135} else {0.025})
    $scale = [Math]::Min(($size-2*$padding-$stroke)/$bounds.Width,($size-2*$padding-$stroke)/$bounds.Height)
    $tx = ($size-$bounds.Width*$scale)/2-$bounds.X*$scale
    $ty = ($size-$bounds.Height*$scale)/2-$bounds.Y*$scale
    $geometry = $group.Clone()
    $geometry.Transform = [Windows.Media.MatrixTransform]::new($scale,0,0,$scale,$tx,$ty)
    $visual = [Windows.Media.DrawingVisual]::new()
    $context = $visual.RenderOpen()
    $pen = [Windows.Media.Pen]::new($navy,$stroke)
    $pen.LineJoin = [Windows.Media.PenLineJoin]::Miter
    $context.DrawGeometry($gradient,$pen,$geometry)
    if ($size -ge 64) {
        $highlight = [Windows.Media.Pen]::new([Windows.Media.SolidColorBrush]::new([Windows.Media.ColorConverter]::ConvertFromString('#80FFFFFF')),$size * 0.0015)
        $context.DrawGeometry($null,$highlight,$geometry)
    }
    $context.Close()
    $bitmap = [Windows.Media.Imaging.RenderTargetBitmap]::new($size,$size,96,96,[Windows.Media.PixelFormats]::Pbgra32)
    $bitmap.Render($visual)
    $encoder = [Windows.Media.Imaging.PngBitmapEncoder]::new()
    $encoder.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($bitmap))
    $memory = [IO.MemoryStream]::new()
    $encoder.Save($memory)
    $bytes = $memory.ToArray(); $memory.Dispose()
    if ($export.Avatar) { [IO.File]::WriteAllBytes((Join-Path $OutputDirectory 'simp-loader-vi-discord.png'),$bytes) }
    elseif ($size -eq 1024) {
        [IO.File]::WriteAllBytes((Join-Path $OutputDirectory 'simp-loader-vi-tray.png'),$bytes)
        [IO.File]::WriteAllBytes((Join-Path $OutputDirectory 'simp-loader-vi.png'),$bytes)
    }
    elseif ($size -eq 4096) { [IO.File]::WriteAllBytes((Join-Path $ProjectRoot 'art\vi-logo-hd.png'),$bytes) }
    elseif ($size -le 256) { $frames += [pscustomobject]@{Size=$size;Bytes=$bytes} }
}
# Portable vector master, generated from the same authoritative geometry/palette.
$svgPaths = ($design.paths | ForEach-Object { '<path d="' + $_ + '" />' }) -join ''
$svgStops = ($design.stops | ForEach-Object { '<stop offset="' + ([string]$_.offset).Replace(',','.') + '" stop-color="' + $_.color + '" />' }) -join ''
$svg = '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1024 1024"><title>SimpLoaderVI VI logo</title><defs><linearGradient id="vice" x1="0" y1="0" x2="0" y2="1">' + $svgStops + '</linearGradient></defs><g fill="url(#vice)" stroke="' + $design.keyline + '" stroke-width="12" stroke-linejoin="miter">' + $svgPaths + '</g></svg>'
[IO.File]::WriteAllText((Join-Path $ProjectRoot 'art\vi-logo.svg'),$svg,[Text.UTF8Encoding]::new($false))

function Write-Ico([string]$Name, [int[]]$Sizes) {
    $picked = @($frames | Where-Object { $Sizes -contains $_.Size })
    $file = [IO.File]::Create((Join-Path $OutputDirectory $Name))
    $writer = [IO.BinaryWriter]::new($file)
    try {
        $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]$picked.Count)
        $offset = 6+16*$picked.Count
        foreach ($frame in $picked) {
            $dimension = if ($frame.Size -eq 256) {0} else {$frame.Size}
            $writer.Write([byte]$dimension);$writer.Write([byte]$dimension)
            $writer.Write([byte]0);$writer.Write([byte]0)
            $writer.Write([uint16]1);$writer.Write([uint16]32)
            $writer.Write([uint32]$frame.Bytes.Length);$writer.Write([uint32]$offset)
            $offset += $frame.Bytes.Length
        }
        foreach ($frame in $picked) { $writer.Write([byte[]]$frame.Bytes) }
    } finally { $writer.Dispose() }
}
Write-Ico 'simp-loader-vi-tray.ico' $traySizes
Write-Ico 'simp-loader-vi.ico' $appSizes
Write-Output 'Built clean VI: SVG, 4096px HD, 2048px circle-safe Discord, 1024px app PNGs, eight-size tray ICO and eleven-size app ICO.'