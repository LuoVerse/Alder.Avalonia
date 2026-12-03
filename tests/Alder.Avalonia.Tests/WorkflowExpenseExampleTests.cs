using System.Globalization;
using System.Text.Json;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Gallery.ViewModels;
using Avalonia.Headless.XUnit;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowExpenseExampleTests
{
    [AvaloniaTheory]
    [InlineData(WorkflowExampleKind.Loan, "loan", 10000)]
    [InlineData(WorkflowExampleKind.Travel, "travel", 20000)]
    [InlineData(WorkflowExampleKind.Reimbursement, "reimbursement", 50000)]
    public void EachExpenseExampleUsesOneComparisonAndTwoRoutes(WorkflowExampleKind kind, string entryCode, int limit)
    {
        var template = WorkflowExampleData.CreateExpenseTemplate(kind, Label);
        var amountField = Assert.Single(WorkflowExampleData.ExpenseFields(Label));
        Assert.Equal("amountCny", amountField.Id);
        var start = template.Nodes.Single(node => node.Kind == WorkflowNodeKind.Start);
        var amountNode = Assert.Single(template.Nodes, node => node.Kind == WorkflowNodeKind.Condition);
        var entry = Assert.Single(template.Edges, edge => edge.From == start.Id);
        Assert.Equal(entryCode, entry.Code);

        var restored = AlderWorkflowDefinition.FromJson(template.ToJson());
        Assert.Equal(kind, WorkflowExampleData.IdentifyExample(restored with { Name = "Renamed", BusinessProcess = "Renamed" }));
        var editor = new AlderWorkflowEditor
        {
            Workflow = restored, ShowRejectRoutes = false, ShowAdvancedBranchConfiguration = false,
            AllowedTimeoutActions = [WorkflowTimeoutAction.AutoApprove, WorkflowTimeoutAction.Wait, WorkflowTimeoutAction.RouteToNode],
            UserItems = WorkflowExampleData.Users(Label), RoleItems = WorkflowExampleData.Roles(Label),
            ConditionalTypes = WorkflowExampleData.ExpenseFields(Label)
        };
        Assert.Empty(editor.ValidateWorkflow());

        var snapshot = editor.GetWorkflow();
        Assert.Equal(template.Nodes.Select(node => node.Id), snapshot.Nodes.Select(node => node.Id));
        Assert.Equal(SortedRoutes(template), SortedRoutes(snapshot));
        var outputs = snapshot.Edges.Where(edge => edge.From == amountNode.Id).ToArray();
        Assert.Equal(2, outputs.Length);
        var higher = Assert.Single(outputs, edge => edge.Route == WorkflowRoute.Match);
        var regular = Assert.Single(outputs, edge => edge.Route == WorkflowRoute.Otherwise);
        Assert.Empty(regular.Conditions);
        Assert.NotEqual(regular.To, higher.To);
        var rule = Assert.Single(higher.Conditions);
        Assert.Equal(("amountCny", WorkflowConditionValueKind.Number, WorkflowConditionOperator.Greater), (rule.FieldKey, rule.ValueKind, rule.Operator));

        foreach (var (amount, expected) in new[] { (limit - .01m, regular.To), ((decimal)limit, regular.To), (limit + .01m, higher.To) })
        {
            Assert.True(rule.TryMatch(amount.ToString(CultureInfo.InvariantCulture), out bool matches));
            Assert.Equal(expected, matches ? higher.To : regular.To);
        }

        var nodes = snapshot.Nodes.ToDictionary(node => node.Id);
        Assert.Equal(amountNode.Id, FollowApprovals(entry.To, "role.applicant-department-head"));
        var copy = snapshot.Nodes.Single(node => node.Kind == WorkflowNodeKind.Copy);
        Assert.Equal(copy.Id, FollowApprovals(regular.To, "role.finance", "role.general-manager"));
        Assert.Equal(copy.Id, FollowApprovals(higher.To, "role.finance", "role.manager", "role.chairperson"));
        Assert.Equal(WorkflowAssigneeKind.Role, copy.CopyRecipientKind);
        Assert.Equal("role.cashier", Assert.Single(copy.CopyRecipients).Id);
        var finish = Assert.Single(snapshot.Edges, edge => edge.From == copy.Id);
        Assert.Equal((WorkflowRoute.Next, WorkflowNodeKind.End), (finish.Route, nodes[finish.To].Kind));

        using var json = JsonDocument.Parse(snapshot.ToJson());
        var value = json.RootElement.GetProperty("edges").EnumerateArray().Single(
            edge => edge.GetProperty("from").GetGuid() == amountNode.Id && edge.GetProperty("code").GetString() == higher.Code)
            .GetProperty("conditions")[0].GetProperty("value");
        Assert.Equal(JsonValueKind.Number, value.ValueKind);
        Assert.Equal(limit, value.GetInt32());

        Guid FollowApprovals(Guid nodeId, params string[] roleIds)
        {
            foreach (string id in roleIds)
            {
                var node = nodes[nodeId];
                Assert.Equal(WorkflowNodeKind.SingleApproval, node.Kind);
                Assert.Equal((WorkflowAssigneeKind.Role, id), (node.Assignee!.Kind, node.Assignee.Id));
                Assert.NotNull(node.Deadline);
                Assert.Equal((false, 24, WorkflowTimeoutAction.Wait), (node.Deadline.Enabled, node.Deadline.Hours, node.Deadline.Action));
                var outgoing = Assert.Single(snapshot.Edges, edge => edge.From == nodeId);
                Assert.Equal(WorkflowRoute.Approve, outgoing.Route);
                nodeId = outgoing.To;
            }
            return nodeId;
        }
    }

    private static IEnumerable<(Guid Source, string Code, WorkflowRoute Route, Guid Target, int Priority)> SortedRoutes(AlderWorkflowDefinition definition) =>
        definition.Edges.OrderBy(edge => edge.From).ThenBy(edge => edge.Code, StringComparer.Ordinal)
            .Select(edge => (edge.From, edge.Code, edge.Route, edge.To, edge.Priority));

    private static string Label(string key) => key;
}
