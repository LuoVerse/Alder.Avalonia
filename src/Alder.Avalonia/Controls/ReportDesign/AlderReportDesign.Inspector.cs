using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderReportDesign
{
    private Control BuildInspector()
    {
        var p = new StackPanel { Spacing = 11, Margin = new Thickness(19, 21) };
        p.Children.Add(Heading("settings", T("Properties")));
        if (Current is { } node)
        {
            var tile = new Border
            {
                Width = 41,
                Height = 41,
                CornerRadius = new(10),
                Background = Brush.Parse("#E8F3FF"),
                Child = new ReportIcon(IconFor(node.Kind), 20, Brush.Parse("#0676DC")) { HorizontalAlignment = HorizontalAlignment.Center }
            };
            void Update(Func<ReportElement, ReportElement> change, bool rebuild = false)
            {
                if (Document.Elements.FirstOrDefault(n => n.Id == node.Id) is { } current) EditNode(change(current), rebuild);
            }

            var nodeName = Edit(T("ElementName"), node.Name, v => Update(n => n with { Name = v }));
            nodeName.Background = Brushes.Transparent;
            nodeName.FontSize = 18;
            nodeName.FontWeight = FontWeight.SemiBold;
            nodeName.Padding = new Thickness(4, 0);
            var title = new StackPanel { Children = { nodeName, Text(T(node.Band.ToString()) + "  /  " + T(node.Kind.ToString()), 12, muted: true) } };
            var summary = new Grid { ColumnDefinitions = new("Auto,*"), ColumnSpacing = 9 };
            Place(summary, tile);
            Place(summary, title, 0, 1);
            p.Children.Add(summary);

            if (node.Kind == ReportElementKind.Table)
            {
                p.Children.Add(Text(T("Dataset"), 13, muted: true));
                var paths = CollectionPaths(SampleData).Append(node.Value).Distinct().ToArray();
                var dataset = new AlderComboBox
                {
                    ItemsSource = paths,
                    SelectedItem = node.Value,
                    AllowsCustomValue = true,
                    FullWidth = true,
                    Variant = InputVariant.Secondary
                };
                AutomationProperties.SetName(dataset, T("Dataset"));
                dataset.SelectionChanged += (_, _) => { if (dataset.SelectedItem is string path) Update(n => n with { Value = path }); };
                dataset.LostFocus += (_, _) => { if (!dataset.IsKeyboardFocusWithin && dataset.Text is { } path) Update(n => n with { Value = path }); };
                p.Children.Add(dataset);
                var caption = new Grid { ColumnDefinitions = new("*,Auto") };
                Place(caption, Text(T("Columns"), 15, true));
                Place(caption, Button("AddColumn", "plus", () => Update(n => n with { Columns = n.Columns.Add(new(T("Column"), "Value")) }, true), iconOnly: true), 0, 1);
                p.Children.Add(caption);
                var head = new Grid { ColumnDefinitions = new("*,*,26") };
                Place(head, Text(T("Label"), 12, muted: true)); Place(head, Text(T("Path"), 12, muted: true), 0, 1);
                p.Children.Add(head);
                var list = new StackPanel { Spacing = 3 };
                for (int i = 0; i < node.Columns.Length; i++)
                {
                    int index = i;
                    var col = node.Columns[i];
                    var g = new Grid { ColumnDefinitions = new("*,1.1*,27"), ColumnSpacing = 3 };
                    var label = Edit(T("Label"), col.Label, v => Update(n => n with { Columns = n.Columns.SetItem(index, n.Columns[index] with { Label = v }) }));
                    var path = Edit(T("Path"), col.Path, v => Update(n => n with { Columns = n.Columns.SetItem(index, n.Columns[index] with { Path = v }) }));
                    label.Background = path.Background = Brushes.Transparent;
                    Place(g, label); Place(g, path, 0, 1);
                    var menu = Button("ColumnActions", "grip", iconOnly: true);
                    menu.Padding = new Thickness(2);
                    var choices = new List<(string, Action)>();
                    if (i > 0) choices.Add(("Up", () => Update(n => n with { Columns = n.Columns.RemoveAt(index).Insert(index - 1, n.Columns[index]) }, true)));
                    if (i + 1 < node.Columns.Length) choices.Add(("Down", () => Update(n => n with { Columns = n.Columns.RemoveAt(index).Insert(index + 1, n.Columns[index]) }, true)));
                    if (node.Columns.Length > 1) choices.Add(("Delete", () => Update(n => n with { Columns = n.Columns.RemoveAt(index) }, true)));
                    menu.Flyout = Menu(choices.ToArray()); menu.IsEnabled = choices.Count > 0;
                    Place(g, menu, 0, 2); list.Children.Add(Surface(g, new(0, 0, 0, 1)));
                }
                p.Children.Add(list);
                var toggle = new AlderSwitch { IsChecked = node.RepeatHeader, Size = AlderSize.Small, VerticalAlignment = VerticalAlignment.Center };
                toggle.IsCheckedChanged += (_, _) => Update(n => n with { RepeatHeader = toggle.IsChecked == true });
                var line = new Grid { ColumnDefinitions = new("*,Auto"), Margin = new Thickness(0, 6) };
                Place(line, Text(T("RepeatHeader"))); Place(line, toggle, 0, 1); AutomationProperties.SetName(toggle, T("RepeatHeader"));
                p.Children.Add(line);
            }
            else
            {
                if (node.Kind is ReportElementKind.Text or ReportElementKind.Line)
                    Field(p, "Text", node.Value, v => Update(n => n with { Value = v }));
                if (node.Kind == ReportElementKind.Text)
                    Field(p, "Subtitle", node.Caption, v => Update(n => n with { Caption = v }));
                if (node.Kind is ReportElementKind.Field or ReportElementKind.Barcode or ReportElementKind.QrCode)
                    Field(p, "Path", node.Value, v => Update(n => n with { Value = v }));
                if (node.Kind == ReportElementKind.Image)
                    p.Children.Add(Button("ChooseImage", "image", () => _ = ChooseImageAsync(node.Id), ButtonVariant.Outline));
                if (node.Kind is ReportElementKind.Text or ReportElementKind.Field or ReportElementKind.PageNumber)
                {
                    p.Children.Add(Text(T("FontSize"), 13, muted: true));
                    p.Children.Add(Number(T("FontSize"), node.FontSize, 4, 144, v => Update(n => n with { FontSize = v })));
                }
            }
        }
        else p.Children.Add(Text(T("SelectNode"), 13, muted: true));
        p.Children.Add(new Border { Height = 9 });
        p.Children.Add(Separator()); p.Children.Add(Heading("file", T("Settings")));
        p.Children.Add(Text(T("Paper"), 13, muted: true));
        var paper = new AlderSelect { ItemsSource = new[] { "A4", "A5", "Letter" }, SelectedItem = Document.Paper, FullWidth = true };
        AutomationProperties.SetName(paper, T("Paper"));
        paper.SelectionChanged += (_, _) => { if (paper.SelectedItem is string key && Document.Paper != key) Change(Document with { Paper = key }, false); };
        p.Children.Add(paper);
        p.Children.Add(Text(T("Orientation"), 13, muted: true));
        var direction = new AlderSegment { Size = AlderSegmentSize.Small, AutoScrollToSelectedItem = false };
        direction.Items.Add(new AlderSegmentItem { Key = "Portrait", Content = ButtonFace("portrait", T("Portrait")) });
        direction.Items.Add(new AlderSegmentItem { Key = "Landscape", Content = ButtonFace("landscape", T("Landscape")) });
        direction.SelectedKey = Document.Landscape ? "Landscape" : "Portrait";
        direction.PropertyChanged += (_, e) =>
        {
            if (e.Property == AlderSegment.SelectedKeyProperty && direction.SelectedKey is string key)
                Change(Document with { Landscape = key == "Landscape" }, false);
        };
        p.Children.Add(direction);
        p.Children.Add(Text(T("Margins") + " (mm)", 13, muted: true));
        p.Children.Add(Number(T("Margins"), Document.MarginMm, 0, 50, v => Change(Document with { MarginMm = v }, false)));
        if (Current is null)
        {
            Field(p, "DocumentName", Document.Name, v => Change(Document with { Name = v }, false));
            Field(p, "Description", Document.Description, v => Change(Document with { Description = v }, false));
        }
        return p;
    }

    private static IEnumerable<string> CollectionPaths(JsonObject? obj, string prefix = "")
    {
        if (obj is null) yield break;
        foreach (var (name, value) in obj)
        {
            var path = prefix.Length == 0 ? name : prefix + "." + name;
            if (value is JsonArray) yield return path;
            else if (value is JsonObject nested)
                foreach (var child in CollectionPaths(nested, path)) yield return child;
        }
    }

    private void Field(StackPanel panel, string key, string value, Action<string> apply)
    {
        panel.Children.Add(Text(T(key), 13, muted: true)); panel.Children.Add(Edit(T(key), value, apply));
    }

    private static AlderInput Edit(string label, string value, Action<string> apply)
    {
        var input = new AlderInput { Text = value, FullWidth = true, Variant = InputVariant.Secondary, Height = 32, MinHeight = 0, FontSize = 13 };
        AutomationProperties.SetName(input, label);
        void Commit()
        {
            string current = input.Text ?? "";
            if (current == value) return;
            value = current; apply(current);
        }
        input.LostFocus += (_, _) => Commit();
        input.KeyDown += (_, e) => { if (e.Key == Key.Enter) { Commit(); e.Handled = true; } };
        return input;
    }

    private static AlderNumberField Number(string label, double value, int min, int max, Action<double> apply)
    {
        var field = new AlderNumberField
        {
            Minimum = min,
            Maximum = max,
            Value = (decimal)value,
            FullWidth = true,
            ShowButtonSpinner = false,
            Variant = InputVariant.Secondary,
            FormatString = "0.##"
        };
        AutomationProperties.SetName(field, label);
        field.ValueChanged += (_, _) => { if (field.Value is { } v && (double)v != value) { value = (double)v; apply(value); } };
        return field;
    }
}
