using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowPanInteractions
{
    [AvaloniaFact]
    public void DraggingAFittedCanvasMovesItWithoutEditingAndFitResetsTheCamera()
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 112, 210);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Filed", 560, 340);
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Pan", [start, end], []) };
        var window = Show(editor);
        try
        {
            var viewport = Viewport(editor);
            var sheet = Sheet(editor);
            string original = editor.GetWorkflow().ToJson();
            var origin = sheet.TranslatePoint(default, window)!.Value;
            var nativeOffset = viewport.Offset;
            WorkflowPlacementInteractions.AssertContentFits(editor);
            Assert.True(viewport.Extent.Width > viewport.Viewport.Width);

            var startPan = ViewportPoint(viewport, .72, .15, window);
            Drag(window, startPan, startPan);
            AssertNear(origin, sheet.TranslatePoint(default, window)!.Value);

            var delta = new Vector(-69, 56);
            Drag(window, startPan, startPan + delta);
            AssertNear(origin + delta, sheet.TranslatePoint(default, window)!.Value);
            Assert.Equal(nativeOffset, viewport.Offset);
            Assert.Equal(original, editor.GetWorkflow().ToJson());

            var worldDropCenter = new Point(655, 525);
            var drop = sheet.TranslatePoint(sheet.ToCanvas(worldDropCenter), window)!.Value;
            Drag(window, Center(Button(editor, "添加抄送节点"), window), drop);
            var copy = Assert.Single(editor.GetWorkflow().Nodes, node => node.Kind == WorkflowNodeKind.Copy);
            var expected = WorkflowCanvas.PlacementPosition(worldDropCenter);
            AssertNear(expected, new Point(copy.X, copy.Y));
            AssertNear(drop, Center(Node(editor, "抄送，"), window));

            var startCard = Node(editor, "开始，Intake");
            var grab = Center(startCard, window);
            var move = grab + new Vector(36, 21);
            var oldWorld = window.TranslatePoint(grab, sheet)!.Value;
            var newWorld = window.TranslatePoint(move, sheet)!.Value;
            Drag(window, grab, move);
            var moved = Assert.Single(editor.GetWorkflow().Nodes, node => node.Id == start.Id);
            AssertNear(new Point(start.X, start.Y) + (Vector)(newWorld - oldWorld), new Point(moved.X, moved.Y));

            WorkflowPlacementInteractions.Fit(editor, window);
            AssertNear(origin, sheet.TranslatePoint(default, window)!.Value);
            Assert.Equal(nativeOffset, viewport.Offset);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void SheetAndOverviewGrowInEveryDirectionWithoutMovingTheDocumentOrigin()
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 112, 210);
        var finish = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Filed", 680, 440);
        var editor = new AlderWorkflowEditor
        {
            Workflow = new(Guid.NewGuid(), "Expandable canvas", [start, finish], [new(start.Id, WorkflowRoute.Next, finish.Id)])
        };
        var window = Show(editor);
        try
        {
            var viewport = Viewport(editor);
            var sheet = Sheet(editor);
            var overview = editor.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "WorkflowMiniMap");
            var preview = overview.GetVisualDescendants().OfType<WorkflowCanvas>().Single();
            var initial = sheet.Extent;
            Assert.Equal(sheet.ContentExtent.Inflate(512), initial);
            var panStart = ViewportPoint(viewport, .43, .27, window);
            for (int i = 0; i < 5; i++) Drag(window, panStart, panStart + new Vector(272, 190));
            Assert.True(preview.Extent.Left < initial.Left && preview.Extent.Top < initial.Top);
            var upperLeft = Place();
            Assert.True(upperLeft.X < -200 && upperLeft.Y < -200);
            Assert.True(sheet.Extent.Left < upperLeft.X && sheet.Extent.Top < upperLeft.Y);

            var card = Node(editor, "抄送，新抄送节点");
            var target = Center(card, window) - new Vector(90, 56);
            Drag(window, Center(card, window), target);
            AssertNear(target, Center(card, window));
            upperLeft = editor.GetWorkflow().Nodes.Single(node => node.Id == upperLeft.Id);

            var reverseStart = ViewportPoint(viewport, .76, .46, window);
            for (int i = 0; i < 11; i++) Drag(window, reverseStart, reverseStart - new Vector(266, 186));
            var lowerRight = Place();
            Assert.True(lowerRight.X > initial.Right && lowerRight.Y > initial.Bottom);
            Assert.True(sheet.Extent.Right > lowerRight.X && sheet.Extent.Bottom > lowerRight.Y);
            Assert.True(preview.Extent.Contains(sheet.ContentExtent));

            var peek = preview.TranslatePoint(preview.ToCanvas(new Point(upperLeft.X + WorkflowCanvas.NodeWidth / 2,
                upperLeft.Y + WorkflowCanvas.NodeHeight / 2)), window)!.Value;
            Drag(window, peek, peek);
            var displayed = sheet.TranslatePoint(sheet.ToCanvas(new Point(upperLeft.X + WorkflowCanvas.NodeWidth / 2,
                upperLeft.Y + WorkflowCanvas.NodeHeight / 2)), viewport)!.Value;
            AssertNear(new Rect(viewport.Bounds.Size).Center, displayed);

            var loaded = AlderWorkflowDefinition.FromJson(editor.GetWorkflow().ToJson());
            foreach (var node in new[] { upperLeft, lowerRight })
            {
                var restored = loaded.Nodes.Single(item => item.Id == node.Id);
                Assert.Equal((node.X, node.Y), (restored.X, restored.Y));
            }

            AlderWorkflowNode Place()
            {
                var origin = sheet.TranslatePoint(sheet.ToCanvas(default), window)!.Value;
                var drop = ViewportPoint(viewport, .61, .58, window);
                var expected = WorkflowCanvas.PlacementPosition(sheet.ToWorld(window.TranslatePoint(drop, sheet)!.Value));
                Drag(window, Center(Button(editor, "添加抄送节点"), window), drop);
                var placed = editor.GetWorkflow().Nodes[^1];
                AssertNear(expected, new Point(placed.X, placed.Y));
                AssertNear(origin, sheet.TranslatePoint(sheet.ToCanvas(default), window)!.Value);
                return placed;
            }
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void CanvasAllowsPointerPanningAtZoomAndRetainsNativeWheelScrolling()
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 120, 240);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Filed", 1150, 450);
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Pan", [start, end], []) };
        var window = Show(editor);
        try
        {
            Click(window, Button(editor, "收起节点库"));
            Click(window, Button(editor, "关闭节点属性"));
            for (int step = 0; step < 6; step++) Click(window, WorkflowPlacementInteractions.ZoomIncrease(editor));
            var viewport = Viewport(editor);
            var sheet = Sheet(editor);
            Assert.True(viewport.Extent.Width > viewport.Viewport.Width && viewport.Extent.Height > viewport.Viewport.Height);
            var bars = viewport.GetVisualDescendants().OfType<ScrollBar>().ToArray();
            Assert.Equal(2, bars.Length);
            Assert.All(bars, bar => Assert.False(bar.IsEffectivelyVisible));
            viewport.Offset = new Vector(92, 101);
            Pump(window);
            Vector nativeOffset = viewport.Offset;
            Assert.True(nativeOffset.X > 0 && nativeOffset.Y > 0);
            var origin = sheet.TranslatePoint(default, window)!.Value;
            string original = editor.GetWorkflow().ToJson();

            var startPan = ViewportPoint(viewport, .55, .12, window);
            var delta = new Vector(54, -46);
            Drag(window, startPan, startPan + delta);
            AssertNear(origin + delta, sheet.TranslatePoint(default, window)!.Value);
            Assert.Equal(nativeOffset, viewport.Offset);

            var beforeWheel = sheet.TranslatePoint(default, window)!.Value;
            var zoom = WorkflowPlacementInteractions.ZoomField(editor);
            var beforeZoom = zoom.Value;
            window.MouseWheel(startPan, new Vector(0, -1));
            Pump(window);
            var scroll = viewport.Offset - nativeOffset;
            Assert.True(scroll.Y > 0);
            AssertNear(beforeWheel - scroll, sheet.TranslatePoint(default, window)!.Value);
            Assert.Equal(beforeZoom, zoom.Value);
            Assert.Equal(original, editor.GetWorkflow().ToJson());
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void ControlWheelZoomsAroundThePointerAndUpdatesTheZoomField()
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 120, 240);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Filed", 1150, 450);
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Zoom", [start, end], []) };
        var window = Show(editor);
        try
        {
            var viewport = Viewport(editor);
            var sheet = Sheet(editor);
            var zoom = WorkflowPlacementInteractions.ZoomField(editor);
            var initialZoom = zoom.Value!.Value;
            var pointer = ViewportPoint(viewport, .78, .46, window);
            var anchor = window.TranslatePoint(pointer, sheet)!.Value;
            var definition = editor.GetWorkflow().ToJson();

            Scroll(1);
            Assert.Equal(initialZoom + zoom.Increment, zoom.Value!.Value, 8);
            Scroll(-1);
            Assert.Equal(initialZoom, zoom.Value!.Value, 8);
            Scroll(20);
            Assert.Equal(zoom.Maximum, zoom.Value);
            Scroll(-20);
            Assert.True(zoom.Value < initialZoom);
            Assert.Equal(definition, editor.GetWorkflow().ToJson());

            void Scroll(double delta)
            {
                window.MouseWheel(pointer, new Vector(0, delta), RawInputModifiers.Control);
                Pump(window);
                AssertNear(pointer, sheet.TranslatePoint(anchor, window)!.Value);
            }
        }
        finally { window.Close(); }
    }

    private static AlderTestWindow Show(AlderWorkflowEditor editor)
    {
        var window = new AlderTestWindow { Width = 1344, Height = 820, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        Pump(window);
        return window;
    }

    private static AlderScrollViewer Viewport(AlderWorkflowEditor editor) =>
        editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(c => c.Name == "GraphViewport");

    private static WorkflowCanvas Sheet(AlderWorkflowEditor editor) => editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(control => control.Name == "WorkflowCanvas");

    private static AlderButton Button(AlderWorkflowEditor editor, string name) =>
        editor.GetVisualDescendants().OfType<AlderButton>().Single(c => AutomationProperties.GetName(c) == name);

    private static Control Node(AlderWorkflowEditor editor, string prefix) =>
        Sheet(editor).GetVisualDescendants().OfType<Decorator>()
            .Single(c => AutomationProperties.GetName(c)?.StartsWith(prefix, StringComparison.Ordinal) == true);

    private static Point ViewportPoint(Control viewport, double x, double y, Window window) =>
        viewport.TranslatePoint(new Point(viewport.Bounds.Width * x, viewport.Bounds.Height * y), window)!.Value;

    private static Point Center(Control control, Window window) => control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;

    private static void Click(Window window, Control control)
    {
        var center = Center(control, window);
        Drag(window, center, center);
    }

    private static void Drag(Window window, Point from, Point to)
    {
        window.MouseMove(from);
        window.MouseDown(from, MouseButton.Left);
        window.MouseMove(to);
        window.MouseUp(to, MouseButton.Left);
        Pump(window);
    }

    private static void AssertNear(Point expected, Point actual)
    {
        Assert.InRange(actual.X, expected.X - 2, expected.X + 2);
        Assert.InRange(actual.Y, expected.Y - 2, expected.Y + 2);
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }
}
