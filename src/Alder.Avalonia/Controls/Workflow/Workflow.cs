using Avalonia;

namespace Alder.Avalonia.Controls;

/// <summary>The role of a node in the workflow graph.</summary>
public enum WorkflowNodeKind
{
    /// <summary>Accepts a new request.</summary>
    Start,
    /// <summary>Waits for one person or role.</summary>
    SingleApproval,
    /// <summary>Requests countersignature from the selected people or roles.</summary>
    Countersign,
    /// <summary>Routes a request according to a comparison.</summary>
    Condition,
    /// <summary>Notifies the selected recipients.</summary>
    Copy,
    /// <summary>Terminates the workflow.</summary>
    End
}

/// <summary>An output on a workflow node.</summary>
public enum WorkflowRoute
{
    /// <summary>Continues to the next node.</summary>
    Next,
    /// <summary>The condition matched.</summary>
    Match,
    /// <summary>The condition did not match.</summary>
    Otherwise,
    /// <summary>The approval succeeded.</summary>
    Approve,
    /// <summary>Leads to the end node after rejection or a deadline configured to end the workflow.</summary>
    Reject,
    /// <summary>The destination configured by an approval's enabled RouteToNode deadline policy.</summary>
    Timeout
}

/// <summary>What happens when an approval exceeds its deadline.</summary>
public enum WorkflowTimeoutAction
{
    /// <summary>Notifies pending approvers and waits.</summary>
    Remind,
    /// <summary>Transfers a single approval to another person or role.</summary>
    Escalate,
    /// <summary>Terminates the workflow at its sole end node using the Reject edge.</summary>
    Return,
    /// <summary>Continues at the destination of the approval's independent Timeout output.</summary>
    RouteToNode,
    /// <summary>Continues waiting without requesting a reminder.</summary>
    Wait,
    /// <summary>Approves automatically and continues along the normal Approve output.</summary>
    AutoApprove
}

internal sealed class WorkflowNode(WorkflowNodeKind kind, string name, Point position)
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public WorkflowNodeKind Kind { get; } = kind;
    public string Name { get; set; } = name;
    public string? Description { get; set; }
    public string? ApprovalCategory { get; set; }
    public Point Position { get; set; } = position;
    public bool IsApproval => Kind is WorkflowNodeKind.SingleApproval or WorkflowNodeKind.Countersign;
    public AlderWorkflowAssignee Assignee { get; set; } = new(WorkflowAssigneeKind.Role);
    public AlderWorkflowAssignee[] Signers { get; set; } = [];
    public WorkflowAssigneeKind? SignerKind { get; set; }
    public int Hours { get; set; } = 24;
    public bool HasDeadline { get; set; } = true;
    public WorkflowTimeoutAction TimeoutAction { get; set; }
    public AlderWorkflowAssignee Escalation { get; set; } = new(WorkflowAssigneeKind.Role);
    // Old mixed recipient lists need an explicit catalog selection.
    public WorkflowAssigneeKind? CopyRecipientKind { get; set; } = WorkflowAssigneeKind.Person;
    public WorkflowCopyTiming? CopyTiming { get; set; }
    public AlderWorkflowAssignee[] Recipients { get; set; } = [];
    public string? LegacyRecipients { get; set; }
    public List<WorkflowOutput> Outputs { get; } = [];
    public bool UsesTimeoutOutput => IsApproval && HasDeadline && TimeoutAction == WorkflowTimeoutAction.RouteToNode;
    public bool UsesRejectionEndOnTimeout => IsApproval && HasDeadline && TimeoutAction == WorkflowTimeoutAction.Return;
    public bool SupportsSingleCondition =>
        Outputs.Count(output => output.Route == WorkflowRoute.Match) <= 1 &&
        Outputs.Count(output => output.Route == WorkflowRoute.Otherwise) <= 1 &&
        Outputs.All(output => output.Route switch
        {
            WorkflowRoute.Match => output.Rules.Count <= 1,
            WorkflowRoute.Otherwise => output.Rules.Count == 0,
            _ => false
        });
    public string SingleConditionIssue => $"「{Name}」包含多条条件、重复出线或其它出线，无法用单条件二选一编辑。请由宿主调整工作流。";

    public bool CanRouteTimeoutTo(WorkflowNode target, bool approvalsOnly) =>
        target != this && target.Kind != WorkflowNodeKind.Start && (!approvalsOnly || target.IsApproval);

    public bool ShowsRoute(WorkflowRoute route, bool showReject, bool showDeadline) => route switch
    {
        WorkflowRoute.Reject => showReject || showDeadline && UsesRejectionEndOnTimeout,
        WorkflowRoute.Timeout => showDeadline && UsesTimeoutOutput,
        _ => true
    };

    public WorkflowOutput? Output(WorkflowRoute route) => Outputs.FirstOrDefault(output => output.Route == route);

    public WorkflowOutput EnsureOutput(WorkflowRoute route)
    {
        if (Output(route) is { } existing) return existing;
        string prefix = route.ToString().ToLowerInvariant(), code = prefix;
        for (int suffix = 2; Outputs.Any(item => item.Code == code); suffix++) code = $"{prefix}-{suffix}";
        var output = new WorkflowOutput(route, code, WorkflowGraph.PortName(route));
        Outputs.Add(output);
        return output;
    }

    public WorkflowRoute? ContinuationRoute => Kind switch
    {
        WorkflowNodeKind.Start or WorkflowNodeKind.Copy => WorkflowRoute.Next,
        WorkflowNodeKind.SingleApproval or WorkflowNodeKind.Countersign => WorkflowRoute.Approve,
        _ => null
    };

    public WorkflowRoute[] EditableRoutes => Kind switch
    {
        WorkflowNodeKind.Start or WorkflowNodeKind.Copy => [WorkflowRoute.Next],
        WorkflowNodeKind.SingleApproval or WorkflowNodeKind.Countersign => [WorkflowRoute.Approve, WorkflowRoute.Reject, WorkflowRoute.Timeout],
        WorkflowNodeKind.Condition => [WorkflowRoute.Match, WorkflowRoute.Otherwise],
        _ => []
    };

}

// Keep each occurrence while editing, even when a draft contains duplicate codes or a missing target.
internal sealed class WorkflowOutput(WorkflowRoute route, string code, string name)
{
    public WorkflowRoute Route { get; set; } = route;
    public string Code { get; set; } = code;
    public string Name { get; set; } = name;
    public Guid To { get; set; }
    public int Priority { get; set; }
    public WorkflowConditionMatch MatchMode { get; set; }
    public List<ConditionRule> Rules { get; } = [];
}

internal sealed record WorkflowValidationIssue(WorkflowNode? Node, string Message);

internal sealed class WorkflowGraph
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; } = "申请审批流程";
    public string? TemplateVersion { get; init; }
    public string? BusinessProcess { get; init; }
    public List<WorkflowNode> Nodes { get; } = [];
    public WorkflowNode? StartNode => Nodes.FirstOrDefault(node => node.Kind == WorkflowNodeKind.Start);
    public WorkflowNode? UniqueEndNode
    {
        get
        {
            var ends = Nodes.Where(node => node.Kind == WorkflowNodeKind.End).Take(2).ToArray();
            return ends.Length == 1 ? ends[0] : null;
        }
    }

    public bool CanAddNode(WorkflowNodeKind kind) => kind is not (WorkflowNodeKind.Start or WorkflowNodeKind.End) ||
        !Nodes.Any(node => node.Kind == kind);

    internal WorkflowNode? FindUnconnectedEmptyNode()
    {
        var nodeIds = Nodes.Select(node => node.Id).ToHashSet();
        var connected = new HashSet<Guid>();
        foreach (var node in Nodes)
            foreach (var output in node.Outputs)
            {
                if (output.To == node.Id || !nodeIds.Contains(output.To) ||
                    !node.ShowsRoute(output.Route, showReject: true, showDeadline: true)) continue;
                connected.Add(node.Id);
                connected.Add(output.To);
            }
        // Start and End can be the initial scaffold. Their completeness is checked with the rest of the template.
        return Nodes.FirstOrDefault(node => node.Kind is not (WorkflowNodeKind.Start or WorkflowNodeKind.End) &&
            !connected.Contains(node.Id));
    }

    public void ConnectTimeoutEnds()
    {
        if (UniqueEndNode is not { } end) return;
        foreach (var node in Nodes.Where(node => node.UsesRejectionEndOnTimeout))
            node.EnsureOutput(WorkflowRoute.Reject).To = end.Id;
    }

    public static WorkflowGraph New()
    {
        var workflow = new WorkflowGraph();
        var start = new WorkflowNode(WorkflowNodeKind.Start, "提交申请", new Point(309, 36));
        var finish = new WorkflowNode(WorkflowNodeKind.End, "流程结束", new Point(309, 580));
        workflow.Nodes.AddRange([start, finish]);
        return workflow;
    }

    public IReadOnlyList<string> Validate(WorkflowAssigneeSources sources, IReadOnlyDictionary<string, WorkflowConditionOption> conditions,
        bool showReject = true, bool showDeadline = true) =>
        FindIssues(sources, conditions, showReject, showDeadline).Select(issue => issue.Message).ToArray();

    internal IReadOnlyList<WorkflowValidationIssue> FindIssues(WorkflowAssigneeSources sources,
        IReadOnlyDictionary<string, WorkflowConditionOption> conditions, bool showReject, bool showDeadline,
        bool showAdvancedBranches = true, IReadOnlyList<WorkflowTimeoutAction>? allowedTimeoutActions = null,
        bool restrictTimeoutTargetsToApprovals = false)
    {
        List<WorkflowValidationIssue> errors = [];
        if (string.IsNullOrWhiteSpace(Name)) errors.Add(new(null, "请填写流程名称。"));
        CheckTerminalNodes(WorkflowNodeKind.Start, "开始节点");
        CheckTerminalNodes(WorkflowNodeKind.End, "结束节点");

        var nodesById = Nodes.ToDictionary(node => node.Id);
        var cyclicTimeouts = new HashSet<WorkflowOutput>();
        foreach (var node in Nodes)
        {
            void Report(string message) => errors.Add(new(node, message));

            if (string.IsNullOrWhiteSpace(node.Name)) Report("有节点尚未命名。");
            if (!showAdvancedBranches && node.Kind == WorkflowNodeKind.Condition && !node.SupportsSingleCondition)
                Report(node.SingleConditionIssue);
            if (showDeadline && node.IsApproval && node.HasDeadline &&
                allowedTimeoutActions is not null && !allowedTimeoutActions.Contains(node.TimeoutAction))
                Report($"「{node.Name}」的超时策略 {node.TimeoutAction} 不在宿主允许的选项中。");
            var codes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var output in node.Outputs)
            {
                if (output.Route == WorkflowRoute.Timeout && !node.IsApproval)
                {
                    Report($"超时出线的源节点「{node.Name}」必须是审批节点。");
                    continue;
                }
                if (!node.ShowsRoute(output.Route, showReject, showDeadline)) continue;
                bool timeoutEnd = !showReject && output.Route == WorkflowRoute.Reject;
                var label = output.Route == WorkflowRoute.Timeout ? $"「{node.Name}」的超时出线「{output.Name}」" :
                    timeoutEnd ? $"「{node.Name}」的超时结束目标" : $"「{node.Name}」的「{output.Name}」";
                if (string.IsNullOrWhiteSpace(output.Code)) Report($"{label}缺少出线编码。");
                else if (!codes.Add(output.Code)) Report($"「{node.Name}」的出线编码「{output.Code}」重复。");
                if (string.IsNullOrWhiteSpace(output.Name)) Report($"「{node.Name}」存在未命名的出线。");
                if (output.To == Guid.Empty) Report($"{label}缺少去向。");
                else if (!nodesById.TryGetValue(output.To, out var target)) Report($"{label}的目标节点不存在。");
                else if (target.Kind == WorkflowNodeKind.Start || target == node) Report($"{label}的目标节点无效。");
                else if (output.Route == WorkflowRoute.Reject && target.Kind != WorkflowNodeKind.End)
                    Report($"{label}必须指向结束节点。");
                else if (output.Route == WorkflowRoute.Timeout)
                {
                    if (!node.CanRouteTimeoutTo(target, restrictTimeoutTargetsToApprovals))
                        Report($"{label}的目标节点无效，必须指向另一审批节点。");
                    else if (LeadsBackTo(target, node))
                    {
                        cyclicTimeouts.Add(output);
                        Report($"{label}与目标「{target.Name}」形成循环。");
                    }
                }
                if (!node.EditableRoutes.Contains(output.Route)) Report($"{label}与节点类型不匹配。");
                if (output.Route == WorkflowRoute.Match)
                {
                    if (output.Rules.Count == 0) Report($"{label}缺少判断条件。");
                    foreach (var rule in output.Rules) ValidateRule(rule, label, Report);
                }
                else if (output.Rules.Count != 0) Report($"{label}不应包含判断条件。");
            }

            foreach (var route in node.EditableRoutes)
            {
                if (!node.ShowsRoute(route, showReject, showDeadline)) continue;
                int count = node.Outputs.Count(output => output.Route == route);
                string name = !showReject && route == WorkflowRoute.Reject ? "超时结束" : PortName(route);
                if (count == 0) Report($"「{node.Name}」缺少{name}去向。");
                else if (route != WorkflowRoute.Match && count > 1) Report($"「{node.Name}」的{name}出口重复。");
            }

            if (node.Kind == WorkflowNodeKind.SingleApproval && sources.Find(node.Assignee) is null)
                Report($"请为「{node.Name}」选择一个可用的审批对象。");
            if (node.Kind == WorkflowNodeKind.Countersign)
            {
                if (node.Signers.Length == 0 || node.Signers.Length == 1 && node.Signers[0].Kind == WorkflowAssigneeKind.Person)
                    Report($"「{node.Name}」需要至少两位会签人员或一个角色。");
                if (node.Signers.Any(signer => sources.Find(signer) is null))
                    Report($"「{node.Name}」包含不可用的会签对象。");
            }
            if (showDeadline && node.IsApproval && node.HasDeadline && (node.Hours is < 1 or > 720 ||
                node.TimeoutAction == WorkflowTimeoutAction.Escalate && sources.Find(node.Escalation) is null))
                Report($"请补齐「{node.Name}」的超时规则。");
            if (node.Kind == WorkflowNodeKind.Copy)
            {
                if (node.LegacyRecipients is not null)
                    Report($"请核对「{node.Name}」的旧版抄送名单，并从目录选择抄送对象。");
                if (node.CopyRecipientKind is null)
                    Report($"「{node.Name}」的旧名单包含两种类型，请选择抄送人员或角色。");
                else if (node.Recipients.Length == 0 && node.LegacyRecipients is null)
                    Report($"请为「{node.Name}」选择抄送对象。");
                if (node.Recipients.Any(recipient => sources.Find(recipient) is null))
                    Report($"「{node.Name}」包含不可用的抄送对象。");
            }
        }

        if (StartNode is { } start)
        {
            HashSet<WorkflowNode> reached = [];
            Dictionary<WorkflowNode, int> visiting = [];
            Visit(start, null, 0);
            // Hiding the deadline inspector preserves an existing enabled policy. Its target
            // and downstream nodes still belong to the template, even if they are exclusively
            // reachable through that hidden route.
            if (!showDeadline)
            {
                var pending = new Stack<WorkflowNode>(
                    reached.Where(node => node.UsesTimeoutOutput).SelectMany(node => node.Outputs)
                        .Where(edge => edge.Route == WorkflowRoute.Timeout && nodesById.ContainsKey(edge.To))
                        .Select(edge => nodesById[edge.To]));
                while (pending.TryPop(out var node))
                {
                    if (!reached.Add(node)) continue;
                    foreach (var output in node.Outputs)
                        if (node.ShowsRoute(output.Route, showReject, true) && nodesById.TryGetValue(output.To, out var next)) pending.Push(next);
                }
            }
            // A legacy template may have a dedicated rejection end. Hiding rejection settings also
            // hides this route from reachability checks, without making that end an orphan.
            if (!showReject)
                foreach (var approval in reached.Where(node => node.IsApproval).ToArray())
                    foreach (var reject in approval.Outputs.Where(output => output.Route == WorkflowRoute.Reject))
                        if (nodesById.TryGetValue(reject.To, out var end) && end.Kind == WorkflowNodeKind.End) reached.Add(end);
            foreach (var node in Nodes.Except(reached))
                errors.Add(new(node, $"「{node.Name}」尚未接入从开始节点发起的流程。"));

            void Visit(WorkflowNode node, WorkflowNode? source, int reportedTimeouts)
            {
                if (visiting.TryGetValue(node, out int previousTimeouts))
                {
                    // A timeout that closes this cycle has already been reported on its own approval.
                    if (previousTimeouts == reportedTimeouts) errors.Add(new(source, $"「{node.Name}」形成循环。"));
                    return;
                }
                if (!reached.Add(node)) return;
                visiting.Add(node, reportedTimeouts);
                foreach (var output in node.Outputs)
                    if (node.ShowsRoute(output.Route, showReject, showDeadline) && nodesById.TryGetValue(output.To, out var next))
                        Visit(next, node, reportedTimeouts + (cyclicTimeouts.Contains(output) ? 1 : 0));
                visiting.Remove(node);
            }
        }
        return errors;

        bool LeadsBackTo(WorkflowNode target, WorkflowNode source)
        {
            var pending = new Stack<WorkflowNode>();
            var seen = new HashSet<WorkflowNode>();
            pending.Push(target);
            while (pending.TryPop(out var node))
            {
                if (node == source) return true;
                if (!seen.Add(node)) continue;
                foreach (var output in node.Outputs)
                    if (node.ShowsRoute(output.Route, showReject, showDeadline) && nodesById.TryGetValue(output.To, out var next))
                        pending.Push(next);
            }
            return false;
        }

        void CheckTerminalNodes(WorkflowNodeKind kind, string label)
        {
            var terminals = Nodes.Where(node => node.Kind == kind).Take(2).ToArray();
            if (terminals.Length == 0) errors.Add(new(null, $"请添加{label}。"));
            else if (terminals.Length > 1) errors.Add(new(terminals[1], $"工作流只能有一个{label}。"));
        }

        void ValidateRule(ConditionRule rule, string label, Action<string> report)
        {
            if (string.IsNullOrWhiteSpace(rule.FieldKey)) report($"请为{label}选择判断字段。");
            else if (!conditions.TryGetValue(rule.FieldKey, out var field)) report($"{label}的判断字段「{rule.FieldKey}」不可用。");
            else if (field.ValueKind != WorkflowConditionValueKind.Auto && field.ValueKind != rule.ValueKind)
                report($"{label}的判断字段类型已变更，请重新选择字段。");
            else if (!rule.IsConfigured) report($"请检查{label}的比较方式与比较值。");
            else if (field.ValueKind == WorkflowConditionValueKind.Enum)
            {
                var selected = rule.Operator == WorkflowConditionOperator.In ? rule.Values : [rule.ExpectedValue];
                if (field.Options.IsDefaultOrEmpty || selected.Any(id => !field.Options.Any(option => option.Id == id)))
                    report($"{label}包含不可用的枚举值。");
            }
        }
    }

    public static string PortName(WorkflowRoute route) => route switch
    {
        WorkflowRoute.Approve => "同意",
        WorkflowRoute.Reject => "拒绝",
        WorkflowRoute.Timeout => "超时",
        WorkflowRoute.Match => "满足条件",
        WorkflowRoute.Otherwise => "默认",
        _ => "下一步"
    };
}
