using System.Text.Json.Nodes;
using Alder.Avalonia.Controls;

namespace Alder.Avalonia.Samples;

internal static class DispatchSample
{
    internal static AlderReportDocument CreateDocument() => AlderReportDocument.FromJson(Read("dispatch.report.json"));
    internal static JsonObject CreateData() => JsonNode.Parse(Read("dispatch-data.json"))!.AsObject();
    private static string Read(string name)
    {
        using var reader = new StreamReader(typeof(DispatchSample).Assembly.GetManifestResourceStream("ReportDesign." + name)!);
        return reader.ReadToEnd();
    }
}
