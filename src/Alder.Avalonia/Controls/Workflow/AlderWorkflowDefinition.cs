using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Alder.Avalonia.Controls;

/// <summary>An immutable workflow draft, including the graph, node settings, and canvas positions.</summary>
/// <param name="Id">The stable workflow identifier.</param>
/// <param name="Name">The workflow name.</param>
/// <param name="Nodes">The node definitions.</param>
/// <param name="Edges">The connections between nodes.</param>
public readonly record struct AlderWorkflowDefinition(Guid Id, string Name, ImmutableArray<AlderWorkflowNode> Nodes, ImmutableArray<AlderWorkflowEdge> Edges)
{
    /// <summary>The optional, host-assigned version label shown next to the workflow name.</summary>
    public string? TemplateVersion { get; init; }

    /// <summary>The optional display name of the business process this workflow applies to.</summary>
    public string? BusinessProcess { get; init; }

    /// <summary>Reads a workflow definition from JSON and upgrades supported older formats.</summary>
    public static AlderWorkflowDefinition FromJson(string json) => WorkflowPersistence.Parse(json);

    /// <summary>Writes the definition in Alder's versioned JSON format.</summary>
    public string ToJson() => WorkflowPersistence.Serialize(this);
}

/// <summary>One node in a workflow, with the settings that apply to its kind.</summary>
/// <param name="Id">The stable node identifier used by edges.</param>
/// <param name="Kind">The node's role in the graph.</param>
/// <param name="Name">The node's display name.</param>
/// <param name="X">The horizontal canvas position in DIPs.</param>
/// <param name="Y">The vertical canvas position in DIPs.</param>
/// <param name="Condition">The first comparison on the first matching output, for compatibility with single-rule definitions.</param>
/// <param name="Assignee">The selection for a single approval node.</param>
/// <param name="Deadline">The deadline settings for an approval node.</param>
/// <param name="Signers">References from the selected countersignature directory. Each role is stored as a single reference.</param>
/// <param name="CopyRecipients">Recipients selected for a copy node.</param>
/// <param name="CopyRecipientKind">The directory used by a copy node.</param>
/// <param name="LegacyRecipients">An unresolved free-text recipient list from an older definition.</param>
public sealed record AlderWorkflowNode(Guid Id, WorkflowNodeKind Kind, string Name, double X, double Y,
    AlderWorkflowCondition? Condition = null, AlderWorkflowAssignee? Assignee = null, AlderWorkflowDeadline? Deadline = null,
    ImmutableArray<AlderWorkflowAssignee> Signers = default, ImmutableArray<AlderWorkflowAssignee> CopyRecipients = default,
    WorkflowAssigneeKind? CopyRecipientKind = null, string? LegacyRecipients = null)
{
    /// <summary>The directory shared by the approval node's selected objects.</summary>
    [JsonIgnore]
    public WorkflowApprovalType? ApprovalType => Kind switch
    {
        WorkflowNodeKind.SingleApproval => Assignee?.ApprovalType,
        WorkflowNodeKind.Countersign when EffectiveSignerKind is { } kind => AlderWorkflowAssignee.ToApprovalType(kind),
        _ => null
    };

    /// <summary>The selected user's or role's ID and display name for a single approval.</summary>
    [JsonIgnore]
    public AlderWorkflowApprovalObject? ApprovalObject => Kind == WorkflowNodeKind.SingleApproval ? Assignee?.ApprovalObject : null;

    /// <summary>The countersignature directory, including when the draft has no selected signers.</summary>
    public WorkflowAssigneeKind? SignerKind { get; init; }

    internal WorkflowAssigneeKind? EffectiveSignerKind => SignerKind ?? (Signers.IsDefaultOrEmpty ? null : Signers[0]?.Kind);

    /// <summary>An optional description of the node in the design.</summary>
    public string? Description { get; init; }

    /// <summary>Optional approval category metadata retained for existing workflow definitions.</summary>
    public string? ApprovalCategory { get; init; }

    /// <summary>When the host sends this copy notification. An absent setting uses <see cref="WorkflowCopyTiming.OnArrival"/>.</summary>
    public WorkflowCopyTiming? CopyTiming { get; init; }
}

/// <summary>The notification timing stored by a copy node.</summary>
public enum WorkflowCopyTiming
{
    /// <summary>Sends when the workflow reaches the copy node.</summary>
    OnArrival,
    /// <summary>Sends when the preceding node completes.</summary>
    AfterPreviousNode
}

/// <summary>A directed connection from a node's output to another node.</summary>
/// <param name="From">The origin node ID.</param>
/// <param name="Route">The output on the origin node.</param>
/// <param name="To">The destination node ID, or <see cref="Guid.Empty"/> for an unconnected draft output.</param>
public readonly record struct AlderWorkflowEdge(Guid From, WorkflowRoute Route, Guid To)
{
    /// <summary>Stable output code, unique within <see cref="From"/>.</summary>
    public string Code { get; init; } = Route.ToString().ToLowerInvariant();
    /// <summary>Display name of this output.</summary>
    public string Name { get; init; } = WorkflowGraph.PortName(Route);
    /// <summary>Host-visible branch priority. Lower values come first.</summary>
    public int Priority { get; init; }
    /// <summary>Whether all or any of the comparisons are required.</summary>
    public WorkflowConditionMatch MatchMode { get; init; }
    /// <summary>Comparisons belonging to this output. A default array accepts the legacy node-level condition.</summary>
    public ImmutableArray<AlderWorkflowCondition> Conditions { get; init; }
}

/// <summary>How a host interprets a group of branch comparisons.</summary>
public enum WorkflowConditionMatch
{
    /// <summary>All comparisons must match.</summary>
    All,
    /// <summary>At least one comparison must match.</summary>
    Any
}

/// <summary>A comparison against a field from the host's condition catalog.</summary>
/// <param name="Operator">The comparison operation.</param>
/// <param name="FieldKey">The stable key of the request field.</param>
/// <param name="ValueKind">How the input and expected values are interpreted.</param>
/// <param name="Value">The comparison value in text form.</param>
public sealed record AlderWorkflowCondition(WorkflowConditionOperator Operator, string? FieldKey, WorkflowConditionValueKind ValueKind, string Value)
{
    /// <summary>Stable enum option IDs for a set comparison.</summary>
    public ImmutableArray<string> Values { get; init; } = [];

    /// <summary>Legacy scalar comparison helper for the original number, duration, timestamp and text formats. Hosts interpret branch groups and enums.</summary>
    public bool TryMatch(string? actual, out bool matches) => new ConditionRule(FieldKey, ValueKind, Operator, Value).TryMatch(actual, out matches);
}

/// <summary>The deadline and timeout behavior of an approval node.</summary>
/// <param name="Enabled">Whether the deadline applies. Drafts retain configured destinations when the deadline is disabled.</param>
/// <param name="Hours">The deadline in hours.</param>
/// <param name="Action">The host's timeout policy. RouteToNode uses the node's Timeout edge, AutoApprove follows Approve, and Return uses Reject to reach the sole end node.</param>
/// <param name="Escalation">The recipient when the timeout action escalates.</param>
public sealed record AlderWorkflowDeadline(bool Enabled, int Hours, WorkflowTimeoutAction Action, AlderWorkflowAssignee? Escalation = null);
