using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkiaSharp;
using ZXing;
using ZXing.Common;

namespace Alder.Avalonia.AotSmoke;

internal static class ScannableCodesRenderSmoke
{
    private const string TrackingUrl = "https://alder.example/t/7K2M";
    private const string WarehouseNumber = "WH-240017";
    private const string Ean = "5901234123457";
    private static readonly SKColor CodeInk = SKColor.Parse("#111113");

    public static void Run()
    {
        foreach (var theme in new[] { ThemeVariant.Light, ThemeVariant.Dark })
        foreach (double scale in new[] { 1d, 1.25d, 2d })
            Verify(theme, scale);
    }

    private static void Verify(ThemeVariant theme, double scale)
    {
        var host = new Border { Padding = new Thickness(13, 11), Background = Brushes.DimGray };
        var window = new AlderTestWindow
        {
            Width = 460, Height = 260, Content = host, RequestedThemeVariant = theme
        };
        window.Show();
        window.SetRenderScaling(scale);
        try
        {
            var qr = new AlderQrCode { Value = TrackingUrl };
            host.Child = qr;
            foreach (var (size, edge) in new[] { (AlderSize.Small, 112), (AlderSize.Medium, 144), (AlderSize.Large, 176) })
            {
                qr.Size = size;
                VerifyDecoded(qr, BarcodeFormat.QR_CODE, TrackingUrl);
                CheckSize(qr, edge, edge);
            }
            qr.Height = 88;
            qr.Width = 104;
            VerifyDecoded(qr, BarcodeFormat.QR_CODE, TrackingUrl);
            CheckSize(qr, 104, 88);
            VerifyMinimumSquare(qr, TrackingUrl, "URL");

            qr.Value = "ALDER";
            VerifyMinimumSquare(qr, qr.Value, "short text");
            qr.Value = TrackingUrl + "/" + new string('x', 180);
            qr.Width = qr.Height = 50;
            VerifyPlaceholder(qr, AlderCodeStatus.TooSmall);
            qr.Width = qr.Height = 176;
            VerifyDecoded(qr, BarcodeFormat.QR_CODE, qr.Value);

            qr.Value = "仓库 A-07 📦";
            qr.Width = qr.Height = 144;
            VerifyDecoded(qr, BarcodeFormat.QR_CODE, qr.Value);
            qr.Height = 18;
            VerifyPlaceholder(qr, AlderCodeStatus.TooSmall);
            CheckSize(qr, 144, 18);
            qr.Value = null;
            VerifyPlaceholder(qr, AlderCodeStatus.Empty);
            qr.Value = new string('x', 10_000);
            VerifyPlaceholder(qr, AlderCodeStatus.Invalid);
            qr.Value = TrackingUrl;
            qr.Height = 88;
            VerifyDecoded(qr, BarcodeFormat.QR_CODE, TrackingUrl);

            var code = new AlderBarcode { Value = WarehouseNumber };
            host.Child = code;
            VerifyDecoded(code, BarcodeFormat.CODE_128, WarehouseNumber);
            CheckSize(code, 320, 104);
            VerifyMinimumBarcode(code, BarcodeFormat.CODE_128, WarehouseNumber);
            code.Width = 320;
            code.Height = 38;
            VerifyPlaceholder(code, AlderCodeStatus.TooSmall);
            code.Height = 44;
            code.ShowText = false;
            VerifyDecoded(code, BarcodeFormat.CODE_128, WarehouseNumber);

            code.Format = AlderBarcodeFormat.Ean13;
            code.Value = Ean[..12];
            code.ShowText = true;
            VerifyMinimumBarcode(code, BarcodeFormat.EAN_13, Ean);
            code.Value = Ean[..12] + "0";
            VerifyPlaceholder(code, AlderCodeStatus.Invalid, "Check digit does not match");
            code.Value = Ean;
            VerifyDecoded(code, BarcodeFormat.EAN_13, Ean);
            code.Format = AlderBarcodeFormat.Code128;
            code.Value = "仓库";
            VerifyPlaceholder(code, AlderCodeStatus.Invalid);
            code.Value = "";
            VerifyPlaceholder(code, AlderCodeStatus.Empty);
        }
        finally { window.Close(); }

        void VerifyMinimumSquare(AlderQrCode code, string value, string sample)
        {
            int edge = FindFirstFit(code, 112, side => code.Width = code.Height = side);
            code.Width = code.Height = edge - 1;
            VerifyPlaceholder(code, AlderCodeStatus.TooSmall);
            code.Width = code.Height = edge;
            VerifyDecoded(code, BarcodeFormat.QR_CODE, value);
            Console.WriteLine($"{theme.Key} {scale}× QR ({sample}) {edge}×{edge} DIP decoded, {edge - 1}×{edge - 1} DIP too small");
        }

        void VerifyMinimumBarcode(AlderBarcode code, BarcodeFormat format, string value)
        {
            code.Height = 104;
            int width = FindFirstFit(code, 320, w => code.Width = w);
            code.Width = width - 1;
            VerifyPlaceholder(code, AlderCodeStatus.TooSmall);
            code.Width = width;
            int height = FindFirstFit(code, 104, h => code.Height = h);
            code.Height = height - 1;
            VerifyPlaceholder(code, AlderCodeStatus.TooSmall);
            code.Height = height;
            VerifyDecoded(code, format, value);
            Console.WriteLine($"{theme.Key} {scale}× {format} {width}×{height} DIP decoded, each axis too small one DIP below");
        }

        int FindFirstFit(Control code, int high, Action<int> resize)
        {
            int low = 0;
            while (low < high)
            {
                int mid = (low + high) / 2;
                resize(mid);
                UpdateLayout();
                if (StatusOf(code) == AlderCodeStatus.Ready) high = mid;
                else low = mid + 1;
            }
            return low;
        }

        void VerifyDecoded(Control code, BarcodeFormat format, string expected)
        {
            using var crop = Capture(code);
            var status = StatusOf(code);
            if (status != AlderCodeStatus.Ready)
                throw new InvalidOperationException($"{format} unexpectedly reported {status} at {code.Bounds.Size}, {theme.Key}, {scale}×.");
            var reader = new BarcodeReaderGeneric
            {
                Options = new DecodingOptions { TryHarder = true, PossibleFormats = [format] }
            };
            var rgb = new byte[crop.Width * crop.Height * 3];
            for (int y = 0; y < crop.Height; y++)
            for (int x = 0; x < crop.Width; x++)
            {
                var pixel = crop.GetPixel(x, y);
                int offset = (y * crop.Width + x) * 3;
                rgb[offset] = pixel.Red;
                rgb[offset + 1] = pixel.Green;
                rgb[offset + 2] = pixel.Blue;
            }
            var result = reader.Decode(new RGBLuminanceSource(rgb, crop.Width, crop.Height, RGBLuminanceSource.BitmapFormat.RGB24));
            if (result?.Text != expected || result.BarcodeFormat != format)
                throw new InvalidOperationException($"Decoded {result?.Text ?? "(empty)"} instead of {expected} ({format}, {code.Bounds.Size}, {theme.Key}, {scale}×).");
        }

        void VerifyPlaceholder(Control code, AlderCodeStatus expected, string? message = null)
        {
            using var frame = Capture(code);
            var actual = StatusOf(code);
            if (actual != expected || frame.Pixels.Contains(CodeInk))
                throw new InvalidOperationException($"Expected {expected} without code ink, got {actual} at {code.Bounds.Size} ({theme.Key}, {scale}×).");
            message ??= expected switch
            {
                AlderCodeStatus.TooSmall => "Increase the code size",
                AlderCodeStatus.Empty => code is AlderQrCode ? "No QR code" : "No barcode",
                _ => code is AlderQrCode ? "QR code cannot be generated" : "Invalid barcode value"
            };
            var label = code.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Name == "CodeStateText");
            if (!label.IsEffectivelyVisible || label.Text != message)
                throw new InvalidOperationException($"Expected the {expected} placeholder '{message}', got '{label.Text}'.");

        }

        SKBitmap Capture(Control code)
        {
            UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
            using var image = window.CaptureRenderedFrame() ?? throw new InvalidOperationException("No rendered code frame.");
            using var stream = new MemoryStream();
            image.Save(stream, PngBitmapEncoderOptions.Default);
            using var bitmap = SKBitmap.Decode(stream.ToArray());
            var origin = code.TranslatePoint(default, window)!.Value;
            var rect = new SKRectI((int)Math.Round(origin.X * scale), (int)Math.Round(origin.Y * scale),
                (int)Math.Round((origin.X + code.Bounds.Width) * scale), (int)Math.Round((origin.Y + code.Bounds.Height) * scale));
            var crop = new SKBitmap();
            if (bitmap.ExtractSubset(crop, rect)) return crop;
            crop.Dispose();
            throw new InvalidOperationException($"Code bounds were outside the rendered frame: {rect}.");
        }

        void UpdateLayout()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
        }

        void CheckSize(Control code, double width, double height)
        {
            var size = code.Bounds.Size;
            // Avalonia rounds layout to physical pixels at fractional scaling.
            if (Math.Abs(size.Width - width) > 1 / scale || Math.Abs(size.Height - height) > 1 / scale)
                throw new InvalidOperationException($"Expected {width}×{height} DIP, got {size} ({theme.Key}, {scale}×).");
        }
    }

    private static AlderCodeStatus StatusOf(Control code) =>
        code is AlderQrCode qr ? qr.Status : ((AlderBarcode)code).Status;
}
