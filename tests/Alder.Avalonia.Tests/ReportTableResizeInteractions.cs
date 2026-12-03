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
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public class ReportTableResizeInteractions
{
    private static ReportElement Template() => new(Guid.NewGuid(), ReportElementKind.Table, ReportBand.Body,
        "Dispatch", .08, .44, .82, .38)
    {
        Value = "Lines", Columns = [new("Item", "name", 2), new("Unit", "unit"), new("Qty", "qty")]
    };

    [AvaloniaFact]
    public void ColumnAndRowDividersUseTheSameUndoAndJsonAsTheInspector()
    {
        var table = Template();
        var data = new JsonArray();
        for (int i = 0; i < 21; i++) data.Add(new JsonObject { ["name"] = "row " + i });
        var editor = new AlderReportDesign { EditorLanguage = "en-US", Document = new() { Elements = [table] },
            SampleData = new JsonObject { ["Lines"] = data } };
        var window = new AlderTestWindow { Content = editor, Width = 1480, Height = 900 };
        try
        {
            window.Show(); Pump();
            var canvas = editor.GetVisualDescendants().OfType<ReportCanvas>().Single();
            canvas.SetZoom(.65);
            var box = canvas.OnScreen(table);
            Point OnWindow(double x, double y) => canvas.TranslatePoint(new Point(x, y), window)!.Value;
            void Drag(Point from, Point to, bool cancel = false)
            {
                var before = editor.Document;
                window.MouseMove(from); window.MouseDown(from, MouseButton.Left);
                window.MouseMove(to, RawInputModifiers.LeftMouseButton); Pump();
                Assert.Same(before, editor.Document);
                if (cancel) Press(PhysicalKey.Escape);
                window.MouseUp(to, MouseButton.Left); Pump();
            }

            var column = OnWindow(box.Center.X, box.Top + 6);
            Drag(column, column.WithX(column.X + 22), cancel: true);
            Assert.Equal(table, editor.Document.Elements[0]);

            Drag(column, column.WithX(column.X + 22));
            var wider = editor.Document.Elements[0];
            Assert.True(wider.Columns[0].Weight > 2);
            Assert.Equal(3, wider.Columns[0].Weight + wider.Columns[1].Weight, 9);
            Assert.Equal(table.Columns[2], wider.Columns[2]);
            Assert.Equal(canvas.OnScreen(wider), box);
            Press(PhysicalKey.ArrowRight);
            Assert.True(editor.Document.Elements[0].Columns[0].Weight > wider.Columns[0].Weight);
            Assert.Equal(box, canvas.OnScreen(editor.Document.Elements[0]));
            Click("Undo");

            var row = OnWindow(box.X + box.Width * .35, box.Top + 43.6 * canvas.Zoom);
            Drag(row, row.WithY(row.Y + 8));
            var resized = editor.Document.Elements[0];
            Assert.Equal(2, resized.RowWeights.Length);
            Assert.True(resized.RowWeights[0] > 1);
            Assert.Equal(2, resized.RowWeights.Sum(), 9);
            string saved = editor.Document.ToJson();
            Click("Undo"); Assert.Equal(wider, editor.Document.Elements[0]);
            Click("Undo"); Assert.Equal(table, editor.Document.Elements[0]);
            Click("Redo"); Click("Redo"); Assert.Equal(saved, editor.Document.ToJson());
            editor.Document = AlderReportDocument.FromJson(saved);
            Assert.Equal(saved, editor.Document.ToJson());

            var recovered = editor.Document.Elements[0];
            Click("Preview"); Pump();
            Assert.True(canvas.Preview);
            var slices = new List<int>();
            for (int page = 0; page < canvas.PageCount; page++)
            {
                if (page > 0) Click("Next page");
                var slice = canvas.TablePage(recovered);
                slices.AddRange(Enumerable.Range(slice.First, slice.Count));
                Assert.True(slice.HasHeader);
            }
            Assert.Equal(Enumerable.Range(0, 21), slices);
            Drag(column, column.WithX(column.X + 18));
            Assert.Equal(saved, editor.Document.ToJson());
            void Click(string action)
            {
                var button = editor.GetVisualDescendants().OfType<AlderButton>()
                    .Single(b => b.IsEffectivelyVisible && AutomationProperties.GetName(b) == action);
                Assert.True(button.IsEnabled);
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Pump();
            }
        }
        finally { window.Close(); }

        void Pump() { Dispatcher.UIThread.RunJobs(); window.UpdateLayout(); AvaloniaHeadlessPlatform.ForceRenderTimerTick(1); }
        void Press(PhysicalKey key)
        {
            window.KeyPressQwerty(key, RawInputModifiers.None);
            window.KeyReleaseQwerty(key, RawInputModifiers.None);
        }
    }

    [AvaloniaFact]
    public void UndoDuringAnElementDragCannotReapplyTheOldDraftOnRelease()
    {
        var node = new ReportElement(Guid.NewGuid(), ReportElementKind.Text, ReportBand.Header, "Title", .19, .1, .30, .09) { Value = "Title" };
        var editor = new AlderReportDesign { Document = new() { Elements = [node] } };
        var window = new AlderTestWindow { Width = 1400, Height = 900, Content = editor };
        try
        {
            window.Show(); window.UpdateLayout();
            var canvas = editor.GetVisualDescendants().OfType<ReportCanvas>().Single();
            var box = canvas.OnScreen(node);
            var from = canvas.TranslatePoint(box.Center, window)!.Value;
            void Press(PhysicalKey key, RawInputModifiers mods = RawInputModifiers.None)
            {
                window.KeyPressQwerty(key, mods); window.KeyReleaseQwerty(key, mods);
            }
            window.MouseMove(from); window.MouseDown(from, MouseButton.Left); window.MouseUp(from, MouseButton.Left);
            Press(PhysicalKey.ArrowRight);
            Assert.True(editor.Document.Elements[0].X > node.X);
            window.MouseDown(from, MouseButton.Left);
            var to = from.WithX(from.X + 32);
            window.MouseMove(to, RawInputModifiers.LeftMouseButton);
            Press(PhysicalKey.Z, RawInputModifiers.Control);
            Assert.Equal(node, editor.Document.Elements[0]);
            window.MouseUp(to, MouseButton.Left);
            Assert.Equal(node, editor.Document.Elements[0]);
            Press(PhysicalKey.Y, RawInputModifiers.Control);
            Assert.Equal(node.X + .001, editor.Document.Elements[0].X, 8);
            // Escape also abandons an ordinary element drag without adding any history.
            window.MouseDown(from, MouseButton.Left); window.MouseMove(to, RawInputModifiers.LeftMouseButton);
            Press(PhysicalKey.Escape); window.MouseUp(to, MouseButton.Left);
            Assert.Equal(node.X + .001, editor.Document.Elements[0].X, 8);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void ClampedColumnsRoundTripAndTheLastSingleRecordHasAResizeHandle()
    {
        var table = Template() with { Columns = [new("A", "a", .026), new("B", "b", .04)], RepeatHeader = false };
        var canvas = new ReportCanvas { Selected = table.Id };
        var window = new AlderTestWindow { Width = 1000, Height = 740, Content = canvas };
        var data = new JsonObject { ["Lines"] = new JsonArray(1, 2, 3, 4, 5, 6) };
        void Load(ReportElement value) => canvas.SetDocument(new() { Elements = [value] }, data);
        canvas.Moved += Load;
        Load(table);
        try
        {
            window.Show(); window.UpdateLayout(); canvas.SetZoom(.7);
            var box = canvas.OnScreen(table);
            void Drag(Point from, Point to)
            {
                from = canvas.TranslatePoint(from, window)!.Value;
                to = canvas.TranslatePoint(to, window)!.Value;
                window.MouseMove(from); window.MouseDown(from, MouseButton.Left);
                window.MouseMove(to, RawInputModifiers.LeftMouseButton); window.MouseUp(to, MouseButton.Left);
            }
            var x = box.Left + box.Width * .026 / .066;
            Drag(new(x, box.Top + 5), new(box.Left, box.Top + 5));
            var saved = AlderReportDocument.FromJson(canvas.Document.ToJson());
            var stored = Assert.Single(saved.Elements);
            Assert.Equal(.01, stored.Columns[0].Weight);

            int capacity = canvas.TablePage(stored).Count;
            data["Lines"] = new JsonArray(Enumerable.Range(0, capacity + 1).Select(n => (JsonNode?)JsonValue.Create(n)).ToArray());
            Load(stored); canvas.Page = 1;
            Assert.Equal((capacity, 1, false), canvas.TablePage(stored));
            var y = box.Top + 43.6 * canvas.Zoom;
            Drag(new(box.Left + 35, y), new(box.Left + 35, y + 5));
            Assert.True(Assert.Single(canvas.Document.Elements).RowWeights[1] > 1);
            canvas.Page = 2;
            Assert.False(canvas.TablePage(stored with { RepeatHeader = true }).HasHeader);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void UnevenRowsSetPreviewCapacityWithAndWithoutRepeatedHeaders()
    {
        var table = Template() with { RowWeights = [2, .5, 1.5, 2], RepeatHeader = false };
        var canvas = new ReportCanvas { Preview = true };
        var rows = new JsonArray();
        for (int i = 0; i < 23; i++) rows.Add(i);
        canvas.SetDocument(new() { Elements = [table] }, new JsonObject { ["Lines"] = rows });
        var first = canvas.TablePage(table);
        Assert.True(first.HasHeader);
        Assert.Equal(2, first.Count);
        var collected = new List<int>();
        for (int i = 0; i < canvas.PageCount; i++)
        {
            canvas.Page = i;
            var page = canvas.TablePage(table);
            Assert.Equal(i == 0, page.HasHeader);
            if (i == 1) Assert.True(page.Count > first.Count);
            collected.AddRange(Enumerable.Range(page.First, page.Count));
        }
        Assert.Equal(Enumerable.Range(0, rows.Count), collected);
        var legacyJson = JsonNode.Parse(new AlderReportDocument { Elements = [table] }.ToJson())!.AsObject();
        var node = legacyJson["elements"]![0]!.AsObject();
        node.Remove("rowWeights");
        Assert.Empty(AlderReportDocument.FromJson(legacyJson.ToJsonString()).Elements[0].RowWeights);
        node["rowWeights"] = new JsonArray(.5, -1);
        Assert.Throws<JsonException>(() => AlderReportDocument.FromJson(legacyJson.ToJsonString()));
    }
}
