namespace Alder.Avalonia.Controls;

internal static class ReportInspectorStrings
{
    internal static string Get(string key, bool chinese) => key switch
    {
        "ComponentProperties" => chinese ? "组件属性" : "Component properties",
        "DataBinding" => chinese ? "数据绑定" : "Data binding",
        "FieldPath" => chinese ? "字段路径" : "Field path",
        "ExampleValue" => chinese ? "示例值" : "Sample value",
        "CustomPath" => chinese ? "输入自定义路径…" : "Enter custom path…",
        "Typography" => chinese ? "文字样式" : "Typography",
        "ReportFont" => chinese ? "字体" : "Font",
        "ReportFontTheme" => chinese ? "主题默认" : "Theme default",
        "ReportFontPuHuiTi" => chinese ? "阿里巴巴普惠体" : "Alibaba PuHuiTi",
        "ReportFontSansSerif" => chinese ? "系统黑体" : "System sans serif",
        "ReportFontSerif" => chinese ? "系统宋体" : "System serif",
        "FontPoints" => chinese ? "字号（pt）" : "Font size (pt)",
        "FontStyle" => chinese ? "字形" : "Font style",
        "Bold" => chinese ? "粗体" : "Bold",
        "Italic" => chinese ? "斜体" : "Italic",
        "Underline" => chinese ? "下划线" : "Underline",
        "TextAlignment" => chinese ? "对齐" : "Alignment",
        "TextColor" => chinese ? "文字颜色" : "Text color",
        "NodeGeometry" => chinese ? "位置与尺寸（mm）" : "Position and size (mm)",
        "NodeX" => chinese ? "水平位置 X" : "Position X",
        "NodeY" => chinese ? "垂直位置 Y" : "Position Y",
        "NodeWidth" => chinese ? "宽度" : "Width",
        "NodeHeight" => chinese ? "高度" : "Height",
        "CollapsedNodeGeometry" => chinese ? "展开所属分区后可调整位置与尺寸" : "Expand this band to edit the position and size.",
        "BandNeedsSpace" => chinese ? "请先增大分区高度，或将组件拖到其他分区" : "Increase the band height or drag the component into another band.",
        _ => key
    };
}
