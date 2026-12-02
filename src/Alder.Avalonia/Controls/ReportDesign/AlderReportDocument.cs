using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Avalonia;

namespace Alder.Avalonia.Controls;

/// <summary>The printable content of a report node.</summary>
public enum ReportElementKind
{
    /// <summary>Static text with an optional subtitle.</summary>
    Text,
    /// <summary>An embedded raster image.</summary>
    Image,
    /// <summary>A collection rendered in paginated rows.</summary>
    Table,
    /// <summary>A horizontal line with an optional label.</summary>
    Line,
    /// <summary>A Code 128 symbol.</summary>
    Barcode,
    /// <summary>A QR code.</summary>
    QrCode,
    /// <summary>The current page and total page count.</summary>
    PageNumber,
    /// <summary>A value from the report's data object.</summary>
    Field
}

/// <summary>A node's group in the document tree.</summary>
public enum ReportBand
{
    /// <summary>Page heading elements.</summary>
    Header,
    /// <summary>Body elements.</summary>
    Body,
    /// <summary>Page footer elements.</summary>
    Footer
}

/// <summary>A column caption and its property path relative to a data row.</summary>
public sealed record ReportColumn(string Label, string Path, double Weight = 1);

/// <summary>A printable node. Its bounds are fractions of the area inside the page margins.</summary>
public sealed record ReportElement(Guid Id, ReportElementKind Kind, ReportBand Band, string Name,
    double X, double Y, double Width, double Height)
{
    /// <summary>Literal text or the path to a root value or collection.</summary>
    public string Value { get; init; } = "";
    /// <summary>Optional supporting text.</summary>
    public string Caption { get; init; } = "";
    /// <summary>Font size at 100% zoom, in DIPs.</summary>
    public double FontSize { get; init; } = 16;
    /// <summary>Whether to emphasize the primary text.</summary>
    public bool Bold { get; init; }
    /// <summary>Right-aligns text inside the element.</summary>
    public bool AlignRight { get; init; }
    /// <summary>Repeats the table header on subsequent pages.</summary>
    public bool RepeatHeader { get; init; } = true;
    /// <summary>Columns in their printing order.</summary>
    public ImmutableArray<ReportColumn> Columns { get; init; } = [];
    /// <summary>Base64-encoded image bytes for an image node.</summary>
    public string? ImageData { get; init; }
}

/// <summary>An immutable report template. Runtime data is supplied separately.</summary>
public sealed record AlderReportDocument
{
    /// <summary>Current file format version.</summary>
    [JsonRequired]
    public int Version { get; init; } = 1;
    /// <summary>Template title displayed by the editor.</summary>
    public string Name { get; init; } = "Report";
    /// <summary>Optional description below the title.</summary>
    public string Description { get; init; } = "";
    /// <summary>Paper format, one of A4, A5 or Letter.</summary>
    public string Paper { get; init; } = "A4";
    /// <summary>Uses the long edge as the page width.</summary>
    public bool Landscape { get; init; } = true;
    /// <summary>Inset on all four sides in millimetres.</summary>
    public double MarginMm { get; init; } = 15;
    /// <summary>Elements in back-to-front order.</summary>
    [JsonRequired]
    public ImmutableArray<ReportElement> Elements { get; init; } = [];

    /// <summary>Writes a versioned template without including runtime data.</summary>
    public string ToJson() => JsonSerializer.Serialize(this, ReportJsonContext.Default.AlderReportDocument);

    /// <summary>Reads and validates a versioned report template.</summary>
    public static AlderReportDocument FromJson(string json)
    {
        var doc = JsonSerializer.Deserialize(json, ReportJsonContext.Default.AlderReportDocument)
            ?? throw new JsonException("Missing report.");
        if (doc.Version != 1 || doc.Name is null || doc.Description is null || doc.Elements.IsDefault ||
            doc.Paper is not ("A4" or "A5" or "Letter") || !Within(doc.MarginMm, 0, 50))
            throw new JsonException("Invalid report or paper settings.");
        HashSet<Guid> ids = [];
        foreach (var item in doc.Elements)
        {
            if (item is null || item.Id == Guid.Empty || !ids.Add(item.Id) || !Enum.IsDefined(item.Band) || !Enum.IsDefined(item.Kind) ||
                item.Name is null || item.Value is null || item.Caption is null || !Within(item.FontSize, 4, 144) ||
                !Within(item.X, 0, 1) || !Within(item.Y, 0, 1) || !Within(item.Width, .001, 1) || !Within(item.Height, .001, 1) ||
                item.X + item.Width > 1.000001 || item.Y + item.Height > 1.000001 || item.Columns.IsDefault ||
                item.Columns.Any(c => c is null || c.Label is null || c.Path is null || !Within(c.Weight, .01, 100)) ||
                item.Kind == ReportElementKind.Table && item.Columns.IsEmpty)
                throw new JsonException("Invalid report element.");
        }
        return doc;
    }

    private static bool Within(double value, double min, double max) => value >= min && value <= max;
    internal Size PageMm
    {
        get
        {
            var size = Paper switch { "A5" => new Size(148, 210), "Letter" => new Size(215.9, 279.4), _ => new Size(210, 297) };
            return Landscape ? new(size.Height, size.Width) : size;
        }
    }

    internal static JsonNode? Resolve(JsonNode? root, string path)
    {
        foreach (var key in path.Split('.', StringSplitOptions.TrimEntries))
            root = (root as JsonObject)?[key];
        return root;
    }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, WriteIndented = true,
    UseStringEnumConverter = true)]
[JsonSerializable(typeof(AlderReportDocument))]
internal partial class ReportJsonContext : JsonSerializerContext;
