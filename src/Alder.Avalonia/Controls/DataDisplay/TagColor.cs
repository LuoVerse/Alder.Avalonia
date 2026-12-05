using System.ComponentModel;
using System.Globalization;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

/// <summary>Selects a theme-aware semantic color for a tag.</summary>
public enum TagColorPreset
{
    /// <summary>Uses the variant's default color.</summary>
    Default,
    /// <summary>Uses the neutral palette.</summary>
    Neutral,
    /// <summary>Uses the success palette.</summary>
    Success,
    /// <summary>Uses the information palette.</summary>
    Info,
    /// <summary>Uses the warning palette.</summary>
    Warning,
    /// <summary>Uses the error palette.</summary>
    Error
}

/// <summary>A tag color specified as a semantic preset or a custom Avalonia color.</summary>
[TypeConverter(typeof(TagColorConverter))]
public readonly record struct TagColor
{
    /// <summary>The semantic preset, or Default when this value contains a custom color.</summary>
    public TagColorPreset Preset { get; }

    /// <summary>The custom color, if present.</summary>
    public Color? CustomColor { get; }

    /// <summary>Creates a tag color from a semantic preset.</summary>
    public TagColor(TagColorPreset preset) => Preset = preset;

    /// <summary>Creates a tag color from a custom color.</summary>
    public TagColor(Color color) => CustomColor = color;

    /// <summary>Converts a semantic preset to a tag color.</summary>
    public static implicit operator TagColor(TagColorPreset preset) => new(preset);

    /// <summary>Converts an Avalonia color to a tag color.</summary>
    public static implicit operator TagColor(Color color) => new(color);

    /// <summary>Parses a case-insensitive preset name or an Avalonia hexadecimal color.</summary>
    public static TagColor Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        string text = value.Trim();
        if (text.StartsWith('#') && Color.TryParse(text, out var color))
            return new(color);
        if (Enum.TryParse<TagColorPreset>(text, true, out var preset) &&
            string.Equals(text, Enum.GetName(preset), StringComparison.OrdinalIgnoreCase))
            return new(preset);
        throw new FormatException($"'{value}' is not a tag color preset or a hexadecimal color.");
    }
}

internal sealed class TagColorConverter : TypeConverter
{
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType) =>
        sourceType == typeof(string) || sourceType == typeof(Color) || sourceType == typeof(TagColorPreset) ||
        base.CanConvertFrom(context, sourceType);

    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value) =>
        value switch
        {
            string text => TagColor.Parse(text),
            Color color => new TagColor(color),
            TagColorPreset preset => new TagColor(preset),
            _ => base.ConvertFrom(context, culture, value),
        };
}
