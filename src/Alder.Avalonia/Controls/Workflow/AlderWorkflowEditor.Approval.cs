using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderWorkflowEditor
{
    private void BuildApproval(StackPanel body, WorkflowNode node)
    {
        body.Spacing = 5;
        AddSection(body, node.Kind == WorkflowNodeKind.Countersign ? "会签人设置" : "审批人设置");
        if (node.Kind == WorkflowNodeKind.Countersign)
            AddSignerFields(body, node);
        else
            AddAssigneeFields(body, false, node.Assignee, selection => node.Assignee = selection);

        AddSection(body, "审批同意流转");
        body.Children.Add(InspectorField(ShowRejectRoutes ? "同意" : "下一步", "审批同意后流转至", RoutePicker(node, WorkflowRoute.Approve)));
        if (ShowRejectRoutes)
            body.Children.Add(InspectorField("拒绝", "审批拒绝后流转至", node.UsesRejectionEndOnTimeout
                ? AutomaticEndTarget() : RoutePicker(node, WorkflowRoute.Reject)));
        if (ShowApprovalDeadlines)
            BuildApprovalDeadline(body, node);
    }

    private void BuildApprovalDeadline(StackPanel body, WorkflowNode node)
    {
        AddSection(body, "审批时限");
        var deadline = new AlderSwitch { IsChecked = node.HasDeadline, Size = AlderSize.Small, HorizontalAlignment = HorizontalAlignment.Left };
        deadline.IsCheckedChanged += (_, _) => Edit(() => node.HasDeadline = deadline.IsChecked == true, rebuild: true);
        body.Children.Add(Field("启用审批时限", deadline));
        if (!node.HasDeadline) return;
        var hours = new AlderNumberField
        {
            Minimum = 1, Maximum = 720, Increment = 1, Value = node.Hours, FormatString = "0",
            ParsingNumberStyle = NumberStyles.Integer, FullWidth = true
        };
        hours.ValueChanged += (_, _) =>
        {
            if (hours.Value is { } value) Edit(() => node.Hours = (int)value);
        };
        body.Children.Add(Field("处理时限（小时）", hours));
        WorkflowTimeoutAction[] actions = node.Kind == WorkflowNodeKind.Countersign
            ? [WorkflowTimeoutAction.Remind, WorkflowTimeoutAction.Return, WorkflowTimeoutAction.RouteToNode]
            : [WorkflowTimeoutAction.Remind, WorkflowTimeoutAction.Escalate, WorkflowTimeoutAction.Return, WorkflowTimeoutAction.RouteToNode];
        body.Children.Add(Field("超时处理", Picker(actions.Select(action => action switch
        {
            WorkflowTimeoutAction.Remind => "提醒并继续等待",
            WorkflowTimeoutAction.Escalate => "转交指定审批对象",
            WorkflowTimeoutAction.Return => "结束流程",
            _ => "转到指定节点"
        }).ToArray(), Array.IndexOf(actions, node.TimeoutAction),
            index => Edit(() =>
            {
                node.TimeoutAction = actions[index];
                if (node.UsesTimeoutOutput) node.EnsureOutput(WorkflowRoute.Timeout);
            }, rebuild: true))));
        if (node.TimeoutAction == WorkflowTimeoutAction.Escalate)
            AddAssigneeFields(body, true, node.Escalation, selection => node.Escalation = selection);
        else if (node.UsesTimeoutOutput)
            body.Children.Add(Field("超时目标节点", RoutePicker(node, WorkflowRoute.Timeout)));
        else if (node.UsesRejectionEndOnTimeout)
            body.Children.Add(Field("超时结束节点", AutomaticEndTarget()));
    }

    private Control AutomaticEndTarget() => workflow.UniqueEndNode is { } end
        ? PickerIdentity(Glyph(WorkflowCanvas.IconKey(end.Kind), WorkflowCanvas.Tone(end.Kind), 14), end.Name)
        : Text(workflow.CanAddNode(WorkflowNodeKind.End) ? "请添加结束节点" : "请保留一个结束节点", 11, "AlderMuted");

    private static Grid InspectorField(string name, string caption, Control control, string? description = null)
    {
        var field = Field(name, control, description, stacked: true);
        field.RowSpacing = 3;
        if (field.Children[0] is AlderLabel { Content: AccessText label }) label.Text = caption;
        return field;
    }

    private static AlderRadioGroup RecipientKindChoices(WorkflowAssigneeKind? selected, Action<WorkflowAssigneeKind> apply)
    {
        var group = new AlderRadioGroup
        {
            Orientation = Orientation.Horizontal,
            Spacing = 7, HorizontalAlignment = HorizontalAlignment.Left
        };
        foreach (var (kind, label) in new[] { (WorkflowAssigneeKind.Person, "指定人员"), (WorkflowAssigneeKind.Role, "指定角色") })
        {
            var item = new AlderRadioButton
            {
                Content = label, Height = 24, FontSize = 11, Padding = new Thickness(4, 1)
            };
            item.Classes.Add("card");
            item.Classes.Add("workflow-inspector-choice");
            AlderChoiceGroup.SetKey(item, kind.ToString());
            group.Children.Add(item);
        }
        group.SelectedKeys = selected is { } kindSelection ? [kindSelection.ToString()] : [];
        group.PropertyChanged += (_, change) =>
        {
            if (change.Property == AlderChoiceGroup.SelectedKeysProperty &&
                Enum.TryParse<WorkflowAssigneeKind>(group.SelectedKeys.FirstOrDefault(), out var kind)) apply(kind);
        };
        return group;
    }
}
