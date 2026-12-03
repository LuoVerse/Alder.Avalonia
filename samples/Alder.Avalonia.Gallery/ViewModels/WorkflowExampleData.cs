using System.Globalization;
using Alder.Avalonia.Controls;

namespace Alder.Avalonia.Gallery.ViewModels;

public enum WorkflowExampleKind { Leave, Reimbursement, Travel, Loan }

internal static class WorkflowExampleData
{
    private static readonly ExpenseCategory[] ExpenseCategories =
    [
        new(WorkflowExampleKind.Loan, "loan", "WorkflowExampleExpenseLoan", 10_000),
        new(WorkflowExampleKind.Travel, "travel", "WorkflowExampleExpenseTravel", 20_000),
        new(WorkflowExampleKind.Reimbursement, "reimbursement", "WorkflowExampleExpenseReimbursement", 50_000)
    ];

    private sealed record ExpenseCategory(WorkflowExampleKind Kind, string Code, string LabelKey, int Limit);

    public static string ExampleLabelKey(WorkflowExampleKind kind) => kind == WorkflowExampleKind.Leave
        ? "WorkflowExampleLeaveBusinessProcess" : ExpenseCategories.Single(category => category.Kind == kind).LabelKey;

    public static WorkflowExampleKind? IdentifyExample(AlderWorkflowDefinition definition)
    {
        if (definition.Nodes.FirstOrDefault(node => node.Kind == WorkflowNodeKind.Start) is { } start)
        {
            var code = definition.Edges.FirstOrDefault(edge => edge.From == start.Id && edge.Route == WorkflowRoute.Next).Code;
            // The entry output code survives edits to the amount and translations of the business name.
            if (ExpenseCategories.FirstOrDefault(category => category.Code == code) is { } expense)
                return expense.Kind;
        }
        return definition.Edges.Any(edge => !edge.Conditions.IsDefaultOrEmpty &&
            edge.Conditions.Any(rule => rule.FieldKey is "paidLeave" or "leaveDays")) ? WorkflowExampleKind.Leave : null;
    }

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
        new("role.applicant-department-head", text("WorkflowExampleDepartmentHead")),
        new("role.hr", text("WorkflowExampleHrRole")),
        new("role.general-manager", text("WorkflowExampleGeneralManagerRole")),
        new("role.manager", text("WorkflowExampleManagerRole")),
        new("role.chairperson", text("WorkflowExampleChairpersonRole")),
        new("role.cashier", text("WorkflowExampleCashierRole"))
    ];

    public static WorkflowConditionOption[] Conditions(Func<string, string> text) =>
    [
        new("amountCny", text("WorkflowExampleAmount"), WorkflowConditionValueKind.Number) { Unit = text("WorkflowExampleCurrencyUnit") },
        new("duration", text("WorkflowExampleDuration"), WorkflowConditionValueKind.Number) { Unit = text("WorkflowExampleHoursUnit") },
        new("quantity", text("WorkflowExampleQuantity"), WorkflowConditionValueKind.Number) { Unit = text("WorkflowExampleItemsUnit") }
    ];

    public static WorkflowConditionOption[] LeaveFields(Func<string, string> text) =>
    [
        new("paidLeave", text("WorkflowExamplePaidLeave"), WorkflowConditionValueKind.Enum)
        {
            Options = [new("yes", text("WorkflowExampleYes")), new("no", text("WorkflowExampleNo"))]
        },
        new("leaveDays", text("WorkflowExampleLeaveDays"), WorkflowConditionValueKind.Number) { Unit = text("WorkflowExampleDaysUnit") }
    ];

    public static WorkflowConditionOption[] ExpenseFields(Func<string, string> text) =>
    [
        new("amountCny", text("WorkflowExampleAmount"), WorkflowConditionValueKind.Number) { Unit = text("WorkflowExampleCurrencyUnit") }
    ];

    public static AlderWorkflowDefinition CreateLeaveTemplate(Func<string, string> text)
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, text("WorkflowExampleLeaveStart"), 12, 320);
        var paid = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, text("WorkflowExamplePaidLeave"), 228, 320);
        var duration = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, text("WorkflowExampleLongLeave"), 448, 164);
        var manager = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.SingleApproval, text("WorkflowExampleLeaveManagerApproval"), 674, 423,
            Assignee: new(WorkflowAssigneeKind.Person, "person.zhou", text("WorkflowExampleZhou")),
            Deadline: new(true, 24, WorkflowTimeoutAction.AutoApprove));
        var hr = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Countersign, text("WorkflowExampleHrReview"), 674, 156,
            Deadline: new(true, 48, WorkflowTimeoutAction.RouteToNode),
            Signers: [new(WorkflowAssigneeKind.Role, "role.hr", text("WorkflowExampleHrRole"))]);
        var alternate = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.SingleApproval, text("WorkflowExampleBackupReview"), 894, 42,
            Assignee: new(WorkflowAssigneeKind.Person, "person.chen", text("WorkflowExampleChen")),
            Deadline: new(true, 24, WorkflowTimeoutAction.Wait));
        var copy = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Copy, text("WorkflowExampleLeaveCopy"), 1096, 320,
            CopyRecipients: [new(WorkflowAssigneeKind.Person, "person.lin", text("WorkflowExampleLin"))],
            CopyRecipientKind: WorkflowAssigneeKind.Person) { CopyTiming = WorkflowCopyTiming.OnArrival };
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, text("WorkflowExampleFinish"), 1300, 320);
        return new(Guid.NewGuid(), text("WorkflowExampleLeaveTemplate"), [start, paid, duration, manager, hr, alternate, copy, end],
        [
            new(start.Id, WorkflowRoute.Next, paid.Id),
            new(paid.Id, WorkflowRoute.Match, duration.Id)
            {
                Code = "paid", Name = text("WorkflowExamplePaidLeave"),
                Conditions = [new(WorkflowConditionOperator.Equal, "paidLeave", WorkflowConditionValueKind.Enum, "yes")]
            },
            new(paid.Id, WorkflowRoute.Otherwise, manager.Id) { Code = "unpaid", Name = text("WorkflowExampleUnpaidLeave") },
            new(duration.Id, WorkflowRoute.Match, hr.Id)
            {
                Code = "long-leave", Name = text("WorkflowExampleLongLeave"),
                Conditions = [new(WorkflowConditionOperator.Greater, "leaveDays", WorkflowConditionValueKind.Number, "7")]
            },
            new(duration.Id, WorkflowRoute.Otherwise, manager.Id) { Code = "standard-leave", Name = text("WorkflowExampleStandardLeave") },
            new(manager.Id, WorkflowRoute.Approve, copy.Id),
            new(hr.Id, WorkflowRoute.Approve, copy.Id),
            new(hr.Id, WorkflowRoute.Timeout, alternate.Id) { Code = "timeout-review", Name = text("WorkflowExampleTimeout") },
            new(alternate.Id, WorkflowRoute.Approve, copy.Id),
            new(copy.Id, WorkflowRoute.Next, end.Id)
        ])
        {
            TemplateVersion = "v1.0", BusinessProcess = text("WorkflowExampleLeaveBusinessProcess")
        };
    }

    public static AlderWorkflowDefinition CreateExpenseTemplate(WorkflowExampleKind kind, Func<string, string> text)
    {
        var category = ExpenseCategories.Single(item => item.Kind == kind);
        var roles = Roles(text).ToDictionary(role => role.Id, StringComparer.Ordinal);
        string label = text(category.LabelKey);
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, text("WorkflowExampleExpenseSubmit"), 18, 306);
        var department = Approve("WorkflowExampleExpenseDepartmentApproval", "role.applicant-department-head", 226, 306);
        var amount = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, text("WorkflowExampleReviewPath"), 434, 306);
        var regularFinance = Approve("WorkflowExampleExpenseFinanceRegular", "role.finance", 652, 427);
        var generalManager = Approve("WorkflowExampleExpenseGeneralManagerApproval", "role.general-manager", 870, 427);
        var highFinance = Approve("WorkflowExampleExpenseFinanceHigh", "role.finance", 652, 185);
        var manager = Approve("WorkflowExampleExpenseManagerApproval", "role.manager", 870, 185);
        var chairperson = Approve("WorkflowExampleExpenseChairpersonApproval", "role.chairperson", 1088, 185);
        var copy = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Copy, text("WorkflowExampleExpenseCopy"), 1306, 306,
            CopyRecipients: [Role("role.cashier")], CopyRecipientKind: WorkflowAssigneeKind.Role);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, text("WorkflowExampleFinish"), 1514, 306);
        return new(Guid.NewGuid(), string.Format(text("WorkflowExampleExpenseApprovalTitle"), label),
            [start, department, amount, highFinance, manager, chairperson, regularFinance, generalManager, copy, end],
        [
            new(start.Id, WorkflowRoute.Next, department.Id) { Code = category.Code },
            new(department.Id, WorkflowRoute.Approve, amount.Id),
            new(amount.Id, WorkflowRoute.Match, highFinance.Id)
            {
                Code = "above-limit", Name = text("WorkflowExampleExpenseAboveLimit"),
                Conditions = [new(WorkflowConditionOperator.Greater, "amountCny", WorkflowConditionValueKind.Number,
                    category.Limit.ToString(CultureInfo.InvariantCulture))]
            },
            new(amount.Id, WorkflowRoute.Otherwise, regularFinance.Id) { Code = "within-limit", Name = text("WorkflowExampleExpenseWithinLimit") },
            new(highFinance.Id, WorkflowRoute.Approve, manager.Id),
            new(manager.Id, WorkflowRoute.Approve, chairperson.Id),
            new(chairperson.Id, WorkflowRoute.Approve, copy.Id),
            new(regularFinance.Id, WorkflowRoute.Approve, generalManager.Id),
            new(generalManager.Id, WorkflowRoute.Approve, copy.Id),
            new(copy.Id, WorkflowRoute.Next, end.Id)
        ])
        {
            TemplateVersion = "v1.0", BusinessProcess = label
        };

        AlderWorkflowNode Approve(string titleKey, string roleId, double x, double y) =>
            new(Guid.NewGuid(), WorkflowNodeKind.SingleApproval, text(titleKey), x, y,
                Assignee: Role(roleId), Deadline: new(false, 24, WorkflowTimeoutAction.Wait));

        AlderWorkflowAssignee Role(string id) => new(WorkflowAssigneeKind.Role, id, roles[id].DisplayName);
    }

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
