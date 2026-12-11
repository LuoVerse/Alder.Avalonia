using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.Styling;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderReportDesign
{
    private AlderTabs ribbonTabs = null!;
    private Control fileTools = null!, pageTools = null!, arrangeTools = null!, viewTools = null!;
    private AlderTextBlock marginValue = null!, directionValue = null!, paperValue = null!;
    private AlderPopover? marginPopup;
    private int designTab = 2;

    private Control BuildToolbar()
    {
        var ribbon = new Grid { RowDefinitions = new("35,Auto") };
        ribbonTabs = new AlderTabs
        {
            Variant = AlderTabsVariant.Secondary, FillTabStrip = false, HeaderAlignment = AlderTabAlignment.Start,
            Padding = new Thickness(0), BorderThickness = new Thickness(0), Height = 35
        };
        foreach (var key in new[] { "File", "Home", "PageLayout", "View" })
            ribbonTabs.Items.Add(new AlderTabItem { Header = T(key), Padding = new Thickness(17, 3) });
        ribbonTabs.SelectedIndex = canvas.Preview ? 3 : designTab;
        ribbonTabs.SelectionChanged += (_, _) =>
        {
            if (!built) return;
            if (!canvas.Preview) designTab = ribbonTabs.SelectedIndex;
            UpdateRibbon();
        };
        undoButton = Button("Undo", "undo", () => History(false), iconOnly: true);
        redoButton = Button("Redo", "redo", () => History(true), iconOnly: true);
        var tabs = new Grid { ColumnDefinitions = new("Auto,Auto,Auto,Auto,*"), ColumnSpacing = 8, Margin = new Thickness(10, 0) };
        Place(tabs, ribbonTabs);
        Place(tabs, Separator(true), 0, 1);
        Place(tabs, undoButton, 0, 2);
        Place(tabs, redoButton, 0, 3);
        tabs.SizeChanged += (_, e) =>
        {
            bool compact = e.NewSize.Width < 480;
            tabs.ColumnDefinitions[0].Width = compact ? GridLength.Star : GridLength.Auto;
            tabs.ColumnDefinitions[4].Width = compact ? new GridLength(0) : GridLength.Star;
            tabs.ColumnSpacing = compact ? 4 : 8;
            foreach (var tab in ribbonTabs.Items.OfType<AlderTabItem>())
                tab.Padding = new Thickness(compact ? 6 : 17, 3);
        };
        Place(ribbon, Surface(tabs, new(0, 0, 0, 1)));

        var bar = new Grid
        {
            ColumnDefinitions = new("*,Auto"), RowDefinitions = new("75,0"),
            ColumnSpacing = 8, Margin = new Thickness(12, 0)
        };
        var margins = PageTool("Margins", "margins", out marginValue);
        margins.Flyout = MarginPopover();
        var direction = PageTool("Orientation", "pageOrientation", out directionValue);
        direction.Flyout = Menu(("Portrait", () => Change(Document.WithPaper(Document.Paper, false))),
                                ("Landscape", () => Change(Document.WithPaper(Document.Paper, true))));
        var paper = PageTool("Paper", "paperSize", out paperValue);
        paper.Flyout = Menu(("A4", () => SetPaper("A4")), ("A5", () => SetPaper("A5")), ("Letter", () => SetPaper("Letter")));
        pageTools = Row(12, RibbonGroup("PageSetup", margins, direction, paper), Separator(true));

        pointer = Button("Select", "select", () => { canvas.Hand = false; UpdateStatus(); });
        hand = Button("Pan", "hand", () => { canvas.Hand = true; UpdateStatus(); });
        foreach (var tool in new[] { pointer, hand })
            tool.Styles.Add(new Style(s => s.Class("selected-tool"))
            {
                Setters =
                {
                    new Setter(BackgroundProperty, new DynamicResourceExtension("AlderSelectionCardFill")),
                    new Setter(ForegroundProperty, new DynamicResourceExtension("AlderAccent"))
                }
            });
        align = Button("Align", "align");
        align.Flyout = Menu(("AlignLeft", () => Align(0)), ("AlignCenter", () => Align(.5)), ("AlignRight", () => Align(1)));
        layer = Button("Layers", "layers");
        layer.Flyout = Menu(("Forward", () => Reorder(true)), ("Backward", () => Reorder(false)), ("Delete", RemoveSelected));
        arrangeTools = Row(12, RibbonGroup("Arrange", align, layer), Separator(true), RibbonGroup("CanvasTools", pointer, hand));
        fileTools = RibbonGroup("File", Button("New", "new", () => _ = NewAsync()), Button("Open", "folder", () => _ = OpenAsync()));
        viewTools = RibbonGroup("Zoom", Button("ZoomOut", "minus", () => canvas.SetZoom(canvas.Zoom / 1.2)),
            Button("ZoomIn", "plus", () => canvas.SetZoom(canvas.Zoom * 1.2)), Button("Fit", "fit", () => canvas.SetZoom(null)));
        Place(bar, Scroll(Row(12, fileTools, pageTools, arrangeTools, viewTools), true));
        preview = Button("Preview", "eye", TogglePreview, ButtonVariant.Outline);
        var actions = Row(8, preview, Button("Save", "save", () => _ = SaveAsync(), ButtonVariant.Primary));
        actions.HorizontalAlignment = HorizontalAlignment.Right;
        Place(bar, actions, 0, 1);
        bar.SizeChanged += (_, e) =>
        {
            bool stacked = e.NewSize.Width < 520;
            bar.RowDefinitions[1].Height = stacked ? new GridLength(40) : new GridLength(0);
            Grid.SetRow(actions, stacked ? 1 : 0);
            Grid.SetColumn(actions, stacked ? 0 : 1);
            Grid.SetColumnSpan(actions, stacked ? 2 : 1);
        };
        var bottom = Surface(bar, new(0, 0, 0, 1));
        bottom[!Border.BackgroundProperty] = new DynamicResourceExtension("AlderSurface");
        Place(ribbon, bottom, 1);
        return ribbon;
    }

    private Control RibbonGroup(string label, params Control[] controls)
    {
        var group = new Grid { RowDefinitions = new("*,16"), Height = 66 };
        Place(group, Row(4, controls));
        var caption = Text(T(label), 11, muted: true);
        caption.HorizontalAlignment = HorizontalAlignment.Center;
        Place(group, caption, 1);
        return group;
    }

    private AlderButton PageTool(string key, string icon, out AlderTextBlock value)
    {
        var button = Button(key, icon);
        value = Text("", 12, muted: true);
        var caption = new StackPanel { Spacing = 1, Children = { Text(T(key), 14, true), value } };
        var glyph = new Grid { Width = 34, Height = 34 };
        glyph[!global::Avalonia.Controls.Documents.TextElement.ForegroundProperty] = new DynamicResourceExtension("AlderMuted");
        glyph.Children.Add(new ReportIcon(icon, 34));
        var mark = new ReportIcon(icon + "Mark", 34);
        mark[!global::Avalonia.Controls.Documents.TextElement.ForegroundProperty] = new DynamicResourceExtension("AlderAccent");
        glyph.Children.Add(mark);
        button.Content = Row(10, glyph, caption, new ReportIcon("chev", 12));
        button.MinWidth = key switch { "Margins" => 172, "Orientation" => 164, _ => 202 };
        button.Height = 46;
        button.HorizontalContentAlignment = HorizontalAlignment.Left;
        return button;
    }

    private void SetPaper(string format) => Change(Document.WithPaper(format, Document.Landscape));

    private void UpdateRibbon()
    {
        int tab = ribbonTabs.SelectedIndex;
        ((AlderTabItem)ribbonTabs.Items[1]!).IsEnabled = !canvas.Preview;
        ((AlderTabItem)ribbonTabs.Items[2]!).IsEnabled = !canvas.Preview;
        fileTools.IsVisible = tab == 0;
        pageTools.IsVisible = tab == 2 && !canvas.Preview;
        arrangeTools.IsVisible = (tab == 1 || tab == 2) && !canvas.Preview;
        viewTools.IsVisible = tab == 3;
        marginValue.Text = MarginSummary(Document.EffectiveMargins);
        directionValue.Text = T(Document.Landscape ? "Landscape" : "Portrait");
        var size = Document.PageMm;
        paperValue.Text = $"{Document.Paper} · {size.Width:0.#} × {size.Height:0.#} mm";
    }

    private string MarginSummary(ReportPageMargins margins) =>
        margins.Top == margins.Bottom && margins.Top == margins.Left && margins.Top == margins.Right
            ? string.Format(T("AllMargins"), margins.Top.ToString("0.#")) : T("CustomMargins");

    private void TogglePreview()
    {
        CloseMarginEditor();
        canvas.Preview = !canvas.Preview;
        if (canvas.Preview)
        {
            designTab = ribbonTabs.SelectedIndex;
            ribbonTabs.SelectedIndex = 3;
        }
        else ribbonTabs.SelectedIndex = designTab;
        canvas.Page = 0;
        canvas.SetZoom(null);
        Refresh();
    }

    private AlderPopover TemplateDetailsPopover()
    {
        var popup = new AlderPopover { Placement = PlacementMode.BottomEdgeAlignedLeft, ContentPadding = new Thickness(16) };
        popup.Opening += (_, _) =>
        {
            var original = Document;
            var title = new AlderInput { Text = original.Name, FullWidth = true };
            var notes = new AlderInput { Text = original.Description, FullWidth = true };
            AutomationProperties.SetName(title, T("DocumentName"));
            AutomationProperties.SetName(notes, T("Description"));
            void Apply()
            {
                var text = title.Text?.Trim();
                if (string.IsNullOrEmpty(text)) { title.IsInvalid = true; title.Focus(); return; }
                popup.Hide();
                if (ReferenceEquals(original, Document)) Change(original with { Name = text, Description = notes.Text ?? "" });
            }
            var form = new StackPanel { Width = 260, Spacing = 8 };
            form.Children.Add(Text(T("DocumentName"), 13)); form.Children.Add(title);
            form.Children.Add(Text(T("Description"), 13)); form.Children.Add(notes);
            form.Children.Add(DialogActions(popup, Apply));
            form.KeyDown += (_, e) => { if (!e.Handled && e.Key == Key.Enter) { e.Handled = true; Apply(); } };
            popup.Content = form;
        };
        return popup;
    }

    private StackPanel DialogActions(AlderPopover popup, Action apply)
    {
        var buttons = Row(8, Button("Cancel", "close", popup.Hide), Button("OK", "check", apply, ButtonVariant.Primary));
        foreach (var button in buttons.Children.OfType<AlderButton>()) button.Content = AutomationProperties.GetName(button);
        buttons.HorizontalAlignment = HorizontalAlignment.Right;
        return buttons;
    }

    private void CloseMarginEditor() => marginPopup?.Hide();

    private AlderPopover MarginPopover()
    {
        var popup = new AlderPopover { Placement = PlacementMode.BottomEdgeAlignedLeft, ContentPadding = new Thickness(16), SurfaceCornerRadius = new(16) };
        AlderReportDocument? openingDocument = null;
        var openingPage = 0;
        popup.Opening += (_, _) =>
        {
            marginPopup = popup;
            var original = openingDocument = Document;
            openingPage = canvas.Page;
            var initial = original.EffectiveMargins;
            var form = new StackPanel { Width = 216, Spacing = 8 };
            form.Children.Add(Text(T("Margins"), 15, true));
            var top = MarginRow(form, "MarginTop", initial.Top);
            var bottom = MarginRow(form, "MarginBottom", initial.Bottom);
            var leftMargin = MarginRow(form, "MarginLeft", initial.Left);
            var rightMargin = MarginRow(form, "MarginRight", initial.Right);
            canvas.ShowMarginGuides = true;
            AlderReportDocument? Read()
            {
                if (leftMargin.Value is not { } l || top.Value is not { } t ||
                    rightMargin.Value is not { } r || bottom.Value is not { } b) return null;
                return original.WithMargins(new ReportPageMargins((double)l,(double)t,(double)r,(double)b));
            }
            void Apply()
            {
                if (Read() is not { } result || !ReferenceEquals(Document, original)) return;
                popup.Hide();
                if (result.EffectiveMargins != initial) Change(result);
            }
            var inputs = new[] { top, bottom, leftMargin, rightMargin };
            foreach (var input in inputs) input.ValueChanged += (_, _) =>
            {
                if (!popup.IsOpen || !ReferenceEquals(Document, original) || Read() is not { } candidate) return;
                canvas.Page = openingPage;
                canvas.SetDocument(candidate, SampleData);
                UpdateStatus();
            };
            form.Children.Add(DialogActions(popup, Apply));
            form.KeyDown += (_, e) => { if (!e.Handled && e.Key == Key.Enter) { e.Handled = true; Apply(); } };
            popup.Content = form;
            top.AttachedToVisualTree += (_, _) => Dispatcher.UIThread.Post(() => { if (popup.IsOpen) top.Focus(); });
        };
        popup.Closed += (_, _) =>
        {
            if (marginPopup != popup) return;
            marginPopup = null;
            canvas.ShowMarginGuides = false;
            if (ReferenceEquals(openingDocument, Document)) canvas.Page = openingPage;
            openingDocument = null;
            canvas.SetDocument(Document, SampleData);
            UpdateStatus();
            popup.Content = null;
        };
        return popup;
    }

    private AlderNumberField MarginRow(StackPanel panel, string key, double initial)
    {
        var label = T(key);
        var line = new Grid { ColumnDefinitions = new("*,140"), Height = 36 };
        Place(line, Text(label));
        var input = new AlderNumberField
        {
            Value = (decimal)initial, Minimum = 0, Maximum = (decimal)(key is "MarginLeft" or "MarginRight" ? Document.PageMm.Width : Document.PageMm.Height),
            Increment = .1m, FormatString = "0.#", ShowButtonSpinner = false, FullWidth = true,
            Padding = new Thickness(12, 4, 36, 4), MinHeight = 0, Height = 34
        };
        AutomationProperties.SetName(input, label);
        Place(line, input, 0, 1);
        var unit = Text("mm", 12, muted: true);
        unit.HorizontalAlignment = HorizontalAlignment.Right;
        unit.Margin = new Thickness(0,0,12,0); unit.IsHitTestVisible = false;
        Place(line, unit, 0, 1);
        panel.Children.Add(line);
        return input;
    }
}
