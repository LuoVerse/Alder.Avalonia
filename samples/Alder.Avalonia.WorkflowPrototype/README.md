# AlderWorkflowEditor

**English** · [简体中文](README.zh-CN.md)

`AlderWorkflowEditor` produces an editable workflow template containing nodes, canvas positions, connections and recipient references. The host owns form data, condition evaluation, role resolution, assignments, approval outcomes, timeouts, storage and publication.

## Design a template in the Gallery

Open Data Views → Workflow Editor and choose Leave request, Expense reimbursement, Travel expenses, or Loan application next to **Import JSON**. Each example keeps its edits and latest saved draft for the session. The leave example checks whether the request is for paid leave. Only the Match path checks whether the request exceeds seven days. Longer paid leave goes to HR countersignature. Unpaid leave and shorter paid leave go to a designated single approver.

Drag an empty area of the canvas with the left mouse button to pan. Hold Ctrl and roll the mouse wheel to zoom around the pointer, or use the percentage field and its stepper buttons. Press Ctrl+0 (⌘+0 on macOS) to fit the diagram. The canvas hides its scroll bars at every zoom level. The minimap opens by default and shows the live diagram and its current viewport. Click it to jump to a location or drag the viewport outline to pan.

The canvas reserves 512 canvas units on each side of the diagram and grows in all four directions as you add or move nodes. Fit focuses on the diagram. The minimap includes the whole diagram and the current viewport, even when you pan beyond the existing nodes. Saved templates can contain negative `x` and `y` coordinates.

Select **校验工作流** in the title bar to validate the workflow. When the view needs adjusting, the canvas pans or zooms smoothly before playback. For very large graphs, the view keeps the start node at a readable scale. The animation highlights nodes and connections until you edit the draft or run another check. If validation stops at an invalid node, the editor opens its properties and moves the node to the center of the available canvas. The lower-right corner shows the result. Validation uses the draft structure and the bound catalogs.

1. Drag each node type from the library at the top left of the canvas and release it where you want to create the node. Add a start, condition, countersignature, copy and end node this way. Select the node icon to expand the library and the settings icon to open node properties. In a compact window, drag a type out of the expanded library. The canvas appears so you can drop it into place. Select a node to name it in the inspector on the right, and drag it on the canvas to move it. Connect the start node to the condition.
2. The regular approval uses AutoApprove after 24 hours. HR countersignature uses RouteToNode after 48 hours to reach the backup approver, whose policy is Wait after 24 hours. Only the timeout route enters backup approval. All three approval outputs meet at a single copy node, which can store people or roles and leads to the end.
3. Edit each branch through its field, operator, comparison value, and two destination pickers. Select Leave days, choose Greater than, and enter `7`. You can save or export directly from that edit. Values of 6.5 and 7 take Otherwise, and 7.5 takes Match.
4. **Save** and **Reopen saved JSON** keep a draft in the current session. **Export** writes a complete template to a file, and **Import JSON** reads it in another session. Fixed directory IDs such as `person.zhou` and `role.hr` resolve in a fresh process.

Save, Export, and Validate Workflow focus a disconnected node and show an error in the canvas notice. Start and End are checked as part of the complete graph. Save still passes the draft snapshot to the host. Connect and configure the isolated node, or remove it, to resume export.

The standalone expense sample demonstrates the unrestricted branch editor and holds the last saved JSON in memory. Run it with `dotnet run --project samples/Alder.Avalonia.WorkflowPrototype`.

### Expense application example

Choose the expense type in the application picker. The department head approves first. Each expense workflow then uses one condition to compare `amountCny` with its sample threshold. Match goes through Finance, the manager, and the chairperson in order. Otherwise goes through Finance and the general manager in order. An amount equal to the threshold takes Otherwise.

| Expense type | Threshold (CNY) |
| --- | ---: |
| Expense reimbursement | 50,000 |
| Travel expenses | 20,000 |
| Loan application | 10,000 |

Both approval paths meet at a cashier copy node before ending. The Gallery identifies each expense example by the stable output code on its start node when reimporting it. Older expense JSON with multiple branch outputs is preserved on import and reports the nodes that exceed the single-condition limit.

## Minimal integration

Load `AlderTheme` and bind the host ViewModel from a view with an `x:DataType`.

```xml
<alder:AlderWorkflowEditor
    Workflow="{CompiledBinding Workflow, Mode=TwoWay}"
    SaveCommand="{CompiledBinding SaveCommand}"
    UserItems="{CompiledBinding Users}" RoleItems="{CompiledBinding Roles}"
    UserKey="UserId" RoleKey="RoleId"
    UserDisplayMemberBinding="{CompiledBinding FullName, DataType={x:Type vm:WorkflowUser}}"
    RoleDisplayMemberBinding="{CompiledBinding RoleName, DataType={x:Type vm:WorkflowRole}}"
    ConditionalTypes="{CompiledBinding Fields}"
    ShowAdvancedBranchConfiguration="False"
    AllowedTimeoutActions="{CompiledBinding TimeoutActions}"
    RestrictTimeoutTargetsToApprovals="True"
    ShowRejectRoutes="False" ShowApprovalDeadlines="True" />
```

Expose a notifying `AlderWorkflowDefinition?` property named `Workflow`. Empty node and edge collections provide a blank canvas. This example uses ReactiveUI for the save command. Any host `ICommand` implementation can receive the snapshot.

```csharp
public IReadOnlyList<WorkflowUser> Users { get; } = [new("person.lin", "Lin Chen")];
public IReadOnlyList<WorkflowRole> Roles { get; } =
    [new("role.finance", "Finance team"), new("role.applicant-department-head", "Applicant’s department head")];
public IReadOnlyList<WorkflowConditionOption> Fields { get; } =
[
    new("paidLeave", "Paid leave", WorkflowConditionValueKind.Enum)
        { Options = [new("yes", "Yes"), new("no", "No")] },
    new("leaveDays", "Leave days", WorkflowConditionValueKind.Number) { Unit = "days" }
];
public IReadOnlyList<WorkflowTimeoutAction> TimeoutActions { get; } =
    [WorkflowTimeoutAction.AutoApprove, WorkflowTimeoutAction.Wait, WorkflowTimeoutAction.RouteToNode];

// Initialize in the ViewModel constructor.
Workflow = new AlderWorkflowDefinition(Guid.NewGuid(), "Leave approval", [], [])
{
    TemplateVersion = "v1.0",
    BusinessProcess = "Leave request"
};
SaveCommand = ReactiveCommand.Create<AlderWorkflowDefinition>(snapshot => { savedJson = snapshot.ToJson(); });

// Assign a reloaded template to the bound property.
Workflow = AlderWorkflowDefinition.FromJson(savedJson);
```

This example uses `public sealed record WorkflowUser(string UserId, string FullName);` and `public sealed record WorkflowRole(string RoleId, string RoleName);`. Map `vm` to the namespace containing those types.

Edits and completed node drags update `Workflow`. Clicking Save passes an independent `AlderWorkflowDefinition` snapshot to the command. Call `editor.ValidateWorkflow()` separately to check destinations, output codes, condition values and directory references.

The toolbar displays the bound `Name` and optional `TemplateVersion` as read-only text. The optional `BusinessProcess` appears below, aligned with the name. JSON persists the metadata as `templateVersion` and `businessProcess`.

Set `ExportCommand` to add a title bar export action. The editor reports disconnected empty nodes before invoking the command. The command receives the editor instance. The Gallery calls `ValidateWorkflow()` to check completeness before writing `GetWorkflow().ToJson()` through the storage provider. Hosts can store drafts through `SaveCommand` or `GetWorkflow()`.

Both `ShowRejectRoutes` and `ShowApprovalDeadlines` default to `true`. Setting them to `false` leaves one continuation in the approval inspector. Snapshots retain any existing rejection routes and deadline settings.

| Host property | Default | Behavior |
| --- | --- | --- |
| `ShowAdvancedBranchConfiguration` | `true` | Set to `false` for a single comparison on `Match` and two destinations, `Match` and `Otherwise`. If an existing condition contains more comparisons or outputs, the editor shows an issue on that node and preserves its branch data for the host to resolve. Incomplete drafts remain editable. |
| `AllowedTimeoutActions` | `null` | Lists selectable policies in order. Replace the list to change the options. A new approval uses the first allowed policy supported by its type. An empty list disables deadlines for new approvals. Existing disallowed policies are retained and flagged. |
| `RestrictTimeoutTargetsToApprovals` | `false` | When true, `RouteToNode` can target another single approval or countersignature. Template validation reports missing or invalid destinations and cycles on the source approval. |

Deadlines use integer hours from 1 through 720. These actions apply when `deadline.enabled` is true. Timing, request assignments and policy execution are handled by the host.

| `deadline.action` | Host behavior |
| --- | --- |
| `AutoApprove` | Automatically approve and follow the normal `Approve` edge. |
| `Wait` | Continue waiting without a reminder. The existing `Remind` policy sends a reminder and continues waiting. |
| `RouteToNode` | Follow the independent `Timeout` edge. Its `to` contains the target node ID. |

A disabled deadline or a different action can retain a dormant `Timeout` edge. The host only follows this edge for an enabled deadline using `RouteToNode`.

With an enabled deadline and the end-workflow action (`Return`), the editor automatically connects the approval to the sole end node using its `Reject` edge. Complete templates require one start and one end. Older templates with several end nodes remain editable and report the duplicate ends during validation.

## Stable IDs and JSON

- A node's stable code is its `Id` (GUID). An output is identified by `(From, Code)`. Its `To` is the destination GUID. Parallel outputs can share both endpoints. `Guid.Empty` represents an unconnected draft output.
- Each conditional output carries a name, priority, `MatchMode` (`All` or `Any`) and `Conditions`. The default output uses `WorkflowRoute.Otherwise`. A valid number is written as a JSON number, e.g. `{"fieldKey":"amountCny","operator":"Greater","valueKind":"Number","value":100000}`. Enum equality stores the stable option ID in `value`. Set membership stores IDs in `values`.
- A single approval exports `approvalType` (`User` or `role`) and `approvalObject`, for example `{"approvalType":"role","approvalObject":{"Id":"role.finance","Name":"Finance team"}}`. A countersignature has one node-level `approvalType` and a `signers` array of `{Id, Name}` objects, for example `{"kind":"Countersign","approvalType":"role","signers":[{"Id":"role.finance","Name":"Finance team"}]}`. Selecting one role creates one entry. Hosts can read `AlderWorkflowNode.ApprovalType` from the save snapshot. A draft may contain just the type. Copy nodes continue to use `copyRecipients`.
- `UserKey` and `RoleKey` read stable catalog IDs and write them as strings in `Id`. `UserDisplayMemberBinding` and `RoleDisplayMemberBinding` supply the displayed and exported `Name`. The corresponding display member paths and direct `WorkflowAssigneeOption` catalogs also work. Directory renames resolve by ID. Missing entries retain the saved reference and last known name and are reported by the picker and validation.
- `ConditionalTypes` accepts `WorkflowConditionOption` with an optional `Unit` and enum `Options`. Existing field catalogs can continue using `ConditionalKey`, `ConditionalDisplayMemberPath` and `ConditionalValueKindMemberPath`. Set `ConditionalUnitMemberPath` and `ConditionalOptionsMemberPath` to map units and enum options on custom fields. `Auto`, `Number`, `Duration`, `DateTime` and `Text` are supported.
- A restricted branch uses the same JSON structure. Its `Match` edge has one entry in `conditions`, and its `Otherwise` edge has none. The editor settings belong to the host and are configured again when reopening JSON.
- The leave example stores `{"operator":"Greater","fieldKey":"leaveDays","valueKind":"Number","value":7}` on `long-leave`. The value is a JSON number. A legacy draft can still load with a blank value or an ID missing from the current catalog. The editor preserves those values for review.
- The new action values are `"Wait"` and `"AutoApprove"`, for example `"deadline": {"enabled": true, "hours": 24, "action": "AutoApprove"}`. A file containing either value uses `schemaVersion: 8` and requires Alder.Avalonia 2.0.5 or a host reader that supports schema 8. Other files continue to export as schema 7, readable by Alder.Avalonia 2.0.4. The new reader accepts schemas 1–8. Existing timeout enum values keep their names and numeric values.
- Legacy countersigners are converted when they share one directory. Resolve older mixed user and role lists before importing them. Node descriptions use the optional `description` field, and `approvalCategory` is preserved. A copy node can store `copyTiming` as `OnArrival` or `AfterPreviousNode`; the default is `OnArrival`. An older node-level condition moves to its matching edge, and free-text copy lists remain available as `legacyRecipients`.
