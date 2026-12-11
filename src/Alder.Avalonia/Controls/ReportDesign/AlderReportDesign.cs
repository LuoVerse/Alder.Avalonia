using System.Globalization;
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

/// <summary>Edits paginated report templates using a component palette, document tree, paper canvas and inspector.</summary>
public sealed partial class AlderReportDesign : UserControl
{
    /// <summary>Identifies the two-way report template property.</summary>
    public static readonly StyledProperty<AlderReportDocument> DocumentProperty =
        AvaloniaProperty.Register<AlderReportDesign, AlderReportDocument>(nameof(Document), new(), defaultBindingMode: BindingMode.TwoWay);
    /// <summary>Gets the current immutable template or replaces the open document.</summary>
    public AlderReportDocument Document { get => GetValue(DocumentProperty); set => SetValue(DocumentProperty, value); }

    /// <summary>Identifies the runtime data used for preview.</summary>
    public static readonly StyledProperty<JsonObject?> SampleDataProperty =
        AvaloniaProperty.Register<AlderReportDesign, JsonObject?>(nameof(SampleData));
    /// <summary>Root data for field and table bindings. Replace this value to refresh the preview.</summary>
    public JsonObject? SampleData { get => GetValue(SampleDataProperty); set => SetValue(SampleDataProperty, value); }

    /// <summary>Identifies the editor language property.</summary>
    public static readonly StyledProperty<string?> EditorLanguageProperty =
        AvaloniaProperty.Register<AlderReportDesign, string?>(nameof(EditorLanguage));
    /// <summary>Language tag for the editor chrome. Defaults to the current UI culture.</summary>
    public string? EditorLanguage { get => GetValue(EditorLanguageProperty); set => SetValue(EditorLanguageProperty, value); }

    /// <summary>Identifies the read-only modification state.</summary>
    public static readonly DirectProperty<AlderReportDesign, bool> IsModifiedProperty =
        AvaloniaProperty.RegisterDirect<AlderReportDesign, bool>(nameof(IsModified), editor => editor.IsModified);

    /// <summary>Whether the current template differs from the last opened or saved snapshot.</summary>
    public bool IsModified => modified;
    private bool modified;
    private ReportBand insertionBand = ReportBand.Body;

    private readonly ReportCanvas canvas = new();
    private readonly DialogHost dialogs = new();
    private readonly AlderContentControl inspector = new();
    private readonly AlderTreeView tree = new();
    private readonly Dictionary<Guid, AlderTreeViewItem> nodes = [];
    private readonly StackPanel palette = new() { Spacing = 7 };
    private readonly List<AlderReportDocument> undo = [], redo = [];
    private readonly HashSet<ReportBand> collapsed = [];

    private AlderReportDocument? saved = new();
    private AlderReportDocument? treeDocument;
    private Border stateIndicator = null!;
    private Guid? selection;
    private bool publishing, updatingTree, built, rootCollapsed;
    private string filename = "", feedback = "";
    private Grid body = null!;
    private Control left = null!, right = null!;
    private Grid footerColumns = null!;
    private AlderTextBlock canvasPageLabel = null!;
    private AlderTextBlock name = null!, description = null!, status = null!, page = null!, zoom = null!, file = null!, canvasTitle = null!;
    private AlderButton undoButton = null!, redoButton = null!, prev = null!, next = null!, preview = null!, pointer = null!, hand = null!, align = null!, layer = null!;
    private ReportElement? Current => Document.Elements.FirstOrDefault(node => node.Id == selection);
    private string T(string key) => ReportStrings.Get(key, (EditorLanguage ?? CultureInfo.CurrentUICulture.Name).StartsWith("zh", StringComparison.OrdinalIgnoreCase));

    /// <summary>Initializes a new blank editor.</summary>
    public AlderReportDesign()
    {
        canvas.Translate = T;
        canvas.SelectedChanged += id => Select(id);
        canvas.Moved += node => EditNode(node);
        canvas.PageLayoutChanged += value => Change(value);
        canvas.ZoomChanged += () => { if (built) UpdateStatus(); };
        tree.SelectionChanged += (_, _) =>
        {
            if (updatingTree || tree.SelectedItem is not AlderTreeViewItem item) return;
            if (item.Tag is ReportBand band) insertionBand = band;
            Select(item.Tag as Guid?);
        };
        Content = dialogs;
        saved = Document;
        Build();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (!built || publishing) return;
        if (change.Property == DocumentProperty)
        {
            CloseMarginEditor();
            saved = Document;
            insertionBand = ReportBand.Body;
            undo.Clear(); redo.Clear(); collapsed.Clear(); rootCollapsed = false;
            filename = ""; feedback = ""; canvas.Page = 0; canvas.SetZoom(null);
            selection = Document.Elements.FirstOrDefault(n => n.Kind == ReportElementKind.Field)?.Id ?? Document.Elements.FirstOrDefault()?.Id;
            Refresh();
        }
        else if (change.Property == SampleDataProperty) { canvas.SetDocument(Document, SampleData); inspector.Content = BuildInspector(); UpdateStatus(); }
        else if (change.Property == EditorLanguageProperty) Build();
    }

    private void Build()
    {
        CloseMarginEditor();
        built = false;
        treeDocument = null;
        // Detach retained interactive controls before composing them into the new language's layout.
        if (dialogs.Content is not null)
        {
            foreach (var control in new Control[] { canvas, inspector, tree, palette })
            {
                if (control.Parent is Panel panel) panel.Children.Remove(control);
                else if (control.Parent is ContentControl host) host.Content = null;
            }
        }
        var layout = new Grid { RowDefinitions = new("72,Auto,*,42") };
        layout[!Panel.BackgroundProperty] = new DynamicResourceExtension("AlderSurface");
        Place(layout, BuildHeader());
        Place(layout, BuildToolbar(), 1);
        body = new Grid { ColumnDefinitions = new("254,*,294"), RowDefinitions = new("*,0") };
        left = Surface(BuildLeft(), new(0, 0, 1, 0));
        right = Surface(Scroll(inspector), new(1, 0, 0, 0));
        Place(body, left);
        Place(body, BuildCenter(), 0, 1);
        Place(body, right, 0, 2);
        body.SizeChanged += (_, _) => ArrangePanels();
        Place(layout, body, 2);
        Place(layout, BuildFooter(), 3);
        dialogs.Content = layout;
        built = true;
        Refresh();
    }

    private void ArrangePanels()
    {
        bool compact = body.Bounds.Width < 1180;
        bool stacked = body.Bounds.Width < 810 && !canvas.Preview;
        body.ColumnDefinitions[0].Width = new GridLength(canvas.Preview ? 0 : compact ? 176 : 254);
        body.ColumnDefinitions[2].Width = new GridLength(canvas.Preview || stacked ? 0 : compact ? 244 : 294);
        body.RowDefinitions[1].Height = stacked ? new GridLength(.7, GridUnitType.Star) : new GridLength(0);
        Grid.SetColumn(right, stacked ? 0 : 2); Grid.SetRow(right, stacked ? 1 : 0); Grid.SetColumnSpan(right, stacked ? 3 : 1);
        left.IsVisible = right.IsVisible = !canvas.Preview;
        footerColumns.ColumnDefinitions[0].Width = new GridLength(canvas.Preview ? 0 : compact ? 176 : 254);
        footerColumns.ColumnDefinitions[2].Width = new GridLength(canvas.Preview || stacked ? 0 : compact ? 244 : 294);
        footerColumns.Children[0].IsVisible = !canvas.Preview;
    }

    private void Refresh(bool rebuildInspector = true)
    {
        if (Current is null) selection = null;
        canvas.Selected = selection;
        canvas.SetDocument(Document, SampleData);
        if (treeDocument is null || treeDocument.Name != Document.Name ||
            !treeDocument.Elements.Select(n => (n.Id, n.Kind, n.Band, n.Name)).SequenceEqual(Document.Elements.Select(n => (n.Id, n.Kind, n.Band, n.Name))))
            RebuildTree();
        else SyncTreeSelection();
        treeDocument = Document;
        if (rebuildInspector) inspector.Content = BuildInspector();
        ArrangePanels();
        UpdateStatus();
    }

    private void Select(Guid? id)
    {
        if (id == selection) return;
        selection = id;
        if (Current is { } node) insertionBand = node.Band;
        canvas.Selected = id;
        canvas.InvalidateVisual();
        SyncTreeSelection();
        inspector.Content = BuildInspector();
        UpdateStatus();
    }

    private void SyncTreeSelection()
    {
        updatingTree = true;
        try
        {
            if (selection is { } key && nodes.TryGetValue(key, out var item)) tree.SelectedItem = item;
            else if (tree.SelectedItem is AlderTreeViewItem { Tag: Guid }) tree.SelectedItem = null;
        }
        finally { updatingTree = false; }
    }

    private void Change(AlderReportDocument value, bool rebuildInspector = true)
    {
        if (Document == value) return;
        if (undo.Count >= 60) undo.RemoveAt(0);
        undo.Add(Document); redo.Clear();
        Publish(value, rebuildInspector);
    }

    private void Publish(AlderReportDocument value, bool rebuildInspector = true)
    {
        CloseMarginEditor();
        publishing = true;
        try { SetCurrentValue(DocumentProperty, value); }
        finally { publishing = false; }
        feedback = "";
        Refresh(rebuildInspector);
    }

    private void EditNode(ReportElement node, bool rebuildInspector = true)
    {
        var old = Document.Elements.FirstOrDefault(n => n.Id == node.Id);
        var index = old is null ? -1 : Document.Elements.IndexOf(old);
        if (index >= 0 && Document.Elements[index] != node)
            Change(Document with { Elements = Document.Elements.SetItem(index, node) }, rebuildInspector);
    }

    private void History(bool forward)
    {
        var from = forward ? redo : undo;
        if (from.Count == 0) return;
        (forward ? undo : redo).Add(Document);
        var value = from[^1]; from.RemoveAt(from.Count - 1);
        Publish(value);
    }

    private void RemoveSelected()
    {
        if (Current is { } node)
            Change(Document with { Elements = Document.Elements.Remove(node) });
    }

    private void UpdateStatus()
    {
        if (!built) return;
        SetAndRaise(IsModifiedProperty, ref modified, Document != saved);
        name.Text = Document.Name; description.Text = Document.Description;
        description.IsVisible = description.Text?.Length > 0;
        status.Text = feedback.Length > 0 ? feedback : Document == saved ? T("Saved") : T("Unsaved");
        stateIndicator.Background = IsModified ? Brushes.DarkOrange : Brushes.SeaGreen;
        file.Text = filename.Length > 0 ? filename : Document.Name + ".report.json";
        canvasTitle.Text = T(canvas.Preview ? "Preview" : "Canvas");
        page.Text = $"{canvas.Page + 1} / {canvas.PageCount}";
        canvasPageLabel.Text = string.Format(T("PageLabel"), canvas.Page + 1);
        zoom.Text = $"{canvas.Zoom:P0}";
        prev.IsEnabled = canvas.Page > 0; next.IsEnabled = canvas.Page + 1 < canvas.PageCount;
        undoButton.IsEnabled = !canvas.Preview && undo.Count > 0; redoButton.IsEnabled = !canvas.Preview && redo.Count > 0;
        var previewLabel = T(canvas.Preview ? "Return" : "Preview");
        if (AutomationProperties.GetName(preview) != previewLabel)
        {
            preview.Content = ButtonFace(canvas.Preview ? "edit" : "eye", previewLabel);
            AutomationProperties.SetName(preview, previewLabel);
        }
        UpdateRibbon();
        pointer.Classes.Set("selected-tool", !canvas.Hand);
        hand.Classes.Set("selected-tool", canvas.Hand);
        layer.IsEnabled = Current is not null;
        align.IsEnabled = Current is { } node && !Document.IsBandCollapsed(node.Band);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled) return;
        bool cmd = (e.KeyModifiers & (KeyModifiers.Control | KeyModifiers.Meta)) != 0;
        if (cmd && e.Key == Key.S) { canvas.Focus(); _ = SaveAsync(); }
        else if (cmd && e.Key == Key.O) _ = OpenAsync();
        else if (e.Source is TextBox) return;
        else if (cmd && e.Key == Key.Z && !canvas.Preview) History(e.KeyModifiers.HasFlag(KeyModifiers.Shift));
        else if (cmd && e.Key == Key.Y && !canvas.Preview) History(true);
        else if (canvas.IsFocused && !canvas.Preview && e.Key == Key.Delete) RemoveSelected();
        else if (canvas.IsFocused && !canvas.Preview && Current is { } node && !Document.IsBandCollapsed(node.Band)
            && e.Key is Key.Left or Key.Right or Key.Up or Key.Down)
        {
            double step = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? .01 : .001;
            var (top, bottom) = Document.ElementBandLimits(node);
            EditNode(node with
            {
                X = Math.Clamp(node.X + (e.Key == Key.Left ? -step : e.Key == Key.Right ? step : 0), 0, 1 - node.Width),
                Y = Math.Clamp(node.Y + (e.Key == Key.Up ? -step : e.Key == Key.Down ? step : 0), top, Math.Max(top, bottom - node.Height))
            });
        }
        else return;
        e.Handled = true;
    }
}
