# AlderWorkflowEditor

**English** · [简体中文](README.zh-CN.md)

`AlderWorkflowEditor` produces an editable workflow template containing nodes, canvas positions, connections and recipient references. The host owns form data, condition evaluation, role resolution, assignments, approval outcomes, timeouts, storage and publication.

## Design a template in the Gallery

Open Data Views → Workflow Editor. The expense approval example sends amounts of at least CNY 50,000 to Finance countersignature. Other amounts go to the department manager. Finance continues to the copy node on approval, and its 24-hour timeout leads to the department manager. Select Finance to edit the time limit, action, and destination.

Drag an empty area of the canvas with the left mouse button to pan. Hold Ctrl and roll the mouse wheel to zoom around the pointer, or use the percentage field and its stepper buttons. Press Ctrl+0 (⌘+0 on macOS) to fit the diagram. The canvas hides its scroll bars at every zoom level. The minimap opens by default and shows the live diagram and its current viewport. Click it to jump to a location or drag the viewport outline to pan.

The canvas reserves 512 canvas units on each side of the diagram and grows in all four directions as you add or move nodes. Fit focuses on the diagram. The minimap includes the whole diagram and the current viewport, even when you pan beyond the existing nodes. Saved templates can contain negative `x` and `y` coordinates.

Select **检查模板** in the title bar to animate the template check. The animation highlights each node and connection it traverses. The highlights remain until you change the draft or run another check. If the check stops at an invalid node, the editor opens its properties and moves the node to the center of the available canvas. The lower-right corner of the canvas shows the result. The check uses the draft structure and the bound catalogs.

1. Drag each node type from the library at the top left of the canvas and release it where you want to create the node. Add a start, condition, countersignature, copy and end node this way. Select the node icon to expand the library and the settings icon to open node properties. In a compact window, drag a type out of the expanded library. The canvas appears so you can drop it into place. Select a node to name it in the inspector on the right, and drag it on the canvas to move it. Connect the start node to the condition.
2. An approval node takes one person or one role. A countersignature node takes multiple selections from one directory. In the countersignature inspector, switch to Roles and select Finance team. Switching directories clears the selected signers. Use Undo to restore them. Choose users or roles for the copy node. Connect the countersignature to the copy node and the copy node to the end.
3. Set the branch comparison to amount ≥ 50000 CNY and choose a destination for each result. Open **高级分支配置** for more branch outputs, condition groups, priorities, and output codes.
4. Save passes the snapshot to the Gallery ViewModel. The title bar lets you check completeness, undo and redo edits in the current draft. Drafts can be saved with open issues. Use **Export** in the title bar to write the draft as JSON.

The standalone sample holds the last saved JSON in memory. Run it with `dotnet run --project samples/Alder.Avalonia.WorkflowPrototype`.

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
    ShowRejectRoutes="False" ShowApprovalDeadlines="True" />
```

Expose a notifying `AlderWorkflowDefinition?` property named `Workflow`. Empty node and edge collections provide a blank canvas. This example uses ReactiveUI for the save command. Any host `ICommand` implementation can receive the snapshot.

```csharp
public IReadOnlyList<WorkflowUser> Users { get; } = [new("person.lin", "Lin Chen")];
public IReadOnlyList<WorkflowRole> Roles { get; } =
    [new("role.finance", "Finance team"), new("role.applicant-department-head", "Applicant’s department head")];
public IReadOnlyList<WorkflowConditionOption> Fields { get; } =
[
    new("amountCny", "Amount", WorkflowConditionValueKind.Number) { Unit = "CNY" },
    new("duration", "Duration", WorkflowConditionValueKind.Number) { Unit = "hours" },
    new("quantity", "Quantity", WorkflowConditionValueKind.Number) { Unit = "items" }
];

// Initialize in the ViewModel constructor.
Workflow = new AlderWorkflowDefinition(Guid.NewGuid(), "Expense approval", [], [])
{
    TemplateVersion = "v1.0",
    BusinessProcess = "Expense reimbursement"
};
SaveCommand = ReactiveCommand.Create<AlderWorkflowDefinition>(snapshot => { savedJson = snapshot.ToJson(); });

// Assign a reloaded template to the bound property.
Workflow = AlderWorkflowDefinition.FromJson(savedJson);
```

This example uses `public sealed record WorkflowUser(string UserId, string FullName);` and `public sealed record WorkflowRole(string RoleId, string RoleName);`. Map `vm` to the namespace containing those types.

Edits and completed node drags update `Workflow`. Clicking Save passes an independent `AlderWorkflowDefinition` snapshot to the command. Call `editor.ValidateWorkflow()` separately to check destinations, output codes, condition values and directory references.

The toolbar displays the bound `Name` and optional `TemplateVersion` as read-only text. The optional `BusinessProcess` appears below, aligned with the name. JSON persists the metadata as `templateVersion` and `businessProcess`.

Set `ExportCommand` to add a title bar export action. It receives the editor instance, so the host can obtain the current snapshot with `GetWorkflow()` and use the window’s storage provider.

Both `ShowRejectRoutes` and `ShowApprovalDeadlines` default to `true`. Setting them to `false` leaves one continuation in the approval inspector. Snapshots retain any existing rejection routes and deadline settings.

Deadlines use integer hours from 1 through 720. When `deadline.enabled` is true and `deadline.action` is `RouteToNode`, the host reads the approval’s `Timeout` edge and uses its `to` node ID as the destination. The independent `Approve` edge defines the normal continuation. A disabled deadline or a different timeout action can retain a dormant timeout edge in the draft for later editing.

With an enabled deadline and the end-workflow action (`Return`), the editor automatically connects the approval to the sole end node using its `Reject` edge. Complete templates require one start and one end. Older templates with several end nodes remain editable and report the duplicate ends during validation.

## Stable IDs and JSON

- A node's stable code is its `Id` (GUID). An output is identified by `(From, Code)`. Its `To` is the destination GUID. Parallel outputs can share both endpoints. `Guid.Empty` represents an unconnected draft output.
- Each conditional output carries a name, priority, `MatchMode` (`All` or `Any`) and `Conditions`. The default output uses `WorkflowRoute.Otherwise`. A valid number is written as a JSON number, e.g. `{"fieldKey":"amountCny","operator":"Greater","valueKind":"Number","value":100000}`. Enum equality stores the stable option ID in `value`. Set membership stores IDs in `values`.
- A single approval exports `approvalType` (`User` or `role`) and `approvalObject`, for example `{"approvalType":"role","approvalObject":{"Id":"role.finance","Name":"Finance team"}}`. A countersignature has one node-level `approvalType` and a `signers` array of `{Id, Name}` objects, for example `{"kind":"Countersign","approvalType":"role","signers":[{"Id":"role.finance","Name":"Finance team"}]}`. Selecting one role creates one entry. Hosts can read `AlderWorkflowNode.ApprovalType` from the save snapshot. A draft may contain just the type. Copy nodes continue to use `copyRecipients`.
- `UserKey` and `RoleKey` read stable catalog IDs and write them as strings in `Id`. `UserDisplayMemberBinding` and `RoleDisplayMemberBinding` supply the displayed and exported `Name`. The corresponding display member paths and direct `WorkflowAssigneeOption` catalogs also work. Directory renames resolve by ID. Missing entries retain the saved reference and last known name and are reported by the picker and validation.
- `ConditionalTypes` accepts `WorkflowConditionOption` with an optional `Unit` and enum `Options`. Existing field catalogs can continue using `ConditionalKey`, `ConditionalDisplayMemberPath` and `ConditionalValueKindMemberPath`. Set `ConditionalUnitMemberPath` and `ConditionalOptionsMemberPath` to map units and enum options on custom fields. `Auto`, `Number`, `Duration`, `DateTime` and `Text` are supported.
- `ToJson()` writes `schemaVersion: 7`. `FromJson()` also reads versions 1–6 and converts legacy countersigners that share one directory. Legacy templates with users and roles in the same countersignature need that node’s directory resolved before import. Node descriptions use the optional `description` field. Existing `approvalCategory` metadata is preserved on import and export. A copy node optionally stores `copyTiming` as `OnArrival` or `AfterPreviousNode`. A missing value uses `OnArrival`. An older node-level condition becomes a condition on its matching output. Older free-text copy lists stay available as `legacyRecipients` for review.
