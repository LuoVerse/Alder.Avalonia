using System.Globalization;
using Avalonia;
using Avalonia.Data.Converters;

namespace Alder.Avalonia.Controls;

internal sealed class NumberFieldCorners : IMultiValueConverter
{
    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values is not [CornerRadius radius, bool vertical])
            return AvaloniaProperty.UnsetValue;

        return (vertical, parameter is "Decrease") switch
        {
            (false, true) => new CornerRadius(radius.TopLeft, 0, 0, radius.BottomLeft),
            (false, false) => new CornerRadius(0, radius.TopRight, radius.BottomRight, 0),
            (true, true) => new CornerRadius(0, 0, radius.BottomRight, 0),
            (true, false) => new CornerRadius(0, radius.TopRight, 0, 0)
        };
    }
}
