# 表格、看板、日程与地图

[English](data-controls.md) · **简体中文**

这些控件从应用的数据模型生成界面。把数据和顺序保存在业务记录中，把用户上次使用的视图状态保存在偏好设置中。重开页面时先重建数据集合与模板，再用稳定的 ID 恢复选中、展开和定位。

## 报表模板设计

用 `AlderReportDesign` 编辑可保存的分页模板。把 `Document` 双向绑定到 `AlderReportDocument`，并把记录作为独立的 `JsonObject` 传给 `SampleData`。替换该对象会刷新预览；`EditorLanguage` 设置编辑器语言，`IsModified` 可读取当前修改状态。用 `AlderReportDocument.FromJson(json)` 打开模板，用 `Document.ToJson()` 保存。模板版本字段描述文件格式，独立于 NuGet 版本。

元素位置和尺寸是纸张边距内可用区域的比例。页眉、正文和页脚通过 `ReportBand` 分组。字段的 `Value` 指向根数据，表格的 `Value` 指向行集合，`ReportColumn.Path` 相对每条记录解析。纸张支持 A4、A5 和 Letter，可设置方向和毫米边距，再用编辑器预览分页效果。[API](../components/generated/alder-report-design.api.md) · [出库单模板、数据和绑定示例](../components/examples/report-design.md)

在「页面布局」中分别设置上、下、左、右页边距。代码可调用 `document.WithMargins(new ReportPageMargins(left, top, right, bottom))`，单位为毫米。旧模板的 `MarginMm` 仍作为四边默认值。纵向标尺上的四个手柄分别控制页眉和页脚的上下沿。将同一区域的两条边拖到一起即可收起到 0 mm。区域内的组件保留在模板中，画布和预览会隐藏它们，重新拉开后即可看到。

选中表格后可拖动行列分界，或用 F6 选择分界、方向键微调。表格的 `RowWeights` 依次记录表头和每页各行的相对高度，省略项默认为 1。属性栏的字号使用磅，模板中的 `FontSize` 使用 DIP，16.5 pt 对应 22 DIP。

编辑器较窄时，保存状态移到标题下方，预览和保存操作移到工具栏下方。画布标题栏保留页码，样例数据按钮以带可访问名称的图标显示。工具栏仍可横向滚动。

## 树的勾选与按需加载

用 `ShowCheckBoxes` 显示复选框，双向绑定 `CheckedKeys`。勾选与 `SelectedItem` 独立，聚焦行后按空格可切换勾选。通过 `NodeKeySelector` 为每个节点提供唯一的稳定键，通过 `ChildrenSelector` 返回子集合，使折叠分支也能参与父子联动。关闭 `CascadeChecks` 可逐节点独立勾选。

为待加载的节点设置 `CanLoadChildren` 和 `LoadChildrenAsync`。加载函数接收节点与取消令牌，返回子节点集合。展开期间显示加载指示，失败后可点击重试。折叠或移除节点会取消进行中的请求，已加载分支重新展开时复用结果。 [Gallery](../../samples/Alder.Avalonia.Gallery/Views/TreeViewExample.axaml)

## Table 与 Data Grid

使用 `AlderTable` 展示行、列和选择。需要固定列、拖拽重排、显式配置虚拟化或服务端排序时，使用同一套列定义的 `AlderDataGrid`。下面的 AXAML 放在已声明 `alder`、`local` 命名空间以及 ViewModel `x:DataType` 的视图中。

```xml
<alder:AlderDataGrid Height="320" RowHeight="40"
                     ItemsSource="{CompiledBinding Rows}"
                     RowKeySelector="{CompiledBinding RowKey}"
                     SelectionMode="Multiple" ShowSelectionCheckboxes="True"
                     SelectedKeys="{CompiledBinding SelectedKeys, Mode=TwoWay}"
                     SortDescriptor="{CompiledBinding Sort, Mode=TwoWay}">
  <alder:AlderDataGrid.Columns>
    <alder:AlderTableColumn Key="title" Header="任务" Width="Auto"
                            CanSort="True" SortComparison="{CompiledBinding ByTitle}">
      <alder:AlderTableColumn.CellTemplate>
        <DataTemplate x:DataType="local:TaskRow">
          <TextBlock Text="{CompiledBinding Title}" />
        </DataTemplate>
      </alder:AlderTableColumn.CellTemplate>
    </alder:AlderTableColumn>
  </alder:AlderDataGrid.Columns>
</alder:AlderDataGrid>
```

例如，令 `TaskRow` 为 `record TaskRow(string Id, string Title)`，`Rows` 为 `ObservableCollection<TaskRow>`，`RowKey` 为 `Func<object, object>`（`row => ((TaskRow)row).Id`），`ByTitle` 为 `Comparison<object>`（比较两个 `TaskRow` 的标题）。`SelectedKeys` 使用 `IReadOnlyCollection<object>?`，`Sort` 使用 `AlderTableSort?`。由应用代码重新赋值时，通过 ViewModel 的属性变更通知更新控件。

| 操作 | 接入方式 |
| --- | --- |
| 树形行 | 提供 `ChildrenSelector`，设置 `TreeColumnKey`，双向绑定 `ExpandedKeys` |
| 服务端排序 | 设 `SortMode="External"`，在 `SortChangedCommand` 中使用收到的 `AlderTableSort` 重新查询。初次载入时用已保存的排序发起首个请求 |
| 增量加载 | 用 `HasMoreItems`、`IsLoading` 和 `LoadMoreCommand` 管理后续页。由业务命令防止重复请求，查询条件变更时丢弃旧请求的结果 |
| 拖拽行 | 开启 `CanReorderRows` 并绑定 `ReorderCommand`，根据 `DataGridReorderRequest` 的行键、目标键、位置和父键更新数据源。默认在排序生效时关闭拖拽 |
| 从上次状态继续 | 保存选中和展开项的业务 ID，以及排序的列 `ColumnKey` 和 `Direction`。恢复时保留 ID 的原始类型，例如整数键恢复为整数。丢弃失效列和已删除的项 |

为网格提供有限高度，例如放在 `Grid` 的星号行中，让网格内部滚动。`VisibleRowCount` 统计的是当前展开后展平视图中的总行数。验证虚拟化时，应在有限视口内检查实际生成的行容器。[Table 示例](../../samples/Alder.Avalonia.Gallery/Views/TableExample.axaml) · [Data Grid 示例](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml) · [Data Grid ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/DataGridViewModel.cs)

### 表头筛选

在 `AlderDataGrid` 上设置 `ShowFilterRow="True"`，为各列启用文本搜索或复选框筛选。放置行操作按钮的列设为 `IsActionColumn="True"`。本地筛选绑定 `FilterValueSelector`，由宿主查询和分页时使用外部模式并处理 `FilterChangedCommand`。[表头筛选 API](../components/alder-data-grid.api.zh-CN.md#表头筛选)

### 列宽与对齐

设置 `Width="Auto"`，列宽取可见表头与已测量行内容中所需的最大宽度，并应用 `MinWidth` 和 `MaxWidth`。仍可指定固定宽度，也可用默认星号宽度。Auto 和星号列混用时，星号列分配剩余空间。列总宽超过视口时，横向滚动即可查看。Auto 表头、行以及 DataGrid 的固定列使用同一个像素对齐后的滚动偏移。

`AlderDataGrid` 在布局 Auto 列前会测量当前筛选、展开后已加载的全部行，包括视口外的行和列。行容器继续按需生成，滚动同一批数据时列宽保持稳定。使用服务端分页时，测量范围是宿主当前提供的行。Gallery 的虚拟化示例会在首屏为末行较长的 SKU 留足宽度。[Gallery 示例](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml)

`AlderTable` 测量每个已生成行中的 Auto 列，包括横向视口外的列。表头和普通单元格默认居中，两侧各留 6 DIP，可通过 `HorizontalContentAlignment` 覆盖。固定行高的普通单元格上下各留 7 DIP。`ActualWidth` 记录实际列宽，`Width` 保留配置值。

设置固定 `RowHeight` 时，可滚动表格会在原位复用行容器，减少快速纵向滚动时的布局开销。自动行高与直接提供 `TableViewRow` 容器的集合使用原生列表面板。分页时，用 ViewModel 中同一个页码驱动 `AlderPagination.CurrentPage` 和表格的 `ItemsSource`。[分页器](navigation-and-actions.zh-CN.md)

[列 API](../components/generated/alder-table-column.api.md)

## 键盘进入网格与窄窗详情

多选网格显示复选框时，从页面按 Tab 可能先进入表头的全选复选框，下一次就离开网格。应从筛选框用 Tab 和 Shift+Tab 实际走一遍。直接调用行或排序按钮的 `Focus()`，只能验证已经取得焦点之后的行为。

一种可运行的接法是在工具栏放一个可通过 Tab 到达的 `AlderSelect` 用于排序，并给网格提供明确的行入口，例如在指定入口按下方向键。排序选择器与 `SortChangedCommand` 共用同一条外部查询路径。可排序的列头会先更新 `SortDescriptor`，再调用命令。工具栏选择或恢复状态主动设置排序描述时，由宿主发起查询。加载期间可以保留旧行，取消或忽略已经失效的结果。

以下视图层方法应在布局完成后调用。没有已呈现的行时，将焦点留在入口或移回搜索框。进入行后，让网格继续处理方向键和空格。需要回到特定记录时先按业务键定位，若该行在视口外，需让它进入视口后再聚焦。行容器可能被回收，应在需要时重新查找。

~~~csharp
using System.Linq;
using Alder.Avalonia.Controls;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;

static bool FocusFirstGridRow(AlderDataGrid grid)
{
    var table = grid.GetVisualDescendants().OfType<TableView>().FirstOrDefault();
    var row = table?.GetRealizedContainers().OfType<Control>()
        .FirstOrDefault(item => item.Focusable && item.IsEffectivelyVisible && item.IsEffectivelyEnabled);
    return row?.Focus(NavigationMethod.Tab) == true;
}
~~~

主从页面给网格有限视口，详情区单独负责自己的滚动。在最小支持窗宽和窗高下，检查显示详情后还剩几行完整记录。上下堆叠空间不足时，在全宽列表和全宽详情之间切换，ViewModel 保留选中的业务键。提供明确的打开及返回入口，布局完成后将焦点移入详情，返回时聚焦对应行，找不到时回到搜索框。[带类型的详情模板](mvvm-integration.zh-CN.md#用带类型的模板展示选中记录)

## Kanban

`AlderKanban.ItemsSource` 提供列。列模板用 `AlderKanbanColumn` 声明 `Key`、`Header` 和卡片的 `ItemsSource`。拖拽命令收到 `KanbanMoveRequest`，其中 `SourceColumn` 和 `TargetColumn` 是列的 `Key`，`Item` 是卡片对象，`TargetIndex` 是应用移动后的插入位置。同列移动时可用 `ObservableCollection.Move`，跨列时从源集合移除后插入目标集合。提交前用当前集合重新定位卡片，以处理拖动期间的数据更新。

例如，在项目数据中保存如下记录。由拖拽命令更新卡片的列 ID 和顺序。打开看板时先按列 ID 分组，再按每列的顺序构建绑定集合。跨列移动时，源列和目标列的顺序应一并保存。

```json
{
  "columns": [
    { "id": "todo", "title": "待办", "taskIds": ["t-12", "t-18"] },
    { "id": "doing", "title": "进行中", "taskIds": ["t-09"] }
  ]
}
```

[列与卡片模板](../../samples/Alder.Avalonia.Gallery/Views/KanbanExample.axaml) · [同列和跨列移动代码](../../samples/Alder.Avalonia.Gallery/ViewModels/KanbanViewModel.cs)

## File Tree

当前源码的默认主题在相邻可见节点行之间留出 3 DIP，包括文件夹与第一个子节点之间。通过 `AlderFileTree.GuideLines` 可控制竖向缩进引导线。[File Tree API](../components/generated/alder-file-tree.api.md)

```csharp
using Alder.Avalonia.Controls;

var folder = new AlderFileTreeNode("project-id", "Project")
{
    IsFolder = true,
    IsExpanded = true
};
folder.Children.Add(new AlderFileTreeNode("notes-id", "notes.md"));
var tree = new AlderFileTree { ItemsSource = new[] { folder } };
```

节点用 `Key` 标识，`Children` 维护层级。需要拖拽时，按 Gallery 示例启用拖放并绑定 `MoveCommand`。命令收到 `AlderFileTreeMove`，根据 `Items`、`Target` 和 `Position` 判断移动范围。应用负责权限判断、防止把目录移入自己的子树，以及在真实文件移动成功后更新节点集合。

保存应用自己的节点记录，例如 `id`、`parentId`、顺序和名称。节点从文件系统生成时，刷新后可按稳定 ID 恢复状态。展开状态存节点键，重新构建时设置各节点的 `IsExpanded`。多选也可保存键，加载后将键解析成新的节点对象再恢复选择。[File Tree 示例](../../samples/Alder.Avalonia.Gallery/Views/FileTreeExample.axaml) · [拖拽与多选 ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/FileTreeViewModel.cs)

## Agenda

`Events` 接收 `AlderAgendaEvent` 的可观察集合。应用把新增、移动、调整结束时间和删除接到 `EditCommand`，接收 `AlderAgendaEdit`。创建时分配稳定 ID，修改时按 ID 替换记录，删除时从集合移除。业务校验和写入存储都在命令中完成。下面是 ViewModel 里的移动或调整时长分支。

```csharp
using Alder.Avalonia.Controls;
using System.Collections.ObjectModel;

static void UpdateTimes(ObservableCollection<AlderAgendaEvent> events, AlderAgendaEdit edit)
{
    for (int i = 0; i < events.Count; i++)
    {
        if (events[i].Id != edit.Event?.Id)
            continue;

        events[i] = events[i] with { Start = edit.Start, End = edit.End };
        return;
    }
}
```

保存业务事件的 ID、标题、时间及全天标记。控件的 `Start` 和 `End` 是日程时区中的墙上时间。保存实际时刻时，在应用层保留时区并完成映射。全天事件的结束日期是排他的，例如 11 月 26 日这一天的全天事件结束于 11 月 27 日。恢复视图时可以再设置 `DisplayDate`、`View` 和 `SelectedEventId`。[Agenda 示例](../../samples/Alder.Avalonia.Gallery/Views/AgendaExample.axaml) · [完整编辑 ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/AgendaViewModel.cs)

## Map

`AlderMap` 使用宿主提供的地理数据。`Basemap` 可放底图多边形，`Paths` 画线路或区域，`RoadLayers` 按缩放层级绘制路网，`Markers` 提供地点及其弹窗内容。

```csharp
using Alder.Avalonia.Controls;

var station = new MapCoordinate(31.2304, 121.4737);
var map = new AlderMap
{
    Center = station,
    Zoom = 12,
    Markers = new[] { new AlderMapMarker(station, "站点 A") }
};
```

上面的代码只提供一个点位。实际显示道路和边界时，从应用加载对应地理图层。用 `FlyTo(center, zoom)` 实现从结果列表定位。用户偏好可保存 `Center`、`Zoom` 与 `Bearing`。点位详情在应用中保存自己的 ID，加载后将 ID 对应到当前 `Markers` 的对象，再设置 `SelectedMarker`。[地图图层和定位示例](../../samples/Alder.Avalonia.Gallery/Views/MapExample.axaml) · [Map ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/MapViewModel.cs)

## 二维码与条形码

将文本或链接绑定到 `AlderQrCode.Value`。二维码使用 UTF-8 编码和 M 级纠错。`Size` 默认为 Medium，Small、Medium、Large 对应推荐边长 112、144、176 DIP。

将字符串绑定到 `AlderBarcode.Value`，用 `Format` 选择 `Code128` 或 `Ean13`。Code 128 接受可打印 ASCII 字符。EAN-13 接受 12 位数字并计算校验位，也可接收并校验完整的 13 位数字。下方编号显示完整编码值。条形码默认推荐尺寸为 320 × 104 DIP。设置 `ShowText="False"` 可隐藏编号，推荐高度为 84 DIP。

```xml
<alder:AlderQrCode Width="104" Height="88" Value="{CompiledBinding TrackingUrl}"
                   AutomationProperties.Name="包裹跟踪二维码" />
<alder:AlderBarcode Width="280" Height="70" Value="{CompiledBinding WarehouseNumber}"
                    Format="Code128" AutomationProperties.Name="仓库条形码" />
```

显式 `Width` 和 `Height` 决定可用空间，二维码保持正方形并居中。浅色和深色主题均为白底黑码，保留扫描留白。布局完成后可读取或绑定 `Status`，区分 `Ready`、`Empty`、`Invalid` 和 `TooSmall`。无内容、值无效或空间不足时显示占位状态。

每个最窄模块至少占两个完整设备像素。条形码还需至少 24 个设备像素的条高，并留出内边距和可选编号的高度。最小 DIP 尺寸取决于内容、渲染倍率和实际布局空间。相机、扫码枪和打印场景需在目标设备和介质上验证。[二维码示例](../components/examples/qr-code.md) · [条形码示例](../components/examples/barcode.md)

## 标签

`AlderTag.Color` 接受 Neutral、Success、Info、Warning、Error 等语义色，也接受 Avalonia 十六进制色值。C# 可直接赋值 `TagColorPreset` 或 `Avalonia.Media.Color`，也可用 `TagColor.Parse` 解析字符串。颜色需要随数据变化时可绑定 `Color`。

`Variant="Solid"` 使用实底和 1 DIP 细边，自定义色值直接用作底色。`Filled` 使用低强度填充，`Outlined` 使用透明底和 1 DIP 描边。Default 指定颜色时使用浅底。Surface 指定颜色时保留主题表面，并显示有色描边。Solid、Filled、Outlined 未指定颜色时使用 Neutral。语义色跟随当前主题。彩色标签选中后保留底色并显示内侧选中环，键盘焦点环位于外沿。

| `Size` | 最小高度 | 文字 | 前置图标 | 移除叉号 | 移除点击区宽度 |
| --- | --- | --- | --- | --- | --- |
| Small | 20 DIP | 11 DIP | 10 DIP | 6 DIP | 20 DIP |
| Medium（默认） | 24 DIP | 12 DIP | 12 DIP | 8 DIP | 24 DIP |
| Large | 32 DIP | 14 DIP | 16 DIP | 10 DIP | 28 DIP |

标签组为子项提供 `Color`、`Variant` 和 `Size` 默认值，子项可以分别覆盖。绑定 `IsRemovable` 后，可处理 `RemoveRequested`，也可绑定 `AlderTagGroup.RemoveCommand` 来更新集合。自定义内容可继承标签文字样式，也可以显式指定字号。

```axaml
<alder:AlderTag Color="Success" Variant="Solid" Size="Small"
                Content="已通过" Icon="{StaticResource AlderIconCheckCircle}" />
<alder:AlderTag Color="#356C62" Variant="Outlined" Content="设计" />
```

[标签 API](../components/generated/alder-tag.api.md) · [Gallery 示例](../components/examples/tag.md)

## 其他数据展示

| 控件 | 数据与状态 |
| --- | --- |
| List View | 绑定 `ItemsSource` 与项目模板，按需要启用单选或多选。对需恢复的选择保存业务键，再映射回已重建的行对象。[示例](../../samples/Alder.Avalonia.Gallery/Views/ListViewExample.axaml) |
| Carousel | 绑定 `ItemsSource` 与 `ItemTemplate`，用 `SelectedIndex` 或 `GoTo` 恢复停靠位置。内容顺序可能改变时保存项目 ID，重新计算索引。[示例](../../samples/Alder.Avalonia.Gallery/Views/CarouselExample.axaml) |
| Floating TOC | 准备标题条目和内容锚点，将 `ScrollHost` 绑定到正文的滚动容器，用于跟踪当前章节和跳转。鼠标位于展开的目录面板内时，滚轮事件留在面板内，包括条目全部可见或列表已到顶、到底时。记住阅读位置时保存业务章节 ID。[示例](../../samples/Alder.Avalonia.Gallery/Views/FloatingTocExample.axaml) |
| Timeline、KPI、Widget | 用事件、指标或小组件配置重建展示。持久化原始值及其时间、单位等业务信息。[Timeline](../../samples/Alder.Avalonia.Gallery/Views/TimelineExample.axaml) · [KPI](../../samples/Alder.Avalonia.Gallery/Views/KpiExample.axaml) · [Widget](../../samples/Alder.Avalonia.Gallery/Views/WidgetExample.axaml) |
