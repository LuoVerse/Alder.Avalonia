using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderReportDesign
{
    private static readonly string[] KindIcons = ["text", "image", "table", "rule", "barcode", "qr", "page", "field"];
    private static string IconFor(ReportElementKind kind) => KindIcons[(int)kind];

    private static AlderTextBlock Text(string value, double size = 14, bool bold = false, bool muted = false)
    {
        var t = new AlderTextBlock
        {
            Text = value,
            FontSize = size,
            FontWeight = bold ? FontWeight.SemiBold : FontWeight.Normal,
            VerticalAlignment = VerticalAlignment.Center,
            TextTrimming = TextTrimming.CharacterEllipsis
        };
        if (muted) t[!TextBlock.ForegroundProperty] = new DynamicResourceExtension("AlderMuted");
        return t;
    }

    private static StackPanel Row(double gap, params Control[] controls)
    {
        var p = new StackPanel { Orientation = Orientation.Horizontal, Spacing = gap, VerticalAlignment = VerticalAlignment.Center };
        foreach (var c in controls) p.Children.Add(c);
        return p;
    }

    private static void Place(Grid grid, Control child, int row = 0, int col = 0)
    {
        Grid.SetRow(child, row); Grid.SetColumn(child, col); grid.Children.Add(child);
    }

    private static Border Surface(Control child, Thickness edge)
    {
        var border = new Border { Child = child, BorderThickness = edge };
        border[!Border.BorderBrushProperty] = new DynamicResourceExtension("AlderSeparator");
        return border;
    }

    private static AlderScrollViewer Scroll(Control child, bool horizontal = false) => new()
    {
        Content = child,
        HorizontalScrollBarVisibility = horizontal ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled,
        VerticalScrollBarVisibility = horizontal ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto
    };

    private static Control ButtonFace(string icon, string label) => label.Length == 0 ? new ReportIcon(icon) : Row(7, new ReportIcon(icon), Text(label, 13, true));

    private AlderButton Button(string key, string icon, Action? run = null, ButtonVariant variant = ButtonVariant.Ghost, bool iconOnly = false)
    {
        var title = T(key);
        var button = new AlderButton
        {
            Content = ButtonFace(icon, iconOnly ? "" : title),
            Size = AlderSize.Small,
            Variant = variant,
            CornerRadius = new(8),
            MinWidth = 0,
            Padding = new Thickness(iconOnly ? 7 : 10, 4),
            VerticalAlignment = VerticalAlignment.Center
        };
        AutomationProperties.SetName(button, title);
        if (iconOnly) AlderToolTip.SetTip(button, title);
        if (run is not null) button.Click += (_, _) => run();
        return button;
    }

    private static AlderSeparator Separator(bool vertical = false) => new()
    {
        IsDecorative = true,
        Orientation = vertical ? Orientation.Vertical : Orientation.Horizontal,
        Height = vertical ? 19 : 1,
        VerticalAlignment = VerticalAlignment.Center
    };

    private static Control Heading(string icon, string name) => Row(9, new ReportIcon(icon, 18), Text(name, 17, true));

    private Control BuildHeader()
    {
        var header = new Grid
        {
            ColumnDefinitions = new("Auto,Auto,*,Auto"), RowDefinitions = new("*,Auto"),
            ColumnSpacing = 16, Margin = new Thickness(20, 0)
        };
        var mark = new Border
        {
            Width = 40,
            Height = 40,
            CornerRadius = new(10),
            Background = Brush.Parse("#1D2D3C"),
            Child = new ReportIcon("file", 21, Brushes.White) { HorizontalAlignment = HorizontalAlignment.Center }
        };
        var brand = Text("ReportDesign", 20, true);
        var divider = Separator(true);
        Place(header, Row(12, mark, brand));
        Place(header, divider, 0, 1);
        name = Text("", 20, true); description = Text("", 13, muted: true);
        var titleLine = new Grid { ColumnDefinitions = new("*,Auto"), ColumnSpacing = 4 };
        Place(titleLine, name);
        var rename = Button("EditTemplate", "edit", iconOnly: true);
        rename.Width = rename.Height = 24;
        rename.MinHeight = 0;
        rename.Padding = new Thickness(4);
        rename.Flyout = TemplateDetailsPopover();
        global::Avalonia.Controls.Chrome.WindowDecorationProperties.SetElementRole(rename, WindowDecorationsElementRole.User);
        Place(titleLine, rename, 0, 1);
        var details = new Decorator { Child = description };
        var titles = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center, Children = { titleLine, details } };
        Place(header, titles, 0, 2);
        status = Text("", 12, muted: true); status.MaxWidth = 230;
        AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
        stateIndicator = new Border { Width = 7, Height = 7, CornerRadius = new(4), VerticalAlignment = VerticalAlignment.Center };
        var statusLine = new Grid { ColumnDefinitions = new("Auto,*"), ColumnSpacing = 7, VerticalAlignment = VerticalAlignment.Center };
        Place(statusLine, stateIndicator);
        Place(statusLine, status, 0, 1);
        Place(header, statusLine, 0, 3);
        header.SizeChanged += (_, e) =>
        {
            bool compact = e.NewSize.Width < 560;
            brand.IsVisible = divider.IsVisible = details.IsVisible = !compact;
            header.ColumnSpacing = compact ? 7 : 16;
            header.Margin = new Thickness(header.Margin.Left, compact ? 7 : 0, header.Margin.Right, compact ? 7 : 0);
            Grid.SetRow(statusLine, compact ? 1 : 0);
            Grid.SetColumn(statusLine, compact ? 2 : 3);
        };
        var strip = Surface(header, new(0, 0, 0, 1));
        strip.AttachedToVisualTree += (_, _) =>
        {
            if (TopLevel.GetTopLevel(this) is not AlderWindow { ShowTitleBar: false } window || window.Content != this) return;
            header.Margin = OperatingSystem.IsMacOS()
                ? new Thickness(86, header.Margin.Top, 20, header.Margin.Bottom)
                : new Thickness(20, header.Margin.Top, 150, header.Margin.Bottom);
            strip.Background = Brushes.Transparent;
            global::Avalonia.Controls.Chrome.WindowDecorationProperties.SetElementRole(strip, global::Avalonia.Input.WindowDecorationsElementRole.TitleBar);
        };
        return strip;
    }

    private AlderMenuFlyout Menu(params (string Key, Action Run)[] choices)
    {
        var menu = new AlderMenuFlyout();
        foreach (var (key, run) in choices)
        {
            var item = new AlderMenuItem { Header = T(key) };
            item.Click += (_, _) => run();
            menu.Items.Add(item);
        }
        return menu;
    }

    private void Align(double position)
    {
        if (Current is { } n && !Document.IsBandCollapsed(n.Band))
            EditNode(n with { X = (1 - n.Width) * position });
    }

    private void Reorder(bool forward)
    {
        if (Current is not { } n) return;
        var items = Document.Elements;
        int index = items.IndexOf(n);
        int to = Math.Clamp(index + (forward ? 1 : -1), 0, items.Length - 1);
        if (to != index) Change(Document with { Elements = items.RemoveAt(index).Insert(to, n) });
    }

    private Control BuildLeft()
    {
        var panel = new StackPanel { Margin = new Thickness(15, 21), Spacing = 14 };
        panel.Children.Add(Heading("grid", T("Palette")));
        var search = new AlderSearchField { PlaceholderText = T("Search"), FullWidth = true, MinHeight = 32, Height = 34 };
        AutomationProperties.SetName(search, T("Search"));
        search.TextChanged += (_, _) => UpdatePalette(search.Text);
        panel.Children.Add(search);
        panel.Children.Add(palette);
        UpdatePalette(null);
        var nodePanel = new Grid { RowDefinitions = new("Auto,*") };
        Place(nodePanel, new Border { Margin = new Thickness(16, 17, 12, 8), Child = Heading("structure", T("Nodes")) });
        Place(nodePanel, Scroll(tree), 1);
        var split = new Grid { RowDefinitions = new("Auto,*") };
        var paletteScroll = Scroll(panel);
        split.SizeChanged += (_, e) => paletteScroll.MaxHeight = Math.Max(90, e.NewSize.Height * .55);
        Place(split, Surface(paletteScroll, new(0, 0, 0, 1)));
        Place(split, nodePanel, 1);
        panel.SizeChanged += (_, e) =>
        {
            int columns = e.NewSize.Width < 172 ? 1 : 2;
            if (paletteColumns != columns) { paletteColumns = columns; UpdatePalette(search.Text); }
        };
        return split;
    }

    private int paletteColumns = 2;
    private void UpdatePalette(string? query)
    {
        palette.Children.Clear();
        var kinds = Enum.GetValues<ReportElementKind>().Where(k => string.IsNullOrWhiteSpace(query) ||
            T(k.ToString()).Contains(query.Trim(), StringComparison.CurrentCultureIgnoreCase)).ToArray();
        for (int i = 0; i < kinds.Length; i += paletteColumns)
        {
            var pair = new Grid { ColumnDefinitions = new(paletteColumns == 1 ? "*" : "*,*"), ColumnSpacing = 7 };
            for (int j = 0; j < paletteColumns && i + j < kinds.Length; j++)
            {
                var kind = kinds[i + j];
                var b = PaletteButton(kind);
                b.HorizontalAlignment = HorizontalAlignment.Stretch; b.Padding = new Thickness(3, 2); b.Height = 36;
                Place(pair, b, 0, j);
            }
            palette.Children.Add(pair);
        }
    }

    private AlderButton PaletteButton(ReportElementKind kind)
    {
        var button = Button(kind.ToString(), IconFor(kind), variant: ButtonVariant.Outline);
        Point? start = null;
        bool dragged = false;
        Point? DropPoint(PointerEventArgs e)
        {
            var point = canvas.RelativePoint(e.GetPosition(canvas));
            return point is { } p && FindInsertionBand(p) is not null ? p : null;
        }
        button.AddHandler(PointerPressedEvent, (_, e) =>
        {
            if (e.GetCurrentPoint(button).Properties.IsLeftButtonPressed) { start = e.GetPosition(this); dragged = false; }
        }, RoutingStrategies.Tunnel);
        button.AddHandler(PointerMovedEvent, (_, e) =>
        {
            if (start is not { } from || !e.GetCurrentPoint(button).Properties.IsLeftButtonPressed) return;
            if (!dragged && ((Vector)(e.GetPosition(this) - from)).Length < 5) return;
            if (!dragged) { dragged = true; if (e.Pointer.Captured is null) e.Pointer.Capture(button); }
            canvas.SetInsertionPoint(DropPoint(e));
        }, RoutingStrategies.Tunnel, handledEventsToo: true);
        button.AddHandler(PointerReleasedEvent, (_, e) =>
        {
            var target = DropPoint(e);
            start = null;
            canvas.SetInsertionPoint(null);
            if (dragged && target is { } position) Insert(kind, position);
            global::Avalonia.Threading.Dispatcher.UIThread.Post(() => dragged = false);
        }, RoutingStrategies.Tunnel, handledEventsToo: true);
        button.PointerCaptureLost += (_, _) => { start = null; canvas.SetInsertionPoint(null); };
        button.Click += (_, _) => { if (!dragged) Insert(kind); dragged = false; };
        return button;
    }

    private ReportBand? FindInsertionBand(Point? target)
    {
        var band = Current?.Band ?? insertionBand;
        if (target is { } p)
        {
            var edges = Document.BandEdges;
            if (p.Y < edges.HeaderTop || p.Y > edges.FooterBottom) return null;
            band = p.Y < edges.HeaderBottom ? ReportBand.Header : p.Y < edges.FooterTop ? ReportBand.Body : ReportBand.Footer;
        }
        // A new node must occupy at least 0.1% of the printable height in the template format.
        return !Document.IsBandCollapsed(band) && Document.GetBandBoundsMm(band).Height >= Document.PrintableMm.Height * .001 - 1e-9
            ? band : null;
    }

    private void Insert(ReportElementKind kind, Point? target = null)
    {
        var name = T(kind.ToString());
        var edges = Document.BandEdges;
        if (FindInsertionBand(target) is not { } band)
        {
            feedback = T("BandNeedsSpace");
            UpdateStatus();
            return;
        }
        var (start, end) = band switch
        {
            ReportBand.Header => (edges.HeaderTop, edges.HeaderBottom),
            ReportBand.Footer => (edges.FooterTop, edges.FooterBottom),
            _ => (edges.HeaderBottom, edges.FooterTop)
        };
        var item = new ReportElement(Guid.NewGuid(), kind, band, name, .12, .22, kind == ReportElementKind.Table ? .72 : .28,
            kind == ReportElementKind.Table ? .4 : kind is ReportElementKind.Image or ReportElementKind.QrCode ? .22 : .1)
        {
            Value = kind switch
            {
                ReportElementKind.Text => name,
                ReportElementKind.Table => "Lines",
                ReportElementKind.Field or ReportElementKind.Barcode => "Header.DocumentNo",
                ReportElementKind.QrCode => "Header.TrackingUrl",
                _ => ""
            },
            Columns = kind == ReportElementKind.Table ? [new(T("Column"), "Name")] : []
        };
        double height = Math.Max(.001, Math.Min(item.Height, end - start));
        item = item with
        {
            X = Math.Clamp(target?.X ?? item.X, 0, 1 - item.Width),
            Y = Math.Min(1 - height, Math.Clamp(target?.Y ?? start + .025, start, Math.Max(start, end - height))),
            Height = height
        };
        selection = item.Id;
        collapsed.Remove(band); rootCollapsed = false;
        Change(Document with { Elements = Document.Elements.Add(item) });
    }

    private void RebuildTree()
    {
        updatingTree = true;
        try
        {
            tree.Items.Clear(); nodes.Clear();
            var root = new AlderTreeViewItem { Header = Row(6, new ReportIcon("file", 15), Text(Document.Name, 13, true)), IsExpanded = !rootCollapsed };
            root.PropertyChanged += (_, e) => { if (!updatingTree && e.Property == TreeViewItem.IsExpandedProperty) rootCollapsed = !root.IsExpanded; };
            foreach (var band in Enum.GetValues<ReportBand>())
            {
                var branch = new AlderTreeViewItem { Tag = band, Header = Row(6, new ReportIcon("section", 15), Text(T(band.ToString()), 13, true)), IsExpanded = !collapsed.Contains(band) };
                branch.PropertyChanged += (_, e) =>
                {
                    if (updatingTree || e.Property != TreeViewItem.IsExpandedProperty) return;
                    if (branch.IsExpanded) collapsed.Remove(band); else collapsed.Add(band);
                };
                foreach (var n in Document.Elements.Where(n => n.Band == band))
                {
                    var item = new AlderTreeViewItem { Tag = n.Id, Header = Row(7, new ReportIcon(IconFor(n.Kind), 14), Text(n.Name, 13)) };
                    AutomationProperties.SetName(item, n.Name);
                    nodes[n.Id] = item; branch.Items.Add(item);
                }
                root.Items.Add(branch);
            }
            tree.Items.Add(root);
            if (selection is { } id && nodes.TryGetValue(id, out var selected)) tree.SelectedItem = selected;
        }
        finally { updatingTree = false; }
    }

    private Control BuildCenter()
    {
        var g = new Grid { RowDefinitions = new("48,*") };
        var bar = new Grid { ColumnDefinitions = new("*,Auto"), ColumnSpacing = 6, Margin = new Thickness(16, 0) };
        canvasTitle = Text("", 15, true);
        canvasPageLabel = Text("", 12, muted: true);
        var label = new Grid { ColumnDefinitions = new("Auto,*,Auto,Auto"), ColumnSpacing = 8 };
        var glyph = new ReportIcon("file");
        var divider = Separator(true);
        Place(label, glyph);
        Place(label, canvasTitle, 0, 1);
        Place(label, divider, 0, 2);
        Place(label, canvasPageLabel, 0, 3);
        Place(bar, label);
        var data = Button("Data", "database", () => _ = DataAsync());
        var dataLabel = data.Content;
        var dataIcon = new ReportIcon("database");
        AlderToolTip.SetTip(data, T("Data"));
        Place(bar, data, 0, 1);
        bar.SizeChanged += (_, e) =>
        {
            bool compact = e.NewSize.Width < 300;
            data.IsIconOnly = compact;
            data.Content = compact ? dataIcon : dataLabel;
            glyph.IsVisible = divider.IsVisible = !compact;
            label.ColumnSpacing = compact ? 3 : 8;
        };
        Place(g, Surface(bar, new(0, 0, 0, 1)));
        AutomationProperties.SetName(canvas, T("Canvas"));
        Place(g, canvas, 1);
        return g;
    }

    private Control BuildFooter()
    {
        footerColumns = new Grid { ColumnDefinitions = new("254,*,294") };
        var tools = new Grid { ColumnDefinitions = new("Auto,*,Auto"), Margin = new Thickness(12, 0) };
        file = Text("", 12, muted: true); file.MaxWidth = 194;
        var fileInfo = Row(6, new ReportIcon("file", 14), file);
        fileInfo.Margin = new Thickness(14, 0);
        Place(footerColumns, fileInfo);
        page = Text("", 13); zoom = Text("", 13);
        prev = Button("Previous", "right", () => Flip(-1), iconOnly: true);
        ((ReportIcon)prev.Content!).RenderTransform = new RotateTransform(180);
        next = Button("Next", "right", () => Flip(1), iconOnly: true);
        Place(tools, Row(4, prev, page, next));
        Place(tools, Row(4, Button("ZoomOut", "minus", () => canvas.SetZoom(canvas.Zoom / 1.2), iconOnly: true), zoom,
            Button("ZoomIn", "plus", () => canvas.SetZoom(canvas.Zoom * 1.2), iconOnly: true), Separator(true),
            Button("Fit", "fit", () => canvas.SetZoom(null))), 0, 2);
        Place(footerColumns, tools, 0, 1);
        return Surface(footerColumns, new(0, 1, 0, 0));
    }

    private void Flip(int delta)
    {
        canvas.Page = Math.Clamp(canvas.Page + delta, 0, canvas.PageCount - 1);
        canvas.InvalidateVisual(); UpdateStatus();
    }
}
