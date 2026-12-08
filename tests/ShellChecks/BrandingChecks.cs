// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Xml.Linq;

internal static class BrandingChecks
{
    public static void Run(Action<bool, string> check)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root != null && !File.Exists(Path.Combine(root.FullName, "art/vi-logo.svg"))) root = root.Parent;
        if (root == null) throw new IOException("Branding master not found.");
        BitmapFrame Read(string relative)
        {
            using var stream = File.OpenRead(Path.Combine(root.FullName, relative));
            return BitmapFrame.Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        }
        var app = Read("src/SimpLoaderVI/assets/simp-loader-vi-tray.png");
        check(app.PixelWidth == 1024 && app.PixelHeight == 1024, "App logo must remain a sharp square PNG.");
        var hd = Read("art/vi-logo-hd.png");
        check(hd.PixelWidth == 4096 && hd.PixelHeight == 4096, "HD master must be 4096px square.");
        var avatar = Read("src/SimpLoaderVI/assets/simp-loader-vi-discord.png");
        check(avatar.PixelWidth == 2048 && avatar.PixelHeight == 2048, "Discord avatar must be a 2048px square.");
        var pixels = new FormatConvertedBitmap(avatar, PixelFormats.Bgra32, null, 0);
        var stride = pixels.PixelWidth * 4; var data = new byte[stride * pixels.PixelHeight]; pixels.CopyPixels(data, stride, 0);
        var visible = 0; var outside = 0; var radius = pixels.PixelWidth / 2.0 - 4;
        for (var y = 0; y < pixels.PixelHeight; y++)
        for (var x = 0; x < pixels.PixelWidth; x++)
        {
            if (data[y * stride + x * 4 + 3] == 0) continue;
            visible++;
            var dx = x + .5 - pixels.PixelWidth / 2.0; var dy = y + .5 - pixels.PixelHeight / 2.0;
            if (dx * dx + dy * dy > radius * radius) outside++;
        }
        check(visible > pixels.PixelWidth * pixels.PixelHeight / 10, "Avatar must contain a visible VI mark.");
        check(outside == 0, "Discord circular cropping must not cut off any visible artwork.");
        check(data[3] == 0 && data[^1] == 0, "Logo corners must remain transparent.");
        var svg = XDocument.Load(Path.Combine(root.FullName, "art/vi-logo.svg"));
        check(svg.Root?.Name.LocalName == "svg" && svg.Descendants().Count(x => x.Name.LocalName == "path") == 2, "Vector master must retain two outlined letter shapes.");
    }
}
