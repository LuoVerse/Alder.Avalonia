using System.Diagnostics;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderWorkflowEditor
{
    private readonly AlderChip checkNotice = new()
    {
        Name = "WorkflowCheckNotice", Size = AlderSize.Small, Variant = ChipVariant.Soft, IsVisible = false,
        HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom,
        Content = new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis }
    };
    private DispatcherTimer? checkTimer;
    private bool? checkPassed;

    private sealed record CheckStage(WorkflowNode[] Nodes, WorkflowCanvas.CheckPath[] Paths, double Duration);

    private IReadOnlyList<WorkflowValidationIssue> ReadTemplateIssues() => workflow.FindIssues(
        attached && !catalogRefreshQueued ? sources : ReadAssigneeSources(observeLabels: false),
        attached && !catalogRefreshQueued ? conditions : ReadConditionCatalog(), ShowRejectRoutes, ShowApprovalDeadlines,
        ShowAdvancedBranchConfiguration, AllowedTimeoutActions, RestrictTimeoutTargetsToApprovals);

    private bool FocusUnconnectedEmptyNode()
    {
        if (workflow.FindUnconnectedEmptyNode() is not { } node) return false;
        ResetTemplateCheck();
        CompleteTemplateCheck(new(node, $"「{node.Name}」尚未接入流程。"));
        return true;
    }

    private void RunTemplateCheck()
    {
        if (!checkNotice.IsAttachedToVisualTree() || FocusUnconnectedEmptyNode()) return;
        ResetTemplateCheck();
        if (singlePane && compactPane != WorkspacePane.Canvas)
        {
            ShowCompactPane(WorkspacePane.Canvas);
            UpdateLayout();
        }
        var issues = ReadTemplateIssues();
        var stages = PlanTemplateCheck(issues, out var failure);
        if (stages.Count == 0)
        {
            CompleteTemplateCheck(failure);
            return;
        }

        bool preparingViewport = PrepareCheckViewport();
        int index = 0;
        double stageStart = 0;
        long started = Stopwatch.GetTimestamp();
        var timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) };
        timer.Tick += (_, _) => Render(Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        checkTimer = timer;
        Render(0);
        if (checkTimer == timer) timer.Start();

        void Render(double elapsed)
        {
            if (checkTimer != timer) return;
            if (preparingViewport)
            {
                stageStart = elapsed;
                if (cancelCanvasFocus is not null) return;
                preparingViewport = false;
            }
            bool reduced = AlderMotion.GetReduced(this);
            while (index < stages.Count && (reduced || elapsed - stageStart >= stages[index].Duration))
            {
                var completed = stages[index++];
                canvas.MarkCheckStageComplete(completed.Nodes, completed.Paths);
                stageStart = elapsed;
            }
            if (index == stages.Count)
            {
                CompleteTemplateCheck(failure);
                return;
            }
            var stage = stages[index];
            canvas.ShowCheckFrame(new(stage.Nodes, stage.Paths, (elapsed - stageStart) / stage.Duration));
        }
    }

    private List<CheckStage> PlanTemplateCheck(IReadOnlyList<WorkflowValidationIssue> issues, out WorkflowValidationIssue? failure)
    {
        List<CheckStage> stages = [];
        failure = issues.FirstOrDefault();
        if (workflow.StartNode is not { } start) return stages;

        var byNode = issues.ToLookup(issue => issue.Node);
        var paths = canvas.GetCheckPaths().ToLookup(path => path.Source);
        HashSet<WorkflowNode> visited = [start];
        WorkflowNode[] frontier = [start];
        while (frontier.Length != 0)
        {
            // Each incoming path is drawn. Once paths merge, the shared node and its outputs are checked once.
            if (frontier.SelectMany(node => byNode[node]).FirstOrDefault() is { } issue)
            {
                failure = issue;
                var arrived = frontier.Where(node => !byNode[node].Any()).ToArray();
                if (arrived.Length != 0) stages.Add(new(arrived, [], 0));
                break;
            }
            stages.Add(new(frontier, [], 360));
            var links = frontier.SelectMany(node => paths[node]).ToArray();
            if (links.Length == 0) break;
            stages.Add(new([], links, Math.Clamp(links.Max(link => link.Length) * 3.15, 460, 1450)));
            frontier = links.Select(link => link.Target).Where(visited.Add).ToArray();
        }
        return stages;
    }

    private void ResetTemplateCheck()
    {
        if (checkTimer is null && checkPassed is null) return;
        checkTimer?.Stop();
        checkTimer = null;
        checkNotice.IsVisible = false;
        checkPassed = null;
        canvas.ClearCheckHighlights();
    }

    private void CompleteTemplateCheck(WorkflowValidationIssue? failure)
    {
        checkTimer?.Stop();
        checkTimer = null;
        checkPassed = failure is null;
        canvas.ShowCheckFrame(failure?.Node is { } failed ? new([], [], 0, failed) : null);
        if (failure?.Node is { } node)
        {
            if (!ReferenceEquals(selected, node)) SelectNode(node);
            openInspectorForFailure?.Invoke(node);
        }
        string message = failure?.Message ?? "工作流校验通过";
        ((TextBlock)checkNotice.Content!).Text = message;
        checkNotice.Color = failure is null ? AlderStatusColor.Success : AlderStatusColor.Danger;
        checkNotice[!AlderChip.IconProperty] = new DynamicResourceExtension(failure is null ? "AlderIconCheckCircle" : "AlderIconWarning");
        AutomationProperties.SetName(checkNotice, message);
        AlderToolTip.SetTip(checkNotice, message);
        checkNotice.IsVisible = true;
    }
}
