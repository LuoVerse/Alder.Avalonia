using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;

namespace Alder.Avalonia.Controls;

internal static class WorkflowResources
{
    public static ResourceDictionary Create()
    {
        var resources = new ResourceDictionary
        {
            ["WorkflowBranchIcon"] = Geometry.Parse(
                "M7 1 H9 V4.5 L13 8.5 V13 H15 V15 H11 V9.3 L8 6.3 L5 9.3 V15 H1 V13 H3 V8.5 L7 4.5 Z"),
            ["WorkflowStartIcon"] = Geometry.Parse("F0 M4 2.5 L13 8 L4 13.5 Z M5.5 5.2 L10 8 L5.5 10.8 Z"),
            ["WorkflowEndIcon"] = Geometry.Parse(
                "F0 M15 8 A7 7 0 1 1 1 8 A7 7 0 1 1 15 8 Z M13.5 8 A5.5 5.5 0 1 0 2.5 8 A5.5 5.5 0 1 0 13.5 8 Z M5.5 5.5 H10.5 V10.5 H5.5 Z"),
            ["AlderText.SelectSeparator"] = "、",
            ["AlderText.SelectPair"] = "{0}、{1}",
            ["AlderText.SelectListEnd"] = "{0}、{1}"
        };
        var light = new ResourceDictionary();
        var dark = new ResourceDictionary();
        foreach (var (name, daylight, nighttime) in new[]
        {
            ("CanvasBrush", "#F8F8F9", "#111113"),
            ("InspectorSurface", "#EDEDEE", "#17171A"),
            ("FieldSurface", "#FFFFFF", "#232325"),
            ("Dots", "#D5D5DB", "#303038"),
            ("Line", "#A7A7B0", "#6A6A77"),
            ("RejectLine", "#CB6263", "#CA7778"),
            ("AmberInk", "#835416", "#EAB963"),
            ("VioletInk", "#65449C", "#CCB0F4"),
            ("VioletSoft", "#EDE4FA", "#34284D"),
            ("GreenInk", "#246747", "#8ED3AC"),
            ("CyanInk", "#226472", "#92D9E5"),
            ("CyanSoft", "#DFF4F7", "#243B41"),
            ("GreenTile", "#087B57", "#168B65"),
            ("VioletTile", "#783FD0", "#8550E5"),
            ("AmberTile", "#956116", "#AD721D"),
            ("CyanTile", "#176E82", "#16829A"),
            ("NodeSurface", "#FFFFFF", "#232325"),
            ("NodeSelectedSurface", "#DAEDFE", "#182B44")
        })
        {
            light["Workflow" + name] = new SolidColorBrush(Color.Parse(daylight));
            dark["Workflow" + name] = new SolidColorBrush(Color.Parse(nighttime));
        }
        resources.ThemeDictionaries[ThemeVariant.Light] = light;
        resources.ThemeDictionaries[ThemeVariant.Dark] = dark;
        return resources;
    }
}
