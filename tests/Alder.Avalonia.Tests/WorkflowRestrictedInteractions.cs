using System.Collections.Immutable;
using System.Diagnostics;
using System.Text.Json;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Gallery.ViewModels;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowRestrictedInteractions
{
    [AvaloniaTheory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void EditedLeaveDaysSurviveAnImmediateSaveOrExport(bool export, bool keepFocus)
    {
        var template = Template();
        var duration = template.Nodes[2];
        var longLeave = template.Edges.Single(edge => edge.Code == "long-leave");
        // Start with the same partially configured comparison as a previously exported draft.
        template = template with
        {
            Edges = template.Edges.Replace(longLeave, longLeave with
            {
                Conditions = [new(WorkflowConditionOperator.Equal, "leaveDays", WorkflowConditionValueKind.Number, "")]
            })
        };
        using var host = new EditorHost(template);
        host.Select(duration);
        host.ChooseWithKeyboard(host.Field<AlderSelect>("条件类型"), PhysicalKey.Home);
        host.ChooseWithKeyboard(host.Field<AlderSelect>("条件类型"), PhysicalKey.End);
        host.ChooseWithKeyboard(host.Field<AlderSelect>("比较关系"), PhysicalKey.Home);
        var value = host.Field<AlderInput>("对比数值");
        Assert.True(value.Focus());
        string command = export ? "导出" : "保存";
        if (keepFocus) host.Field<AlderButton>(command).Focusable = false;
        host.Window.KeyTextInput("7");
        host.PressButton(command);
        if (keepFocus) Assert.True(value.IsFocused);

        string json;
        if (export) json = Assert.IsType<string>(host.ExportedJson);
        else
        {
            var snapshot = Assert.IsType<AlderWorkflowDefinition>(host.Saved);
            var savedRule = Assert.Single(snapshot.Edges.Single(edge => edge.Code == "long-leave").Conditions);
            Assert.Equal((WorkflowConditionOperator.Greater, "7"), (savedRule.Operator, savedRule.Value));
            json = snapshot.ToJson();
        }

        using var document = JsonDocument.Parse(json);
        var condition = document.RootElement.GetProperty("edges").EnumerateArray()
            .Single(edge => edge.GetProperty("code").GetString() == "long-leave").GetProperty("conditions")[0];
        Assert.Equal("Greater", condition.GetProperty("operator").GetString());
        Assert.Equal("leaveDays", condition.GetProperty("fieldKey").GetString());
        Assert.Equal("Number", condition.GetProperty("valueKind").GetString());
        Assert.Equal(JsonValueKind.Number, condition.GetProperty("value").ValueKind);
        Assert.Equal(7, condition.GetProperty("value").GetInt32());

        var restored = host.Reload(json);
        host.Select(duration);
        Assert.Equal("大于（>）", host.Field<AlderSelect>("比较关系").SelectionText);
        Assert.Equal("7", host.Field<AlderInput>("对比数值").Text);
        var rule = Assert.Single(restored.Edges.Single(edge => edge.Code == "long-leave").Conditions);
        foreach (var (days, expected) in new[] { ("6.5", false), ("7", false), ("7.5", true) })
        {
            Assert.True(rule.TryMatch(days, out bool matches));
            Assert.Equal(expected, matches);
        }
    }

    [AvaloniaTheory]
    [InlineData(WorkflowAssigneeKind.Person, "抄送人员", "person.shen", "WorkflowExampleShen")]
    [InlineData(WorkflowAssigneeKind.Role, "抄送角色", "role.hr", "WorkflowExampleHrRole")]
    public void GalleryCopyReferencesAndApprovalPathsSurviveSaveAndReload(
        WorkflowAssigneeKind kind, string field, string id, string displayName)
    {
        var template = Template();
        var manager = template.Nodes.Single(node => node.Deadline?.Action == WorkflowTimeoutAction.AutoApprove);
        var hr = template.Nodes.Single(node => node.Kind == WorkflowNodeKind.Countersign);
        var backup = template.Nodes.Single(node => node.Deadline?.Action == WorkflowTimeoutAction.Wait);
        var copy = template.Nodes.Single(node => node.Kind == WorkflowNodeKind.Copy);
        var end = template.Nodes.Single(node => node.Kind == WorkflowNodeKind.End);
        using var host = new EditorHost(template);
        host.Select(copy);
        var directory = host.Field<AlderRadioGroup>("抄送对象类型");
        host.PressControl(directory.Children.OfType<AlderRadioButton>().Single(
            button => Equals(button.Content, kind == WorkflowAssigneeKind.Person ? "指定人员" : "指定角色")));
        var picker = host.Field<AlderAutocomplete>(field);
        picker.SelectedItems = new List<object?> { picker.Items.Cast<object>().Single(item => picker.TextSelector!(item) == displayName) };
        host.Pump();
        Assert.Empty(host.Editor.ValidateWorkflow());
        var restored = host.SaveAndReload();

        Assert.Equal(template.Nodes.Select(node => node.Id), restored.Nodes.Select(node => node.Id));
        Assert.Equal(template.Edges.Select(edge => (edge.From, edge.Code, edge.Route, edge.To)),
            restored.Edges.Select(edge => (edge.From, edge.Code, edge.Route, edge.To)));
        Assert.Equal((hr.Id, WorkflowRoute.Timeout, "timeout-review"), restored.Edges.Where(edge => edge.To == backup.Id)
            .Select(edge => (edge.From, edge.Route, edge.Code)).Single());
        Assert.Equal(new[] { manager.Id, hr.Id, backup.Id }, restored.Edges.Where(edge => edge.To == copy.Id && edge.Route == WorkflowRoute.Approve)
            .Select(edge => edge.From));
        Assert.Contains(restored.Edges, edge => edge.From == copy.Id && edge.Route == WorkflowRoute.Next && edge.To == end.Id);
        var nodes = restored.Nodes.ToDictionary(node => node.Id);
        CheckDeadline(manager, 24, WorkflowTimeoutAction.AutoApprove);
        CheckDeadline(hr, 48, WorkflowTimeoutAction.RouteToNode);
        CheckDeadline(backup, 24, WorkflowTimeoutAction.Wait);
        Assert.Equal(hr.Signers.Single(), nodes[hr.Id].Signers.Single());
        Assert.Equal(kind, nodes[copy.Id].CopyRecipientKind);
        Assert.Equal(new AlderWorkflowAssignee(kind, id, displayName), Assert.Single(nodes[copy.Id].CopyRecipients));

        host.Select(copy);
        picker = host.Field<AlderAutocomplete>(field);
        Assert.Equal(displayName, picker.TextSelector!(Assert.Single(picker.SelectedItems!.Cast<object>())));
        Assert.Empty(host.Editor.ValidateWorkflow());

        void CheckDeadline(AlderWorkflowNode original, int hours, WorkflowTimeoutAction action)
        {
            var node = nodes[original.Id];
            Assert.Equal((true, hours, action), (node.Deadline!.Enabled, node.Deadline.Hours, node.Deadline.Action));
            Assert.Equal(original.Assignee, node.Assignee);
        }
    }

    [AvaloniaTheory]
    [InlineData("保存")]
    [InlineData("保存配置")]
    [InlineData("导出")]
    [InlineData("校验工作流")]
    public void AllActionsLocateTheUnconnectedConditionAndDraftSavingStillWorks(string action)
    {
        using var host = new EditorHost(Template());
        WorkflowPlacementInteractions.Place(host.Editor, host.Window, "添加条件分支节点", new Point(450, 245));
        host.PressButton(action);
        var notice = host.Editor.GetVisualDescendants().OfType<AlderChip>().Single(chip => chip.Name == "WorkflowCheckNotice");
        Assert.True(notice.IsEffectivelyVisible);
        Assert.Equal(AlderStatusColor.Danger, notice.Color);
        Assert.Contains("尚未接入流程", AutomationProperties.GetName(notice));
        Assert.Null(host.ExportedJson);
        if (action is "保存" or "保存配置") Assert.NotNull(host.Saved);
        else Assert.Null(host.Saved);

        var draft = host.Saved ?? host.Editor.GetWorkflow();
        var empty = draft.Nodes.Single(node => node.Name == "新条件分支节点");
        Assert.Equal(empty.Id, host.Canvas.CurrentCheckFrame?.FailedNode?.Id);
        Assert.Equal(empty.Name, host.Field<AlderInput>("节点名称").Text);
        var edges = draft.Edges.Where(edge => edge.From == empty.Id).ToArray();
        Assert.Equal(new[] { WorkflowRoute.Match, WorkflowRoute.Otherwise }, edges.Select(edge => edge.Route));
        Assert.All(edges, edge => Assert.Equal(Guid.Empty, edge.To));
        host.Reload(draft.ToJson());
        Assert.Contains(host.Editor.ValidateWorkflow(), issue => issue.Contains(empty.Name) && issue.Contains("缺少判断条件"));
        host.Select(empty);
        host.PressButton("删除节点");
        Assert.Empty(host.Editor.ValidateWorkflow());
        host.PressButton("导出");
        Assert.NotNull(host.ExportedJson);
    }

    [AvaloniaFact]
    public async Task BlockedExportOpensTheInspectorAndMovesTheCanvasThroughIntermediatePositions()
    {
        var template = Template();
        var empty = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, "Unconnected", 340, 24);
        using var host = new EditorHost(template with { Nodes = template.Nodes.Add(empty) });
        host.PressButton("关闭节点属性");
        var viewport = host.Editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(scroll => scroll.Name == "GraphViewport");
        var library = host.Editor.GetVisualDescendants().OfType<AlderCard>().Single(card => card.Name == "NodeLibraryCard");
        var inspector = host.Editor.GetVisualDescendants().OfType<AlderCard>().Single(card => card.Name == "WorkflowInspector");
        Assert.False(inspector.IsEffectivelyVisible);
        var before = Position();
        AlderMotion.SetReduced(host.Window, false);
        host.PressButton("导出");

        var timer = Stopwatch.StartNew();
        List<Point> positions = [];
        while (timer.Elapsed < TimeSpan.FromSeconds(2))
        {
            double x = (library.Bounds.Right + library.Margin.Right + viewport.Bounds.Width) / 2;
            positions.Add(Position());
            if (inspector.IsHitTestVisible && Distance(positions[^1], new Point(x, viewport.Bounds.Height / 2)) < 1.5) break;
            await Task.Delay(16);
            host.Pump();
        }
        Assert.True(inspector.IsEffectivelyVisible && inspector.IsHitTestVisible);
        var after = Position();
        var center = new Point((library.Bounds.Right + library.Margin.Right + viewport.Bounds.Width) / 2, viewport.Bounds.Height / 2);
        Assert.InRange(Distance(after, center), 0, 1.5);
        Assert.Contains(positions, point => Distance(point, before) > 8 && Distance(point, after) > 8);
        Assert.Null(host.ExportedJson);

        Point Position()
        {
            var card = WorkflowLayoutInteractions.CanvasNode(host.Editor, empty.Name);
            return card.TranslatePoint(new Rect(card.Bounds.Size).Center, viewport)!.Value;
        }

        static double Distance(Point first, Point second) => ((Vector)(first - second)).Length;
    }

    [AvaloniaFact]
    public void GalleryLeaveConditionsAndParallelOutputsSurviveSaveAndReload()
    {
        var template = Template();
        var paid = template.Nodes[1];
        var duration = template.Nodes[2];
        var manager = template.Nodes[3];
        using var host = new EditorHost(template);
        Assert.Empty(host.Editor.ValidateWorkflow());
        host.Select(paid);
        Assert.Equal(duration.Name, host.Target("ConditionYesTarget").SelectionText);
        Assert.Equal(manager.Name, host.Target("ConditionNoTarget").SelectionText);
        host.Choose(host.Field<AlderSelect>("对比数值"), "WorkflowExampleNo");
        host.Choose(host.Field<AlderSelect>("对比数值"), "WorkflowExampleYes");
        host.Select(duration);
        Assert.False(host.HasField<AlderButton>("高级分支配置"));
        Assert.False(host.HasField<AlderButton>("添加判断条件"));
        Assert.False(host.HasField<AlderButton>("添加条件线"));
        Assert.Equal("7", host.Field<AlderInput>("对比数值").Text);
        host.Field<AlderInput>("对比数值").Text = "9";
        host.Choose(host.Target("ConditionYesTarget"), manager.Name);

        var saved = host.SaveAndReload();
        Assert.Equal(template.Nodes.Select(node => (node.Id, node.X, node.Y)), saved.Nodes.Select(node => (node.Id, node.X, node.Y)));
        Assert.Equal(template.Edges.Select(edge => (edge.From, edge.Route, edge.Code)), saved.Edges.Select(edge => (edge.From, edge.Route, edge.Code)));
        Assert.Equal(("paidLeave", WorkflowConditionOperator.Equal, "yes"),
            Comparison(saved.Edges.Single(edge => edge.From == paid.Id && edge.Route == WorkflowRoute.Match)));
        var durationEdges = saved.Edges.Where(edge => edge.From == duration.Id).ToArray();
        Assert.Equal(2, durationEdges.Length);
        Assert.All(durationEdges, edge => Assert.Equal(manager.Id, edge.To));
        Assert.Equal(("leaveDays", WorkflowConditionOperator.Greater, "9"), Comparison(durationEdges.Single(edge => edge.Route == WorkflowRoute.Match)));
        Assert.Empty(durationEdges.Single(edge => edge.Route == WorkflowRoute.Otherwise).Conditions);
        host.Select(duration);
        Assert.Equal("9", host.Field<AlderInput>("对比数值").Text);
        Assert.Equal(manager.Name, host.Target("ConditionYesTarget").SelectionText);
        Assert.Equal(manager.Name, host.Target("ConditionNoTarget").SelectionText);
        host.Choose(host.Target("ConditionYesTarget"), template.Nodes[5].Name);
        Assert.Equal(manager.Id, host.Editor.GetWorkflow().Edges.Single(edge => edge.From == duration.Id && edge.Route == WorkflowRoute.Otherwise).To);

        static (string?, WorkflowConditionOperator, string) Comparison(AlderWorkflowEdge edge)
        {
            var rule = Assert.Single(edge.Conditions);
            return (rule.FieldKey, rule.Operator, rule.Value);
        }
    }

    [AvaloniaFact]
    public void RestrictingAnExistingTemplatePreservesComplexBranchesAndLegacyPolicies()
    {
        var template = Template();
        var paid = template.Nodes[1];
        var route = template.Edges.Single(edge => edge.From == paid.Id && edge.Route == WorkflowRoute.Match);
        var review = template.Nodes[3];
        template = template with
        {
            Edges = template.Edges.Add(route with { Code = "second", Conditions = route.Conditions.Add(route.Conditions[0]) }),
            Nodes = template.Nodes.SetItem(3, review with { Deadline = review.Deadline! with { Action = WorkflowTimeoutAction.Remind } })
        };
        using var host = new EditorHost(template);
        host.Select(paid);
        Assert.Contains(host.Editor.ValidateWorkflow(), message => message.Contains(paid.Name) && message.Contains("单条件二选一"));
        Assert.False(host.HasField<AlderButton>("添加条件线"));
        Assert.False(host.HasField<AlderSelect>("条件类型"));
        Assert.Contains(host.Editor.GetVisualDescendants().OfType<TextBlock>(), text => text.Text?.Contains("请由宿主调整工作流") == true);
        host.Select(review);
        Assert.Contains(host.Editor.ValidateWorkflow(), message => message.Contains(review.Name) && message.Contains("Remind"));
        var policies = host.Field<AlderSelect>("超时处理");
        Assert.Equal(-1, policies.SelectedIndex);
        Assert.DoesNotContain("提醒并继续等待", policies.Items.Cast<string>());
        var original = host.Editor.GetWorkflow().ToJson();
        var restored = host.SaveAndReload();
        Assert.Equal(original, restored.ToJson());
        Assert.Equal(WorkflowTimeoutAction.Remind, restored.Nodes[3].Deadline!.Action);
        Assert.Equal(3, restored.Edges.Count(edge => edge.From == paid.Id));

        host.Editor.ShowAdvancedBranchConfiguration = true;
        host.Select(paid);
        Assert.True(host.HasField<AlderButton>("添加条件线"));
        host.Editor.ShowAdvancedBranchConfiguration = false;
        host.Pump();
        Assert.False(host.HasField<AlderButton>("添加条件线"));
        Assert.Equal(original, host.Editor.GetWorkflow().ToJson());
    }

    [AvaloniaTheory]
    [InlineData(3)]
    [InlineData(4)]
    public void BothApprovalTypesRoundTripEachTimeoutPolicy(int nodeIndex)
    {
        var template = Template();
        var approval = template.Nodes[nodeIndex];
        var destination = template.Nodes[nodeIndex == 3 ? 4 : 3];
        var normalDestination = template.Nodes[^1];
        using var host = new EditorHost(template);
        host.Select(approval);
        var initial = host.Field<AlderSelect>("超时处理");
        Assert.Equal(new[] { "直接同意", "继续等待", "转到另一审批节点" }, initial.Items.Cast<string>());
        host.Choose(initial, "转到另一审批节点");
        var target = host.Field<AlderSelect>("超时目标节点");
        var labels = target.Items.Cast<object>().Select(item => target.TextSelector!(item)).ToArray();
        Assert.Equal(template.Nodes.Where(node => node.Id != approval.Id &&
            node.Kind is WorkflowNodeKind.SingleApproval or WorkflowNodeKind.Countersign).Select(node => node.Name), labels);
        host.Choose(target, destination.Name);
        host.Choose(host.Field<AlderSelect>("下一步"), normalDestination.Name);
        var hours = host.Field<AlderNumberField>("处理时限（小时）");
        hours.Value = 36;
        var saved = host.SaveAndReload();
        var timeout = saved.Edges.Single(edge => edge.From == approval.Id && edge.Route == WorkflowRoute.Timeout);
        Assert.Equal(destination.Id, timeout.To);
        Assert.NotEqual(saved.Edges.Single(edge => edge.From == approval.Id && edge.Route == WorkflowRoute.Approve).To, timeout.To);
        Assert.Equal(normalDestination.Id, saved.Edges.Single(edge => edge.From == approval.Id && edge.Route == WorkflowRoute.Approve).To);
        host.Select(approval);
        Assert.Equal(destination.Name, host.Field<AlderSelect>("超时目标节点").SelectionText);
        Assert.Equal(36m, host.Field<AlderNumberField>("处理时限（小时）").Value);

        foreach (var (action, label) in new[]
        {
            (WorkflowTimeoutAction.Wait, "继续等待"), (WorkflowTimeoutAction.AutoApprove, "直接同意")
        })
        {
            host.Choose(host.Field<AlderSelect>("超时处理"), label);
            Assert.False(host.HasField<AlderSelect>("超时目标节点"));
            Assert.DoesNotContain(host.Canvas.GetCheckPaths(), path => path.Source.Id == approval.Id && path.Output.Route == WorkflowRoute.Timeout);
            saved = host.SaveAndReload();
            var restored = saved.Nodes[nodeIndex];
            Assert.Equal((true, 36, action), (restored.Deadline!.Enabled, restored.Deadline.Hours, restored.Deadline.Action));
            Assert.Equal(approval.ApprovalObject, restored.ApprovalObject);
            if (approval.Signers.IsDefaultOrEmpty) Assert.True(restored.Signers.IsDefaultOrEmpty);
            else Assert.Equal(approval.Signers.AsEnumerable(), restored.Signers.AsEnumerable());
            Assert.Equal((timeout.Code, destination.Id), saved.Edges.Where(edge => edge.From == approval.Id && edge.Route == WorkflowRoute.Timeout)
                .Select(edge => (edge.Code, edge.To)).Single());
            host.Select(approval);
            Assert.Equal(label, host.Field<AlderSelect>("超时处理").SelectionText);
        }
        host.Choose(host.Field<AlderSelect>("超时处理"), "转到另一审批节点");
        Assert.Equal(destination.Name, host.Field<AlderSelect>("超时目标节点").SelectionText);
        host.Field<AlderSwitch>("启用审批时限").IsChecked = false;
        host.Pump();
        Assert.False(host.HasField<AlderSelect>("超时目标节点"));
        Assert.DoesNotContain(host.Canvas.GetCheckPaths(), path => path.Source.Id == approval.Id && path.Output.Route == WorkflowRoute.Timeout);
    }

    [AvaloniaTheory]
    [InlineData("missing", "缺少去向")]
    [InlineData("no-output", "缺少超时去向")]
    [InlineData("unknown", "目标节点不存在")]
    [InlineData("end", "目标节点无效")]
    [InlineData("self", "目标节点无效")]
    [InlineData("cycle", "形成循环")]
    public void TemplateCheckLocatesTheApprovalWithTheInvalidTimeout(string scenario, string message)
    {
        var template = Template();
        var manager = template.Nodes[3];
        var hr = template.Nodes[4];
        var end = template.Nodes[^1];
        var target = scenario switch
        {
            "missing" => Guid.Empty,
            "unknown" => Guid.NewGuid(),
            "end" => end.Id,
            "self" => hr.Id,
            _ => manager.Id
        };
        template = template with
        {
            Edges = template.Edges.Where(edge => scenario != "no-output" || edge.Route != WorkflowRoute.Timeout)
                .Select(edge => edge.Route == WorkflowRoute.Timeout ? edge with { To = target } :
                scenario == "cycle" && edge.From == manager.Id ? edge with { To = hr.Id } : edge).ToImmutableArray()
        };
        using var host = new EditorHost(template);
        host.Click("校验工作流");
        Assert.Equal(hr.Id, host.Canvas.CurrentCheckFrame?.FailedNode?.Id);
        Assert.Equal(hr.Name, host.Field<AlderInput>("节点名称").Text);
        Assert.Contains(host.Editor.ValidateWorkflow(), issue => issue.Contains(hr.Name) && issue.Contains(message));
        if (scenario == "end")
        {
            var picker = host.Field<AlderSelect>("超时目标节点");
            Assert.Contains(end.Name, picker.PlaceholderText);
            Assert.DoesNotContain(picker.Items.Cast<object>(), item => picker.TextSelector!(item)!.Contains(end.Name));
            Assert.Equal(end.Id, host.Editor.GetWorkflow().Edges.Single(edge => edge.Route == WorkflowRoute.Timeout).To);
        }
    }

    [AvaloniaFact]
    public void NewNodesUseTheRestrictedBranchShapeAndFirstAllowedTimeoutPolicy()
    {
        using var host = new EditorHost(null);
        host.Editor.AllowedTimeoutActions = [WorkflowTimeoutAction.Wait, WorkflowTimeoutAction.AutoApprove];
        WorkflowPlacementInteractions.Place(host.Editor, host.Window, "添加条件分支节点", new Point(450, 220));
        var snapshot = host.Editor.GetWorkflow();
        var condition = snapshot.Nodes.Single(node => node.Kind == WorkflowNodeKind.Condition);
        Assert.Equal(new[] { WorkflowRoute.Match, WorkflowRoute.Otherwise }, snapshot.Edges.Where(edge => edge.From == condition.Id).Select(edge => edge.Route));
        Assert.False(host.HasField<AlderButton>("高级分支配置"));
        WorkflowPlacementInteractions.Place(host.Editor, host.Window, "添加单人审批节点", new Point(650, 270));
        var deadline = host.Editor.GetWorkflow().Nodes.Single(node => node.Kind == WorkflowNodeKind.SingleApproval).Deadline!;
        Assert.Equal((true, 24, WorkflowTimeoutAction.Wait), (deadline.Enabled, deadline.Hours, deadline.Action));
        Assert.DoesNotContain(host.Editor.GetWorkflow().Edges, edge => edge.Route == WorkflowRoute.Timeout);
        host.Choose(host.Field<AlderSelect>("超时处理"), "直接同意");
        Assert.DoesNotContain(host.Editor.GetWorkflow().Edges, edge => edge.Route is WorkflowRoute.Timeout or WorkflowRoute.Reject);

        host.Editor.AllowedTimeoutActions = [WorkflowTimeoutAction.RouteToNode];
        WorkflowPlacementInteractions.Place(host.Editor, host.Window, "添加会签审批节点", new Point(690, 390));
        var countersign = host.Editor.GetWorkflow().Nodes.Single(node => node.Kind == WorkflowNodeKind.Countersign);
        Assert.Equal(WorkflowTimeoutAction.RouteToNode, countersign.Deadline!.Action);
        Assert.Equal(Guid.Empty, Assert.Single(host.Editor.GetWorkflow().Edges,
            edge => edge.From == countersign.Id && edge.Route == WorkflowRoute.Timeout).To);
    }

    [Theory]
    [InlineData(WorkflowTimeoutAction.Remind, 7)]
    [InlineData(WorkflowTimeoutAction.Escalate, 7)]
    [InlineData(WorkflowTimeoutAction.Return, 7)]
    [InlineData(WorkflowTimeoutAction.RouteToNode, 7)]
    [InlineData(WorkflowTimeoutAction.Wait, 8)]
    [InlineData(WorkflowTimeoutAction.AutoApprove, 8)]
    public void JsonUsesVersionEightOnlyForNewPolicies(WorkflowTimeoutAction action, int version)
    {
        var template = Template();
        template = template with { Nodes = template.Nodes.SetItem(3, template.Nodes[3] with
        {
            Deadline = new(false, 24, action)
        }).SetItem(5, template.Nodes[5] with { Deadline = new(true, 24, WorkflowTimeoutAction.Remind) }) };
        string json = template.ToJson();
        using var doc = JsonDocument.Parse(json);
        Assert.Equal(version, doc.RootElement.GetProperty("schemaVersion").GetInt32());
        Assert.Equal(action.ToString(), doc.RootElement.GetProperty("nodes")[3].GetProperty("deadline").GetProperty("action").GetString());
        Assert.Equal(action, AlderWorkflowDefinition.FromJson(json).Nodes[3].Deadline!.Action);
        if (version == 8)
            Assert.Throws<InvalidDataException>(() => AlderWorkflowDefinition.FromJson(json.Replace("\"schemaVersion\": 8", "\"schemaVersion\": 7")));
    }

    private static string Label(string key) => key;
    private static AlderWorkflowDefinition Template() => WorkflowExampleData.CreateLeaveTemplate(Label);

    private sealed class EditorHost : IDisposable
    {
        public AlderTestWindow Window { get; } = new() { Width = 1550, Height = 850 };
        public AlderWorkflowEditor Editor { get; private set; }
        public WorkflowCanvas Canvas => Editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(canvas => canvas.Name == "WorkflowCanvas");
        public AlderWorkflowDefinition? Saved { get; private set; }
        public string? ExportedJson { get; private set; }

        public EditorHost(AlderWorkflowDefinition? template)
        {
            Editor = Create(template);
            Window.Content = Editor;
            AlderMotion.SetReduced(Window, true);
            Window.Show();
            Pump();
        }

        private AlderWorkflowEditor Create(AlderWorkflowDefinition? template) => new()
        {
            Workflow = template, ShowAdvancedBranchConfiguration = false, ShowRejectRoutes = false,
            RestrictTimeoutTargetsToApprovals = true,
            AllowedTimeoutActions = [WorkflowTimeoutAction.AutoApprove, WorkflowTimeoutAction.Wait, WorkflowTimeoutAction.RouteToNode],
            UserItems = WorkflowExampleData.Users(Label), RoleItems = WorkflowExampleData.Roles(Label), ConditionalTypes = WorkflowExampleData.LeaveFields(Label),
            SaveCommand = new TestCommand<AlderWorkflowDefinition>(snapshot => Saved = snapshot),
            ExportCommand = new TestCommand<AlderWorkflowEditor>(editor => ExportedJson = editor.GetWorkflow().ToJson())
        };

        public AlderWorkflowDefinition SaveAndReload()
        {
            Saved = null;
            PressButton("保存");
            return Reload(Assert.IsType<AlderWorkflowDefinition>(Saved).ToJson());
        }

        public AlderWorkflowDefinition Reload(string json)
        {
            var restored = AlderWorkflowDefinition.FromJson(json);
            Editor = Create(restored);
            Window.Content = Editor;
            Pump();
            return restored;
        }

        public void Select(AlderWorkflowNode node)
        {
            var card = WorkflowLayoutInteractions.CanvasNode(Editor, node.Name);
            var point = card.TranslatePoint(new Rect(card.Bounds.Size).Center, Window)!.Value;
            Window.MouseMove(point);
            Window.MouseDown(point, MouseButton.Left);
            Window.MouseUp(point, MouseButton.Left);
            Pump();
            Assert.Equal(node.Name, Field<AlderInput>("节点名称").Text);
        }

        public void Choose(AlderSelect picker, string label)
        {
            picker.SelectedItem = Assert.Single(picker.Items.Cast<object>(), item => (picker.TextSelector?.Invoke(item) ?? item.ToString()) == label);
            Pump();
        }

        public void ChooseWithKeyboard(AlderSelect picker, PhysicalKey position)
        {
            var trigger = picker.GetVisualDescendants().OfType<Button>().Single(button => button.Name == "PART_Trigger");
            Assert.True(trigger.Focus());
            PressKey(PhysicalKey.F4);
            Assert.True(picker.IsDropDownOpen);
            PressKey(position);
            PressKey(PhysicalKey.Enter);
            Assert.False(picker.IsDropDownOpen);
        }

        private void PressKey(PhysicalKey key)
        {
            Window.KeyPressQwerty(key, RawInputModifiers.None);
            Window.KeyReleaseQwerty(key, RawInputModifiers.None);
            Pump();
        }

        public void PressButton(string label) => PressControl(Field<AlderButton>(label));

        public void PressControl(Control control)
        {
            var point = control.TranslatePoint(new Rect(control.Bounds.Size).Center, Window)!.Value;
            Window.MouseMove(point);
            Window.MouseDown(point, MouseButton.Left);
            Window.MouseUp(point, MouseButton.Left);
            Pump();
        }

        public AlderSelect Target(string name) => Editor.GetVisualDescendants().OfType<AlderSelect>().Single(item => item.Name == name);
        public T Field<T>(string label) where T : Control => Fields<T>(label).Single();
        public bool HasField<T>(string label) where T : Control => Fields<T>(label).Any();
        private IEnumerable<T> Fields<T>(string label) where T : Control =>
            Editor.GetVisualDescendants().OfType<T>().Where(item => AutomationProperties.GetName(item) == label);

        public void Click(string label)
        {
            Field<AlderButton>(label).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Pump();
        }

        public void Pump()
        {
            Dispatcher.UIThread.RunJobs();
            Window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }

        public void Dispose() => Window.Close();
    }

    private sealed class TestCommand<T>(Action<T> execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => parameter is T;
        public void Execute(object? parameter) => execute((T)parameter!);
    }
}
