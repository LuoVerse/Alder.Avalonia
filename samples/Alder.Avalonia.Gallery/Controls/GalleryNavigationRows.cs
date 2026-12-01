using System.Globalization;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Gallery.ViewModels;
using Avalonia.Controls.Templates;
using Avalonia.Data.Converters;
using Avalonia.Styling;

namespace Alder.Avalonia.Gallery.Controls;

internal sealed class GalleryNavigationRows : IValueConverter
{
    public ControlTheme? HeadingTheme { get; set; }
    public IDataTemplate? LabelTemplate { get; set; }

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // Headings own their lightweight containers. Only ordinary rows enter the menu's recycle pool.
        return (value as IReadOnlyList<GalleryNavigationItem>)?.Select(item => item.RowKind == "heading"
            ? (object)new AlderSidebarItem { DataContext = item, Header = item, HeaderTemplate = LabelTemplate, Theme = HeadingTheme }
            : item).ToArray();
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
