using System.Collections.Immutable;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowTimeoutInteractions
{
    [AvaloniaTheory]
    [InlineData(WorkflowNodeKind.SingleApproval)]
    [InlineData(WorkflowNodeKind.Countersign)]
    public void SelectingATimeoutDestinationPublishesItsOwnStableEdge(WorkflowNodeKind kind)
    {
        var definition = CreateTemplate(kind);
        var editor = new AlderWorkflowEditor { Workflow = definition, RoleItems = new[] { new WorkflowAssigneeOption("lead", "Lead") } };
        var window = new AlderTestWindow { Width = 1220, Height = 780, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump();
            Assert.Empty(editor.ValidateWorkflow());
            Assert.False(TimeoutPickerVisible());
            ChangePolicy("转到指定节点");
            Assert.Single(editor.ValidateWorkflow(), text => text.Contains("超时") && text.Contains("缺少"));
            var target = Field<AlderSelect>("超时目标节点");
            var approval = definition.Nodes[1];
            var review = definition.Nodes[2];
            Assert.DoesNotContain(target.Items.Cast<object>(), item => target.TextSelector!(item) == approval.Name);
            Assert.DoesNotContain(target.Items.Cast<object>(), item => target.TextSelector!(item) == definition.Nodes[0].Name);
            target.SelectedItem = Assert.Single(target.Items.Cast<object>(), item => target.TextSelector!(item) == review.Name);
            Pump();
            Assert.Empty(editor.ValidateWorkflow());

            var snapshot = AlderWorkflowDefinition.FromJson(editor.GetWorkflow().ToJson());
            var timeout = Assert.Single(snapshot.Edges, edge => edge.Route == WorkflowRoute.Timeout);
            Assert.Equal((approval.Id, "timeout", review.Id), (timeout.From, timeout.Code, timeout.To));
            Assert.Equal(WorkflowTimeoutAction.RouteToNode, snapshot.Nodes[1].Deadline!.Action);
            Assert.Contains(snapshot.Edges, edge => edge.Route == WorkflowRoute.Approve && edge.To == review.Id);
            Assert.Contains(snapshot.Edges, edge => edge.Route == WorkflowRoute.Reject && edge.To == definition.Nodes[3].Id);

            editor.Workflow = snapshot;
            Pump();
            Assert.Equal(review.Name, Field<AlderSelect>("超时目标节点").SelectionText);
            ChangePolicy("结束流程");
            Assert.False(TimeoutPickerVisible());
            Assert.Empty(editor.ValidateWorkflow());
            ChangePolicy("转到指定节点");
            Assert.Equal(review.Name, Field<AlderSelect>("超时目标节点").SelectionText);
            var toggle = editor.GetVisualDescendants().OfType<AlderSwitch>().Single(control => AutomationProperties.GetName(control) == "启用审批时限");
            toggle.IsChecked = false;
            Pump();
            Assert.False(TimeoutPickerVisible());
            Assert.False(editor.GetWorkflow().Nodes[1].Deadline!.Enabled);
            Assert.Equal(timeout.Code, Assert.Single(editor.GetWorkflow().Edges, edge => edge.Route == WorkflowRoute.Timeout).Code);

            editor.Workflow = snapshot;
            editor.ShowApprovalDeadlines = false;
            Pump();
            Assert.False(TimeoutPickerVisible());
            Assert.Empty(editor.ValidateWorkflow());
            Assert.Equal(timeout.To, Assert.Single(editor.GetWorkflow().Edges, edge => edge.Route == WorkflowRoute.Timeout).To);
        }
        finally { window.Close(); }

        void ChangePolicy(string name)
        {
            var action = Field<AlderSelect>("超时处理");
            action.SelectedItem = Assert.Single(action.Items.Cast<object>(), item => Equals(item, name));
            Pump();
        }
        T Field<T>(string name) where T : Control => editor.GetVisualDescendants().OfType<T>()
            .Single(control => AutomationProperties.GetName(control) == name);
        bool TimeoutPickerVisible() => editor.GetVisualDescendants().OfType<AlderSelect>()
            .Any(control => control.IsEffectivelyVisible && AutomationProperties.GetName(control) == "超时目标节点");
        void Pump()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }
    }

    [Fact]
    public void ReusingTheRejectionEndForReturnRemainsIndependentOfTheTimeoutEdge()
    {
        var definition = CreateTemplate(WorkflowNodeKind.SingleApproval);
        var graph = WorkflowPersistence.Restore(definition);
        var approval = graph.Nodes[1];
        var reject = approval.Output(WorkflowRoute.Reject)!;
        approval.TimeoutAction = WorkflowTimeoutAction.Return;
        approval.Outputs.Remove(reject);
        var standaloneTimeout = approval.EnsureOutput(WorkflowRoute.Timeout);
        standaloneTimeout.To = graph.Nodes[2].Id;
        var sources = new WorkflowAssigneeSources([new("lead", "Lead")], []);
        var fields = new Dictionary<string, WorkflowConditionOption>();
        Assert.Contains(graph.Validate(sources, fields, showReject: false), issue => issue.Contains("超时结束"));
        Assert.Empty(graph.Validate(sources, fields, showReject: false, showDeadline: false));
        approval.Outputs.Add(reject);
        Assert.Empty(graph.Validate(sources, fields, showReject: false));
        reject.To = graph.Nodes[2].Id;
        Assert.Contains(graph.Validate(sources, fields, showReject: false), issue => issue.Contains("必须指向结束节点"));
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void EndingOnTimeoutConnectsToTheOnlyEndWithoutADestinationPicker(bool showReject)
    {
        var definition = CreateTemplate(WorkflowNodeKind.SingleApproval);
        var editor = new AlderWorkflowEditor
        {
            Workflow = definition with { Edges = definition.Edges.RemoveAt(2) },
            ShowRejectRoutes = showReject, RoleItems = new[] { new WorkflowAssigneeOption("lead", "Lead") }
        };
        var window = new AlderTestWindow { Width = 1200, Height = 740, Content = editor };
        window.Show();
        try
        {
            window.UpdateLayout();
            var strategy = editor.GetVisualDescendants().OfType<AlderSelect>().Single(picker => AutomationProperties.GetName(picker) == "超时处理");
            strategy.SelectedItem = "结束流程";
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Assert.DoesNotContain(editor.GetVisualDescendants().OfType<AlderSelect>(), picker =>
                AutomationProperties.GetName(picker) is "超时结束节点" or "拒绝");
            var draft = editor.GetWorkflow();
            var end = draft.Nodes[3];
            Assert.Contains(editor.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == end.Name && text.IsEffectivelyVisible);
            var edge = Assert.Single(draft.Edges, edge => edge.Route == WorkflowRoute.Reject);
            Assert.Equal((draft.Nodes[1].Id, end.Id), (edge.From, edge.To));
            Assert.DoesNotContain(draft.Edges, edge => edge.Route == WorkflowRoute.Timeout);
            var canvas = editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(control => control.Name == "WorkflowCanvas");
            var path = Assert.Single(canvas.GetCheckPaths(), path => path.Output.Route == WorkflowRoute.Reject);
            Assert.Equal(end.Id, path.Target.Id);
            Assert.NotNull(path.Route);
            Assert.Equal(edge, Assert.Single(AlderWorkflowDefinition.FromJson(draft.ToJson()).Edges, item => item.Route == WorkflowRoute.Reject));
            Assert.Empty(editor.ValidateWorkflow());
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void AddingAnEndCompletesAPendingTimeoutAndDisablesDuplicateTerminals()
    {
        var template = CreateTemplate(WorkflowNodeKind.SingleApproval);
        var approval = template.Nodes[1];
        var oldEnd = template.Nodes[3].Id;
        var editor = new AlderWorkflowEditor
        {
            Workflow = template with
            {
                Nodes = [template.Nodes[0], approval with { Deadline = approval.Deadline! with { Action = WorkflowTimeoutAction.Return } }, template.Nodes[2]],
                Edges = template.Edges.Select(edge => edge.To == oldEnd ? edge with { To = Guid.Empty } : edge).ToImmutableArray()
            },
            ShowRejectRoutes = false,
            RoleItems = new[] { new WorkflowAssigneeOption("lead", "Lead") }
        };
        var window = new AlderTestWindow { Width = 1344, Height = 800, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            window.UpdateLayout();
            Assert.Contains(editor.ValidateWorkflow(), issue => issue.Contains("请添加结束节点"));
            Assert.Contains(editor.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == "请添加结束节点" && text.IsEffectivelyVisible);
            Assert.False(Button("添加开始节点").IsEnabled);
            Assert.True(Button("添加结束节点").IsEnabled);

            WorkflowPlacementInteractions.Place(editor, window, "添加结束节点", new Point(400, 410));
            var draft = editor.GetWorkflow();
            var end = Assert.Single(draft.Nodes, node => node.Kind == WorkflowNodeKind.End);
            var timeout = Assert.Single(draft.Edges, edge => edge.Route == WorkflowRoute.Reject);
            Assert.Equal((approval.Id, "reject", end.Id), (timeout.From, timeout.Code, timeout.To));
            Assert.False(Button("添加结束节点").IsEnabled);
            WorkflowPlacementInteractions.Place(editor, window, "添加结束节点", new Point(602, 410));
            Assert.Single(editor.GetWorkflow().Nodes, node => node.Kind == WorkflowNodeKind.End);
        }
        finally { window.Close(); }

        AlderButton Button(string name) => editor.GetVisualDescendants().OfType<AlderButton>()
            .Single(button => AutomationProperties.GetName(button) == name);
    }

    [Fact]
    public void LoadingAPreconfiguredReturnPolicyRestoresItsMissingEndLink()
    {
        var template = CreateTemplate(WorkflowNodeKind.Countersign);
        var approval = template.Nodes[1];
        var imported = AlderWorkflowDefinition.FromJson((template with
        {
            Nodes = template.Nodes.SetItem(1, approval with { Deadline = approval.Deadline! with { Action = WorkflowTimeoutAction.Return } }),
            Edges = template.Edges.RemoveAt(2)
        }).ToJson());

        var reject = Assert.Single(imported.Edges, edge => edge.Route == WorkflowRoute.Reject);
        Assert.Equal((approval.Id, template.Nodes[3].Id), (reject.From, reject.To));
    }

    [Fact]
    public void OnlyAnActiveTimeoutPolicyRequiresASingleValidDestination()
    {
        var template = CreateTemplate(WorkflowNodeKind.SingleApproval);
        var approval = template.Nodes[1];
        var target = template.Nodes[2].Id;
        var bad = new AlderWorkflowEdge(approval.Id, WorkflowRoute.Timeout, Guid.NewGuid()) { Code = "late" };
        var other = new AlderWorkflowEdge(approval.Id, WorkflowRoute.Timeout, target) { Code = "defer" };
        var definition = template with { Edges = template.Edges.Add(bad).Add(other) };
        var graph = WorkflowPersistence.Restore(AlderWorkflowDefinition.FromJson(definition.ToJson()));
        var node = graph.Nodes[1];
        var sources = new WorkflowAssigneeSources([new("lead", "Lead")], []);
        var fields = new Dictionary<string, WorkflowConditionOption>();
        Assert.Empty(graph.Validate(sources, fields));
        node.TimeoutAction = WorkflowTimeoutAction.RouteToNode;
        var issues = graph.Validate(sources, fields);
        Assert.Contains(issues, text => text.Contains("超时") && text.Contains("重复"));
        Assert.Contains(issues, text => text.Contains("目标节点不存在"));
        Assert.Empty(graph.Validate(sources, fields, showDeadline: false));
        node.HasDeadline = false;
        Assert.Empty(graph.Validate(sources, fields));
    }

    [Fact]
    public void TimeoutCanLeadToItsOwnSubgraphAndDoesNotCollideWithAnExistingOutputCode()
    {
        var original = CreateTemplate(WorkflowNodeKind.SingleApproval);
        var approval = original.Nodes[1];
        var copy = original.Nodes[2];
        var end = original.Nodes[3];
        var definition = original with
        {
            Edges = original.Edges.Select(edge => edge.Route == WorkflowRoute.Approve ? edge with { Code = "timeout", To = end.Id } : edge)
                .ToImmutableArray()
        };
        var graph = WorkflowPersistence.Restore(definition);
        var node = graph.Nodes[1];
        node.TimeoutAction = WorkflowTimeoutAction.RouteToNode;
        var timeout = node.EnsureOutput(WorkflowRoute.Timeout);
        timeout.To = copy.Id;
        Assert.NotEqual("timeout", timeout.Code);
        Assert.Same(timeout, node.EnsureOutput(WorkflowRoute.Timeout));
        var sources = new WorkflowAssigneeSources([new("lead", "Lead")], []);
        var fields = new Dictionary<string, WorkflowConditionOption>();
        Assert.Empty(graph.Validate(sources, fields));
        Assert.Empty(graph.Validate(sources, fields, showDeadline: false));
        node.TimeoutAction = WorkflowTimeoutAction.Remind;
        Assert.Contains(graph.Validate(sources, fields), issue => issue.Contains(copy.Name) && issue.Contains("尚未接入"));
    }

    private static AlderWorkflowDefinition CreateTemplate(WorkflowNodeKind kind)
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Start", 40, 20);
        var lead = new AlderWorkflowAssignee(WorkflowAssigneeKind.Role, "lead", "Lead");
        var approval = new AlderWorkflowNode(Guid.NewGuid(), kind, "Approve", 40, 140,
            Assignee: kind == WorkflowNodeKind.SingleApproval ? lead : null,
            Signers: kind == WorkflowNodeKind.Countersign ? [lead] : default,
            Deadline: new(true, 12, WorkflowTimeoutAction.Remind));
        var copy = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Copy, "Notify", 180, 260,
            CopyRecipients: [lead], CopyRecipientKind: WorkflowAssigneeKind.Role);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "End", 40, 400);
        return new(Guid.NewGuid(), "Deadline", [start, approval, copy, end],
            [new(start.Id, WorkflowRoute.Next, approval.Id), new(approval.Id, WorkflowRoute.Approve, copy.Id),
             new(approval.Id, WorkflowRoute.Reject, end.Id), new(copy.Id, WorkflowRoute.Next, end.Id)]);
    }
}
