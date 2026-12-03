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

public sealed class WorkflowPlacementInteractions
{
    [AvaloniaFact]
    public void CreatesOnlyOnTheBoardAndPreservesVisualDropPositionWhenGrowingTheSheet()
    {
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Placement", [], []) };
        var window = new AlderTestWindow { Width = 1280, Height = 840, Content = editor };
        window.Show();
        try
        {
            Pump(window);
            var library = Named(editor, "添加开始节点");
            var from = Center(library, window);
            var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(c => c.Name == "GraphViewport");
            var nearEdge = viewport.TranslatePoint(new Point(viewport.Bounds.Width - 15, viewport.Bounds.Height - 13), window)!.Value;
            var controls = new[]
            {
                from, Center(Named(editor, "添加结束节点"), window),
                Center(ZoomField(editor), window), new Point(window.Bounds.Width - 25, 360)
            };
            foreach (var outside in controls)
            {
                Drag(window, from, outside);
                Assert.Empty(editor.GetWorkflow().Nodes);
            }

            Start(window, from, nearEdge);
            Assert.True(Preview(editor).IsEffectivelyVisible);
            window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            window.MouseUp(nearEdge, MouseButton.Left);
            Pump(window);
            Assert.False(Preview(editor).IsVisible);
            Assert.Empty(editor.GetWorkflow().Nodes);

            Start(window, from, nearEdge);
            AssertNear(nearEdge, Center(Preview(editor), window));
            window.MouseUp(nearEdge, MouseButton.Left);
            Pump(window);
            Assert.Single(editor.GetWorkflow().Nodes);
            AssertNear(nearEdge, Center(NodeCard(editor, "开始"), window));
            Assert.False(Named(editor, "添加开始节点").IsEnabled);

            var zoom = ZoomIncrease(editor);
            for (int i = 0; i < 5; i++) Drag(window, Center(zoom, window), Center(zoom, window));
            viewport.Offset = new Vector(120, 135);
            Pump(window);
            Assert.True(viewport.Offset.X > 0 && viewport.Offset.Y > 0);
            var scrolledPoint = viewport.TranslatePoint(new Point(viewport.Bounds.Width - 100, viewport.Bounds.Height - 120), window)!.Value;
            Start(window, Center(Named(editor, "添加抄送节点"), window), scrolledPoint);
            AssertNear(scrolledPoint, Center(Preview(editor), window));
            window.MouseUp(scrolledPoint, MouseButton.Left);
            Pump(window);
            Assert.Equal(2, editor.GetWorkflow().Nodes.Length);
            AssertNear(scrolledPoint, Center(NodeCard(editor, "抄送"), window));

            Fit(editor, window);
            AssertContentFits(editor);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void EmptyBoardBesideTheCenteredSheetCanReceiveNodesUnderThePointer()
    {
        var editor = new AlderWorkflowEditor();
        var window = new AlderTestWindow { Width = 1280, Height = 1000, Content = editor };
        window.Show();
        try
        {
            var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(c => c.Name == "GraphViewport");
            foreach (bool leftGutter in new[] { true, false })
            {
                editor.Workflow = new AlderWorkflowDefinition(Guid.NewGuid(), "Gutters", [], []);
                Pump(window);
                var sheet = editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(control => control.Name == "WorkflowCanvas");
                var gutter = leftGutter ? new Point(141, viewport.Bounds.Height - 90) : new Point(viewport.Bounds.Width - 160, 45);
                var to = viewport.TranslatePoint(gutter, window)!.Value;
                var original = sheet.ToWorld(viewport.TranslatePoint(gutter, sheet)!.Value);
                Assert.True(leftGutter ? original.X < 0 : original.Y < 0);
                Start(window, Center(Named(editor, "添加抄送节点"), window), to);
                Assert.True(Preview(editor).IsEffectivelyVisible);
                AssertNear(to, Center(Preview(editor), window));
                window.MouseUp(to, MouseButton.Left);
                Pump(window);
                var node = Assert.Single(editor.GetWorkflow().Nodes);
                AssertNear(WorkflowCanvas.PlacementPosition(original), new Point(node.X, node.Y));
                AssertNear(to, Center(NodeCard(editor, "抄送"), window));
            }
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void DraggingOutOfTheCompactLibraryExposesTheCanvasAndPlacesTheNode()
    {
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Compact", [], []) };
        var window = new AlderTestWindow { Width = 540, Height = 820, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump(window);
            var show = editor.GetVisualDescendants().OfType<AlderBloomMenuTrigger>()
                .Single(c => AutomationProperties.GetName(c) == "展开节点库");
            var origin = Center(show, window);
            window.MouseMove(origin);
            window.MouseDown(origin, MouseButton.Left);
            window.MouseUp(origin, MouseButton.Left);
            Pump(window);
            Assert.False(show.IsEffectivelyVisible);
            var source = Named(editor, "添加抄送节点");
            var to = new Point(342, 510);
            Start(window, Center(source, window), to);
            Assert.True(show.IsEffectivelyVisible);
            AssertNear(to, Center(Preview(editor), window));
            window.MouseUp(to, MouseButton.Left);
            Pump(window);
            Assert.Single(editor.GetWorkflow().Nodes);
            Assert.True(show.IsEffectivelyVisible);
            AssertNear(to, Center(NodeCard(editor, "抄送"), window));
        }
        finally { window.Close(); }
    }

    internal static void Place(AlderWorkflowEditor editor, Window window, string name, Point sheetLocation)
    {
        var sheet = editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(control => control.Name == "WorkflowCanvas");
        var to = sheet.TranslatePoint(sheet.ToCanvas(sheetLocation), window)!.Value;
        Drag(window, Center(Named(editor, name), window), to);
    }

    internal static void AssertContentFits(AlderWorkflowEditor editor)
    {
        var sheet = editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(control => control.Name == "WorkflowCanvas");
        var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(control => control.Name == "GraphViewport");
        var first = sheet.TranslatePoint(sheet.ToCanvas(sheet.ContentExtent.TopLeft), viewport)!.Value;
        var last = sheet.TranslatePoint(sheet.ToCanvas(sheet.ContentExtent.BottomRight), viewport)!.Value;
        Assert.InRange(first.X, -1, last.X);
        Assert.InRange(first.Y, -1, last.Y);
        Assert.InRange(last.X, first.X, viewport.Bounds.Width + 1);
        Assert.InRange(last.Y, first.Y, viewport.Bounds.Height + 1);
    }

    internal static AlderNumberField ZoomField(AlderWorkflowEditor editor) =>
        editor.GetVisualDescendants().OfType<AlderNumberField>().Single(control => control.Name == "WorkflowCanvasZoom");

    internal static RepeatButton ZoomIncrease(AlderWorkflowEditor editor) =>
        ZoomField(editor).GetVisualDescendants().OfType<RepeatButton>().Single(button => button.Name == "PART_IncreaseButton");

    internal static void Fit(AlderWorkflowEditor editor, Window window)
    {
        Assert.True(ZoomField(editor).GetVisualDescendants().OfType<AlderInput>().Single().Focus());
        var modifier = OperatingSystem.IsMacOS() ? RawInputModifiers.Meta : RawInputModifiers.Control;
        window.KeyPressQwerty(PhysicalKey.Digit0, modifier);
        window.KeyReleaseQwerty(PhysicalKey.Digit0, modifier);
        Pump(window);
    }

    private static void Start(Window window, Point from, Point to)
    {
        window.MouseMove(from); window.MouseDown(from, MouseButton.Left);
        window.MouseMove(to); Pump(window);
    }

    private static void Drag(Window window, Point from, Point to)
    {
        Start(window, from, to); window.MouseUp(to, MouseButton.Left); Pump(window);
    }

    private static AlderButton Named(AlderWorkflowEditor editor, string label) =>
        editor.GetVisualDescendants().OfType<AlderButton>().Single(c => AutomationProperties.GetName(c) == label);

    private static AlderCard Preview(AlderWorkflowEditor editor) =>
        editor.GetVisualDescendants().OfType<AlderCard>().Single(c => c.Name == "NodePlacementPreview");

    private static Control NodeCard(AlderWorkflowEditor editor, string kind) =>
        editor.GetVisualDescendants().OfType<Decorator>().Single(c => AutomationProperties.GetName(c)?.StartsWith(kind + "，") == true);

    private static Point Center(Control control, Window window) => control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;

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
