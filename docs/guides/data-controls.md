# Tables, boards, schedules, and maps

**English** · [简体中文](data-controls.zh-CN.md)

These controls display data from application models. Save data and ordering in application records, and save the user's last view state in preferences. When reopening a page, rebuild the data collections and templates before restoring selection, expansion, and position using stable IDs.

## Report template design

Use `AlderReportDesign` to edit a paginated template. Bind `Document` two-way to an `AlderReportDocument` and pass the records separately as a `JsonObject` through `SampleData`. Replace that object to refresh the preview. Set `EditorLanguage` for the editor chrome and read `IsModified` for pending changes. Open a template with `AlderReportDocument.FromJson(json)` and persist it with `Document.ToJson()`. The template version describes the file format independently of the NuGet version.

Element bounds are fractions of the area inside the paper margins. `ReportBand` groups the header, body and footer. Field values address the root data, table values address a collection, and `ReportColumn.Path` resolves relative to each row. Choose A4, A5 or Letter, set orientation and margins in millimetres, then preview pagination. [API](../components/generated/alder-report-design.api.md) · [Dispatch template, data and bindings](../components/examples/report-design.md)

Use **Page layout** to set the four margins individually, or call `document.WithMargins(new ReportPageMargins(left, top, right, bottom))` with millimetres. Existing templates use `MarginMm` as the default for all four sides. The vertical ruler has two handles for the header and two for the footer. Drag either edge to the other to collapse that band to 0 mm. Its elements stay in the template, are hidden in the canvas and preview, and reappear when you drag the edges apart.

Select a table to drag its row and column dividers, or use F6 to select a divider and the arrow keys to adjust it. The optional `RowWeights` entries give the relative heights of the header and successive row positions on each page. Omitted entries default to 1. The inspector displays font size in points and the template stores `FontSize` in DIPs, so 16.5 pt is 22 DIPs.

At narrow widths, the report designer places document status below the title and Preview and Save below the ribbon tools. The canvas header keeps the page number and a compact Sample data button with an accessible name. The ribbon remains horizontally scrollable.

## Tree checks and on-demand children

Enable `ShowCheckBoxes` and bind `CheckedKeys` two-way. Checking a node or pressing Space on a focused row operates independently of `SelectedItem`. Supply a unique stable `NodeKeySelector` and use `ChildrenSelector` to expose known children even when collapsed. Set `CascadeChecks` to false for independent checks.

For branches with pending children, supply `CanLoadChildren` and `LoadChildrenAsync`. The loader takes the node and a cancellation token and returns the child collection. Expansion shows a loading indicator and offers retry on failure. Collapsing or removing a node cancels its pending request. Reopening a loaded branch reuses its result. [Gallery](../../samples/Alder.Avalonia.Gallery/Views/TreeViewExample.axaml)

## Table and Data Grid

Use `AlderTable` to show rows, columns, and selection. For pinned columns, drag reordering, explicit virtualization settings, or server-side sorting, use `AlderDataGrid` with the same column definitions. Put the following AXAML in a view that declares the `alder` and `local` namespaces and the ViewModel's `x:DataType`.

```xml
<alder:AlderDataGrid Height="320" RowHeight="40"
                     ItemsSource="{CompiledBinding Rows}"
                     RowKeySelector="{CompiledBinding RowKey}"
                     SelectionMode="Multiple" ShowSelectionCheckboxes="True"
                     SelectedKeys="{CompiledBinding SelectedKeys, Mode=TwoWay}"
                     SortDescriptor="{CompiledBinding Sort, Mode=TwoWay}">
  <alder:AlderDataGrid.Columns>
    <alder:AlderTableColumn Key="title" Header="Task" Width="Auto"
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

For example, define `TaskRow` as `record TaskRow(string Id, string Title)` and `Rows` as an `ObservableCollection<TaskRow>`. Use a `Func<object, object>` for `RowKey` (`row => ((TaskRow)row).Id`) and a `Comparison<object>` for `ByTitle` (compare the titles of two `TaskRow` objects). Use `IReadOnlyCollection<object>?` for `SelectedKeys` and `AlderTableSort?` for `Sort`. Raise property change notifications when assigning new values from application code.

| Operation | Integration |
| --- | --- |
| Tree rows | Provide `ChildrenSelector`, set `TreeColumnKey`, and bind `ExpandedKeys` two-way. |
| Server-side sorting | Set `SortMode="External"` and requery using the `AlderTableSort` passed to `SortChangedCommand`. Use the saved sort for the first request. |
| Incremental loading | Manage subsequent pages with `HasMoreItems`, `IsLoading`, and `LoadMoreCommand`. Prevent duplicate requests in the application command and discard stale results when query criteria change. |
| Dragging rows | Enable `CanReorderRows` and bind `ReorderCommand`. Update the source using the row key, target key, position, and parent key from `DataGridReorderRequest`. Dragging is disabled by default while sorting is active. |
| Restoring view state | Save the application IDs for selected and expanded items, along with the sort's `ColumnKey` and `Direction`. Restore the original ID types, such as integers for integer keys. Drop missing columns and deleted items. |

Give the grid a bounded height, for example by placing it in a star-sized `Grid` row, so it can scroll internally. `VisibleRowCount` counts all rows in the flattened view after expansion. To verify virtualization, inspect the row containers actually created within a bounded viewport. [Table example](../../samples/Alder.Avalonia.Gallery/Views/TableExample.axaml) · [Data Grid example](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml) · [Data Grid ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/DataGridViewModel.cs)

### Header filters

Set `ShowFilterRow="True"` on `AlderDataGrid` to enable per-column text searches and checkbox filters. Mark columns containing row action buttons with `IsActionColumn="True"`. Bind `FilterValueSelector` for local filtering, or handle `FilterChangedCommand` in external mode when the host queries and pages the results. [Header filter API](../components/alder-data-grid.api.md#header-filters)

### Column sizing

Set `Width="Auto"` to use the largest natural width of the visible header and measured row content, within `MinWidth` and `MaxWidth`. Fixed widths and the default star sizing are also supported. With a mix of Auto and star widths, star columns share the remaining viewport width. If the columns exceed the viewport, scroll horizontally to reach them. Auto headers and rows use the same pixel-aligned scroll offset, including the pinned columns in DataGrid.

`AlderDataGrid` measures all loaded rows in the current filtered and expanded view before laying out Auto columns. This includes rows and columns outside the viewport. Row containers remain virtualized, and scrolling through the same rows keeps the widths stable. With server paging, the grid measures the rows supplied by the host. The Gallery's Virtualized example sizes the SKU column to fit a longer SKU in the final row. [Gallery example](../../samples/Alder.Avalonia.Gallery/Views/DataGridExample.axaml)

`AlderTable` measures each realized row, including Auto columns outside the horizontal viewport. The default header and data cell alignment is Center, with 6 DIP of padding on each side. Ordinary fixed-height cells use 7 DIP of top and bottom padding. Set `HorizontalContentAlignment` on a column to override the alignment. `ActualWidth` reports the resolved width while `Width` retains its configured value.

With a fixed `RowHeight`, a scrollable table rebinds ordinary row containers in place as rows enter the viewport. This reduces layout work during fast vertical scrolling. A collection that supplies its own `TableViewRow` containers uses the native items panel, as does automatic row height. Use the same ViewModel page value for `AlderPagination.CurrentPage` and the table's `ItemsSource`. [Pagination](navigation-and-actions.md)

[Column API](../components/generated/alder-table-column.api.md)

## Keyboard access and compact details

In a multiple-selection grid with checkboxes, Tab from the page can land on the select-all header and then leave the grid. Verify the real focus path from the search field, forward and backward. A direct call to focus a row or sort button only verifies what happens after entering the grid.

For keyboard access, one working pattern puts an `AlderSelect` for sort order in the toolbar and gives the grid an explicit row-entry shortcut, such as Down from a dedicated entry point. The sort picker and `SortChangedCommand` should use the same external query path. A sortable header sets `SortDescriptor` before invoking that command. When the toolbar or restored state sets the descriptor, the host also starts the query. Keep the current rows while loading and cancel or ignore superseded results.

Use the following view-layer helper after layout. If no row is realized, leave focus at the entry point or return it to the search field. Once inside a row, let the grid handle arrow keys and Space. If returning to a specific record, find it by business key and realize it first if it is outside the viewport. Avoid caching recycled row containers.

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

For a master–detail page, keep a bounded viewport for the grid and a separate scroll owner for detail content. At the minimum supported window size, check how many full rows are visible with the detail pane open. If stacking leaves too little room, switch between a full-width list and a full-width detail view. Keep the selected business key in the ViewModel. Provide an explicit open and return action, move focus into details after layout, and restore row focus on return or use the search field as a fallback. [Typed detail template](mvvm-integration.md#show-a-selected-record-with-a-typed-template)

## Kanban

`AlderKanban.ItemsSource` supplies the columns. Use `AlderKanbanColumn` in the column template to declare `Key`, `Header`, and the card `ItemsSource`. The drag command receives a `KanbanMoveRequest`. `SourceColumn` and `TargetColumn` contain the column keys, `Item` is the card object, and `TargetIndex` is the insertion index after the move. Use `ObservableCollection.Move` within a column. Between columns, remove from the source collection and insert into the target. Look up the card in the current collection before committing to account for updates during the drag.

The following record is an example of what to persist. Use the drag command to update the card's column ID and order. When opening the board, group by column ID and build the bound collections in each column's saved order. When moving across columns, save both the source and target order together.

```json
{
  "columns": [
    { "id": "todo", "title": "To do", "taskIds": ["t-12", "t-18"] },
    { "id": "doing", "title": "In progress", "taskIds": ["t-09"] }
  ]
}
```

[Column and card templates](../../samples/Alder.Avalonia.Gallery/Views/KanbanExample.axaml) · [Moving cards within and between columns](../../samples/Alder.Avalonia.Gallery/ViewModels/KanbanViewModel.cs)

## File Tree

The default theme in the current source places 3 DIP between adjacent visible node rows, including the gap from a folder to its first child. `AlderFileTree.GuideLines` controls the vertical indentation guides. [File Tree API](../components/generated/alder-file-tree.api.md)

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

Use `Key` to identify nodes and `Children` to represent the hierarchy. To support dragging, enable drag and drop and bind `MoveCommand` as shown in the Gallery. The command receives an `AlderFileTreeMove`. Use its `Items`, `Target`, and `Position` to determine the move. The application checks permissions, prevents a directory from moving into its own subtree, and updates the node collection after the file move succeeds.

Persist your own node records with fields such as `id`, `parentId`, order, and name. For nodes generated from the file system, restore state by stable ID after refreshing. Save expanded node keys and set each node's `IsExpanded` when rebuilding. For multi-selection, save selected keys and resolve them to the newly loaded node objects. [File Tree example](../../samples/Alder.Avalonia.Gallery/Views/FileTreeExample.axaml) · [Drag-and-drop and multi-selection ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/FileTreeViewModel.cs)

## Agenda

`Events` accepts an observable collection of `AlderAgendaEvent` objects. Route creation, moves, duration changes, and deletion to `EditCommand`, which receives an `AlderAgendaEdit`. Assign a stable ID when creating an event, replace the record by ID on edit, and remove it on deletion. The command handles application validation and persistence. The code below shows the ViewModel branch for moving or resizing an event.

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

Persist the application event ID, title, time, and all-day flag. The control's `Start` and `End` use wall-clock time in the schedule's time zone. To persist actual instants, retain the time zone and perform the conversion in the application. All-day end dates are exclusive. For example, an all-day event on November 26 ends on November 27. To restore the view, set `DisplayDate`, `View`, and `SelectedEventId`. [Agenda example](../../samples/Alder.Avalonia.Gallery/Views/AgendaExample.axaml) · [Full editing ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/AgendaViewModel.cs)

## Map

`AlderMap` draws geographic data supplied by the host. Use `Basemap` for basemap polygons, `Paths` for lines or regions, `RoadLayers` for road networks by zoom level, and `Markers` for places and their popup content.

```csharp
using Alder.Avalonia.Controls;

var station = new MapCoordinate(31.2304, 121.4737);
var map = new AlderMap
{
    Center = station,
    Zoom = 12,
    Markers = new[] { new AlderMapMarker(station, "Station A") }
};
```

The example supplies one marker. Load the corresponding geographic layers from the application to show roads and boundaries. Use `FlyTo(center, zoom)` to navigate from a result list. Save `Center`, `Zoom`, and `Bearing` as user preferences. Persist application IDs for places, resolve an ID to the current object in `Markers` on load, and set `SelectedMarker`. [Map layers and navigation example](../../samples/Alder.Avalonia.Gallery/Views/MapExample.axaml) · [Map ViewModel](../../samples/Alder.Avalonia.Gallery/ViewModels/MapViewModel.cs)

## QR codes and barcodes

Bind `AlderQrCode.Value` to the text or URL. QR codes use UTF-8 and error correction level M. `Size` defaults to Medium, with 112, 144, and 176 DIP preferred squares for Small, Medium, and Large.

Bind `AlderBarcode.Value` to a string and set `Format` to `Code128` or `Ean13`. Code 128 accepts printable ASCII. EAN-13 calculates the check digit for 12 ASCII digits and validates 13 digits. It displays the complete encoded number. Barcode prefers 320 × 104 DIP. Set `ShowText="False"` to hide the number and use a preferred height of 84 DIP.

```xml
<alder:AlderQrCode Width="104" Height="88" Value="{CompiledBinding TrackingUrl}"
                   AutomationProperties.Name="Package tracking QR code" />
<alder:AlderBarcode Width="280" Height="70" Value="{CompiledBinding WarehouseNumber}"
                    Format="Code128" AutomationProperties.Name="Warehouse barcode" />
```

Explicit `Width` and `Height` set the available space. The QR symbol stays square and centers within it. Both controls draw dark modules on white in Light and Dark themes and preserve the quiet zones. After layout, read or bind `Status` to distinguish `Ready`, `Empty`, `Invalid`, and `TooSmall`. The controls show a placeholder when content is missing, invalid, or cannot fit.

Each module needs at least two whole device pixels. Linear barcodes also need at least 24 device pixels of bar height, plus space for padding and the optional number. The smallest usable DIP size depends on the encoded content, the render scale, and the effective layout bounds. For camera or hardware scanning and for printing, verify the result on the target device and substrate. [QR Code examples](../components/examples/qr-code.md) · [Barcode examples](../components/examples/barcode.md)

## Tags

Set `AlderTag.Color` to a semantic preset (Neutral, Success, Info, Warning, or Error) or an Avalonia hex color. In C# assign a `TagColorPreset` or `Avalonia.Media.Color` directly, or use `TagColor.Parse` for strings. Bind `Color` for dynamic values.

Use `Variant="Solid"` for an opaque accent when the hex is opaque, plus a 1-DIP edge. A custom hex supplies the exact fill. `Filled` uses a tint, and `Outlined` uses a transparent background and 1-DIP outline. An explicit color with the Default variant uses the tint, and with the Surface variant it uses the theme surface and a colored outline. Solid, Filled, and Outlined use Neutral if no color is set. Semantic colors use the active theme. A colored selected tag keeps its fill and shows an inner selection ring. The theme's keyboard focus ring stays on the outer edge.

| `Size` | Minimum height | Text | Leading icon | Remove glyph | Remove target width |
| --- | --- | --- | --- | --- | --- |
| Small | 20 DIP | 11 DIP | 10 DIP | 6 DIP | 20 DIP |
| Medium (default) | 24 DIP | 12 DIP | 12 DIP | 8 DIP | 24 DIP |
| Large | 32 DIP | 14 DIP | 16 DIP | 10 DIP | 28 DIP |

A group supplies inherited `Color`, `Variant`, and `Size` defaults. A tag can override each value. Bind `IsRemovable` and handle `RemoveRequested`, or bind `AlderTagGroup.RemoveCommand` to update the collection. Custom content can inherit the tag's text style or provide explicit typography.

```axaml
<alder:AlderTag Color="Success" Variant="Solid" Size="Small"
                Content="Approved" Icon="{StaticResource AlderIconCheckCircle}" />
<alder:AlderTag Color="#356C62" Variant="Outlined" Content="Design" />
```

[Tag API](../components/generated/alder-tag.api.md) · [Gallery examples](../components/examples/tag.md)

## Other data displays

| Control | Data and state |
| --- | --- |
| List View | Bind `ItemsSource` and an item template. Enable single or multiple selection as needed. Persist application keys and map them to the rebuilt row objects when restoring selection. [Example](../../samples/Alder.Avalonia.Gallery/Views/ListViewExample.axaml) |
| Carousel | Bind `ItemsSource` and `ItemTemplate`. Use `SelectedIndex` or `GoTo` to restore position. If the content order can change, save the item ID and recompute its index. [Example](../../samples/Alder.Avalonia.Gallery/Views/CarouselExample.axaml) |
| Floating TOC | Supply heading entries and content anchors. Bind `ScrollHost` to the article's scroll viewer for active heading tracking and navigation. Wheel input over the expanded panel stays inside it, including when the list fits or reaches either end. To remember the reading position, save the application section ID. [Example](../../samples/Alder.Avalonia.Gallery/Views/FloatingTocExample.axaml) |
| Timeline, KPI, Widget | Rebuild the display from events, metrics, or widget configuration. Persist raw values and application data such as their timestamps and units. [Timeline](../../samples/Alder.Avalonia.Gallery/Views/TimelineExample.axaml) · [KPI](../../samples/Alder.Avalonia.Gallery/Views/KpiExample.axaml) · [Widget](../../samples/Alder.Avalonia.Gallery/Views/WidgetExample.axaml) |
