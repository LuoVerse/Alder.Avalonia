using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowWorkspaceInteractions
{
    [AvaloniaTheory]
    [InlineData("NodeLibraryCard", "收起节点库")]
    [InlineData("WorkflowInspector", "关闭节点属性")]
    public async Task FittedCanvasMovesThroughIntermediatePositionsDuringPaneCollapse(string name, string close)
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Start", 18, 60);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "End", 880, 420);
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Motion", [start, end], [new(start.Id, WorkflowRoute.Next, end.Id)]) };
        var window = new AlderTestWindow { Width = 1344, Height = 756, Content = editor };
        window.Show();
        try
        {
            Pump();
            var canvas = editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(control => control.Name == "WorkflowCanvas");
            var panel = editor.GetVisualDescendants().OfType<AlderCard>().Single(card => card.Name == name);
            var button = editor.GetVisualDescendants().OfType<AlderButton>().Single(item => AutomationProperties.GetName(item) == close);
            var initial = Position();
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.False(panel.IsHitTestVisible);
            Assert.Null(panel.Clip);
            Pump();
            var startingWidth = Assert.IsType<EllipseGeometry>(panel.Clip).Rect.Width;
            Assert.InRange(Distance(Position(), initial), 0, 6);

            List<Point> frames = [];
            List<double> clipWidths = [];
            while (panel.Clip is not null && frames.Count < 60)
            {
                await Task.Delay(16);
                Pump();
                if (panel.Clip is EllipseGeometry ripple)
                {
                    clipWidths.Add(ripple.Rect.Width);
                    frames.Add(Position());
                }
            }
            Assert.Null(panel.Clip);
            Assert.Contains(clipWidths, width => width < startingWidth);
            var final = Position();
            var distance = Distance(final, initial);
            Assert.True(distance > 12);
            Assert.Contains(frames, intermediate => Distance(intermediate, initial) > distance * .2 &&
                Distance(intermediate, final) > distance * .2);
            Assert.InRange(Distance(frames[^1], final), 0, 8);
            Assert.Equal((end.X, end.Y), (editor.GetWorkflow().Nodes[1].X, editor.GetWorkflow().Nodes[1].Y));

            Point Position() => canvas.TranslatePoint(canvas.ToCanvas(new Point(end.X, end.Y)), window)!.Value;
            static double Distance(Point a, Point b) => ((Vector)(a - b)).Length;
        }
        finally { window.Close(); }

        void Pump()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [AvaloniaTheory]
    [InlineData(1344)]
    [InlineData(520)]
    public async Task SidePanelsRevealFromThePointerAndReleaseTheirClip(double width)
    {
        var editor = new AlderWorkflowEditor();
        var window = new AlderTestWindow { Width = width, Height = 756, Content = editor };
        window.Show();
        try
        {
            Pump();
            foreach (var (name, open, close) in new[] {
                ("NodeLibraryCard", "展开节点库", "收起节点库"),
                ("WorkflowInspector", "展开节点属性", "关闭节点属性") })
            {
                var panel = editor.GetVisualDescendants().OfType<AlderCard>().Single(card => card.Name == name);
                var launcher = editor.GetVisualDescendants().OfType<AlderBloomMenuTrigger>()
                    .Single(button => AutomationProperties.GetName(button) == open);
                var dismiss = editor.GetVisualDescendants().OfType<AlderButton>()
                    .Single(button => AutomationProperties.GetName(button) == close);
                if (panel.IsEffectivelyVisible)
                {
                    Click(dismiss, new Rect(dismiss.Bounds.Size).Center);
                    Assert.IsType<EllipseGeometry>(panel.Clip);
                    Assert.False(panel.IsHitTestVisible);
                    await Settle(panel);
                }
                Assert.False(panel.IsEffectivelyVisible);
                Assert.True(launcher.IsEffectivelyVisible);
                Assert.Equal(44, launcher.Bounds.Width);
                Assert.Equal(44, launcher.Bounds.Height);
                Assert.Equal(new CornerRadius(22), launcher.CornerRadius);
                Assert.True(launcher.TryFindResource("AlderToolbarShadow", launcher.ActualThemeVariant, out var shadow));
                Assert.Equal(shadow, launcher.BoxShadow);

                // Use an off-centre input position to distinguish the pointer origin from keyboard activation.
                var pointer = Click(launcher, new Point(27, 14));
                var ripple = Assert.IsType<EllipseGeometry>(panel.Clip);
                Assert.True(panel.IsEffectivelyVisible);
                Assert.False(launcher.IsEffectivelyVisible);
                Assert.Equal(pointer, panel.TranslatePoint(ripple.Rect.Center, window));
                await Settle(panel);
                Assert.True(panel.IsHitTestVisible);
                Assert.True(panel.IsEffectivelyVisible);
                Click(dismiss, new Rect(dismiss.Bounds.Size).Center);
                Assert.IsType<EllipseGeometry>(panel.Clip);
                await Settle(panel);
                Assert.True(launcher.IsEffectivelyVisible);
                Assert.False(panel.IsEffectivelyVisible);
            }
        }
        finally { window.Close(); }

        Point Click(Control item, Point local)
        {
            var point = item.TranslatePoint(local, window)!.Value;
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump();
            return point;
        }

        async Task Settle(Control panel)
        {
            for (int frame = 0; frame < 50 && panel.Clip is not null; frame++)
            {
                await Task.Delay(20);
                Pump();
            }
            Assert.Null(panel.Clip);
        }

        void Pump()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [AvaloniaFact]
    public void PaletteCardsKeepTheirReferenceSurfaceAndFollowNodeSelectionInBothThemes()
    {
        var approve = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.SingleApproval, "Approval", 240, 70);
        var branch = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, "Branch", 480, 70);
        var editor = new AlderWorkflowEditor
        {
            Workflow = new AlderWorkflowDefinition(Guid.NewGuid(), "Expense approval", [approve, branch], [])
        };
        var window = new AlderTestWindow { Width = 1344, Height = 756, Content = editor, RequestedThemeVariant = ThemeVariant.Light };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump();
            var card = Button("添加条件分支节点");
            var approval = Button("添加单人审批节点");
            Assert.Equal(56, card.Bounds.Height);
            Assert.Equal(new CornerRadius(8), card.CornerRadius);
            Assert.Equal(new Thickness(1), card.BorderThickness);
            Assert.True(card.Bounds.Width >= 180);
            Assert.Equal(Resource("AlderSurfaceSecondary"), card.Background);
            Assert.Equal(Resource("AlderAccent"), approval.BorderBrush);

            var branchCard = WorkflowLayoutInteractions.CanvasNode(editor, "Branch");
            var point = branchCard.TranslatePoint(new Rect(branchCard.Bounds.Size).Center, window)!.Value;
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump();
            Assert.Equal(Resource("AlderAccent"), card.BorderBrush);
            Assert.Equal(Resource("WorkflowNodeSelectedSurface"), card.Background);
            Assert.Equal(Resource("AlderBorder"), approval.BorderBrush);
            var light = Assert.IsAssignableFrom<ISolidColorBrush>(card.Background).Color;

            window.RequestedThemeVariant = ThemeVariant.Dark;
            Pump();
            Assert.Equal(Resource("WorkflowNodeSelectedSurface"), card.Background);
            Assert.NotEqual(light, Assert.IsAssignableFrom<ISolidColorBrush>(card.Background).Color);
        }
        finally { window.Close(); }

        object? Resource(string key)
        {
            Assert.True(editor.TryFindResource(key, editor.ActualThemeVariant, out var brush));
            return brush;
        }

        AlderButton Button(string name) => editor.GetVisualDescendants().OfType<AlderButton>()
            .Single(button => AutomationProperties.GetName(button) == name);

        void Pump()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [AvaloniaFact]
    public void CollapsingTheInspectorAndUsingTheOverviewPreservesTheDraft()
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Start", 28, 60);
        var finish = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Finish", 1160, 480);
        var editor = new AlderWorkflowEditor
        {
            Workflow = new AlderWorkflowDefinition(Guid.NewGuid(), "Expense approval", [start, finish],
                [new(start.Id, WorkflowRoute.Next, finish.Id)])
        };
        var window = new AlderTestWindow { Width = 1344, Height = 756, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump();
            var library = Named<AlderCard>(c => c.Name == "NodeLibraryCard");
            var inspector = Named<AlderCard>(c => c.Name == "WorkflowInspector");
            var viewport = Named<AlderScrollViewer>(c => c.Name == "GraphViewport");
            var canvas = Named<WorkflowCanvas>(control => control.Name == "WorkflowCanvas");
            Assert.True(library.IsEffectivelyVisible && inspector.IsEffectivelyVisible);
            var initialWidth = viewport.Bounds.Width;

            Click(Button("关闭节点属性"));
            Assert.False(inspector.IsEffectivelyVisible);
            Assert.True(viewport.Bounds.Width > initialWidth);
            Assert.True(library.IsEffectivelyVisible && canvas.IsHitTestVisible);
            Click(Named<AlderBloomMenuTrigger>(c => AutomationProperties.GetName(c) == "展开节点属性"));
            Assert.True(inspector.IsEffectivelyVisible);
            for (int i = 0; i < 7; i++) Click(WorkflowPlacementInteractions.ZoomIncrease(editor));
            var overview = Named<Control>(c => AutomationProperties.GetName(c) == "流程小地图");
            Assert.True(overview.IsEffectivelyVisible);
            Click(overview, new Point(overview.Bounds.Width - 8, overview.Bounds.Height - 8));
            Assert.True(viewport.Offset.X > 0);
            var beginning = overview.TranslatePoint(new Point(overview.Bounds.Width - 22, overview.Bounds.Height / 2), window)!.Value;
            var beforeDrag = canvas.TranslatePoint(default, window)!.Value;
            window.MouseMove(beginning);
            window.MouseDown(beginning, MouseButton.Left);
            window.MouseMove(beginning - new Vector(55, 0));
            window.MouseUp(beginning - new Vector(55, 0), MouseButton.Left);
            Pump();
            Assert.True(canvas.TranslatePoint(default, window)!.Value.X - beforeDrag.X > 80);
            Assert.Equal((start.Id, start.X, start.Y), ToLocation(editor.GetWorkflow().Nodes[0]));
            Assert.Equal((finish.Id, finish.X, finish.Y), ToLocation(editor.GetWorkflow().Nodes[1]));

            window.Width = 540;
            Pump();
            foreach (var action in new[] { "撤销", "重做", "校验工作流" })
            {
                var button = Button(action);
                var bounds = button.TranslatePoint(new Point(button.Bounds.Width, button.Bounds.Height), window);
                Assert.True(button.IsEffectivelyVisible);
                Assert.InRange(bounds!.Value.X, 0, window.ClientSize.Width);
            }
        }
        finally { window.Close(); }

        T Named<T>(Predicate<T> match) where T : Control =>
            editor.GetVisualDescendants().OfType<T>().Single(control => match(control));
        AlderButton Button(string label) => Named<AlderButton>(c => AutomationProperties.GetName(c) == label);
        static (Guid Id, double X, double Y) ToLocation(AlderWorkflowNode node) => (node.Id, node.X, node.Y);

        void Click(Control control, Point? local = null)
        {
            var point = control.TranslatePoint(local ?? new Rect(control.Bounds.Size).Center, window)!.Value;
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump();
        }

        void Pump()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
        }
    }
}
