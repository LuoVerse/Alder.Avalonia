using System.Diagnostics;
using System.Collections.Immutable;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowCanvasInteractions
{
    [AvaloniaFact]
    public void CanvasZoomAcceptsAPercentageAndKeepsScrollBarsHidden()
    {
        var editor = new AlderWorkflowEditor();
        var window = new AlderTestWindow { Width = 1280, Height = 800, Content = editor };
        window.Show();
        try
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            var zoom = WorkflowPlacementInteractions.ZoomField(editor);
            var input = Assert.Single(zoom.GetVisualDescendants().OfType<AlderInput>());
            Assert.Equal(TextAlignment.Center, input.TextAlignment);
            Assert.True(input.Focus());
            input.SelectAll();
            window.KeyTextInput("125%");
            window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Assert.Equal(1.25m, zoom.Value);
            var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(scroll => scroll.Name == "GraphViewport");
            Assert.Equal(ScrollBarVisibility.Hidden, viewport.HorizontalScrollBarVisibility);
            Assert.Equal(ScrollBarVisibility.Hidden, viewport.VerticalScrollBarVisibility);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task NodeTooltipOpensPromptlyAndDismissesOnLeaveOrDrag()
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 150, 220);
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Tooltips", [start], []) };
        var window = new AlderTestWindow { Width = 1344, Height = 780, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump();
            var card = WorkflowLayoutInteractions.CanvasNode(editor, "Intake");
            var center = card.TranslatePoint(new Rect(card.Bounds.Size).Center, window)!.Value;
            window.MouseMove(center);
            Pump();
            Assert.Null(Tooltip());
            var tip = await WaitForTooltip();
            Assert.Equal("Intake\n流程入口", Assert.IsType<AlderTextBlock>(tip.Child).Text);

            window.MouseMove(center + new Vector(0, 110));
            Pump();
            Assert.Null(Tooltip());

            window.MouseMove(center);
            await WaitForTooltip();
            window.MouseDown(center, MouseButton.Left);
            var end = center + new Vector(40, 60);
            window.MouseMove(end);
            Pump();
            Assert.Null(Tooltip());
            window.MouseUp(end, MouseButton.Left);
            Pump();
            var moved = Assert.Single(editor.GetWorkflow().Nodes);
            Assert.True(moved.X > start.X && moved.Y > start.Y);
        }
        finally { window.Close(); }

        AnchoredSurface? Tooltip() => window.GetVisualDescendants().OfType<AnchoredSurface>()
            .SingleOrDefault(surface => surface.Name == "AlderToolTipSurface");

        async Task<AnchoredSurface> WaitForTooltip()
        {
            var elapsed = Stopwatch.StartNew();
            while (Tooltip() is null && elapsed.ElapsedMilliseconds < 800)
            {
                await Task.Delay(16);
                Pump();
            }
            return Assert.IsType<AnchoredSurface>(Tooltip());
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
    public void SelectedNodeSurfaceTracksTheThemeWhileTheNodeKeepsItsIdentity()
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 20, 220);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Filed", 290, 220);
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Theme", [start, end], []) };
        var window = new AlderTestWindow { Width = 1344, Height = 780, Content = editor, RequestedThemeVariant = ThemeVariant.Light };
        window.Show();
        try
        {
            Pump();
            var selected = NodeSurface("开始，Intake");
            var normal = NodeSurface("结束，Filed");
            Assert.Same(WorkflowCanvas.Brush(editor, "WorkflowNodeSelectedSurface"), selected.Background);
            Assert.Same(WorkflowCanvas.Brush(editor, "WorkflowNodeSurface"), normal.Background);
            var selectedLight = Assert.IsAssignableFrom<ISolidColorBrush>(selected.Background).Color;

            window.RequestedThemeVariant = ThemeVariant.Dark;
            Pump();
            Assert.NotEqual(selectedLight, Assert.IsAssignableFrom<ISolidColorBrush>(selected.Background).Color);
            Assert.Same(WorkflowCanvas.Brush(editor, "WorkflowNodeSelectedSurface"), selected.Background);
            Assert.Same(WorkflowCanvas.Brush(editor, "WorkflowNodeSurface"), normal.Background);
            Assert.Equal(start, editor.GetWorkflow().Nodes[0]);
        }
        finally { window.Close(); }

        AlderCard NodeSurface(string name) => editor.GetVisualDescendants().OfType<Decorator>()
            .Single(part => AutomationProperties.GetName(part)?.StartsWith(name + "，", StringComparison.Ordinal) == true)
            .GetVisualDescendants().OfType<AlderCard>().Single();

        void Pump()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [AvaloniaTheory]
    [InlineData(1)]
    [InlineData(2)]
    public void FittingKeepsDraggableNodesClearOfTheFloatingLibrary(int scale)
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 0, 20);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Filed", 1550, 170);
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Library", [start, end], []) };
        var window = new AlderTestWindow { Width = 1140, Height = 760, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        window.SetRenderScaling(scale);
        try
        {
            Pump();
            var board = editor.GetVisualDescendants().OfType<Grid>().Single(control => control.Name == "GraphBoard");
            var library = board.GetVisualChildren().OfType<AlderCard>().Single();
            var viewport = board.GetVisualChildren().OfType<AlderScrollViewer>().Single();
            var startCard = viewport.GetVisualDescendants().OfType<Decorator>()
                .Single(item => AutomationProperties.GetName(item)?.StartsWith("开始，Intake，", StringComparison.Ordinal) == true);
            Assert.Equal(board.Bounds.Size, viewport.Bounds.Size);
            Assert.True(board.Bounds.Width > library.Bounds.Width + 300);
            Assert.True(library.Bounds.Top > 0 && library.Bounds.Left > 0);
            Assert.True(library.Bounds.Bottom < board.Bounds.Height);
            Assert.False(library.ClipToBounds);
            Assert.True(startCard.TranslatePoint(default, board)!.Value.X >= library.Bounds.Right);

            var magnify = WorkflowPlacementInteractions.ZoomIncrease(editor);
            for (int i = 0; i < 7; i++) Click(magnify);
            viewport.Offset = new Vector(viewport.Extent.Width, 0);
            Pump();
            Assert.True(viewport.Offset.X > 0);
            WorkflowPlacementInteractions.Fit(editor, window);
            WorkflowPlacementInteractions.AssertContentFits(editor);
            Assert.True(startCard.TranslatePoint(default, board)!.Value.X >= library.Bounds.Right);
            var center = startCard.TranslatePoint(new Rect(startCard.Bounds.Size).Center, window)!.Value;
            var hit = Assert.IsAssignableFrom<Control>(window.InputHitTest(center));
            Assert.Contains(startCard, hit.GetSelfAndVisualAncestors());
            var target = center + new Vector(22, 28);
            window.MouseDown(center, MouseButton.Left);
            window.MouseMove(target);
            window.MouseUp(target, MouseButton.Left);
            Pump();
            var updated = editor.GetWorkflow().Nodes.Single(item => item.Id == start.Id);
            Assert.True(updated.X > start.X && updated.Y > start.Y);

            window.Width = 500;
            Pump();
            var show = editor.GetVisualDescendants().OfType<AlderBloomMenuTrigger>()
                .Single(control => AutomationProperties.GetName(control) == "展开节点库");
            Click(show);
            Assert.True(library.IsEffectivelyVisible);
            Assert.False(viewport.IsEffectivelyVisible);
            Assert.False(magnify.IsEffectivelyVisible);
            Assert.DoesNotContain(board.GetVisualAncestors().OfType<Grid>().First().GetVisualDescendants().OfType<TextBlock>(),
                label => label.Text == "流程画布" && label.IsEffectivelyVisible);
        }
        finally { window.Close(); }

        void Click(Control button)
        {
            var point = button.TranslatePoint(new Rect(button.Bounds.Size).Center, window)!.Value;
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump();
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
    public void PackedSheetGrowsAndReloadsNodesOutsideTheOriginalBounds()
    {
        var packed = Enumerable.Range(0, 21).Select(i => new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Copy,
            $"Copy {i}", 37 + i % 3 * 272, 44 + i / 3 * 96)).ToImmutableArray();
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Packed", packed, []) };
        var window = new AlderTestWindow { Width = 1250, Height = 800, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump();
            WorkflowPlacementInteractions.Place(editor, window, "添加抄送节点", new Point(335, 230));
            WorkflowPlacementInteractions.Place(editor, window, "添加抄送节点", new Point(610, 465));
            var appended = editor.GetWorkflow().Nodes.Skip(packed.Length).ToArray();
            Assert.Equal(2, appended.Length);
            Assert.NotEqual((appended[0].X, appended[0].Y), (appended[1].X, appended[1].Y));
            var center = WorkflowCanvas.PlacementPosition(new Point(610, 465));
            Assert.InRange(appended[1].X, center.X - 2, center.X + 2);
            Assert.InRange(appended[1].Y, center.Y - 2, center.Y + 2);
            var draft = editor.GetWorkflow();
            var distant = appended[1] with { X = 4200.5, Y = 1160 };
            var json = (draft with { Nodes = draft.Nodes.Replace(appended[1], distant) }).ToJson();

            editor = new AlderWorkflowEditor { Workflow = AlderWorkflowDefinition.FromJson(json) };
            window.Content = editor;
            Pump();
            var moved = editor.GetWorkflow().Nodes.Single(node => node.Id == appended[1].Id);
            Assert.Equal((4200.5, 1160d), (moved.X, moved.Y));
            var sheet = editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(control => control.Name == "WorkflowCanvas");
            Assert.True(sheet.Width >= moved.X + WorkflowCanvas.NodeWidth && sheet.Height >= moved.Y + WorkflowCanvas.NodeHeight);

            var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(scroll => scroll.Name == "GraphViewport");
            WorkflowPlacementInteractions.AssertContentFits(editor);
            WorkflowPlacementInteractions.ZoomField(editor).Value += .1m;
            Pump();
            Assert.True(viewport.Extent.Width > viewport.Viewport.Width);
            viewport.Offset = new Vector(viewport.Extent.Width, viewport.Extent.Height);
            Assert.True(viewport.Offset.X > 0);
            WorkflowPlacementInteractions.Fit(editor, window);
            WorkflowPlacementInteractions.AssertContentFits(editor);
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
}
