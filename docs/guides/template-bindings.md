# Bind data and page commands inside templates

[简体中文](template-bindings.zh-CN.md) · [MVVM integration](mvvm-integration.md)

Use the object's type below as the template's `x:DataType`. Keep the page ViewModel on the outer view. The device example shares records between a table, picker and map, then calls a page command inside a marker popup. [Runnable AXAML](../../samples/Alder.Avalonia.Scenarios/Views/DeviceMapView.axaml) · [ViewModel](../../samples/Alder.Avalonia.Scenarios/ViewModels/DeviceMapViewModel.cs)

| Template slot | Data inside the template |
| --- | --- |
| AlderTable or AlderDataGrid, AlderTableColumn.CellTemplate | The entire source row, such as Device. CellTemplate takes precedence over the column Binding. HeaderTemplate receives the column Header. EmptyContentTemplate and FooterTemplate receive the table's EmptyContent and Footer. |
| AlderSelect and related pickers, ItemTemplate | The original option from ItemsSource, such as Device. SelectionTemplate receives SelectedItem when the single selected-value presenter is shown. Editable text fields and multiple-selection tags have their own presentation. |
| AlderTreeView.ItemTemplate | The business node at the current level. Set the TreeDataTemplate data type to the node type and its ItemsSource to that node's children. With explicit containers, HeaderTemplate receives the container's Header. [Hierarchical example](../../samples/Alder.Avalonia.Gallery/Views/TreeViewExample.axaml) |
| AlderFileTree.ItemTemplate | The built-in node type is AlderFileTreeNode. Keep its Children binding when replacing the TreeDataTemplate and display Title. [Default file tree template](../../src/Alder.Avalonia/Themes/FileTree.axaml) |
| AlderMap.MarkerPopupTemplate | The selected AlderMapMarker. Title is its label. Detail holds the business object supplied by the host. The default popup uses Detail as its body when no custom template is set. |
| AlderMap.OverlayContentTemplate | The object supplied to OverlayContent. Declare its type separately for a legend or map toolbar. [Map theme](../../src/Alder.Avalonia/Themes/Map.axaml) |

The marker popup is a child of the map template. The device example uses `$parent[alder:AlderMap].((vm:DeviceMapViewModel)DataContext).Locate` for the command and `CommandParameter="{CompiledBinding}"` for the current marker. A table-cell button can resolve its page command through the owning AlderTable and pass the current row. [Table command example](../../samples/Alder.Avalonia.Gallery/Views/TableExample.axaml)

Select the second device and check the picker, highlighted row and marker popup agree. Activate “Locate device” and verify the selected device stays active at zoom 15. For a tree template, expand a parent and check that its children render using the node template.
