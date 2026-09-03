using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Zidimi.Uninstaller.Platform.Windows;

/// <summary>
/// Adapts the WPF/native icon implementation to neutral PNG bytes at the service boundary.
/// Platform code may depend on WPF; Models and Services/Abstractions do not.
/// </summary>
public static class IconDataService
{
    private const int FallbackRenderSize = 64;

    public static byte[] GetIconData(string? rawPath)
        => EncodePng(IconService.GetIcon(rawPath)) ?? Array.Empty<byte>();

    public static byte[]? EncodePng(ImageSource? source)
    {
        if (source is null)
            return null;

        try
        {
            BitmapSource bitmap = source as BitmapSource ?? RenderImageSource(source);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using var stream = new MemoryStream();
            encoder.Save(stream);
            return stream.ToArray();
        }
        catch
        {
            return null;
        }
    }

    private static BitmapSource RenderImageSource(ImageSource source)
    {
        var width = source.Width;
        var height = source.Height;
        if (double.IsNaN(width) || double.IsInfinity(width) || width <= 0)
            width = FallbackRenderSize;
        if (double.IsNaN(height) || double.IsInfinity(height) || height <= 0)
            height = FallbackRenderSize;

        var pixelWidth = Math.Max(1, (int)Math.Ceiling(width));
        var pixelHeight = Math.Max(1, (int)Math.Ceiling(height));
        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
            context.DrawImage(source, new Rect(0, 0, pixelWidth, pixelHeight));

        var bitmap = new RenderTargetBitmap(pixelWidth, pixelHeight, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        return bitmap;
    }
}
