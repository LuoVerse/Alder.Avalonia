using Alder.Avalonia.Controls;

namespace Alder.Avalonia.Gallery.ViewModels;

internal static class WorkflowExampleData
{
    public static WorkflowAssigneeOption[] Users(Func<string, string> text) =>
    [
        new("person.lin", text("WorkflowExampleLin")),
        new("person.shen", text("WorkflowExampleShen")),
        new("person.zhou", text("WorkflowExampleZhou")),
        new("person.chen", text("WorkflowExampleChen"))
    ];

    public static WorkflowAssigneeOption[] Roles(Func<string, string> text) =>
    [
        new("role.finance", text("WorkflowExampleFinance")),
        new("role.applicant-department-head", text("WorkflowExampleDepartmentHead"))
    ];

    public static WorkflowConditionOption[] Conditions(Func<string, string> text) =>
    [
        new("amountCny", text("WorkflowExampleAmount"), WorkflowConditionValueKind.Number) { Unit = text("WorkflowExampleCurrencyUnit") },
        new("duration", text("WorkflowExampleDuration"), WorkflowConditionValueKind.Number) { Unit = text("WorkflowExampleHoursUnit") },
        new("quantity", text("WorkflowExampleQuantity"), WorkflowConditionValueKind.Number) { Unit = text("WorkflowExampleItemsUnit") }
    ];

    public static AlderWorkflowDefinition Create(Func<string, string> text, Func<string, string>? catalogId = null)
    {
        string Id(string key) => catalogId?.Invoke(key) ?? key;

        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, text("WorkflowExampleSubmit"), 18, 306);
        var branch = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, text("WorkflowExampleReviewPath"), 226, 306)
            { Description = text("WorkflowExampleReviewDescription") };
        var finance = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Countersign, text("WorkflowExampleFinanceReview"), 466, 185,
            Deadline: new(true, 24, WorkflowTimeoutAction.RouteToNode),
            Signers: [new(WorkflowAssigneeKind.Role, Id("role.finance"), text("WorkflowExampleFinance"))])
            { Description = text("WorkflowExampleFinanceDescription") };
        var manager = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.SingleApproval, text("WorkflowExampleManagerReview"), 466, 427,
            Assignee: new(WorkflowAssigneeKind.Person, Id("person.zhou"), text("WorkflowExampleZhou")))
            { Description = text("WorkflowExampleManagerDescription") };
        var copy = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Copy, text("WorkflowExampleNotify"), 704, 306,
            CopyRecipients:
            [
                new(WorkflowAssigneeKind.Person, Id("person.lin"), text("WorkflowExampleLin")),
                new(WorkflowAssigneeKind.Person, Id("person.shen"), text("WorkflowExampleShen"))
            ],
            CopyRecipientKind: WorkflowAssigneeKind.Person)
            { Description = text("WorkflowExampleNotifyDescription") };
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, text("WorkflowExampleFinish"), 916, 306);
        return new(Guid.NewGuid(), text("WorkflowExampleName"), [start, branch, finance, manager, copy, end],
        [
            new(start.Id, WorkflowRoute.Next, branch.Id),
            new(branch.Id, WorkflowRoute.Match, finance.Id)
            {
                Code = "high-amount", Name = text("WorkflowExampleHighAmount"), Priority = 10,
                Conditions = [new(WorkflowConditionOperator.AtLeast, "amountCny", WorkflowConditionValueKind.Number, "50000")]
            },
            new(branch.Id, WorkflowRoute.Otherwise, manager.Id)
                { Code = "standard", Name = text("WorkflowExampleStandard"), Priority = 20 },
            new(finance.Id, WorkflowRoute.Approve, copy.Id),
            new(finance.Id, WorkflowRoute.Timeout, manager.Id)
                { Code = "timeout", Name = text("WorkflowExampleTimeout") },
            new(manager.Id, WorkflowRoute.Approve, copy.Id),
            new(copy.Id, WorkflowRoute.Next, end.Id)
        ])
        {
            TemplateVersion = "v1.0",
            BusinessProcess = text("WorkflowExampleBusinessProcess")
        };
    }
}
