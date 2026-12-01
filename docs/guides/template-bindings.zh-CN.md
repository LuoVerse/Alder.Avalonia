# 在模板内绑定数据和页面命令

[English](template-bindings.md) · [MVVM 接入](mvvm-integration.zh-CN.md)

为模板的 `x:DataType` 填写下表中的对象类型。外层视图继续使用页面 ViewModel。设备示例把同一组选项用于表格、选择器和地图，弹窗内的按钮调用页面命令。[可运行的 AXAML](../../samples/Alder.Avalonia.Scenarios/Views/DeviceMapView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/DeviceMapViewModel.cs)

| 模板入口 | 模板内绑定到什么 |
| --- | --- |
| AlderTable、AlderDataGrid 的 AlderTableColumn.CellTemplate | 数据源中的整行，如示例的 Device。CellTemplate 优先于列的 Binding；列头 HeaderTemplate 收到列的 Header。EmptyContentTemplate 和 FooterTemplate 分别收到表格的 EmptyContent 和 Footer。 |
| AlderSelect 及相关选择器的 ItemTemplate | ItemsSource 中的原始选项，如 Device。单选展示区使用 SelectionTemplate 时传入 SelectedItem。项目使用文本编辑区或多选标签时，按实际展示区选择模板。 |
| AlderTreeView.ItemTemplate | 当前层级的业务节点。TreeDataTemplate 的 x:DataType 写节点类型，ItemsSource 绑定该节点的子项集合。使用显式容器时，HeaderTemplate 收到容器的 Header。[层级节点示例](../../samples/Alder.Avalonia.Gallery/Views/TreeViewExample.axaml) |
| AlderFileTree.ItemTemplate | 内置模型是 AlderFileTreeNode。自定义 TreeDataTemplate 时保留 Children 绑定，使用 Title 显示名称。[默认文件树模板](../../src/Alder.Avalonia/Themes/FileTree.axaml) |
| AlderMap.MarkerPopupTemplate | 当前选中的 AlderMapMarker。Title 是标记名，Detail 的类型取决于创建标记时放入的业务对象。默认弹窗在没有自定义模板时用 Detail 作为正文。 |
| AlderMap.OverlayContentTemplate | 页面传给 OverlayContent 的对象。为它单独声明数据类型，可用于图例或地图操作区。[地图主题](../../src/Alder.Avalonia/Themes/Map.axaml) |

地图的标记详情位于地图自己的模板内。设备示例用 `$parent[alder:AlderMap].((vm:DeviceMapViewModel)DataContext).Locate` 取得页面命令，`CommandParameter="{CompiledBinding}"` 传入当前标记。表格的列内按钮可以沿 AlderTable 取页面命令，同时传入当前行。[表格命令示例](../../samples/Alder.Avalonia.Gallery/Views/TableExample.axaml)

验证时选第二台设备，检查选择器、表格高亮和弹窗同步。点击弹窗的 “Locate device”，应保留该设备并把地图缩放到 15。树模板另行展开一个含子节点的项目，确认子项使用相同的节点模板。
