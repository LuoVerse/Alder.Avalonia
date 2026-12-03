using System.Text.Json.Serialization;

namespace Alder.Avalonia.Controls;

/// <summary>Identifies the catalog used by an approval or copy recipient.</summary>
public enum WorkflowAssigneeKind
{
    /// <summary>Identifies an item from the role catalog.</summary>
    Role,
    /// <summary>Identifies an item from the user catalog.</summary>
    Person
}

/// <summary>The approval directory represented in exported definitions.</summary>
public enum WorkflowApprovalType
{
    /// <summary>The approval is assigned to a user.</summary>
    User,
    /// <summary>The approval is assigned to a role.</summary>
    [JsonStringEnumMemberName("role")]
    Role
}

/// <summary>The selected directory entry. Its name is a display snapshot.</summary>
/// <param name="Id">The stable ID supplied by the host catalog.</param>
/// <param name="Name">The display name at save time, or null when a legacy name is unknown.</param>
public sealed record AlderWorkflowApprovalObject(
    [property: JsonPropertyName("Id")] string Id,
    [property: JsonPropertyName("Name"), JsonIgnore(Condition = JsonIgnoreCondition.Never)] string? Name);

/// <summary>A selectable approval assignee, identified by the host system's stable ID.</summary>
public sealed record WorkflowAssigneeOption(string Id, string DisplayName)
{
    internal object? SourceItem { get; init; }
    internal object PickerItem => SourceItem ?? this;
    internal bool IsUnavailable { get; init; }
}

/// <summary>A saved selection. The label remains available when the directory entry is missing.</summary>
/// <param name="Kind">The catalog containing the entry.</param>
/// <param name="Id">The stable entry ID, or null for a draft without a selection.</param>
/// <param name="Label">The most recently known display label.</param>
public sealed record AlderWorkflowAssignee(WorkflowAssigneeKind Kind, string? Id = null, string? Label = null)
{
    /// <summary>The user or role approval type in the exported definition.</summary>
    [JsonIgnore]
    public WorkflowApprovalType ApprovalType => ToApprovalType(Kind);

    /// <summary>The ID and display name of the selected entry, or null for an empty selection.</summary>
    [JsonIgnore]
    public AlderWorkflowApprovalObject? ApprovalObject => Id is { } id ? new(id, Label) : null;

    internal static WorkflowApprovalType ToApprovalType(WorkflowAssigneeKind kind) => kind switch
    {
        WorkflowAssigneeKind.Person => WorkflowApprovalType.User,
        WorkflowAssigneeKind.Role => WorkflowApprovalType.Role,
        _ => throw new InvalidDataException("审批对象类型无效。")
    };
}

/// <summary>Supplies the external role and person catalogs used by the workflow.</summary>
internal sealed class WorkflowAssigneeSources
{
    public WorkflowAssigneeSources(IEnumerable<WorkflowAssigneeOption> roles, IEnumerable<WorkflowAssigneeOption> people)
    {
        Roles = Snapshot(roles, nameof(roles));
        People = Snapshot(people, nameof(people));
    }

    public IReadOnlyList<WorkflowAssigneeOption> Roles { get; }
    public IReadOnlyList<WorkflowAssigneeOption> People { get; }
    internal WorkflowAssigneeKind DefaultSignerKind =>
        Roles.Count == 0 && People.Count > 0 ? WorkflowAssigneeKind.Person : WorkflowAssigneeKind.Role;

    internal IReadOnlyList<WorkflowAssigneeOption> For(WorkflowAssigneeKind kind) => kind == WorkflowAssigneeKind.Role ? Roles : People;

    internal WorkflowAssigneeOption? Find(WorkflowAssigneeKind kind, string? id) =>
        For(kind).FirstOrDefault(option => option.Id == id);

    internal WorkflowAssigneeOption? Find(AlderWorkflowAssignee selection) => Find(selection.Kind, selection.Id);

    internal string Name(AlderWorkflowAssignee selection) => Find(selection)?.DisplayName ?? selection.Label ?? selection.Id ?? "";

    internal AlderWorkflowAssignee WithCurrentLabel(AlderWorkflowAssignee selection) =>
        Find(selection) is { } option && selection.Label != option.DisplayName ? selection with { Label = option.DisplayName } : selection;

    internal void RefreshLabels(IEnumerable<WorkflowNode> nodes)
    {
        foreach (var node in nodes)
        {
            node.Assignee = WithCurrentLabel(node.Assignee);
            node.Escalation = WithCurrentLabel(node.Escalation);
            for (int i = 0; i < node.Signers.Length; i++)
                node.Signers[i] = WithCurrentLabel(node.Signers[i]);
            for (int i = 0; i < node.Recipients.Length; i++)
                node.Recipients[i] = WithCurrentLabel(node.Recipients[i]);
        }
    }

    private static IReadOnlyList<WorkflowAssigneeOption> Snapshot(IEnumerable<WorkflowAssigneeOption> source, string parameter)
    {
        ArgumentNullException.ThrowIfNull(source, parameter);
        var options = source.ToArray();
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var option in options)
        {
            if (option is null || string.IsNullOrWhiteSpace(option.Id) || string.IsNullOrWhiteSpace(option.DisplayName) || !ids.Add(option.Id))
                throw new ArgumentException("审批目录中的每一项都需要唯一的 ID 和有效的显示名称。", parameter);
        }
        return Array.AsReadOnly(options);
    }
}
