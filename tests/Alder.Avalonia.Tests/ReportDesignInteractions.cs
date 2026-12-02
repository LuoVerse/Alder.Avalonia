using System.Text.Json;
using System.Text.Json.Nodes;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public class ReportDesignInteractions
{
    private static readonly ReportElement Table = new(Guid.NewGuid(), ReportElementKind.Table, ReportBand.Body, "Detail", 0, .2, 1, .39)
    { Value = "data.rows", Columns = [new("Name", "name")] };
    private static readonly ReportElement Title = new(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Header, "Heading", 0, 0, .4, .1) { Value = "Manifest" };

    [AvaloniaFact]
    public void CanvasAndTreeShareSelectionAndADragIsOneUndoStep()
    {
        var editor = Create();
        var window = Show(editor);
        try
        {
            var canvas = editor.GetVisualDescendants().OfType<ReportCanvas>().Single();
            var tree = editor.GetVisualDescendants().OfType<AlderTreeView>().Single();
            Point point = canvas.TranslatePoint(canvas.OnScreen(Title).Center, window)!.Value;
            window.MouseMove(point); window.MouseDown(point, MouseButton.Left);
            var destination = point + new Point(40, 22);
            window.MouseMove(destination, RawInputModifiers.LeftMouseButton); window.MouseUp(destination, MouseButton.Left);
            Pump(window);
            Assert.Equal(Title.Id, ((AlderTreeViewItem)tree.SelectedItem!).Tag);
            Assert.True(editor.Document.Elements[0].X > 0);
            Click(editor, "Undo");
            Assert.Equal(Title, editor.Document.Elements[0]);
            Click(editor, "Redo");
            Assert.True(editor.Document.Elements[0].X > 0);
            var table = tree.GetVisualDescendants().OfType<AlderTreeViewItem>().Single(n => Equals(n.Tag, Table.Id));
            tree.SelectedItem = table;
            Assert.Equal(Table.Id, canvas.Selected);
            Click(editor, "Add column");
            Assert.Equal(2, editor.Document.Elements[1].Columns.Length);
            tree.SelectedItem = tree.GetVisualDescendants().OfType<AlderTreeViewItem>().Single(n => Equals(n.Tag, ReportBand.Footer));
            Click(editor, "QR code");
            Assert.Equal(ReportElementKind.QrCode, editor.Document.Elements[^1].Kind);
            Assert.Equal(ReportBand.Footer, editor.Document.Elements[^1].Band);
            Click(editor, "Undo");
            Assert.Equal(2, editor.Document.Elements.Length);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void ColumnMenuCanMoveAndDeleteColumnsWhileTheInspectorIsRebuilt()
    {
        var editor = Create();
        var window = Show(editor);
        try
        {
            AlderMotion.SetReduced(window, false);
            var tree = editor.GetVisualDescendants().OfType<AlderTreeView>().Single();
            tree.SelectedItem = tree.GetVisualDescendants().OfType<AlderTreeViewItem>().Single(n => Equals(n.Tag, Table.Id));
            Click(editor, "Add column");
            var original = editor.Document.Elements[1].Columns;

            Choose(0, "Move down");
            Assert.Equal([original[1], original[0]], editor.Document.Elements[1].Columns.ToArray());
            Choose(1, "Move up");
            Assert.Equal(original.ToArray(), editor.Document.Elements[1].Columns.ToArray());
            Choose(0, "Delete");
            Assert.Equal(original[1], Assert.Single(editor.Document.Elements[1].Columns));
            Assert.False(Assert.Single(ColumnButtons()).IsEnabled);
            Click(editor, "Undo");
            Assert.Equal(original.ToArray(), editor.Document.Elements[1].Columns.ToArray());

            IEnumerable<AlderButton> ColumnButtons() => editor.GetVisualDescendants().OfType<AlderButton>()
                .Where(b => AutomationProperties.GetName(b) == "Column actions");

            void Choose(int index, string action)
            {
                var button = ColumnButtons().ElementAt(index);
                Press(button);
                var flyout = Assert.IsType<AlderMenuFlyout>(button.Flyout);
                Assert.True(flyout.IsOpen);
                var item = Assert.Single(flyout.Items.OfType<AlderMenuItem>(), i => Equals(i.Header, action));
                Press(item);
                Assert.False(flyout.IsOpen);
                Assert.False(button.IsAttachedToVisualTree());
            }

            void Press(Control control)
            {
                var point = control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;
                window.MouseMove(point);
                window.MouseDown(point, MouseButton.Left);
                window.MouseUp(point, MouseButton.Left);
                Pump(window);
            }
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void PreviewPagesAndSettingsFollowDataAndUndoWithoutEditingTheRows()
    {
        var editor = Create();
        var window = Show(editor);
        try
        {
            var canvas = editor.GetVisualDescendants().OfType<ReportCanvas>().Single();
            Assert.Equal(5, canvas.PageCount);
            Click(editor, "Next page"); Assert.Equal(1, canvas.Page);
            Click(editor, "Preview"); Assert.True(canvas.Preview);
            Assert.Null(editor.GetVisualDescendants().OfType<AlderTreeView>().FirstOrDefault(t => t.IsEffectivelyVisible));
            Click(editor, "Back to design");
            var segment = editor.GetVisualDescendants().OfType<AlderSegment>().Single();
            segment.SelectedKey = "Portrait"; Assert.False(editor.Document.Landscape);
            Assert.True(canvas.PageCount < 5);
            Click(editor, "Undo"); Assert.True(editor.Document.Landscape);
            editor.SampleData = new();
            Assert.Equal(1, canvas.PageCount);
            editor.EditorLanguage = "zh-CN";
            Pump(window);
            Assert.Contains(editor.GetVisualDescendants().OfType<AlderButton>(), b => AutomationProperties.GetName(b) == "保存模板");
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void PaletteDragInsertsAtDropPointAndCornerResizeSurvivesUndo()
    {
        var editor = Create();
        var window = Show(editor);
        try
        {
            var canvas = editor.GetVisualDescendants().OfType<ReportCanvas>().Single();
            var component = editor.GetVisualDescendants().OfType<AlderButton>().Single(b => AutomationProperties.GetName(b) == "Text");
            var from = component.TranslatePoint(new Rect(component.Bounds.Size).Center, window)!.Value;
            var location = canvas.OnScreen(Table).Center;
            var to = canvas.TranslatePoint(location, window)!.Value;
            var relative = canvas.RelativePoint(location)!.Value;
            window.MouseMove(from); window.MouseDown(from, MouseButton.Left); window.MouseMove(from + new Point(9, 0), RawInputModifiers.LeftMouseButton);
            window.MouseMove(to, RawInputModifiers.LeftMouseButton); window.MouseUp(to, MouseButton.Left); Pump(window);
            var inserted = editor.Document.Elements[^1];
            Assert.Equal(3, editor.Document.Elements.Length);
            Assert.Equal(ReportElementKind.Text, inserted.Kind);
            Assert.Equal(relative.X, inserted.X, 2);
            Assert.Equal(relative.Y, inserted.Y, 2);
            var handle = canvas.TranslatePoint(canvas.OnScreen(inserted).BottomRight, window)!.Value;
            var resized = handle + new Point(30, 14);
            window.MouseMove(handle); window.MouseDown(handle, MouseButton.Left);
            window.MouseMove(resized, RawInputModifiers.LeftMouseButton); window.MouseUp(resized, MouseButton.Left); Pump(window);
            Assert.True(editor.Document.Elements[^1].Width > inserted.Width);
            Click(editor, "Undo"); Assert.Equal(inserted, editor.Document.Elements[^1]);
            Click(editor, "Undo"); Assert.False(editor.IsModified);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task SavingOverALongerFileRestoresTheEditedDocument()
    {
        var editor = Create();
        var window = Show(editor);
        var path = Path.GetTempFileName();
        try
        {
            await File.WriteAllTextAsync(path, new string('x', 10000));
            using var file = Assert.IsAssignableFrom<IStorageFile>(await window.StorageProvider.TryGetFileFromPathAsync(path));
            Click(editor, "QR code");
            await AlderReportDesign.WriteTemplateAsync(file, editor.Document);
            var restored = await AlderReportDesign.ReadTemplateAsync(file);
            Assert.Equal(editor.Document.ToJson(), restored.ToJson());
            Assert.DoesNotContain("row 20", await File.ReadAllTextAsync(path));
        }
        finally { window.Close(); File.Delete(path); }
    }

    [Fact]
    public void TemplateRoundTripsAndRejectsDuplicateNodesAndUnknownFormats()
    {
        var doc = new AlderReportDocument { Elements = [Title, Table] };
        var json = doc.ToJson();
        Assert.Equal(json, AlderReportDocument.FromJson(json).ToJson());
        Assert.Throws<JsonException>(() => AlderReportDocument.FromJson((doc with { Elements = [Title, Title] }).ToJson()));
        Assert.Throws<JsonException>(() => AlderReportDocument.FromJson((doc with { Version = 2 }).ToJson()));
        Assert.Throws<JsonException>(() => AlderReportDocument.FromJson("{}"));
    }

    private static AlderReportDesign Create()
    {
        var data = new JsonArray();
        for (int i = 0; i < 21; i++) data.Add(new JsonObject { ["name"] = "row " + i });
        return new()
        {
            EditorLanguage = "en-US",
            Document = new() { Name = "Dispatch", Elements = [Title, Table] },
            SampleData = new JsonObject { ["data"] = new JsonObject { ["rows"] = data } }
        };
    }

    private static Window Show(AlderReportDesign editor)
    {
        var window = new AlderTestWindow { Width = 1400, Height = 900, Content = editor };
        AlderMotion.SetReduced(window, true); window.Show(); Pump(window); return window;
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(1); Dispatcher.UIThread.RunJobs();
    }

    private static void Click(AlderReportDesign editor, string label)
    {
        var button = Assert.Single(editor.GetVisualDescendants().OfType<AlderButton>(), b => AutomationProperties.GetName(b) == label && b.IsEffectivelyVisible);
        Assert.True(button.IsEnabled);
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Pump((Window)TopLevel.GetTopLevel(editor)!);
    }
}
