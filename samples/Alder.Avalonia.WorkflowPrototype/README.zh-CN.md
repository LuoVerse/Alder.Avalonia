# AlderWorkflowEditor

[English](README.md) · **简体中文**

`AlderWorkflowEditor` 输出可保存和重新编辑的工作流模板。模板包含节点、画布坐标、连线和对象引用。宿主系统负责读取实际表单、判断条件、解析角色、派单、处理审批结果和时限，以及存储和发布模板。

## 在 Gallery 中设计模板

打开「数据视图 → 工作流编辑器」。预置的费用审批模板判断金额是否达到 50,000 元，满足时流转到「财务会签」，否则由部门经理审批。财务会签正常完成后进入抄送，超过 24 小时转给部门经理。在节点属性的「审批时限」中可以修改小时数、超时处理和目标节点。

按住鼠标左键拖动画布空白处即可平移。按住 Ctrl 滚动鼠标滚轮可围绕指针缩放，也可在画布下方输入百分比或用加减按钮调整。按 Ctrl+0（macOS 为 ⌘+0）适应画布。缩放后画布仍隐藏滚动条。小地图默认展开，显示实际流程图和当前视口，点击可定位，拖动视口框可平移画布。

画布在流程四周各预留 512 个画布单位，添加或移动节点时可向四个方向继续扩展。「适应画布」聚焦流程图。小地图会显示完整流程和当前视口，平移到已有节点之外时也会同步更新。保存的模板中，`x` 和 `y` 坐标可以为负数。

点击顶部的「检查模板」，从开始节点沿画布上的分支播放流转动画。动画经过的节点和连线会保持高亮，直到修改草稿或再次检查。检查遇到错误时会停止，展开节点属性，并将出错节点移到剩余画布的中央。画布右下角显示检查结果。检查使用草稿结构和宿主绑定的目录。

1. 从画布左上角的节点库拖出节点类型，在目标位置松开即可创建节点。用这个方式放置开始、条件分支、会签审批、抄送和结束节点。点击节点图标展开节点库，点击齿轮图标展开节点属性。紧凑窗口中，拖出节点类型后会显示画布，在目标位置松开即可。选中节点后可在右侧属性栏改名，也可在画布上拖动节点。把开始节点的下一步设为条件节点。
2. 「审批」节点从人员或角色目录中选择一个对象。「会签」节点可以选择多个同类型对象。在会签节点切换到「角色」并勾选「财务角色」。切换目录会清空原来的会签对象，可以通过撤销恢复。在抄送节点选择人员或角色。将会签连接到抄送，再将抄送连接到结束。
3. 在条件节点的「条件判断配置」选择「金额 ≥ 50000 元」，分别为满足和不满足的情况选择目标节点。需要多条条件线、条件组合、优先级或出线编码时，打开「高级分支配置」。
4. 点击「保存」将快照交给 Gallery ViewModel。标题栏可检查模板、撤销和重做当前草稿的编辑。未完成的模板也可保存。点击「导出」可将草稿写入 JSON 文件。

独立示例使用同一份费用模板，将最近一次保存的 JSON 保存在当前会话内存中。可从仓库根目录运行 `dotnet run --project samples/Alder.Avalonia.WorkflowPrototype`。

## 最小接入

加载 `AlderTheme`，在声明了 `x:DataType` 的视图中绑定宿主 ViewModel。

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

`Workflow` 是可通知变更的 `AlderWorkflowDefinition?` 属性。用空的节点和边集合初始化即可从空画布开始。以下字段与命令示例使用 ReactiveUI，宿主也可提供其他 `ICommand` 实现。

```csharp
public IReadOnlyList<WorkflowUser> Users { get; } = [new("person.lin", "林晨")];
public IReadOnlyList<WorkflowRole> Roles { get; } =
    [new("role.finance", "财务角色"), new("role.applicant-department-head", "申请人部门负责人")];
public IReadOnlyList<WorkflowConditionOption> Fields { get; } =
[
    new("amountCny", "金额", WorkflowConditionValueKind.Number) { Unit = "元" },
    new("duration", "时长", WorkflowConditionValueKind.Number) { Unit = "小时" },
    new("quantity", "数量", WorkflowConditionValueKind.Number) { Unit = "件" }
];

// 在 ViewModel 构造函数中初始化
Workflow = new AlderWorkflowDefinition(Guid.NewGuid(), "费用审批", [], [])
{
    TemplateVersion = "v1.0",
    BusinessProcess = "费用报销"
};
SaveCommand = ReactiveCommand.Create<AlderWorkflowDefinition>(snapshot => { savedJson = snapshot.ToJson(); });

// 重新打开时，将加载结果赋给绑定属性
Workflow = AlderWorkflowDefinition.FromJson(savedJson);
```

示例使用 `public sealed record WorkflowUser(string UserId, string FullName);` 和 `public sealed record WorkflowRole(string RoleId, string RoleName);`。将 `vm` 命名空间指向这两个类型所在的命名空间。

每次编辑和完成拖动都会更新 `Workflow`。点击保存时，命令收到独立的 `AlderWorkflowDefinition` 快照。宿主可单独调用 `editor.ValidateWorkflow()` 检查目标节点、出线编码、条件值及目录引用。

工具栏只读展示宿主绑定的 `Name` 和可选的 `TemplateVersion`。可选的 `BusinessProcess` 显示在下一行，与流程名称左对齐。JSON 将这两项附加信息保存为 `templateVersion` 和 `businessProcess`。

绑定 `ExportCommand` 后，标题栏会显示「导出」。命令接收编辑器实例，宿主可调用 `GetWorkflow()` 获取当前快照，并通过窗口的文件服务导出。

`ShowRejectRoutes` 和 `ShowApprovalDeadlines` 默认均为 `true`。示例隐藏拒绝出口并显示审批时限。宿主也可以同时关闭两项，只显示正常流转。已有的拒绝和超时配置会随快照保留。

启用时限后，`deadline.hours` 保存 1 至 720 的整数小时。`deadline.action` 为 `RouteToNode` 时，宿主读取同一审批节点上 `route` 为 `Timeout` 的出线，以 `to` 的节点 ID 作为超时目标。正常流转由独立的 `Approve` 出线表示。关闭时限或切换处理方式后，草稿会保留原超时出线供下次编辑；只有启用时限且选中 `RouteToNode` 时该出线才生效。

启用时限并选择「结束流程」时，`deadline.action` 保存为 `Return`，编辑器通过 `Reject` 出线自动连接唯一的结束节点。完整模板需要一个开始节点和一个结束节点。旧模板中的多个结束节点仍可编辑，检查模板时会提示处理重复节点。

## 稳定编码和 JSON

- 节点的 `Id` 是稳定 GUID。出线由 `(From, Code)` 标识；`To` 是目标节点的 GUID。两条出线可具有相同的起点和终点。草稿中 `Guid.Empty` 表示尚未选择去向。
- 每条条件线分别保存名称、优先级、`MatchMode`（`All` 或 `Any`）及 `Conditions`。默认线的 `Route` 为 `Otherwise`。数值比较使用 `Number`，合法比较值写为 JSON 数字，例如 `{"fieldKey":"amountCny","operator":"Greater","valueKind":"Number","value":100000}`。枚举等于通过 `value` 保存选项 ID，集合比较通过 `values` 保存多个 ID。
- 单人审批节点使用 `approvalType`（`User` 或 `role`）和 `approvalObject`，例如 `{"approvalType":"role","approvalObject":{"Id":"role.finance","Name":"财务角色"}}`。会签节点也在节点上保存一个 `approvalType`，`signers` 直接存放对应类型的 `{Id, Name}` 对象，例如 `{"kind":"Countersign","approvalType":"role","signers":[{"Id":"role.finance","Name":"财务角色"}]}`。每个角色仍保存为一条引用。宿主可从快照读取 `AlderWorkflowNode.ApprovalType`。草稿可以只设置类型。抄送继续使用 `copyRecipients`。
- `UserKey` 和 `RoleKey` 分别读取目录对象的稳定 ID，以字符串写入 `Id`。`UserDisplayMemberBinding` 和 `RoleDisplayMemberBinding` 分别为选择器和导出的 `Name` 提供显示名。也可使用各自的 `DisplayMemberPath`，或直接绑定 `WorkflowAssigneeOption`。条目改名后按 ID 匹配。条目缺失时保留引用和最近的显示名称，并在选择器及校验结果中提示。
- `ConditionalTypes` 可直接绑定带 `Unit` 和 `Options` 的 `WorkflowConditionOption`。现有字段目录也可继续使用 `ConditionalKey`、`ConditionalDisplayMemberPath`、`ConditionalValueKindMemberPath` 映射。自定义字段上的单位和枚举选项可分别通过 `ConditionalUnitMemberPath`、`ConditionalOptionsMemberPath` 映射。保留 `Auto`、`Number`、`Duration`、`DateTime` 和 `Text` 类型。
- `ToJson()` 导出 `schemaVersion: 7`。`FromJson()` 也支持版本 1–6，会将同类型的旧会签对象转换为新结构。曾把人员和角色放在同一会签节点的旧模板需要先统一该节点的对象类型。节点描述保存在可选的 `description` 字段。已有定义中的 `approvalCategory` 会随 JSON 导入和导出保留。抄送节点的 `copyTiming` 可选择 `OnArrival`（到达时）或 `AfterPreviousNode`（前置节点完成时）。旧模板缺省时按 `OnArrival` 显示。旧节点的单个条件随对应的匹配出线恢复，旧版抄送文本保留为 `legacyRecipients`，供用户核对后重新选择。
