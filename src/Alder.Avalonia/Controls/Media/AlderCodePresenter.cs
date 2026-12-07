using System.Globalization;
using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.VisualTree;
using ZXing;

namespace Alder.Avalonia.Controls;

internal interface ICodeDisplay
{
    CodeEncoding Encoding { get; }
    Size PreferredContentSize { get; }
    bool ShowText { get; }
    void SetStatus(AlderCodeStatus status);
}

internal static class CodeDisplayState
{
    public static void Apply(IPseudoClasses classes, AlderCodeStatus status)
    {
        classes.Set(":empty", status == AlderCodeStatus.Empty);
        classes.Set(":invalid", status == AlderCodeStatus.Invalid);
        classes.Set(":too-small", status == AlderCodeStatus.TooSmall);
    }
}

internal sealed class CodeAutomationPeer(Control owner) : ControlAutomationPeer(owner)
{
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Image;
    protected override string? GetNameCore() =>
        base.GetNameCore() ?? (Owner as ICodeDisplay)?.Encoding.Symbol?.Text;
}

internal sealed class AlderCodePresenter : Decorator
{
    private const int MinimumModulePixels = 2;
    private const int MinimumBarHeightPixels = 24;
    private const double QrInset = 3;
    private const double VerticalInset = 8;
    private const double CaptionHeight = 20;
    private static readonly IBrush Ink = new SolidColorBrush(Color.Parse("#111113")).ToImmutable();
    private static readonly Typeface Digits = new(FontFamily.Parse("Menlo, Consolas, monospace"));

    private TopLevel? root;

    public void Refresh()
    {
        InvalidateMeasure();
        InvalidateVisual();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        root = TopLevel.GetTopLevel(this);
        if (root is not null) root.ScalingChanged += OnScalingChanged;
        Refresh();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        if (root is not null) root.ScalingChanged -= OnScalingChanged;
        root = null;
        base.OnDetachedFromVisualTree(e);
    }

    private void OnScalingChanged(object? sender, EventArgs e) => Refresh();

    protected override Size MeasureOverride(Size availableSize)
    {
        base.MeasureOverride(availableSize);
        return TemplatedParent is ICodeDisplay owner ? owner.PreferredContentSize : default;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        if (TemplatedParent is ICodeDisplay owner)
        {
            var encoding = owner.Encoding;
            owner.SetStatus(encoding.Symbol is { } symbol &&
                GetLayout(symbol, owner.ShowText, finalSize) is null ? AlderCodeStatus.TooSmall : encoding.Status);
        }
        InvalidateVisual();
        return base.ArrangeOverride(finalSize);
    }

    public override void Render(DrawingContext context)
    {
        if (TemplatedParent is not ICodeDisplay { Encoding.Symbol: { } symbol } owner ||
            GetLayout(symbol, owner.ShowText, Bounds.Size) is not { } layout) return;

        var bits = symbol.Bits;
        bool qr = symbol.Format == BarcodeFormat.QR_CODE;
        bool ean = symbol.Format == BarcodeFormat.EAN_13;
        double guardExtension = ean && owner.ShowText ? Math.Min(5, 3 * layout.Pitch) : 0;

        for (int row = 0; row < bits.Height; row++)
        {
            for (int column = 0; column < bits.Width; column++)
            {
                if (!bits[column, row]) continue;
                int start = column;
                while (column + 1 < bits.Width && bits[column + 1, row]) column++;
                double height = layout.BarHeight;
                if (guardExtension > 0 && (start - symbol.FirstBar) is 0 or 2 or 46 or 48 or 92 or 94)
                    height += guardExtension;
                context.FillRectangle(Ink, new Rect(layout.X + start * layout.Pitch, layout.Y + row * layout.Pitch,
                    (column - start + 1) * layout.Pitch, height));
            }
        }

        if (qr || !owner.ShowText) return;
        double captionY = layout.Y + layout.BarHeight + 2;
        if (ean)
        {
            double start = layout.X + symbol.FirstBar * layout.Pitch;
            double fontSize = Math.Min(12, 10 * layout.Pitch);
            DrawLabel(symbol.Text[..1], start - 4 * layout.Pitch, fontSize);
            DrawLabel(symbol.Text[1..7], start + 24 * layout.Pitch, fontSize);
            DrawLabel(symbol.Text[7..], start + 71 * layout.Pitch, fontSize);
        }
        else DrawLabel(symbol.Text, Bounds.Width / 2, 13);

        void DrawLabel(string text, double center, double fontSize)
        {
            var label = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Digits, fontSize, Ink);
            if (label.Width > Bounds.Width)
            {
                label.SetFontSize(fontSize * Bounds.Width / label.Width);
            }
            context.DrawText(label, new Point(center - label.Width / 2, captionY));
        }
    }

    private CodeLayout? GetLayout(CodeSymbol symbol, bool showText, Size size)
    {
        double scale = root?.RenderScaling ?? 1;
        bool qr = symbol.Format == BarcodeFormat.QR_CODE;
        double available = qr ? Math.Min(size.Width, size.Height) - 2 * QrInset : size.Width;
        double modulePixels = Math.Floor(available * scale / symbol.Bits.Width + 1e-7);
        if (modulePixels < MinimumModulePixels) return null;
        double pitch = modulePixels / scale;
        double x = SnapDown((size.Width - symbol.Bits.Width * pitch) / 2);
        if (qr)
            return new(x, SnapDown((size.Height - symbol.Bits.Height * pitch) / 2), pitch, pitch);

        double y = SnapDown(VerticalInset);
        double height = SnapDown(size.Height - y - VerticalInset - (showText ? CaptionHeight : 0));
        return height * scale + 1e-7 < MinimumBarHeightPixels ? null : new(x, y, pitch, height);

        double SnapDown(double value) => Math.Floor(value * scale + 1e-7) / scale;
    }

    private readonly record struct CodeLayout(double X, double Y, double Pitch, double BarHeight);
}
