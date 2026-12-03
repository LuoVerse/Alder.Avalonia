# AlderWorkflowEditor

[English](README.md) · **简体中文**

`AlderWorkflowEditor` 输出可保存和重新编辑的工作流模板。模板包含节点、画布坐标、连线和对象引用。宿主系统负责读取实际表单、判断条件、解析角色、派单、处理审批结果和时限，以及存储和发布模板。

## 在 Gallery 中设计模板

打开「数据视图 → 工作流编辑器」，在「导入 JSON」旁选择「请假申请」「费用报销」「出差费用申请」或「借款申请」。各示例保留本次会话的编辑内容和最近保存的草稿。请假示例先判断是否带薪假，再在满足路径上判断请假天数是否大于 7。超过 7 天的带薪假进入人事会签。无薪假及不超过 7 天的带薪假进入指定人员审批。

按住鼠标左键拖动画布空白处即可平移。按住 Ctrl 滚动鼠标滚轮可围绕指针缩放，也可在画布下方输入百分比或用加减按钮调整。按 Ctrl+0（macOS 为 ⌘+0）适应画布。缩放后画布仍隐藏滚动条。小地图默认展开，显示实际流程图和当前视口，点击可定位，拖动视口框可平移画布。

画布在流程四周各预留 512 个画布单位，添加或移动节点时可向四个方向继续扩展。「适应画布」聚焦流程图。小地图会显示完整流程和当前视口，平移到已有节点之外时也会同步更新。保存的模板中，`x` 和 `y` 坐标可以为负数。

点击顶部的「校验工作流」，从开始节点沿画布上的分支播放流转动画。播放前如需调整视野，画布会平滑缩放或平移。范围较大的工作流会优先清晰显示开始节点。动画经过的节点和连线会保持高亮，直到修改草稿或再次校验。遇到错误时会停止，展开节点属性，并将出错节点移到剩余画布的中央。画布右下角显示校验结果。校验使用草稿结构和宿主绑定的目录。

1. 从画布左上角的节点库拖出节点类型，在目标位置松开即可创建节点。用这个方式放置开始、条件分支、会签审批、抄送和结束节点。点击节点图标展开节点库，点击齿轮图标展开节点属性。紧凑窗口中，拖出节点类型后会显示画布，在目标位置松开即可。选中节点后可在右侧属性栏改名，也可在画布上拖动节点。把开始节点的下一步设为条件节点。
2. 常规审批使用 24 小时「直接同意」。人事角色会签正常完成时进入抄送，48 小时超时则沿独立的 `Timeout` 出线转给备用审批人。备用审批专用于该路径，使用 24 小时「继续等待」。三条同意出线汇入同一个抄送节点。抄送对象可在人员和角色目录间切换，抄送完成后进入结束节点。
3. 在两个条件节点中分别编辑字段、比较关系、比较值和两条出线目标。选择「请假天数」、选「大于」、输入 `7` 后可直接保存或导出。大于比较下，6.5 和 7 走「不满足」，7.5 走「满足」。
4. 「保存」保留草稿，「重开已保存的 JSON」从本次会话恢复草稿。「导出」只写入通过完整性检查的模板，「导入 JSON」可在新进程读取文件。示例目录使用固定 ID，例如 `person.zhou` 和 `role.hr`，回读时按 ID 匹配。

保存、导出和「校验工作流」遇到没有连线的非开始或结束节点时，会展开该节点的属性并平滑聚焦，画布下方显示校验错误。保存仍交付草稿快照。设置连线并补齐节点配置，或删除空节点后，可再次导出。

独立费用审批示例演示高级分支编辑，并将最近一次保存的 JSON 存在当前会话内存中。可从仓库根目录运行 `dotnet run --project samples/Alder.Avalonia.WorkflowPrototype`。

### 费用申请示例

先从下拉框选择具体费用申请。部门领导同意后，进入工作流中唯一的条件节点，用 `amountCny` 比较一次金额。「满足」依次经过财务、经理、董事长审批。「不满足」依次经过财务、总经理审批。等于门槛走「不满足」。

| 费用类型 | 金额门槛 |
| --- | ---: |
| 费用报销 | 50,000 元 |
| 出差费用申请 | 20,000 元 |
| 借款申请 | 10,000 元 |

两条路径都汇入同一个抄送节点，抄送出纳后结束。重新导出并导入这些示例时，Gallery 使用开始出线的稳定编码匹配费用示例。较早导出的多分支费用工作流可原样载入，校验会提示超出单条件二选一限制的节点。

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
    ShowAdvancedBranchConfiguration="False"
    AllowedTimeoutActions="{CompiledBinding TimeoutActions}"
    RestrictTimeoutTargetsToApprovals="True"
    ShowRejectRoutes="False" ShowApprovalDeadlines="True" />
```

`Workflow` 是可通知变更的 `AlderWorkflowDefinition?` 属性。用空的节点和边集合初始化即可从空画布开始。以下字段与命令示例使用 ReactiveUI，宿主也可提供其他 `ICommand` 实现。

```csharp
public IReadOnlyList<WorkflowUser> Users { get; } = [new("person.lin", "林晨")];
public IReadOnlyList<WorkflowRole> Roles { get; } =
    [new("role.finance", "财务角色"), new("role.applicant-department-head", "申请人部门负责人")];
public IReadOnlyList<WorkflowConditionOption> Fields { get; } =
[
    new("paidLeave", "是否带薪假", WorkflowConditionValueKind.Enum)
        { Options = [new("yes", "是"), new("no", "否")] },
    new("leaveDays", "请假天数", WorkflowConditionValueKind.Number) { Unit = "天" }
];
public IReadOnlyList<WorkflowTimeoutAction> TimeoutActions { get; } =
    [WorkflowTimeoutAction.AutoApprove, WorkflowTimeoutAction.Wait, WorkflowTimeoutAction.RouteToNode];

// 在 ViewModel 构造函数中初始化
Workflow = new AlderWorkflowDefinition(Guid.NewGuid(), "请假审批", [], [])
{
    TemplateVersion = "v1.0",
    BusinessProcess = "请假申请"
};
SaveCommand = ReactiveCommand.Create<AlderWorkflowDefinition>(snapshot => { savedJson = snapshot.ToJson(); });

// 重新打开时，将加载结果赋给绑定属性
Workflow = AlderWorkflowDefinition.FromJson(savedJson);
```

示例使用 `public sealed record WorkflowUser(string UserId, string FullName);` 和 `public sealed record WorkflowRole(string RoleId, string RoleName);`。将 `vm` 命名空间指向这两个类型所在的命名空间。

每次编辑和完成拖动都会更新 `Workflow`。点击保存时，命令收到独立的 `AlderWorkflowDefinition` 快照。宿主可单独调用 `editor.ValidateWorkflow()` 检查目标节点、出线编码、条件值及目录引用。

工具栏只读展示宿主绑定的 `Name` 和可选的 `TemplateVersion`。可选的 `BusinessProcess` 显示在下一行，与流程名称左对齐。JSON 将这两项附加信息保存为 `templateVersion` 和 `businessProcess`。

绑定 `ExportCommand` 后，标题栏会显示「导出」。有未接入的空节点时，编辑器定位该节点并拦截导出。其余完整性规则可由宿主使用 `ValidateWorkflow()` 检查。命令接收编辑器实例，可调用 `GetWorkflow()` 获取当前快照，再通过窗口的文件服务写出 JSON。宿主可通过 `SaveCommand` 或 `GetWorkflow()` 保存草稿。

`ShowRejectRoutes` 和 `ShowApprovalDeadlines` 默认均为 `true`。示例隐藏拒绝出口并显示审批时限。宿主也可以同时关闭两项，只显示正常流转。已有的拒绝和超时配置会随快照保留。

| 宿主属性 | 默认值 | 行为 |
| --- | --- | --- |
| `ShowAdvancedBranchConfiguration` | `true` | 设为 `false` 后，每个条件节点只编辑一个比较条件和「满足」「不满足」两条出线。打开超出限制的模板时，编辑器在对应节点提示并保留分支数据，由宿主处理。未填完整的单条件草稿仍可编辑。 |
| `AllowedTimeoutActions` | `null` | 按顺序提供可选策略。修改选项时替换列表。新建审批使用该节点类型支持的第一项，空列表使新建审批的时限保持关闭。已有策略不在列表时保留原值并提示。 |
| `RestrictTimeoutTargetsToApprovals` | `false` | 设为 `true` 后，`RouteToNode` 仅能选择其它单人审批或会签节点。工作流检查会在超时出线的源节点提示目标缺失、无效或形成循环。 |

`deadline.hours` 保存 1 至 720 的整数小时。只有启用时限时，宿主才处理 `deadline.action`。计时、到期判断、待办与派单由宿主负责。

| `deadline.action` | 超时处理 |
| --- | --- |
| `AutoApprove` | 直接同意，沿正常的 `Approve` 出线继续。 |
| `Wait` | 继续等待。已有的 `Remind` 策略会提醒后继续等待。 |
| `RouteToNode` | 走独立的 `Timeout` 出线，`to` 指定目标节点 ID。 |

关闭时限或切换处理方式后，草稿可以保留超时出线。只有启用时限且选中 `RouteToNode` 时，该出线才生效。

启用时限并选择「结束流程」时，`deadline.action` 保存为 `Return`，编辑器通过 `Reject` 出线自动连接唯一的结束节点。完整模板需要一个开始节点和一个结束节点。旧模板中的多个结束节点仍可编辑，校验工作流时会提示处理重复节点。

## 稳定编码和 JSON

- 节点的 `Id` 是稳定 GUID。出线由 `(From, Code)` 标识；`To` 是目标节点的 GUID。两条出线可具有相同的起点和终点。草稿中 `Guid.Empty` 表示尚未选择去向。
- 每条条件线分别保存名称、优先级、`MatchMode`（`All` 或 `Any`）及 `Conditions`。默认线的 `Route` 为 `Otherwise`。数值比较使用 `Number`，合法比较值写为 JSON 数字，例如 `{"fieldKey":"amountCny","operator":"Greater","valueKind":"Number","value":100000}`。枚举等于通过 `value` 保存选项 ID，集合比较通过 `values` 保存多个 ID。
- 单人审批节点使用 `approvalType`（`User` 或 `role`）和 `approvalObject`，例如 `{"approvalType":"role","approvalObject":{"Id":"role.finance","Name":"财务角色"}}`。会签节点也在节点上保存一个 `approvalType`，`signers` 直接存放对应类型的 `{Id, Name}` 对象，例如 `{"kind":"Countersign","approvalType":"role","signers":[{"Id":"role.finance","Name":"财务角色"}]}`。每个角色仍保存为一条引用。宿主可从快照读取 `AlderWorkflowNode.ApprovalType`。草稿可以只设置类型。抄送继续使用 `copyRecipients`。
- `UserKey` 和 `RoleKey` 分别读取目录对象的稳定 ID，以字符串写入 `Id`。`UserDisplayMemberBinding` 和 `RoleDisplayMemberBinding` 分别为选择器和导出的 `Name` 提供显示名。也可使用各自的 `DisplayMemberPath`，或直接绑定 `WorkflowAssigneeOption`。条目改名后按 ID 匹配。条目缺失时保留引用和最近的显示名称，并在选择器及校验结果中提示。
- `ConditionalTypes` 可直接绑定带 `Unit` 和 `Options` 的 `WorkflowConditionOption`。现有字段目录也可继续使用 `ConditionalKey`、`ConditionalDisplayMemberPath`、`ConditionalValueKindMemberPath` 映射。自定义字段上的单位和枚举选项可分别通过 `ConditionalUnitMemberPath`、`ConditionalOptionsMemberPath` 映射。保留 `Auto`、`Number`、`Duration`、`DateTime` 和 `Text` 类型。
- 受限模式沿用同一套 JSON 结构。`Match` 出线的 `conditions` 保存一条比较，`Otherwise` 无条件。受限模式和可选策略是宿主配置，回读 JSON 时由宿主重新绑定。
- 请假示例的 `long-leave` 出线保存 `{"operator":"Greater","fieldKey":"leaveDays","valueKind":"Number","value":7}`。数值 `7` 写为 JSON 数字。旧草稿中的空值与未知目录 ID 仍可读取并保留，目录缺失时显示原引用。
- 新增策略值 `"Wait"` 和 `"AutoApprove"`，例如 `"deadline": {"enabled": true, "hours": 24, "action": "AutoApprove"}`。文件含其中任一策略便使用 `schemaVersion: 8`，需要 Alder.Avalonia 2.0.5 或支持 schema 8 的宿主读取器。其它文件仍导出 schema 7，Alder.Avalonia 2.0.4 可读取。新读取器支持 schema 1–8。原有超时枚举名称和数值保持兼容。
- 旧版会签对象同属一个目录时可直接转换。混合人员和角色的旧会签节点需先统一类型。节点描述保存在 `description`，已有 `approvalCategory` 随导入导出保留。抄送节点的 `copyTiming` 支持 `OnArrival` 和 `AfterPreviousNode`，默认 `OnArrival`。旧节点的单个条件迁移到匹配出线，旧版抄送文本保留为 `legacyRecipients`。
