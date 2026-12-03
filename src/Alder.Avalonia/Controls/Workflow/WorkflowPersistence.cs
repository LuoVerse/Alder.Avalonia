using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia;

namespace Alder.Avalonia.Controls;

/// <summary>Converts workflow definitions to and from the versioned JSON format used by the editor.</summary>
internal static class WorkflowPersistence
{
    private const int ExtendedTimeoutVersion = 8;

    public static AlderWorkflowDefinition Capture(WorkflowGraph workflow, WorkflowAssigneeSources? sources = null)
    {
        var edges = ImmutableArray.CreateBuilder<AlderWorkflowEdge>();
        foreach (var node in workflow.Nodes)
            foreach (var output in node.Outputs)
                edges.Add(new AlderWorkflowEdge(node.Id, output.Route, output.To)
                {
                    Code = output.Code,
                    Name = output.Name,
                    Priority = output.Priority,
                    MatchMode = output.MatchMode,
                    Conditions = output.Rules.Select(CaptureCondition).ToImmutableArray()
                });
        return new(workflow.Id, workflow.Name, workflow.Nodes.Select(node => CaptureNode(node, sources)).ToImmutableArray(), edges.ToImmutable())
        {
            TemplateVersion = workflow.TemplateVersion,
            BusinessProcess = workflow.BusinessProcess
        };
    }

    public static string Serialize(AlderWorkflowDefinition definition) =>
        JsonSerializer.Serialize(ToFile(definition), WorkflowJsonContext.Default.WorkflowFile);

    public static AlderWorkflowDefinition Parse(string json) =>
        Capture(ReadFile(JsonSerializer.Deserialize(json, WorkflowJsonContext.Default.WorkflowFile)));

    public static WorkflowGraph Restore(AlderWorkflowDefinition definition) => ReadFile(ToFile(definition));

    private static WorkflowFile ToFile(AlderWorkflowDefinition definition)
    {
        if (definition.Nodes.IsDefault || definition.Edges.IsDefault)
            throw new InvalidDataException("工作流文件缺少节点或连线集合。");

        var edges = new List<WorkflowEdgeFile>();
        // Existing host code can still construct a node with a single node-level rule and a three-argument edge.
        var legacyRules = definition.Nodes.Where(node => node?.Condition is not null && node.Kind == WorkflowNodeKind.Condition)
            .ToDictionary(node => node.Id, node => node.Condition!);
        foreach (var edge in definition.Edges)
        {
            var rules = edge.Conditions;
            if (edge.Route == WorkflowRoute.Match && legacyRules.Remove(edge.From, out var legacyRule) && rules.IsDefault)
                rules = [legacyRule];
            edges.Add(new(edge.From, edge.Route, edge.To, edge.Code, edge.Name, edge.Priority, edge.MatchMode,
                rules.IsDefaultOrEmpty ? null : rules.Select(ToConditionFile).ToArray()));
        }
        foreach (var (source, rule) in legacyRules)
            edges.Add(new(source, WorkflowRoute.Match, Guid.Empty, "match", WorkflowGraph.PortName(WorkflowRoute.Match),
                Conditions: [ToConditionFile(rule)]));

        int version = definition.Nodes.Any(node => node?.Deadline?.Action is WorkflowTimeoutAction.Wait or WorkflowTimeoutAction.AutoApprove)
            ? ExtendedTimeoutVersion : 7;
        return new WorkflowFile(version, definition.Id, definition.Name, definition.Nodes.Select(node =>
            node is null ? null! : ToNodeFile(node)).ToArray(),
            edges.ToArray(), definition.TemplateVersion, definition.BusinessProcess);
    }

    private static WorkflowNodeFile ToNodeFile(AlderWorkflowNode node)
    {
        bool countersign = node.Kind == WorkflowNodeKind.Countersign;
        if (countersign && node.Assignee is not null || !countersign && node.SignerKind is not null)
            throw new InvalidDataException($"「{node.Name}」的配置与节点类型不匹配。");
        if (!node.Signers.IsDefaultOrEmpty)
            CheckSigners(node.Signers, node.EffectiveSignerKind);

        return new(node.Id, node.Kind, node.Name, node.X, node.Y,
            ApprovalType: countersign ? node.ApprovalType : node.Assignee?.ApprovalType,
            ApprovalObject: node.Assignee?.ApprovalObject,
            Deadline: node.Deadline,
            Signers: node.Signers.IsDefault ? countersign ? [] : null : node.Signers.Select(signer =>
                new WorkflowSignerFile(signer.Id, signer.Label)).ToArray(),
            CopyRecipients: node.CopyRecipients.IsDefault ? null : node.CopyRecipients.ToArray(),
            LegacyRecipients: node.LegacyRecipients,
            CopyRecipientKind: node.CopyRecipientKind,
            Description: node.Description,
            ApprovalCategory: node.ApprovalCategory,
            CopyTiming: node.CopyTiming);
    }

    private static AlderWorkflowCondition CaptureCondition(ConditionRule rule) =>
        new(rule.Operator, rule.FieldKey, rule.ValueKind, rule.ExpectedValue) { Values = rule.Values };

    private static ConditionFile ToConditionFile(AlderWorkflowCondition rule)
    {
        WorkflowOperand? value = rule.Operator == WorkflowConditionOperator.In && rule.Value.Length == 0
            ? null : new WorkflowOperand(rule.Value, false);
        var text = rule.Value.Trim();
        if (rule.ValueKind == WorkflowConditionValueKind.Number && ConditionRule.TryNumber(text, out _))
        {
            // Format as a JSON number from the entered digits. Decimal.TryParse can round a long
            // fractional part, so using the parsed decimal as the wire value would change the threshold.
            bool negative = text.StartsWith('-');
            string unsigned = text.TrimStart('+', '-');
            int point = unsigned.IndexOf('.');
            string whole = (point < 0 ? unsigned : unsigned[..point]).TrimStart('0');
            string fraction = point < 0 ? "" : unsigned[(point + 1)..];
            string token = (negative ? "-" : "") + (whole.Length == 0 ? "0" : whole) + (fraction.Length == 0 ? "" : "." + fraction);
            value = new(token, true);
        }
        return new(rule.Operator, rule.FieldKey, rule.ValueKind, value, Values: rule.Values.IsDefaultOrEmpty ? null : rule.Values.ToArray());
    }

    private static WorkflowGraph ReadFile(WorkflowFile? file)
    {
        if (file is null || file.Id == Guid.Empty || file.Name is null || file.Nodes is null || file.Edges is null)
            throw new InvalidDataException("工作流文件缺少基本数据。");
        if (file.SchemaVersion is < 1 or > ExtendedTimeoutVersion)
            throw new InvalidDataException($"不支持工作流文件版本 {file.SchemaVersion}。");

        var workflow = new WorkflowGraph
        {
            Id = file.Id,
            Name = file.Name,
            TemplateVersion = file.TemplateVersion,
            BusinessProcess = file.BusinessProcess
        };
        Dictionary<Guid, WorkflowNode> nodes = [];
        WorkflowNode? legacyEnd = null;
        Dictionary<Guid, ConditionRule> legacyRules = [];
        foreach (var item in file.Nodes)
        {
            if (item is null || item.Id == Guid.Empty || item.Name is null || !Enum.IsDefined(item.Kind) ||
                !WorkflowCanvas.ContainsNodePosition(new Point(item.X, item.Y), fixedSheet: file.SchemaVersion < 5) ||
                item.IsReturn && (file.SchemaVersion >= 4 || item.Kind != WorkflowNodeKind.End || legacyEnd is not null))
                throw new InvalidDataException("工作流文件包含无效的节点。");

            var node = ReadNode(item, file.SchemaVersion);
            if (!nodes.TryAdd(node.Id, node))
                throw new InvalidDataException("工作流文件包含重复的节点 ID。");
            workflow.Nodes.Add(node);
            if (item.Condition is { } condition)
                legacyRules.Add(node.Id, ReadCondition(condition, file.SchemaVersion));
            if (item.IsReturn) legacyEnd = node;
        }
        if (workflow.Nodes.Count(node => node.Kind == WorkflowNodeKind.Start) > 1)
            throw new InvalidDataException("工作流只能有一个开始节点。");

        HashSet<(Guid, WorkflowRoute)> seen = [];
        foreach (var edge in file.Edges)
        {
            if (edge is null || !nodes.TryGetValue(edge.From, out var from) || !Enum.IsDefined(edge.Route) || !Enum.IsDefined(edge.MatchMode))
                throw new InvalidDataException("工作流文件包含无效的出线。");
            if (file.SchemaVersion < 5)
            {
                if (!nodes.TryGetValue(edge.To, out var target) || from == target || !seen.Add((edge.From, edge.Route)))
                    throw new InvalidDataException("工作流文件包含无效或重复的连线。");
                if (edge.Route == WorkflowRoute.Timeout || !from.EditableRoutes.Contains(edge.Route) || target.Kind == WorkflowNodeKind.Start ||
                    edge.Route == WorkflowRoute.Reject && target.Kind != WorkflowNodeKind.End ||
                    target == legacyEnd && edge.Route != WorkflowRoute.Reject)
                    throw new InvalidDataException("工作流文件中的连线与节点类型不匹配。");
            }
            var output = new WorkflowOutput(edge.Route, edge.Code ?? edge.Route.ToString().ToLowerInvariant(), edge.Name ?? WorkflowGraph.PortName(edge.Route))
            {
                To = edge.To, Priority = edge.Priority, MatchMode = edge.MatchMode
            };
            if (edge.Conditions is { } rules)
                foreach (var rule in rules)
                    output.Rules.Add(ReadCondition(rule ?? throw new InvalidDataException("出线的判断条件无效。"), file.SchemaVersion));
            if (edge.Route == WorkflowRoute.Match && legacyRules.Remove(edge.From, out var previous) && edge.Conditions is null)
                output.Rules.Add(previous);
            from.Outputs.Add(output);
        }
        foreach (var (source, rule) in legacyRules)
            nodes[source].EnsureOutput(WorkflowRoute.Match).Rules.Add(rule);
        if (file.SchemaVersion < 4) MigrateRejectLinks(workflow, legacyEnd);
        workflow.ConnectTimeoutEnds();
        return workflow;
    }

    private static void MigrateRejectLinks(WorkflowGraph workflow, WorkflowNode? legacyEnd)
    {
        var ends = workflow.Nodes.Where(node => node.Kind == WorkflowNodeKind.End && node != legacyEnd).ToArray();
        if (legacyEnd is not null && ends.Length == 0)
        {
            if (legacyEnd.Name == "退回提交者") legacyEnd.Name = "流程结束";
            ends = [legacyEnd];
        }
        else if (legacyEnd is not null)
            workflow.Nodes.Remove(legacyEnd);

        foreach (var node in workflow.Nodes.Where(node => node.IsApproval))
        {
            var reject = node.Output(WorkflowRoute.Reject);
            if (reject is not null && reject.To != legacyEnd?.Id) continue;
            if ((ends.Length == 1 ? ends[0] : FindUniqueEndAfterApproval(workflow, node)) is { } target)
                node.EnsureOutput(WorkflowRoute.Reject).To = target.Id;
            else if (reject is not null)
                node.Outputs.Remove(reject);
        }
    }

    private static WorkflowNode? FindUniqueEndAfterApproval(WorkflowGraph workflow, WorkflowNode approval)
    {
        var nodes = workflow.Nodes.ToDictionary(node => node.Id);
        if (approval.Output(WorkflowRoute.Approve) is not { } output || !nodes.TryGetValue(output.To, out var next)) return null;
        Stack<WorkflowNode> queue = new([next]);
        HashSet<WorkflowNode> seen = [];
        WorkflowNode? end = null;
        while (queue.TryPop(out var node))
        {
            if (!seen.Add(node)) continue;
            if (node.Kind == WorkflowNodeKind.End)
            {
                if (end is not null) return null;
                end = node;
                continue;
            }
            foreach (var link in node.Outputs)
                if (link.Route != WorkflowRoute.Reject && nodes.TryGetValue(link.To, out var target)) queue.Push(target);
        }
        return end;
    }

    private static AlderWorkflowNode CaptureNode(WorkflowNode node, WorkflowAssigneeSources? sources) => new(node.Id, node.Kind, node.Name, node.Position.X, node.Position.Y,
        Condition: node.Output(WorkflowRoute.Match)?.Rules.FirstOrDefault() is { } first ? CaptureCondition(first) : null,
        Assignee: node.Kind == WorkflowNodeKind.SingleApproval ? WithCurrentLabel(node.Assignee, sources) : null,
        Deadline: node.IsApproval ? new AlderWorkflowDeadline(node.HasDeadline, node.Hours, node.TimeoutAction,
            node.Kind == WorkflowNodeKind.SingleApproval ? WithCurrentLabel(node.Escalation, sources) : null) : null,
        Signers: node.Kind == WorkflowNodeKind.Countersign ? node.Signers.Select(signer => WithCurrentLabel(signer, sources)).ToImmutableArray() : default,
        CopyRecipients: node.Kind == WorkflowNodeKind.Copy ? node.Recipients.Select(recipient => WithCurrentLabel(recipient, sources)).ToImmutableArray() : default,
        LegacyRecipients: node.LegacyRecipients,
        CopyRecipientKind: node.Kind == WorkflowNodeKind.Copy ? node.CopyRecipientKind : null)
    {
        Description = node.Description,
        ApprovalCategory = node.ApprovalCategory,
        CopyTiming = node.CopyTiming,
        SignerKind = node.Kind == WorkflowNodeKind.Countersign
            ? node.SignerKind ?? node.Signers.FirstOrDefault()?.Kind ?? sources?.DefaultSignerKind : null
    };

    private static AlderWorkflowAssignee WithCurrentLabel(AlderWorkflowAssignee reference, WorkflowAssigneeSources? sources) =>
        sources?.WithCurrentLabel(reference) ?? reference;

    private static WorkflowNode ReadNode(WorkflowNodeFile item, int version)
    {
        var node = new WorkflowNode(item.Kind, item.Name, new Point(item.X, item.Y))
        {
            Id = item.Id,
            Description = item.Description,
            ApprovalCategory = item.ApprovalCategory,
            CopyTiming = item.CopyTiming
        };
        bool legacy = version < 3;
        if (legacy && (item.Signers is not null || item.CopyRecipients is not null || item.LegacyRecipients is not null || item.CopyRecipientKind is not null) ||
            !legacy && (item.SignerIds is not null || item.Recipients is not null))
            throw new InvalidDataException("审批或抄送数据与文件版本不匹配。");

        var assignee = ReadSingleApproval(item, version);
        var signerKind = version >= 7 && node.Kind == WorkflowNodeKind.Countersign && item.ApprovalType is { } type
            ? ReadApprovalKind(type) : (WorkflowAssigneeKind?)null;
        var signers = legacy
            ? item.SignerIds?.Select(id => new AlderWorkflowAssignee(WorkflowAssigneeKind.Person, id)).ToArray()
            : item.Signers?.Select(signer => ReadSigner(signer, version, signerKind)).ToArray();
        var recipients = legacy && item.Recipients is not null ? [] : item.CopyRecipients;
        if (version >= 5 && node.Kind == WorkflowNodeKind.Copy) recipients ??= [];
        var legacyRecipients = legacy ? item.Recipients : item.LegacyRecipients;
        if (version < 5 && (node.Kind == WorkflowNodeKind.Condition && item.Condition is null ||
                node.Kind == WorkflowNodeKind.SingleApproval && assignee is null ||
                node.Kind == WorkflowNodeKind.Countersign && signers is null ||
                node.IsApproval && item.Deadline is null || node.Kind == WorkflowNodeKind.Copy && recipients is null) ||
            node.Kind != WorkflowNodeKind.Condition && item.Condition is not null ||
            node.Kind != WorkflowNodeKind.SingleApproval && assignee is not null ||
            node.Kind != WorkflowNodeKind.Countersign && signers is not null ||
            !node.IsApproval && item.Deadline is not null ||
            node.Kind != WorkflowNodeKind.Copy && recipients is not null ||
            node.Kind != WorkflowNodeKind.Copy && (legacyRecipients is not null || item.CopyRecipientKind is not null || item.CopyTiming is not null))
            throw new InvalidDataException($"「{item.Name}」的配置与节点类型不匹配。");

        if (item.CopyTiming is { } timing && !Enum.IsDefined(timing))
            throw new InvalidDataException($"「{item.Name}」的抄送时机无效。");

        if (assignee is not null)
        {
            CheckAssignee(assignee);
            node.Assignee = assignee;
        }
        if (signers is not null)
        {
            signerKind ??= signers.FirstOrDefault()?.Kind;
            CheckSigners(signers, version < 5 ? WorkflowAssigneeKind.Person : signerKind);
            node.Signers = signers;
        }
        node.SignerKind = signerKind;
        node.HasDeadline = item.Deadline?.Enabled ?? false;
        if (item.Deadline is { } deadline)
        {
            if (deadline.Hours is < 1 or > 720 || !Enum.IsDefined(deadline.Action) ||
                version < 5 && deadline.Action == WorkflowTimeoutAction.RouteToNode ||
                version < ExtendedTimeoutVersion && deadline.Action is (WorkflowTimeoutAction.Wait or WorkflowTimeoutAction.AutoApprove) ||
                node.Kind == WorkflowNodeKind.Countersign && (deadline.Action == WorkflowTimeoutAction.Escalate || deadline.Escalation is not null))
                throw new InvalidDataException("审批时限配置无效。");
            node.Hours = deadline.Hours;
            node.TimeoutAction = deadline.Action;
            if (deadline.Escalation is { } escalation)
            {
                CheckAssignee(escalation);
                node.Escalation = escalation;
            }
        }
        if (recipients is not null)
        {
            var kind = item.CopyRecipientKind;
            if (kind is { } specified && !Enum.IsDefined(specified))
                throw new InvalidDataException("抄送对象类型无效。");
            CheckSelections(recipients, kind);
            node.Recipients = recipients;
            node.LegacyRecipients = string.IsNullOrWhiteSpace(legacyRecipients) ? null : legacyRecipients;
            if (kind is null && recipients.Length > 0)
            {
                var first = recipients[0].Kind;
                node.CopyRecipientKind = recipients.All(recipient => recipient.Kind == first) ? first : null;
            }
            else
                node.CopyRecipientKind = kind ?? WorkflowAssigneeKind.Person;
        }
        return node;
    }

    private static AlderWorkflowAssignee? ReadSingleApproval(WorkflowNodeFile item, int version)
    {
        if (version < 6)
        {
            if (item.ApprovalType is not null || item.ApprovalObject is not null)
                throw new InvalidDataException("审批数据与文件版本不匹配。");
            return item.Assignee;
        }
        if (item.Assignee is not null)
            throw new InvalidDataException("审批数据与文件版本不匹配。");
        if (version >= 7 && item.Kind == WorkflowNodeKind.Countersign)
        {
            if (item.ApprovalObject is not null)
                throw new InvalidDataException("会签节点的审批对象必须保存在 signers 集合中。");
            return null;
        }
        return item.ApprovalType is null && item.ApprovalObject is null ? null : ReadApproval(item.ApprovalType, item.ApprovalObject);
    }

    private static AlderWorkflowAssignee ReadSigner(WorkflowSignerFile? signer, int version, WorkflowAssigneeKind? signerKind)
    {
        if (signer is not null)
        {
            bool hasCurrentFields = signer.Id is not null || signer.Name is not null;
            bool hasLegacyFields = signer.Kind is not null || signer.LegacyId is not null || signer.Label is not null;
            bool hasTypedObject = signer.ApprovalType is not null || signer.ApprovalObject is not null;
            if (version < 6 && !hasCurrentFields && !hasTypedObject && signer.Kind is { } kind)
                return new(kind, signer.LegacyId, signer.Label);
            if (version == 6 && !hasCurrentFields && !hasLegacyFields)
                return ReadApproval(signer.ApprovalType, signer.ApprovalObject);
            if (version >= 7 && !hasLegacyFields && !hasTypedObject && signerKind is { } directory)
                return new(directory, signer.Id, signer.Name);
        }
        throw new InvalidDataException("会签对象的数据格式无效。");
    }

    private static AlderWorkflowAssignee ReadApproval(WorkflowApprovalType? type, AlderWorkflowApprovalObject? target)
    {
        var kind = ReadApprovalKind(type);
        if (target is not null && string.IsNullOrWhiteSpace(target.Id))
            throw new InvalidDataException("审批对象需要有效的目录 ID。");
        return new(kind, target?.Id, target?.Name);
    }

    private static WorkflowAssigneeKind ReadApprovalKind(WorkflowApprovalType? type) => type switch
    {
        WorkflowApprovalType.User => WorkflowAssigneeKind.Person,
        WorkflowApprovalType.Role => WorkflowAssigneeKind.Role,
        _ => throw new InvalidDataException("审批对象类型无效。")
    };

    private static void CheckSigners(IEnumerable<AlderWorkflowAssignee> signers, WorkflowAssigneeKind? kind)
    {
        if (signers.Any(signer => signer is not null && signer.Kind != kind))
            throw new InvalidDataException("会签节点只能选择同一类型的审批对象（人员或角色）。");
        CheckSelections(signers, kind);
    }

    private static void CheckAssignee(AlderWorkflowAssignee assignee)
    {
        if (!Enum.IsDefined(assignee.Kind) || assignee.Id is { } id && string.IsNullOrWhiteSpace(id) ||
            assignee.Label is { } label && (assignee.Id is null || string.IsNullOrWhiteSpace(label)))
            throw new InvalidDataException("审批对象需要有效的目录类型和 ID。");
    }

    private static void CheckSelections(IEnumerable<AlderWorkflowAssignee> selections, WorkflowAssigneeKind? requiredKind = null)
    {
        HashSet<(WorkflowAssigneeKind, string)> keys = [];
        foreach (var reference in selections)
        {
            if (reference?.Id is not { } id || requiredKind.HasValue && reference.Kind != requiredKind || !keys.Add((reference.Kind, id)))
                throw new InvalidDataException("所选对象需要唯一且有效的类型和 ID。");
            CheckAssignee(reference);
        }
    }

    private static ConditionRule ReadCondition(ConditionFile item, int version)
    {
        ConditionRule rule;
        if (version == 1)
        {
            var number = item.Number?.ToString(CultureInfo.InvariantCulture) ?? "";
            var date = item.Date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var time = item.Time?.ToString("HH:mm:ss.FFFFFFF", CultureInfo.InvariantCulture);
            rule = item.Field switch
            {
                LegacyConditionField.Amount when item.Number is not (< 0 or > 10_000_000) =>
                    new("Amount", WorkflowConditionValueKind.Number, item.Operator, number),
                LegacyConditionField.LeaveDuration when item.Number is not (< 0 or > 8_760) && item.Unit is { } unit && Enum.IsDefined(unit) =>
                    new("LeaveDuration", WorkflowConditionValueKind.Duration, item.Operator,
                        item.Number is null || unit == LegacyDurationUnit.Hour ? number : number + " 工作日"),
                LegacyConditionField.SubmittedAt => new("SubmittedAt", WorkflowConditionValueKind.DateTime, item.Operator,
                    (date + " " + time).Trim()),
                LegacyConditionField.RequestType when item.Type is { } text =>
                    new("RequestType", WorkflowConditionValueKind.Text, item.Operator, text),
                _ => throw new InvalidDataException("条件字段或阈值无效。")
            };
        }
        else
        {
            if (item.ValueKind is not { } kind || !Enum.IsDefined(kind) || !Enum.IsDefined(item.Operator) ||
                version < 5 && item.Value is null || item.Values?.Any(string.IsNullOrWhiteSpace) == true)
                throw new InvalidDataException("条件字段或比较值无效。");
            rule = new(item.FieldKey, kind, item.Operator, item.Value?.Text ?? "") { Values = item.Values?.ToImmutableArray() ?? [] };
        }
        if (version < 5 && !rule.Operators.Contains(item.Operator))
            throw new InvalidDataException("条件字段不支持该比较方式。");
        return rule;
    }
}

internal sealed record WorkflowFile(int SchemaVersion, Guid Id, string Name, WorkflowNodeFile[] Nodes, WorkflowEdgeFile[] Edges,
    string? TemplateVersion = null, string? BusinessProcess = null);
internal sealed record WorkflowEdgeFile(Guid From, WorkflowRoute Route, Guid To, string? Code = null, string? Name = null, int Priority = 0,
    WorkflowConditionMatch MatchMode = WorkflowConditionMatch.All, ConditionFile[]? Conditions = null);
internal sealed record WorkflowNodeFile(Guid Id, WorkflowNodeKind Kind, string Name, double X, double Y,
    ConditionFile? Condition = null, AlderWorkflowAssignee? Assignee = null, string[]? SignerIds = null,
    WorkflowApprovalType? ApprovalType = null, AlderWorkflowApprovalObject? ApprovalObject = null,
    AlderWorkflowDeadline? Deadline = null, string? Recipients = null, WorkflowSignerFile[]? Signers = null,
    AlderWorkflowAssignee[]? CopyRecipients = null, string? LegacyRecipients = null, WorkflowAssigneeKind? CopyRecipientKind = null,
    string? Description = null, string? ApprovalCategory = null, WorkflowCopyTiming? CopyTiming = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool IsReturn = false);
internal sealed record WorkflowSignerFile(
    [property: JsonPropertyName("Id")] string? Id = null,
    [property: JsonPropertyName("Name"), JsonIgnore(Condition = JsonIgnoreCondition.Never)] string? Name = null,
    WorkflowApprovalType? ApprovalType = null, AlderWorkflowApprovalObject? ApprovalObject = null,
    WorkflowAssigneeKind? Kind = null, [property: JsonPropertyName("id")] string? LegacyId = null, string? Label = null);
internal sealed record ConditionFile(WorkflowConditionOperator Operator, string? FieldKey = null, WorkflowConditionValueKind? ValueKind = null, WorkflowOperand? Value = null,
    LegacyConditionField? Field = null, decimal? Number = null, LegacyDurationUnit? Unit = null,
    DateOnly? Date = null, TimeOnly? Time = null, string? Type = null, string[]? Values = null);
[JsonConverter(typeof(WorkflowOperandConverter))]
internal readonly record struct WorkflowOperand(string Text, bool Numeric);

internal sealed class WorkflowOperandConverter : JsonConverter<WorkflowOperand>
{
    public override WorkflowOperand Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String) return new(reader.GetString()!, false);
        if (reader.TokenType != JsonTokenType.Number) throw new JsonException("比较值必须为文本或数值。");
        using var value = JsonDocument.ParseValue(ref reader);
        return new(value.RootElement.GetRawText(), true);
    }

    public override void Write(Utf8JsonWriter writer, WorkflowOperand value, JsonSerializerOptions options)
    {
        if (value.Numeric) writer.WriteRawValue(value.Text);
        else writer.WriteStringValue(value.Text);
    }
}

internal enum LegacyConditionField { Amount, LeaveDuration, SubmittedAt, RequestType }
internal enum LegacyDurationUnit { Hour, Workday }
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true,
    WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull, RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(WorkflowFile))]
internal sealed partial class WorkflowJsonContext : JsonSerializerContext;
