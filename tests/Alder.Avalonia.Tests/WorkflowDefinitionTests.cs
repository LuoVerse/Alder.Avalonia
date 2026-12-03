using System.Text.Json;
using Alder.Avalonia.Controls;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowDefinitionTests
{
    [Fact]
    public void DescriptionsAndApprovalCategoriesAreOptionalNodeMetadata()
    {
        var approval = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.SingleApproval, "Review", 18, 42)
        {
            Description = "Review expenses over the configured threshold.",
            ApprovalCategory = "finance"
        };
        var custom = approval with { Id = Guid.NewGuid(), ApprovalCategory = "host/custom" };
        var finish = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "End", 240, 42);
        var template = new AlderWorkflowDefinition(Guid.NewGuid(), "Expense", [approval, custom, finish], []);

        var json = template.ToJson();
        using var document = JsonDocument.Parse(json);
        Assert.Equal(7, document.RootElement.GetProperty("schemaVersion").GetInt32());
        Assert.False(document.RootElement.GetProperty("nodes")[2].TryGetProperty("approvalCategory", out _));
        Assert.False(document.RootElement.GetProperty("nodes")[2].TryGetProperty("description", out _));
        var restored = AlderWorkflowDefinition.FromJson(json);
        Assert.Equal(approval.Description, restored.Nodes[0].Description);
        Assert.Equal("finance", restored.Nodes[0].ApprovalCategory);
        Assert.Equal("host/custom", restored.Nodes[1].ApprovalCategory);
        Assert.Null(restored.Nodes[2].Description);
    }

    [Fact]
    public void VersionFiveApprovalReferencesUpgradeToTypedObjects()
    {
        var legacy = $$"""
        {
          "schemaVersion": 5,
          "id": "{{Guid.NewGuid()}}",
          "name": "Approval",
          "nodes": [
            { "id": "{{Guid.NewGuid()}}", "kind": "SingleApproval", "name": "Review", "x": 0, "y": 0,
              "assignee": { "kind": "Person", "id": "42", "label": "Chen" } },
            { "id": "{{Guid.NewGuid()}}", "kind": "SingleApproval", "name": "Draft", "x": 0, "y": 0,
              "assignee": { "kind": "Person" } },
            { "id": "{{Guid.NewGuid()}}", "kind": "Countersign", "name": "Finance", "x": 0, "y": 0,
              "signers": [ { "kind": "Role", "id": "42", "label": "Finance" }, { "kind": "Role", "id": "107" } ] }
          ],
          "edges": []
        }
        """;
        var imported = AlderWorkflowDefinition.FromJson(legacy);
        var json = imported.ToJson();
        using var document = JsonDocument.Parse(json);
        var nodes = document.RootElement.GetProperty("nodes");
        Assert.Equal("User", nodes[0].GetProperty("approvalType").GetString());
        Assert.Equal("42", nodes[0].GetProperty("approvalObject").GetProperty("Id").GetString());
        Assert.Equal("Chen", nodes[0].GetProperty("approvalObject").GetProperty("Name").GetString());
        Assert.False(nodes[0].TryGetProperty("assignee", out _));
        Assert.Equal("User", nodes[1].GetProperty("approvalType").GetString());
        Assert.False(nodes[1].TryGetProperty("approvalObject", out _));
        Assert.Equal("role", nodes[2].GetProperty("approvalType").GetString());
        Assert.False(nodes[2].TryGetProperty("approvalObject", out _));
        var signers = nodes[2].GetProperty("signers");
        Assert.Equal(2, signers[0].EnumerateObject().Count());
        Assert.Equal("42", signers[0].GetProperty("Id").GetString());
        Assert.Equal("Finance", signers[0].GetProperty("Name").GetString());
        Assert.Equal("107", signers[1].GetProperty("Id").GetString());
        Assert.Equal(JsonValueKind.Null, signers[1].GetProperty("Name").ValueKind);
        Assert.Equal(json, AlderWorkflowDefinition.FromJson(json).ToJson());
    }

    [Fact]
    public void VersionSixCountersignersUpgradeOnlyWhenTheyShareOneDirectory()
    {
        var file = $$"""
        {
          "schemaVersion": 6,
          "id": "{{Guid.NewGuid()}}",
          "name": "Approval",
          "nodes": [
            { "id": "{{Guid.NewGuid()}}", "kind": "Countersign", "name": "Review", "x": 0, "y": 0,
              "signers": [
                { "approvalType": "User", "approvalObject": { "Id": "42", "Name": "Chen" } },
                { "approvalType": "User", "approvalObject": { "Id": "107", "Name": "Shen" } }
              ] }
          ],
          "edges": []
        }
        """;
        var imported = AlderWorkflowDefinition.FromJson(file);
        var snapshot = Assert.Single(imported.Nodes);
        Assert.Equal(WorkflowApprovalType.User, snapshot.ApprovalType);
        using var document = JsonDocument.Parse(imported.ToJson());
        var node = document.RootElement.GetProperty("nodes")[0];
        Assert.Equal("User", node.GetProperty("approvalType").GetString());
        var signers = node.GetProperty("signers");
        Assert.Equal("42", signers[0].GetProperty("Id").GetString());
        Assert.Equal("Shen", signers[1].GetProperty("Name").GetString());
        Assert.All(signers.EnumerateArray(), signer => Assert.Equal(2, signer.EnumerateObject().Count()));

        var mixed = file.Replace("\"User\", \"approvalObject\": { \"Id\": \"107\"", "\"role\", \"approvalObject\": { \"Id\": \"107\"", StringComparison.Ordinal);
        Assert.Contains("同一类型", Assert.Throws<InvalidDataException>(() => AlderWorkflowDefinition.FromJson(mixed)).Message);
        var mismatched = snapshot with { SignerKind = WorkflowAssigneeKind.Role };
        Assert.Throws<InvalidDataException>(() => (imported with { Nodes = [mismatched] }).ToJson());
    }

    [Fact]
    public void ParallelOutputsRoundTripTypedOperandsAndIndependentGroups()
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Start", 40, 20);
        var branch = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, "Budget", 40, 140);
        var finance = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Countersign, "Finance", 120.5, 260.75,
            Signers: [new(WorkflowAssigneeKind.Role, "finance", "Finance team")]);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "End", 40, 400);
        var definition = new AlderWorkflowDefinition(Guid.NewGuid(), "Expense", [start, branch, finance, end],
        [
            new(start.Id, WorkflowRoute.Next, branch.Id),
            new(branch.Id, WorkflowRoute.Match, finance.Id)
            {
                Code = "large", Name = "High value", Priority = 10, MatchMode = WorkflowConditionMatch.Any,
                Conditions =
                [
                    new(WorkflowConditionOperator.Greater, "amountCny", WorkflowConditionValueKind.Number, "100000"),
                    new(WorkflowConditionOperator.In, "region", WorkflowConditionValueKind.Enum, "") { Values = ["east", "west"] }
                ]
            },
            new(branch.Id, WorkflowRoute.Match, finance.Id)
            {
                Code = "next", Name = "Export", Priority = 20,
                Conditions = [new(WorkflowConditionOperator.Equal, "region", WorkflowConditionValueKind.Enum, "overseas")]
            },
            new(branch.Id, WorkflowRoute.Otherwise, end.Id) { Code = "default", Name = "Standard" },
            new(finance.Id, WorkflowRoute.Approve, end.Id)
        ]);
        var json = definition.ToJson();
        using var document = JsonDocument.Parse(json);
        var highValue = document.RootElement.GetProperty("edges").EnumerateArray().Single(edge => edge.GetProperty("code").GetString() == "large");
        var operands = highValue.GetProperty("conditions");
        Assert.Equal(100000m, operands[0].GetProperty("value").GetDecimal());
        Assert.Equal("east", operands[1].GetProperty("values")[0].GetString());
        Assert.False(operands[1].TryGetProperty("value", out _));

        var restored = AlderWorkflowDefinition.FromJson(json);
        var reviewed = restored.Nodes.Single(node => node.Id == finance.Id);
        Assert.Equal(120.5, reviewed.X);
        Assert.Equal(260.75, reviewed.Y);
        Assert.Equal(new AlderWorkflowAssignee(WorkflowAssigneeKind.Role, "finance", "Finance team"), Assert.Single(reviewed.Signers));
        var outputs = restored.Edges.Where(edge => edge.From == branch.Id && edge.To == finance.Id).ToArray();
        Assert.Equal(2, outputs.Length);
        Assert.Equal(("large", "High value", 10, WorkflowConditionMatch.Any), (outputs[0].Code, outputs[0].Name, outputs[0].Priority, outputs[0].MatchMode));
        Assert.Equal("100000", outputs[0].Conditions[0].Value);
        Assert.Equal(["east", "west"], outputs[0].Conditions[1].Values.ToArray());
        Assert.Equal(("next", 20, WorkflowConditionMatch.All), (outputs[1].Code, outputs[1].Priority, outputs[1].MatchMode));
        Assert.Equal("overseas", Assert.Single(outputs[1].Conditions).Value);
        Assert.Contains(restored.Edges, edge => edge.From == start.Id && edge.Code == "next");

        var graph = WorkflowPersistence.Restore(restored);
        var issues = graph.Validate(new([new("finance", "Renamed team")], []), new Dictionary<string, WorkflowConditionOption>
        {
            ["amountCny"] = new("amountCny", "Amount", WorkflowConditionValueKind.Number),
            ["region"] = new("region", "Region", WorkflowConditionValueKind.Enum)
            {
                Options = [new("east", "East"), new("west", "West"), new("overseas", "Overseas")]
            }
        }, showReject: false, showDeadline: false);
        Assert.Empty(issues);
    }

    [Fact]
    public void IncompleteOutputsReopenAndReportIndependentDesignIssues()
    {
        var unknownTarget = Guid.NewGuid();
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Start", 40, 20);
        var branch = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, "Budget", 40, 140);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "End", 40, 400);
        var draft = new AlderWorkflowDefinition(Guid.NewGuid(), "Draft", [start, branch, end],
        [
            new(start.Id, WorkflowRoute.Next, branch.Id),
            new(branch.Id, WorkflowRoute.Match, unknownTarget)
            {
                Code = "amount", Conditions = [new(WorkflowConditionOperator.Greater, "amount", WorkflowConditionValueKind.Number, "12x")]
            },
            new(branch.Id, WorkflowRoute.Match, Guid.Empty)
            {
                Code = "amount", Conditions = [new(WorkflowConditionOperator.Equal, null, WorkflowConditionValueKind.Auto, "")]
            },
            new(branch.Id, WorkflowRoute.Otherwise, end.Id) { Code = "standard" },
            new(branch.Id, WorkflowRoute.Otherwise, end.Id) { Code = "fallback" }
        ]);
        var restored = AlderWorkflowDefinition.FromJson(draft.ToJson());
        Assert.Equal(5, restored.Edges.Length);
        var parallel = restored.Edges.Where(edge => edge.Code == "amount").ToArray();
        Assert.Equal(unknownTarget, parallel[0].To);
        Assert.Equal("12x", Assert.Single(parallel[0].Conditions).Value);
        Assert.Equal(Guid.Empty, parallel[1].To);
        var issues = WorkflowPersistence.Restore(restored).Validate(new([], []),
            new Dictionary<string, WorkflowConditionOption> { ["amount"] = new("amount", "Amount", WorkflowConditionValueKind.Number) });
        Assert.Contains(issues, issue => issue.Contains("目标节点不存在"));
        Assert.Contains(issues, issue => issue.Contains("出线编码") && issue.Contains("重复"));
        Assert.Contains(issues, issue => issue.Contains("默认") && issue.Contains("重复"));
        Assert.Contains(issues, issue => issue.Contains("比较值"));
        Assert.Contains(issues, issue => issue.Contains("选择判断字段"));
    }

    [Fact]
    public void EmptyCopyDraftKeepsItsChosenDirectoryAndUnresolvedLegacyText()
    {
        var copy = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Copy, "Notify", 0, 0,
            CopyRecipientKind: WorkflowAssigneeKind.Role, LegacyRecipients: "Accounts payable");
        var definition = new AlderWorkflowDefinition(Guid.NewGuid(), "Draft", [copy], []);
        var reopened = Assert.Single(AlderWorkflowDefinition.FromJson(definition.ToJson()).Nodes);
        Assert.Equal(WorkflowAssigneeKind.Role, reopened.CopyRecipientKind);
        Assert.Equal("Accounts payable", reopened.LegacyRecipients);
        Assert.Empty(reopened.CopyRecipients);
    }

    [Fact]
    public void SavingANumericThresholdNeverRoundsItsFractionalDigits()
    {
        var branch = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, "Rate", 0, 0);
        var draft = new AlderWorkflowDefinition(Guid.NewGuid(), "Rate", [branch],
        [
            new(branch.Id, WorkflowRoute.Match, Guid.Empty)
            {
                Conditions = [new(WorkflowConditionOperator.Greater, "rate", WorkflowConditionValueKind.Number,
                    "+000.1234567890123456789012345678901234")]
            }
        ]);
        var json = draft.ToJson();
        Assert.Contains("0.1234567890123456789012345678901234", json);
        var saved = AlderWorkflowDefinition.FromJson(json);
        Assert.Equal("0.1234567890123456789012345678901234", saved.Edges[0].Conditions[0].Value);
    }

    [Fact]
    public void LegacyTemplateWithTwoEndsCanBeEditedAndValidationRequiresOneEnd()
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Start", 0, 0);
        var approval = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.SingleApproval, "Review", 30, 90,
            Assignee: new(WorkflowAssigneeKind.Role, "finance"));
        var accept = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Accepted", 30, 180);
        var reject = accept with { Id = Guid.NewGuid(), Name = "Rejected", X = 300 };
        var definition = new AlderWorkflowDefinition(Guid.NewGuid(), "Expense", [start, approval, accept, reject],
            [new(start.Id, WorkflowRoute.Next, approval.Id), new(approval.Id, WorkflowRoute.Approve, accept.Id), new(approval.Id, WorkflowRoute.Reject, reject.Id)]);
        var imported = AlderWorkflowDefinition.FromJson(definition.ToJson());
        Assert.Equal(2, imported.Nodes.Count(node => node.Kind == WorkflowNodeKind.End));
        Assert.Contains(imported.Edges, edge => edge.Route == WorkflowRoute.Reject && edge.To == reject.Id);
        var graph = WorkflowPersistence.Restore(imported);
        var issues = graph.Validate(new([new("finance", "Finance")], []), new Dictionary<string, WorkflowConditionOption>(), showReject: false);
        Assert.Equal("工作流只能有一个结束节点。", Assert.Single(issues));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void OldNodeRuleAndRecipientShapesUpgradeToEditableOutputs(int version)
    {
        var condition = version == 1
            ? """{"operator":"Greater","field":"Amount","number":10000}"""
            : """{"operator":"Greater","fieldKey":"Amount","valueKind":"Number","value":"10000"}""";
        var signerProperty = version < 3 ? "signerIds" : "signers";
        var signers = version < 3 ? """["user-1","user-2"]"""
            : """[{"kind":"Person","id":"user-1"},{"kind":"Person","id":"user-2"}]""";
        var start = Guid.NewGuid();
        var branch = Guid.NewGuid();
        var approve = Guid.NewGuid();
        var end = Guid.NewGuid();
        var json = $$"""
            {
              "schemaVersion":{{version}}, "id":"{{Guid.NewGuid()}}", "name":"Imported",
              "nodes":[
                {"id":"{{start}}","kind":"Start","name":"Start","x":10,"y":10},
                {"id":"{{branch}}","kind":"Condition","name":"Amount","x":10,"y":120,"condition":{{condition}}},
                {"id":"{{approve}}","kind":"Countersign","name":"Review","x":10,"y":240,"{{signerProperty}}":{{signers}},
                 "deadline":{"enabled":true,"hours":48,"action":"Remind"} },
                {"id":"{{end}}","kind":"End","name":"End","x":10,"y":360}
              ],
              "edges":[
                {"from":"{{start}}","route":"Next","to":"{{branch}}"},
                {"from":"{{branch}}","route":"Match","to":"{{approve}}"},
                {"from":"{{branch}}","route":"Otherwise","to":"{{end}}"},
                {"from":"{{approve}}","route":"Approve","to":"{{end}}"}
              ]
            }
            """;
        var imported = AlderWorkflowDefinition.FromJson(json);
        Assert.Null(imported.TemplateVersion);
        Assert.Null(imported.BusinessProcess);
        var reloaded = AlderWorkflowDefinition.FromJson(imported.ToJson());
        var match = reloaded.Edges.Single(edge => edge.From == branch && edge.Code == "match");
        Assert.Equal(approve, match.To);
        var comparison = Assert.Single(match.Conditions);
        Assert.Equal(("Amount", WorkflowConditionOperator.Greater, "10000"), (comparison.FieldKey, comparison.Operator, comparison.Value));
        Assert.Equal("10000", reloaded.Nodes.Single(node => node.Id == branch).Condition?.Value);
        Assert.Equal(2, reloaded.Nodes.Single(node => node.Id == approve).Signers.Length);
        Assert.Equal(version < 4, reloaded.Edges.Any(edge => edge.From == approve && edge.Route == WorkflowRoute.Reject && edge.To == end));
        Assert.Contains(reloaded.Edges, edge => edge.From == branch && edge.Code == "otherwise" && edge.To == end);
    }
}
