using System.Diagnostics;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowCheckInteractions
{
    [AvaloniaTheory]
    [InlineData("pan", false)]
    [InlineData("zoom", false)]
    [InlineData("wide", false)]
    [InlineData("zoom", true)]
    public async Task WorkflowCheckFramesTheEntryBeforePlayback(string scenario, bool reducedMotion)
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 80, 190);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Finish", scenario == "wide" ? 3900 : 570, 320);
        var editor = new AlderWorkflowEditor { Workflow = new(Guid.NewGuid(), "Review", [start, end], [new(start.Id, WorkflowRoute.Next, end.Id)]) };
        var window = new AlderTestWindow { Width = 1344, Height = 780, Content = editor };
        AlderMotion.SetReduced(window, reducedMotion);
        window.Show();
        try
        {
            Pump();
            var canvas = editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(control => control.Name == "WorkflowCanvas");
            var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(scroll => scroll.Name == "GraphViewport");
            var library = editor.GetVisualDescendants().OfType<AlderCard>().Single(card => card.Name == "NodeLibraryCard");
            var card = WorkflowLayoutInteractions.CanvasNode(editor, start.Name);
            var blank = viewport.TranslatePoint(new Point(viewport.Bounds.Width * .60, viewport.Bounds.Height * .12), window)!.Value;
            if (scenario == "pan")
            {
                for (int i = 0; i < 4; i++)
                {
                    window.MouseMove(blank);
                    window.MouseDown(blank, MouseButton.Left);
                    window.MouseMove(blank + new Vector(260, 175));
                    window.MouseUp(blank + new Vector(260, 175), MouseButton.Left);
                    Pump();
                }
            }
            else if (scenario == "zoom")
            {
                window.MouseWheel(blank, new Vector(0, -20), RawInputModifiers.Control);
                Pump();
            }

            var before = ScreenBounds();
            var check = editor.GetVisualDescendants().OfType<AlderButton>().Single(button => AutomationProperties.GetName(button) == "校验工作流");
            List<Rect> intermediate = [];
            if (!reducedMotion)
                check.Click += (_, _) =>
                {
                    var first = ScreenBounds();
                    Assert.InRange(((Vector)(first.Center - before.Center)).Length, 0, 2);
                    Assert.InRange(Math.Abs(first.Width - before.Width), 0, 2);
                    Assert.Null(canvas.CurrentCheckFrame);
                    window.RequestAnimationFrame(SampleMovement);
                };
            var click = check.TranslatePoint(new Rect(check.Bounds.Size).Center, window)!.Value;
            window.MouseDown(click, MouseButton.Left);
            window.MouseUp(click, MouseButton.Left);
            Pump();
            var elapsed = Stopwatch.StartNew();
            while (canvas.CurrentCheckFrame is null && canvas.CheckedNodes.Count == 0 && elapsed.Elapsed < TimeSpan.FromSeconds(2))
            {
                await Task.Delay(16);
                Pump();
            }
            var after = ScreenBounds();
            var available = new Rect(library.Bounds.Right + library.Margin.Right, 0,
                viewport.Bounds.Width - library.Bounds.Right - library.Margin.Right, viewport.Bounds.Height);
            Assert.True(available.Contains(after), $"Entry {after} is outside {available}.");
            Assert.True(after.Width >= WorkflowCanvas.NodeWidth * .59);
            if (reducedMotion) Assert.Contains(canvas.CheckedNodes, node => node.Id == start.Id);
            else Assert.Equal(start.Id, Assert.Single(canvas.CurrentCheckFrame!.Nodes).Id);

            if (!reducedMotion && scenario == "pan")
                Assert.Contains(intermediate, frame => ((Vector)(frame.Center - before.Center)).Length > 8 &&
                    ((Vector)(frame.Center - after.Center)).Length > 8);
            else if (!reducedMotion)
                Assert.Contains(intermediate, frame => frame.Width > before.Width + 2 && frame.Width < after.Width - 2);

            Rect ScreenBounds() => new(card.TranslatePoint(default, viewport)!.Value,
                card.TranslatePoint(new Rect(card.Bounds.Size).BottomRight, viewport)!.Value);

            void SampleMovement(TimeSpan _)
            {
                if (!editor.IsAttachedToVisualTree() || canvas.CurrentCheckFrame is not null || canvas.CheckedNodes.Count != 0) return;
                intermediate.Add(ScreenBounds());
                window.RequestAnimationFrame(SampleMovement);
            }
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
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task WorkflowCheckFollowsBranchesAndCentersTheInvalidNode(bool invalid, bool collapseInspector)
    {
        var recipient = new AlderWorkflowAssignee(WorkflowAssigneeKind.Person, "lee", "Lee");
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Submit", 20, 240);
        var branch = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, "Split", 235, 240);
        var upper = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Copy, "Notify finance", 465, 125, CopyRecipients: [recipient]);
        var lower = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Copy, "Notify applicant", invalid ? 780 : 465, 350,
            CopyRecipients: invalid ? [] : [recipient]);
        var finish = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Finish", 695, 240);
        var template = new AlderWorkflowDefinition(Guid.NewGuid(), "Expense approval", [start, branch, upper, lower, finish],
        [
            new(start.Id, WorkflowRoute.Next, branch.Id),
            new(branch.Id, WorkflowRoute.Match, upper.Id)
                { Code = "large", Name = "Large", Conditions = [new(WorkflowConditionOperator.Greater, "amount", WorkflowConditionValueKind.Number, "10")] },
            new(branch.Id, WorkflowRoute.Match, upper.Id)
                { Code = "larger", Name = "Larger", Conditions = [new(WorkflowConditionOperator.Greater, "amount", WorkflowConditionValueKind.Number, "20")] },
            new(branch.Id, WorkflowRoute.Otherwise, lower.Id),
            new(upper.Id, WorkflowRoute.Next, finish.Id),
            new(lower.Id, WorkflowRoute.Next, finish.Id)
        ]);
        var editor = new AlderWorkflowEditor
        {
            Workflow = template,
            UserItems = new[] { new WorkflowAssigneeOption("lee", "Lee") },
            ConditionalTypes = new[] { new WorkflowConditionOption("amount", "Amount", WorkflowConditionValueKind.Number) }
        };
        var window = new AlderTestWindow { Width = 1344, Height = 780, Content = editor };
        window.Show();
        try
        {
            Pump();
            var inspector = editor.GetVisualDescendants().OfType<AlderCard>().Single(card => card.Name == "WorkflowInspector");
            if (collapseInspector)
            {
                Click("关闭节点属性");
                await WaitUntil(() => !inspector.IsEffectivelyVisible);
            }
            string original = editor.GetWorkflow().ToJson();
            var canvas = editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(control => control.Name == "WorkflowCanvas");
            var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(scroll => scroll.Name == "GraphViewport");
            var library = editor.GetVisualDescendants().OfType<AlderCard>().Single(card => card.Name == "NodeLibraryCard");
            var notice = editor.GetVisualDescendants().OfType<AlderChip>().Single(chip => chip.Name == "WorkflowCheckNotice");
            Click("校验工作流");
            Assert.Equal(start.Id, Assert.Single(canvas.CurrentCheckFrame!.Nodes).Id);
            Assert.False(notice.IsEffectivelyVisible);

            bool split = false;
            bool reachedEnd = false;
            bool traversedMerge = false;
            var elapsed = Stopwatch.StartNew();
            var beforeFocus = FailedPosition();
            while (!notice.IsEffectivelyVisible && elapsed.Elapsed < TimeSpan.FromSeconds(10))
            {
                beforeFocus = FailedPosition();
                if (canvas.CurrentCheckFrame is { } frame)
                {
                    if (frame.Paths.Length == 3 && frame.Progress > .1 && frame.Progress < .9)
                    {
                        Assert.All(frame.Paths, path => Assert.Equal(branch.Id, path.Source.Id));
                        Assert.Equal(2, frame.Paths.Count(path => path.Target.Id == upper.Id));
                        Assert.Contains(frame.Paths, path => path.Target.Id == lower.Id);
                        Assert.Contains(canvas.CheckedNodes, node => node.Id == start.Id);
                        Assert.Contains(canvas.CheckedNodes, node => node.Id == branch.Id);
                        Assert.Single(canvas.CheckedOutputs);
                        split = true;
                    }
                    traversedMerge |= frame.Paths.Any(path => path.Target.Id == finish.Id);
                    reachedEnd |= frame.Nodes.Any(node => node.Id == finish.Id);
                }
                await Task.Delay(16);
                Pump();
            }

            Assert.True(split);
            Assert.Equal(!invalid, traversedMerge);
            Assert.Equal(!invalid, reachedEnd);
            Assert.True(notice.IsEffectivelyVisible);
            Assert.Equal(AlderSize.Small, notice.Size);
            var label = AutomationProperties.GetName(notice);
            if (invalid)
            {
                Assert.Equal(lower.Id, canvas.CurrentCheckFrame?.FailedNode?.Id);
                Assert.Contains(lower.Name, label);
                Assert.Equal(AlderStatusColor.Danger, notice.Color);
                Assert.Equal(4, canvas.CheckedOutputs.Count);
                Assert.Contains(canvas.CheckedNodes, node => node.Id == upper.Id);
                var intermediatePositions = new List<Point>();
                await WaitUntil(() =>
                {
                    var position = FailedPosition();
                    intermediatePositions.Add(position);
                    double centerX = (library.Bounds.Right + library.Margin.Right + viewport.Bounds.Width) / 2;
                    var center = new Point(centerX, viewport.Bounds.Height / 2);
                    return ((Vector)(position - center)).Length < 1.5;
                });
                var afterFocus = FailedPosition();
                Assert.True(((Vector)(beforeFocus - afterFocus)).Length > 30);
                Assert.Contains(intermediatePositions, position => ((Vector)(position - beforeFocus)).Length > 8 && ((Vector)(position - afterFocus)).Length > 8);
                await WaitUntil(() => inspector.IsEffectivelyVisible && inspector.IsHitTestVisible);
                var name = inspector.GetVisualDescendants().OfType<AlderInput>()
                    .Single(input => AutomationProperties.GetName(input) == "节点名称");
                Assert.Equal(lower.Name, name.Text);
            }
            else
            {
                Assert.Null(canvas.CurrentCheckFrame);
                Assert.Contains("工作流校验通过", label);
                Assert.Equal(5, canvas.CheckedNodes.Count);
                Assert.Equal(6, canvas.CheckedOutputs.Count);
            }
            Assert.Equal(original, editor.GetWorkflow().ToJson());
            Click("校验工作流");
            Assert.Empty(canvas.CheckedNodes);
            Assert.Empty(canvas.CheckedOutputs);
        }
        finally { window.Close(); }

        Point FailedPosition()
        {
            var card = WorkflowLayoutInteractions.CanvasNode(editor, lower.Name);
            var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(scroll => scroll.Name == "GraphViewport");
            return card.TranslatePoint(new Rect(card.Bounds.Size).Center, viewport)!.Value;
        }

        void Click(string name)
        {
            var button = editor.GetVisualDescendants().OfType<AlderButton>()
                .Single(item => AutomationProperties.GetName(item) == name);
            var point = button.TranslatePoint(new Rect(button.Bounds.Size).Center, window)!.Value;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump();
        }

        async Task WaitUntil(Func<bool> condition)
        {
            var elapsed = Stopwatch.StartNew();
            while (!condition() && elapsed.Elapsed < TimeSpan.FromSeconds(2))
            {
                await Task.Delay(16);
                Pump();
            }
            Assert.True(condition());
        }

        void Pump()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }
    }
}
