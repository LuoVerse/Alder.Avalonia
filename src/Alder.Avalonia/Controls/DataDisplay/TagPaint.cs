using Avalonia.Media;
using Avalonia.Media.Immutable;

namespace Alder.Avalonia.Controls;

internal sealed record TagPaint(IBrush Background, IBrush Ink, IBrush? Border)
{
    private static readonly Color DarkInk = Color.FromRgb(24, 24, 27);
    private static readonly Color LightInk = Color.FromRgb(252, 252, 252);

    public static TagPaint Resolve(Color? custom, TagVariant variant, ButtonPalette? palette, Color surface)
    {
        bool dark = Luminance(surface) < .2;
        var surfaceInk = dark ? LightInk : DarkInk;
        var solid = custom ?? (palette?.Solid as ISolidColorBrush)?.Color ?? surfaceInk;
        var visibleSolid = Mix(surface, solid, solid.A / 255d);
        if (variant == TagVariant.Solid)
        {
            var edge = Mix(visibleSolid, dark ? Colors.White : Colors.Black, dark ? .20 : .16);
            return new(Brush(solid), Brush(ReadableInk(visibleSolid)), Brush(edge));
        }

        var soft = custom is null && palette?.Soft is ISolidColorBrush softBrush
            ? softBrush.Color : Mix(surface, visibleSolid, dark ? .22 : .13);
        var softInk = custom is null && palette?.SoftInk is ISolidColorBrush inkBrush
            ? inkBrush.Color : EnsureContrast(visibleSolid, soft, surfaceInk, 5.2);
        if (variant is TagVariant.Outlined or TagVariant.Surface)
        {
            var text = EnsureContrast(softInk, surface, surfaceInk, 4.5);
            var edge = EnsureContrast(Mix(text, surface, .22), surface, surfaceInk, 3.3);
            return new(variant == TagVariant.Outlined ? Brushes.Transparent : Brush(surface), Brush(text), Brush(edge));
        }

        return new(Brush(soft), Brush(EnsureContrast(softInk, soft, surfaceInk, 4.5)), null);
    }

    private static IBrush Brush(Color color) => new ImmutableSolidColorBrush(color);

    private static Color ReadableInk(Color fill)
    {
        var standard = Contrast(DarkInk, fill) > Contrast(LightInk, fill) ? DarkInk : LightInk;
        if (Contrast(standard, fill) >= 4.5) return standard;
        return Contrast(Colors.Black, fill) > Contrast(Colors.White, fill) ? Colors.Black : Colors.White;
    }

    private static Color EnsureContrast(Color start, Color fill, Color anchor, double minimum)
    {
        for (int step = 0; step <= 20; step++)
        {
            var ink = Mix(start, anchor, step / 20d);
            if (Contrast(ink, fill) >= minimum) return ink;
        }
        return ReadableInk(fill);
    }

    private static Color Mix(Color start, Color end, double amount)
    {
        byte Blend(byte a, byte b) => (byte)Math.Round(a + (b - a) * amount);
        return Color.FromRgb(Blend(start.R, end.R), Blend(start.G, end.G), Blend(start.B, end.B));
    }

    private static double Contrast(Color first, Color second)
    {
        var a = Luminance(first);
        var b = Luminance(second);
        return (Math.Max(a, b) + .05) / (Math.Min(a, b) + .05);
    }

    private static double Luminance(Color color)
    {
        static double Linear(byte channel)
        {
            var value = channel / 255d;
            return value <= .04045 ? value / 12.92 : Math.Pow((value + .055) / 1.055, 2.4);
        }

        return .2126 * Linear(color.R) + .7152 * Linear(color.G) + .0722 * Linear(color.B);
    }
}
