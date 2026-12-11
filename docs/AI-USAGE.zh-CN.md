# 在消费项目中接入 Alder 和编码 Agent

[English](AI-USAGE.md) · **简体中文**

给 Agent 提供业务项目的 `.csproj` 路径、目标页面和期望行为，并从 [Alder 文档索引](../llms.txt) 开始。已还原的项目以目标框架在 `obj/project.assets.json` 中解析出的版本为准。依赖还未还原时，可以先按项目声明的版本阅读固定文档，构建后再核对实际版本。用项目指令或单次任务提供下文的约定。

## 2.2.0 组件入口

| 消费端任务 | 接入点 |
| --- | --- |
| 编辑固定格式字段 | 设置 `AlderMaskedTextBox.Mask`，绑定带格式的 `Text`，用 `UnmaskedText` 读取已填字符。表单里通过 `AlderFieldError.Target` 显示必填和掩码未填完整的错误。[掩码输入](guides/forms.zh-CN.md#掩码输入) · [Gallery 源码](components/examples/masked-text-box.md) |
| 重载滚动视图 | 用 `AlderRefreshContainer` 包住有界视口。等待加载前获取事件延迟，传递 `e.CancellationToken`，在 `finally` 中完成延迟。桌面可用 `IsMouseEnabled` 启用鼠标下拉，或由按钮调用 `RequestRefresh()`。[下拉刷新](guides/navigation-and-actions.zh-CN.md#下拉刷新) · [Gallery 源码](components/examples/refresh-container.md) |
| 切换设置并提供相关选项 | 双向绑定 `AlderToggleSplitButton.IsChecked`，将主操作绑定到 `Command`，再挂载 `AlderMenuFlyout` 并设置本地化的 `MenuButtonName`。[分裂切换按钮](guides/navigation-and-actions.zh-CN.md#分裂切换按钮) · [Gallery 源码](components/examples/toggle-split-button.md) |
| 打开放射操作菜单 | 将 `AlderRadialMenu.OpenDuration` 绑定到 `TimeSpan` 并绑定条目命令。默认 600 毫秒，设为零立即展开。再次打开时清除上次点击高亮。[放射菜单](guides/navigation-and-actions.zh-CN.md#放射菜单) |
| 在侧栏放置账号菜单 | 将 `AlderUserMenu` 放在 `AlderSidebar.Footer`，也适用于 `AlderAppLayout` 内的侧栏。双向绑定 `ThemeMode` 可保存偏好，宿主管理主题时设置 `AutoApplyTheme="False"`。通过 `ShowLogOut="True"` 启用内置退出按钮并绑定 `LogOutCommand`，其余账号操作通过 `ItemsSource` 提供。[接入指南](guides/navigation-and-actions.zh-CN.md#侧栏账号菜单) |
| 给输入框添加密码显隐或复制按钮 | 密码字段使用 `ShowPasswordToggle`，非密码字段使用 `ShowCopyButton`。两个属性都支持 `AlderInput` 和 `AlderInputGroup`。自定义尾部按钮可用 `AlderInputActionButtonTheme` 与内置操作保持一致。[输入框操作](guides/forms.zh-CN.md#输入框操作) |
| 设计审批流程 | 双向绑定 `AlderWorkflowEditor.Workflow`，绑定 `UserItems`、`RoleItems` 和 `ConditionalTypes`。`SaveCommand` 接收 `AlderWorkflowDefinition` 快照，`ValidateWorkflow()` 单独检查完整性。设置 `ShowAdvancedBranchConfiguration="False"` 可限定一个比较条件和满足／不满足两条出线。按需通过 `AllowedTimeoutActions` 开放直接同意、继续等待和转审。含直接同意或继续等待的文件使用 schema 8，需要 2.0.5 或兼容读取器。宿主负责解析角色、执行审批和处理超时。[最小接入与 JSON](../samples/Alder.Avalonia.WorkflowPrototype/README.zh-CN.md) · [Gallery 源码](components/examples/workflow-editor.md) |
| 编辑报表模板 | 双向绑定 `AlderReportDesign.Document`，通过 `SampleData` 独立提供预览记录。从 `AlderReportDocument` 查纸张、边距和页带位置的契约。窄版将操作按钮移到工具栏下一行，样例数据使用图标按钮。[模板与数据](components/examples/report-design.md) · [文档 API](components/generated/alder-report-document.api.md) |
| 接入模型对话 | 用 `AlderPromptInput` 绑定草稿、发送、停止和生成状态，将 `AlderChatConversation` 放在有限高度的消息区。宿主管理模型请求、取消、历史和工具调用。[流式输出与历史恢复](guides/chat-and-markdown.zh-CN.md) |
| 显示通知 | 通知列表绑定到 `AlderNotificationItem` 集合。用 `AlderWindowNotification.Show` 在指定窗口内显示弹窗。如果每个位置默认的三条上限不适用，可设置该窗口的 `WindowNotification.MaxCount`。[通知接入](guides/feedback.zh-CN.md#通知中心与窗口通知) |
| 管理多个文档页签 | 选择 `AlderTabs` 的 Compact 变体；从关闭命令取得源数据项，从排序命令取得两个索引。[页签指南](guides/navigation-and-actions.zh-CN.md#紧凑工作区页签) |
| 显示二维码或条形码 | 将文本绑定到 `Value`。用 `AlderQrCode.Size` 选择二维码尺寸，也可显式设置两个控件的 `Width` 和 `Height`，布局后读取 `Status` 处理 `TooSmall`。通过 `AlderBarcode.Format` 和 `ShowText` 设置码制和编号显示。[接入指南](guides/data-controls.zh-CN.md#二维码与条形码) |
| 跨页多选、按需加载树节点 | 用 `SelectedKeys` 提交完整选择。Autocomplete 多选值在单行内横向滚动。用 `CheckedKeys` 记录树的勾选状态，向树的异步加载器传递取消标记。[选择器](guides/forms.zh-CN.md) · [树控件](guides/data-controls.zh-CN.md) |
| 校验编辑表单 | 通过表单的 `Submit` 或 `TrySubmit()` 运行必填校验。宿主管理业务校验和持久化。[表单契约](components/alder-form.api.zh-CN.md) |

[本版完整变更](releases/2.2.0.zh-CN.md)

## 当前源码的按钮布局与语义配色

用 `AlderButton.Shape` 选择 Capsule、Rounded 或 SmallRadius，也可直接设定 `CornerRadius`。设置 `Layout="Vertical"` 可将图标放在文字上方的独立底座中。Soft、Solid 通过 `Color` 选择语义配色，Ghost 按钮设置 `IsIconOnly="True"` 后也可用 `Color` 设置图标颜色。操作绑定到 `Command`。标准 Outline 按钮的 1 DIP 边框与 2 DIP 键盘焦点环分别绘制。次要字段使用主题的半透明底色。主样式 Input、InputGroup 和 TextArea 共用 Web 的悬停底色，焦点环贴着字段外缘。标准 Select 和 Autocomplete 键盘聚焦时使用默认底色，焦点环内的 2 DIP 间隔使用主题背景色。ComboBox 处于错误态时，聚焦的编辑框使用强调色环。消费项目以已安装包的对应发布快照为准。[按钮指南](guides/navigation-and-actions.zh-CN.md#按钮) · [按钮 API](components/generated/alder-button.api.md)

## 当前源码的按钮和输入圆角

在 AXAML 中设置 `Shape`，在 C# 中调用 `control.Shape = ButtonShape.Rounded`。`Capsule`、`Rounded`、`SmallRadius` 分别对应 24、12、6 DIP，`Default` 使用当前主题。每个控件按需设置，拼接按钮仅在外缘使用圆角，输入框的焦点环跟随外框。[按钮](guides/navigation-and-actions.zh-CN.md#按钮) · [输入框](guides/forms.zh-CN.md#输入控件圆角档位)

## 当前源码的标签

将 `AlderTag.Color` 绑定为 `TagColor`，也可在 AXAML 中直接填写语义色名称或十六进制色值。样式可选 Solid、Filled、Outlined，尺寸可选 Small、Medium、Large。用 `AlderTagGroup` 提供默认样式，并绑定 `RemoveCommand` 更新集合。[标签指南](guides/data-controls.zh-CN.md#标签) · [标签 API](components/generated/alder-tag.api.md)

## 当前源码的导航和文件树

- Expandable Action Bar 由悬停展开时保留原操作，指针移动后再交接。菜单浮层在行边缘轻微移入移出时保留高亮。主按钮的默认与交互底色使用共享的强调色。Dropdown 从首个合成帧起就在最终位置淡入。Select 在悬停或聚焦时预备标准浮层，并提前布局较短的纯文本列表。较长的列表使用虚拟化。Select 和 Autocomplete 的相邻可用选项连续交接悬停高亮。Autocomplete 搜索框获焦时立即显示描边。[操作栏、菜单与按钮](guides/navigation-and-actions.zh-CN.md) · [动效](guides/motion.zh-CN.md)
- 有标题的 `AlderSidebarGroup` 在展开侧栏中为组内内容增加 8 DIP 缩进。折叠后，导航图标在各自行内居中。用 `AlderSidebarMenu` 组织多级菜单，其 `GuideLines` 默认为 `Hidden`，也可选 `Always` 或 `Hover`。未选中行以中性色淡入淡出呈现悬停，选中指示器可滑过分组间隔。折叠态从图标旁打开子菜单，选中子项后侧栏保持折叠。[侧栏接入](guides/navigation-and-actions.zh-CN.md#applayout-与-sidebar) · [Sidebar Menu API](components/generated/alder-sidebar-menu.api.md)
- 多页面工作区可将 Sidebar 与 `AlderTabs Variant="Compact"` 组合。默认中性色让 `AlderCard` 和页签内容区形成层次。`Background` 设置页签栏底色，`IndicatorBrush` 设置选中页签和内容区的共用底色。旧选中页签滚出视口后，选中轮廓会直接出现在点中的页签上。[紧凑工作区页签](guides/navigation-and-actions.zh-CN.md#紧凑工作区页签)
- 将 `AlderBloomMenu.CloseLabel` 绑定到本地化的无障碍名称。紧凑关闭按钮平时透明，交互时显示中性底色。[Bloom Menu](COMPONENTS.zh-CN.md#操作与菜单)
- 用 `AlderFileTree` 浏览和移动文件节点。默认主题中，各层级相邻可见节点的行间距为 3 DIP。[文件树接入](guides/data-controls.zh-CN.md#file-tree) · [File Tree API](components/generated/alder-file-tree.api.md)
- 将 `AlderFloatingToc.ScrollHost` 绑定到正文的滚动容器。鼠标在展开的目录面板内滚动时，滚轮事件留在面板内，到顶或到底时也是如此。[目录接入指南](guides/data-controls.zh-CN.md#其他数据展示)

## 当前源码的卡片内表单

在默认 `AlderCard` 内使用主样式的 `AlderInput` 和 `AlderSelect`。主题为卡片绘制一层底色，并分别提供浅色与深色的字段底色。[卡片内表单](guides/forms.zh-CN.md#卡片内表单)

## 当前源码的表格列宽

`AlderTable` 和 `AlderDataGrid` 均可用 `AlderTableColumn.Width="Auto"` 按表头与已测量的行内容决定列宽。给表格有限的可用宽度，列总宽超出时可横向滚动。表头和行使用同一个像素对齐后的滚动偏移。表头和普通单元格默认居中，左右各留 6 DIP，固定行高的普通单元格上下各留 7 DIP。[表格列宽与示例](guides/data-controls.zh-CN.md#列宽与对齐)

`AlderDataGrid` 首次布局就按当前已加载视图中的全部行计算 Auto 列宽，包括视口外的单元格。使用服务端分页时，以宿主提供给 `ItemsSource` 的行计算。[DataGrid API](components/alder-data-grid.api.zh-CN.md)

行高一致时设置 `RowHeight`，可滚动表格会在原位复用行容器。用 `AlderPagination.CurrentPage` 确定表格显示哪一页数据。当前页默认使用强调色文字和底色，其他页码悬停时使用中性底色。[分页外观](components/generated/alder-pagination.api.md#appearance-and-motion--外观与动效)

## 2.1.3 的 DataGrid 表头筛选和放射菜单反馈

在 `AlderDataGrid` 上设置 `ShowFilterRow="True"` 可逐列筛选。用 `FilterKind` 配置文本或复选框筛选，将放置行操作按钮的列设为 `IsActionColumn="True"`。[表头筛选](guides/data-controls.zh-CN.md#表头筛选)

放射菜单的中心按钮在悬停时保持默认底色。扇形菜单项悬停时高亮，点击后显示确认底色，键盘聚焦时显示描边。[放射菜单](guides/navigation-and-actions.zh-CN.md#放射菜单)

## 当前源码的通知

将通知中心绑定到可观察的 `AlderNotificationItem` 集合。用 `AlderWindowNotification.Show` 在指定窗口显示可手动管理的消息，通过自定义正文提供按钮或进度。同一位置的新消息入场时，已有消息沿堆叠方向平滑让位。可用 `AlderWindow.WindowNotification.MaxCount` 或 `AlderWindowNotification.SetMaxCount` 设置每个位置的上限，满栈时最早的消息随新消息入场过渡退出。[通知接入](guides/feedback.zh-CN.md#通知中心与窗口通知)

## 新电脑接入

新建业务项目时复制[消费项目 AGENTS.md](../samples/Alder.Avalonia.Scenarios/AGENTS.md)，已有项目把其中的 Alder 说明并入自己的项目指令。还原依赖后从 `obj/project.assets.json` 读取实际版本，访问 `https://luoverse.github.io/Alder.Avalonia/versions/<版本>/llms.txt`。快照中的 `docs/source.json` 记录包版本与文档提交。

离线使用时从同一版本目录或 GitHub Release 下载 `Alder.Avalonia.Docs-<版本>.zip`，解压到业务项目的 `.alder-docs/<版本>/`。把其中的 `llms.txt` 路径给 Agent，随后沿相对链接阅读同一版本的 API、Gallery AXAML、ViewModel 和示例数据。旧版缺少快照时，按下表读取对应标签。

运行离线 Gallery 时，把同一 GitHub Release 的 `.nupkg` 放入本地包源，与已有依赖缓存一起还原。NuGet.org 尚未提供该版本的公开还原时也可使用这种方式。下面的命令在 ZIP 解压目录运行，把本地目录和版本换成实际值。版本记录在 `docs/source.json` 的 `packageVersion`。

~~~sh
dotnet restore samples/Alder.Avalonia.Gallery -p:AlderPackageVersion=2.2.0 --source /path/to/release-packages --source /path/to/cached-dependencies
dotnet run --project samples/Alder.Avalonia.Gallery -p:AlderPackageVersion=2.2.0 --no-restore
~~~

按[示例依赖索引](components/examples.md)定位视图、数据和辅助类型。组件 API 中的命令行会说明传给 `ICommand.Execute` 的参数，类型链接可继续查构造器和返回值。

做预览时，查看组件参考页的「外观与动效」。一起读选择器和色值，并沿实现链接核对 C# 动效。用实际引用的包加载 `AlderTheme`，渲染同版本 Gallery 示例。当前文档包的 `docs/source.json` 会记录主题与控件源码的校验指纹。[原生预览步骤](components/appearance.md#构建原生预览)

从解压后的 ZIP 或源码根目录运行以下命令，新桌面项目会自带项目指令和可运行页面。

~~~sh
dotnet new install ./samples/Alder.Avalonia.Scenarios
dotnet new alder-workspace -n MyWorkspace
~~~

## 按项目实际引用查文档

| 引用方式 | 文档来源 |
| --- | --- |
| `PackageReference`，包括中央版本管理或传递依赖 | 在 `obj/project.assets.json` 中查看目标框架实际解析的版本，或运行 `dotnet package list --project MyApp.csproj --include-transitive`。依次查项目中的 `.alder-docs/<版本>/llms.txt`、固定版本 Pages 的 `versions/<版本>/llms.txt`、[匹配标签](https://github.com/LuoVerse/Alder.Avalonia/tags)。保持后续链接与所选版本一致。 |
| `ProjectReference` 或本地源码 | 从消费项目定位所引用的 Alder 源码，读取那个检出根目录下的 `llms.txt`，并在同一检出内跟进链接。 |
| 早期版本或自定义包 | 在打包时使用的标签或提交下查组件目录、Gallery 和源码。以项目实际引用的程序集及其 XML API 文档为准。 |

[默认分支的原文入口](https://raw.githubusercontent.com/LuoVerse/Alder.Avalonia/main/llms.txt) 可用于查找指南。使用前逐项确认所引用版本的公开类型和属性。本地检出中的新控件可能与较早发布的预览包使用同一个版本字符串。

## Gallery 纯文本入口与可复用 Agent Skill

[Gallery 纯文本索引](https://luoverse.github.io/Alder.Avalonia/llms.txt)可直接打开 Markdown 和示例，无需加载 WebAssembly 界面。索引标明生成时的源码提交。使用固定 NuGet 版本时，按上表顺序读取本地文档或版本快照，缺失时使用标签。

将 [alder-avalonia-consumer Skill](../skills/alder-avalonia-consumer/SKILL.md) 所在目录复制到 Agent 的技能目录，或直接把该文件交给 Agent。单次任务也可以使用下方的仓库指令。

## 接入页面

1. 从[场景指南](SCENARIOS.zh-CN.md)选页面结构、各区控件和滚动宿主。到[逐控件 API 索引](components/index.md)按类名查属性和绑定，再打开对应 Gallery 的 AXAML 和 C# 示例。
2. 用[主题指南](guides/theming.zh-CN.md)确认主题与局部覆盖范围。用[动效指南](guides/motion.zh-CN.md)选择已有动效，并在整个页面使用同一个减少动效偏好。
3. 用[反馈指南](guides/feedback.zh-CN.md)把等待、进度、空结果、失败、成功映射到合适的控件。按 [MVVM 指南](guides/mvvm-integration.zh-CN.md)确认绑定方向、命令参数与状态归属。
4. 用实际解析的依赖构建。验证窄窗、浅色和深色、键盘焦点与浮层关闭、减少动效，以及任务相关的请求状态。

## 接入真实 AI 请求

1. 双向绑定 `AlderPromptInput.Text`。`SendCommand` 接收草稿文本，`StopCommand` 用来取消当前请求。用 `IsSubmitting` 表示发送中的等待，用 `IsRunning` 表示正在生成回复。[输入控件 API](components/generated/alder-prompt-input.api.md)
2. 把会话条目绑定到 `AlderChatConversation.ItemsSource`。在 UI 线程创建流式 Markdown 条目，将模型返回的文本增量追加到当前回复，结束时完成流。把消息正文、稳定 ID 和请求结果留在宿主模型，重开时据此恢复会话。[会话 API](components/generated/alder-chat-conversation.api.md) · [流式输出示例](guides/chat-and-markdown.zh-CN.md)
3. 在宿主的客户端或服务端处理模型调用、密钥、重试、附件上传和工具授权。先用示例数据验证发送、停止和重开，再接真实模型。[Gallery 会话示例与 ViewModel](components/examples/chat-conversation.md)
4. 给编程助手提供消费项目路径、预期的发送／停止／恢复行为，以及匹配版本的 `llms.txt`。验证时可沿用项目已有的还原结果，或从本地源使用同版发布包和依赖缓存。核对外观与动效时，从相关控件的「外观与动效」参考进入，在实际主题和视口下运行预览。[原生预览](components/appearance.md#构建原生预览)

## 可复制到消费项目的 AGENTS.md

~~~markdown
## Alder.Avalonia 页面

新增或修改 Avalonia 页面前，检查本项目已有的布局、主题，以及实际解析的
Alder.Avalonia 引用。ProjectReference 读取所引用检出的 llms.txt。
PackageReference 先查 .alder-docs/<版本>/llms.txt 或对应版本的 Pages 快照。若均不可用，从 https://github.com/LuoVerse/Alder.Avalonia/tags 找到
匹配版本的标签，读取该标签中的 llms.txt 和链接文档。标签没有索引时，
查该版本的组件目录、Gallery 和公开源码，或程序集 XML 文档。

根据场景指南选页面结构与控件。用逐控件 API 索引查类和示例，确认命名空间、绑定类型和方向、
命令参数，以及滚动由哪一层负责。沿用本项目的导航和主题约定。查看 llms.txt
链接的主题、动效、反馈和 MVVM 指南。用业务状态驱动控件，复用 Alder 的语义资源
和内置动效。

在同一版本的组件参考页核对枚举取值和「外观与动效」。预览使用真实 Alder 控件和同版本 Gallery 示例。
使用项目实际解析的依赖构建，检查窄窗、浅色与深色、键盘焦点、减少动效和相关请求状态。
~~~

## 给 Agent 描述一个页面

给出任务、消费项目路径和影响选型的关键行为，例如：

> 在 `MyApp.csproj` 中做一个工作项管理页，支持按状态和文本筛选，单选时显示行详情，多选时批量完成。滚动表格时保留筛选区，在最小支持窗口宽度下验证页面。

> 给 `MyApp.csproj` 接入审批模板设计页，从 `.alder-docs/2.2.0/llms.txt` 查 `AlderWorkflowEditor`。沿用现有人员和角色目录的稳定 ID，用 `SaveCommand` 保存草稿，并单独提供完整性检查。验证单条件金额分支、角色会签、独立超时转审出线，以及保存重开后的目标和坐标。

[场景指南](SCENARIOS.zh-CN.md#筛选管理页) 可定位到表格、选中和布局的实现。[独立示例项目](../samples/Alder.Avalonia.Scenarios/README.md) 支持引用库源码运行，也可以复制到其他工作区后引用 NuGet 包构建。
