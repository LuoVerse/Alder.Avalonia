using System.Globalization;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.VisualTree;
using Avalonia.Layout;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderReportDesign
{
    private Control BuildInspector()
    {
        var p = new StackPanel { Spacing = 11, Margin = new Thickness(19, 21) };
        p.Children.Add(Heading("settings", T("ComponentProperties")));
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
            nodeName.Variant = InputVariant.Secondary;
            nodeName.Background = Brushes.Transparent;
            nodeName.FontSize = 18;
            nodeName.FontWeight = FontWeight.SemiBold;
            nodeName.Padding = new Thickness(4, 0);
            var title = new StackPanel { Children = { nodeName, Text(T(node.Band.ToString()) + "  /  " + T(node.Kind.ToString()), 12, muted: true) } };
            var summary = new Grid { ColumnDefinitions = new("Auto,*"), ColumnSpacing = 9 };
            Place(summary, tile);
            Place(summary, title, 0, 1);
            p.Children.Add(summary);

            p.Children.Add(Separator());
            if (node.Kind == ReportElementKind.Table)
            {
                p.Children.Add(Text(T("DataBinding"), 15, true));
                p.Children.Add(BindingPathEditor(node, true));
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
                {
                    p.Children.Add(Text(T("DataBinding"), 15, true));
                    p.Children.Add(BindingPathEditor(node, false));
                }
                if (node.Kind == ReportElementKind.Image)
                    p.Children.Add(Button("ChooseImage", "image", () => _ = ChooseImageAsync(node.Id), ButtonVariant.Outline));
                if (node.Kind is ReportElementKind.Text or ReportElementKind.Field or ReportElementKind.PageNumber)
                {
                    p.Children.Add(Separator());
                    p.Children.Add(Text(T("Typography"), 15, true));
                    BuildTextProperties(p, node, change => Update(change));
                }
            }
            p.Children.Add(Separator());
            p.Children.Add(Text(T("NodeGeometry"), 15, true));
            BuildGeometry(p, node);
        }
        else p.Children.Add(Text(T("SelectNode"), 13, muted: true));
        return p;
    }

    private static IEnumerable<string> BindingPaths(JsonObject? obj, bool collections, string prefix = "")
    {
        if (obj is null) yield break;
        foreach (var (name, value) in obj)
        {
            var path = prefix.Length == 0 ? name : prefix + "." + name;
            if (value is JsonArray && collections || value is JsonValue && !collections) yield return path;
            else if (value is JsonObject nested)
                foreach (var child in BindingPaths(nested, collections, path)) yield return child;
        }
    }

    private void Field(StackPanel panel, string key, string value, Action<string> apply)
    {
        panel.Children.Add(Text(T(key), 13, muted: true)); panel.Children.Add(Edit(T(key), value, apply));
    }

    private static AlderInput Edit(string label, string value, Action<string> apply)
    {
        var input = new AlderInput { Text = value, FullWidth = true, Height = 36, MinHeight = 0, FontSize = 14 };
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

    private static AlderSelect InspectorSelect(string name, string[] options, string selected, double size = 14,
        Func<string, string>? display = null)
    {
        var label = new FuncDataTemplate<string>((value, _) =>
        {
            var caption = display?.Invoke(value) ?? value;
            var text = new AlderTextBlock
            {
                Text = caption, FontSize = size, LineHeight = 20, TextWrapping = TextWrapping.NoWrap,
                TextTrimming = TextTrimming.CharacterEllipsis, MaxLines = 1
            };
            AlderToolTip.SetTip(text, caption);
            return text;
        });
        var select = new AlderSelect
        {
            FullWidth = true, FontSize = size, ItemTemplate = label, SelectionTemplate = label,
            ItemsSource = options, SelectedItem = selected
        };
        AutomationProperties.SetName(select, name);
        return select;
    }

    private Control BindingPathEditor(ReportElement node, bool collection)
    {
        var paths = BindingPaths(SampleData, collection).Append(node.Value).Distinct(StringComparer.Ordinal).ToArray();
        var custom = T("CustomPath");
        while (paths.Contains(custom, StringComparer.Ordinal)) custom += "…";
        var caption = T(collection ? "Dataset" : "FieldPath");
        var picker = InspectorSelect(caption, [.. paths, custom], node.Value);
        var manual = new AlderInput { FullWidth = true, IsVisible = false };
        AutomationProperties.SetName(manual, T("CustomPath"));
        var sample = Text("", 12, muted: true);
        void DisplaySample(string path)
        {
            if (collection) return;
            var value = AlderReportDocument.Resolve(SampleData, path)?.ToString() ?? "—";
            sample.Text = T("ExampleValue") + "   " + value;
            AlderToolTip.SetTip(sample, value);
        }
        void Store(string path)
        {
            if (Current is { } current && current.Id == node.Id)
            {
                DisplaySample(path);
                if (current.Value != path) EditNode(current with { Value = path }, false);
            }
        }
        void FinishCustom(bool commit)
        {
            if (!manual.IsVisible) return;
            manual.IsVisible = false;
            var path = commit ? manual.Text?.Trim() ?? "" : Current?.Value ?? node.Value;
            if (!paths.Contains(path, StringComparer.Ordinal))
            {
                paths = [.. paths, path];
                picker.ItemsSource = (string[])[.. paths, custom];
            }
            picker.SelectedItem = path;
        }
        picker.SelectionChanged += (_, _) =>
        {
            if (picker.SelectedItem is not string path) return;
            if (path == custom)
            {
                manual.Text = Current?.Value ?? node.Value;
                manual.IsVisible = true;
                global::Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    if (manual.IsEffectivelyVisible) { manual.Focus(); manual.SelectAll(); }
                }, global::Avalonia.Threading.DispatcherPriority.Input);
            }
            else { manual.IsVisible = false; Store(path); }
        };
        manual.KeyDown += (_, e) =>
        {
            if (e.Key is not (Key.Enter or Key.Escape)) return;
            FinishCustom(e.Key == Key.Enter);
            picker.Focus();
            e.Handled = true;
        };
        manual.LostFocus += (_, _) => FinishCustom(true);
        var group = new StackPanel { Spacing = 7, Children = { Text(caption, 13, muted: true), picker, manual } };
        if (!collection) { DisplaySample(node.Value); group.Children.Add(sample); }
        return group;
    }

    private static Control Labeled(string caption, Control editor) =>
        new StackPanel { Spacing = 6, Children = { Text(caption, 13, muted: true), editor } };

    private static Grid InspectorPair(Control first, Control second, string widths = "*,*")
    {
        var pair = new Grid { ColumnDefinitions = new(widths), ColumnSpacing = 8 };
        Place(pair, first);
        Place(pair, second, 0, 1);
        return pair;
    }

    private void BuildTextProperties(StackPanel panel, ReportElement node, Action<Func<ReportElement, ReportElement>> edit)
    {
        var family = InspectorSelect(T("ReportFont"), Enum.GetNames<ReportFontFamily>(), node.FontFamily.ToString(), 12, k => T("ReportFont" + k));
        family.SelectionChanged += (_, _) =>
        {
            if (family.SelectedItem is string key && Enum.TryParse<ReportFontFamily>(key, out var selected))
                edit(n => n with { FontFamily = selected });
        };
        var size = new AlderNumberField
        {
            FullWidth = true, Minimum = 3, Maximum = 108, Increment = .5m,
            Value = (decimal)node.FontSize * .75m, FormatString = "0.##", ClipValueToMinMax = true,
            Height = 36, FontSize = 14, Padding = new Thickness(0, 8), TextAlignment = TextAlignment.Center
        };
        AutomationProperties.SetName(size, T("FontPoints"));
        size.TemplateApplied += (_, e) =>
        {
            if (e.NameScope.Find<AlderInputSpinner>("PART_Spinner") is not { } spinner) return;
            spinner.ApplyTemplate();
            foreach (var button in spinner.GetTemplateDescendants().OfType<RepeatButton>())
            {
                button.Width = 24;
                if (button.Content is AlderPathIcon icon) icon.Width = icon.Height = 12;
            }
        };
        size.ValueChanged += (_, _) =>
        {
            if (size.Value is not { } points) return;
            var snapped = Math.Clamp(decimal.Round(points * 2, MidpointRounding.AwayFromZero) / 2, 3, 108);
            if (snapped != points) size.SetCurrentValue(NumericUpDown.ValueProperty, snapped);
            else edit(n => n with { FontSize = (double)(points / .75m) });
        };
        var familyAndSize = InspectorPair(Labeled(T("ReportFont"), family), Labeled(T("FontPoints"), size), "1.2*,*");
        familyAndSize.Margin = new Thickness(0, 14, 0, 0);
        panel.Children.Add(familyAndSize);

        var styles = new AlderToggleButtonGroup { Mode = ChoiceMode.Multiple };
        var selectedStyles = new List<string>();
        foreach (var (key, active) in new[] { ("Bold", node.Bold), ("Italic", node.Italic), ("Underline", node.Underline) })
        {
            var button = new AlderToggleButton
            {
                Content = StyleIcon(key), Size = AlderSize.Small, Width = 30, MinWidth = 0,
                Height = 30, Padding = new Thickness(0)
            };
            AlderChoiceGroup.SetKey(button, key);
            AlderToolTip.SetTip(button, T(key));
            AutomationProperties.SetName(button, T(key));
            styles.Children.Add(button);
            if (active) selectedStyles.Add(key);
        }
        styles.SelectedKeys = selectedStyles;
        styles.PropertyChanged += (_, e) =>
        {
            if (e.Property == AlderChoiceGroup.SelectedKeysProperty)
                edit(n => n with { Bold = styles.SelectedKeys.Contains("Bold"), Italic = styles.SelectedKeys.Contains("Italic"), Underline = styles.SelectedKeys.Contains("Underline") });
        };
        var align = new AlderSegment { Size = AlderSegmentSize.Small, AutoScrollToSelectedItem = false };
        AutomationProperties.SetName(align, T("TextAlignment"));
        foreach (var key in new[] { "AlignLeft", "AlignCenter", "AlignRight" })
        {
            var item = new AlderSegmentItem { Key = key, Content = StyleIcon(key), Padding = new Thickness(5, 0) };
            AutomationProperties.SetName(item, T(key));
            AlderToolTip.SetTip(item, T(key));
            align.Items.Add(item);
        }
        align.SelectedKey = node.AlignRight ? "AlignRight" : node.AlignCenter ? "AlignCenter" : "AlignLeft";
        align.PropertyChanged += (_, e) =>
        {
            if (e.Property == AlderSegment.SelectedKeyProperty && align.SelectedKey is string key)
                edit(n => n with { AlignRight = key == "AlignRight", AlignCenter = key == "AlignCenter" });
        };
        panel.Children.Add(InspectorPair(Labeled(T("FontStyle"), styles), Labeled(T("TextAlignment"), align)));
        var color = new AlderCellColorPicker
        {
            Label = T("TextColor"), Value = AlderColorValue.TryParse(node.TextColor, out var ink) ? ink : AlderColorValue.Parse("#142C37"),
            ShowField = true, ShowAlpha = false, CommitOnApply = false, HorizontalAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(0, 13, 0, 0)
        };
        AutomationProperties.SetName(color, T("TextColor"));
        color.PropertyChanged += (_, e) =>
        {
            if (e.Property == AlderColorPicker.ValueProperty) edit(n => n with { TextColor = color.Value.ToString() });
        };
        panel.Children.Add(color);
    }

    private static AlderPathIcon StyleIcon(string key)
    {
        var icon = new AlderPathIcon { Width = 14, Height = 14 };
        icon[!PathIcon.DataProperty] = new DynamicResourceExtension("AlderIcon" + key);
        return icon;
    }

    private void BuildGeometry(StackPanel panel, ReportElement selected)
    {
        double Value(ReportElement node, string key)
        {
            var size = Document.PrintableMm.Size;
            return key switch { "X" => node.X * size.Width, "Y" => node.Y * size.Height,
                "Width" => node.Width * size.Width, _ => node.Height * size.Height };
        }
        Control Editor(string key)
        {
            var title = T("Node" + key);
            var input = new AlderInput { FullWidth = true, IsReadOnly = Document.IsBandCollapsed(selected.Band),
                Text = Value(selected, key).ToString("0.#", CultureInfo.CurrentCulture) };
            AutomationProperties.SetName(input, title);
            if (input.IsReadOnly)
            {
                var help = T("CollapsedNodeGeometry");
                AutomationProperties.SetHelpText(input, help);
                AlderToolTip.SetTip(input, help);
            }
            void Commit()
            {
                if (Current is not { } current || current.Id != selected.Id) return;
                var old = Value(current, key);
                if (Document.IsBandCollapsed(current.Band))
                {
                    input.Text = old.ToString("0.#", CultureInfo.CurrentCulture);
                    return;
                }
                // Rounding the display must not change a stored fractional position on focus loss.
                if (input.Text == old.ToString("0.#", CultureInfo.CurrentCulture)) return;
                if (double.TryParse(input.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var mm) && double.IsFinite(mm))
                {
                    var area = Document.PrintableMm;
                    var (lo, hi) = Document.ElementBandLimits(current);
                    var changed = key switch
                    {
                        "X" => current with { X = Math.Clamp(mm / area.Width, 0, Math.Max(0, 1-current.Width)) },
                        "Y" => current with { Y = Math.Clamp(mm / area.Height, lo, Math.Max(lo, hi-current.Height)) },
                        "Width" => current with { Width = Math.Clamp(mm / area.Width, .001, Math.Max(.001, 1-current.X)) },
                        _ => current with { Height = Math.Clamp(mm / area.Height, .001, Math.Max(.001, hi-current.Y)) }
                    };
                    EditNode(changed, false);
                    current = changed;
                }
                input.Text = Value(current, key).ToString("0.#", CultureInfo.CurrentCulture);
            }
            input.LostFocus += (_, _) => Commit();
            input.KeyDown += (_, e) =>
            {
                if (e.Key == Key.Enter) { Commit(); e.Handled = true; }
                if (e.Key == Key.Escape && Current is { } current)
                {
                    input.Text = Value(current, key).ToString("0.#", CultureInfo.CurrentCulture);
                    e.Handled = true;
                }
            };
            return Labeled(title, input);
        }
        panel.Children.Add(InspectorPair(Editor("X"), Editor("Y")));
        panel.Children.Add(InspectorPair(Editor("Width"), Editor("Height")));
    }
}
