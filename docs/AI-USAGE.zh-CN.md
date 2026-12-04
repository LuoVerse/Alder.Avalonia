# 在消费项目中接入 Alder 和编码 Agent

[English](AI-USAGE.md) · **简体中文**

给 Agent 提供业务项目的 `.csproj` 路径、目标页面和期望行为，并从 [Alder 文档索引](../llms.txt) 开始。已还原的项目以目标框架在 `obj/project.assets.json` 中解析出的版本为准。依赖还未还原时，可以先按项目声明的版本阅读固定文档，构建后再核对实际版本。用项目指令或单次任务提供下文的约定。

## 2.1.0 组件入口

| 消费端任务 | 接入点 |
| --- | --- |
| 打开放射操作菜单 | 将 `AlderRadialMenu.OpenDuration` 绑定到 `TimeSpan` 并绑定条目命令。默认 600 毫秒，设为零立即展开。再次打开时清除上次点击高亮。[放射菜单](guides/navigation-and-actions.zh-CN.md#放射菜单) |
| 在侧栏放置账号菜单 | 将 `AlderUserMenu` 放在 `AlderSidebar.Footer`，也适用于 `AlderAppLayout` 内的侧栏。双向绑定 `ThemeMode` 可保存偏好，宿主管理主题时设置 `AutoApplyTheme="False"`。通过 `ShowLogOut="True"` 启用内置退出按钮并绑定 `LogOutCommand`，其余账号操作通过 `ItemsSource` 提供。[接入指南](guides/navigation-and-actions.zh-CN.md#侧栏账号菜单) |
| 设计审批流程 | 双向绑定 `AlderWorkflowEditor.Workflow`，绑定 `UserItems`、`RoleItems` 和 `ConditionalTypes`。`SaveCommand` 接收 `AlderWorkflowDefinition` 快照，`ValidateWorkflow()` 单独检查完整性。设置 `ShowAdvancedBranchConfiguration="False"` 可限定一个比较条件和满足／不满足两条出线。按需通过 `AllowedTimeoutActions` 开放直接同意、继续等待和转审。含直接同意或继续等待的文件使用 schema 8，需要 2.0.5 或兼容读取器。宿主负责解析角色、执行审批和处理超时。[最小接入与 JSON](../samples/Alder.Avalonia.WorkflowPrototype/README.zh-CN.md) · [Gallery 源码](components/examples/workflow-editor.md) |
| 编辑报表模板 | 双向绑定 `AlderReportDesign.Document`，通过 `SampleData` 独立提供预览记录。从 `AlderReportDocument` 查纸张、边距和页带位置的契约。[模板与数据](components/examples/report-design.md) · [文档 API](components/generated/alder-report-document.api.md) |
| 接入模型对话 | 用 `AlderPromptInput` 绑定草稿、发送、停止和生成状态，将 `AlderChatConversation` 放在有限高度的消息区。宿主管理模型请求、取消、历史和工具调用。[流式输出与历史恢复](guides/chat-and-markdown.zh-CN.md) |
| 管理多个文档页签 | 选择 `AlderTabs` 的 Compact 变体；从关闭命令取得源数据项，从排序命令取得两个索引。[页签指南](guides/navigation-and-actions.zh-CN.md#紧凑工作区页签) |
| 跨页多选、按需加载树节点 | 用 `SelectedKeys` 提交完整选择，用 `CheckedKeys` 记录树的勾选状态，向树的异步加载器传递取消标记。[选择器](guides/forms.zh-CN.md) · [树控件](guides/data-controls.zh-CN.md) |
| 校验编辑表单 | 通过表单的 `Submit` 或 `TrySubmit()` 运行必填校验。宿主管理业务校验和持久化。[表单契约](components/alder-form.api.zh-CN.md) |

[本版完整变更](releases/2.1.0.zh-CN.md)

## 新电脑接入

新建业务项目时复制[消费项目 AGENTS.md](../samples/Alder.Avalonia.Scenarios/AGENTS.md)，已有项目把其中的 Alder 说明并入自己的项目指令。还原依赖后从 `obj/project.assets.json` 读取实际版本，访问 `https://luoverse.github.io/Alder.Avalonia/versions/<版本>/llms.txt`。快照中的 `docs/source.json` 记录包版本与文档提交。

离线使用时从同一版本目录或 GitHub Release 下载 `Alder.Avalonia.Docs-<版本>.zip`，解压到业务项目的 `.alder-docs/<版本>/`。把其中的 `llms.txt` 路径给 Agent，随后沿相对链接阅读同一版本的 API、Gallery AXAML、ViewModel 和示例数据。旧版缺少快照时，按下表读取对应标签。

如果需要运行离线 Gallery，可把同一发布页的 `.nupkg` 放入本地包源，与已有依赖缓存一起还原。下面的命令在 ZIP 解压目录运行，把本地目录和版本换成实际值。版本记录在 `docs/source.json` 的 `packageVersion`。

~~~sh
dotnet restore samples/Alder.Avalonia.Gallery -p:AlderPackageVersion=2.1.0 --source /path/to/release-packages --source /path/to/cached-dependencies
dotnet run --project samples/Alder.Avalonia.Gallery -p:AlderPackageVersion=2.1.0 --no-restore
~~~

按[示例依赖索引](components/examples.md)定位视图、数据和辅助类型。组件 API 中的命令行会说明传给 `ICommand.Execute` 的参数，类型链接可继续查构造器和返回值。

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

使用项目实际解析的依赖构建，检查窄窗、浅色与深色、键盘焦点、减少动效和相关请求状态。
~~~

## 给 Agent 描述一个页面

给出任务、消费项目路径和影响选型的关键行为，例如：

> 在 `MyApp.csproj` 中做一个工作项管理页，支持按状态和文本筛选，单选时显示行详情，多选时批量完成。滚动表格时保留筛选区，在最小支持窗口宽度下验证页面。

> 给 `MyApp.csproj` 接入审批模板设计页，从 `.alder-docs/2.1.0/llms.txt` 查 `AlderWorkflowEditor`。沿用现有人员和角色目录的稳定 ID，用 `SaveCommand` 保存草稿，并单独提供完整性检查。验证单条件金额分支、角色会签、独立超时转审出线，以及保存重开后的目标和坐标。

[场景指南](SCENARIOS.zh-CN.md#筛选管理页) 可定位到表格、选中和布局的实现。[独立示例项目](../samples/Alder.Avalonia.Scenarios/README.md) 支持引用库源码运行，也可以复制到其他工作区后引用 NuGet 包构建。
