using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Reflection;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Rendering.Composition;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class DataGridInteractions
{
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void HeaderSearchUsesStandardInputBackgroundWhileTypingAndAfterBlur(bool dark)
    {
        var input = new AlderInput();
        var grid = new AlderDataGrid
        {
            Height = 180, ShowFilterRow = true, RowHeight = 38,
            ItemsSource = new[] { new FilterRow(1, "Anne", true), new FilterRow(2, "Ben", true) },
            Columns = { TextFilterColumn() }
        };
        var window = new AlderTestWindow
        {
            Width = 490, Height = 272, RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light,
            Content = new StackPanel { Children = { input, grid } }
        };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump(window);
            var search = grid.GetVisualDescendants().OfType<AlderSearchField>().Single();
            var surface = FieldSurface(search);
            var expected = ColorOf(FieldSurface(input));
            Assert.True(search.Focus());
            Pump(window);
            Assert.Equal(expected, ColorOf(surface));

            int backgroundChanges = 0;
            surface.PropertyChanged += (_, change) =>
            {
                if (change.Property == Border.BackgroundProperty) backgroundChanges++;
            };
            window.KeyTextInput("A");
            Pump(window);
            Assert.Equal([1], DisplayedIds(grid));
            Assert.Equal(expected, ColorOf(surface));
            window.KeyTextInput("n");
            Pump(window);
            Assert.Equal("An", search.Text);
            Assert.Equal(expected, ColorOf(surface));

            Assert.True(input.Focus());
            Pump(window);
            Assert.Equal(expected, ColorOf(surface));
            Assert.Equal(0, backgroundChanges);
        }
        finally { window.Close(); }

        static Border FieldSurface(AlderInput editor) =>
            editor.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "FieldSurface");

        static Color ColorOf(Border surface) =>
            Assert.IsAssignableFrom<ISolidColorBrush>(surface.Background).Color;
    }

    [AvaloniaFact]
    public void HeaderFilterEditorsCombineWithSortAndFollowSourceChanges()
    {
        var source = new ObservableCollection<FilterRow>
        {
            new(1, "Anne", true), new(2, "Joanne", false), new(3, "Ben 4", true), new(4, "ANNA", true),
            new(7, "Ann Unknown", null)
        };
        var grid = new AlderDataGrid
        {
            ShowFilterRow = true, RowHeight = 38, ItemsSource = source,
            Filters = new Dictionary<string, object?> { ["status"] = true },
            SelectionMode = TableSelectionMode.Multiple, SelectedKeys = [2],
            RowKeySelector = item => ((FilterRow)item).Id
        };
        var name = TextFilterColumn();
        name.CanSort = true;
        name.SortComparison = (a, b) => StringComparer.OrdinalIgnoreCase.Compare(((FilterRow)a).Name, ((FilterRow)b).Name);
        var code = new AlderTableColumn
        {
            Key = "id", Header = "ID", Width = new GridLength(82), FilterKind = DataGridFilterKind.Text,
            FilterValueSelector = row => ((FilterRow)row).Id
        };
        grid.Columns.AddRange([name, code, ChoiceFilterColumn()]);
        var window = Show(grid);
        try
        {
            var row = grid.GetVisualDescendants().OfType<AlderDataGridFilterRow>().Single();
            var searches = row.GetVisualDescendants().OfType<AlderSearchField>().ToArray();
            var search = searches.Single(editor => AutomationProperties.GetName(editor) == "Name");
            var codeSearch = searches.Single(editor => AutomationProperties.GetName(editor) == "ID");
            var choice = row.GetVisualDescendants().OfType<AlderSelect>().Single();
            Assert.Equal(true, Assert.IsType<AlderDataGridFilterOption>(Assert.Single(choice.SelectedItems!)).Value);
            Assert.Equal(3, grid.VisibleRowCount);
            Assert.Equal([2], grid.SelectedKeys);

            Assert.True(codeSearch.Focus());
            window.KeyTextInput("4");
            Pump(window);
            Assert.Equal([4], DisplayedIds(grid));
            var clear = codeSearch.GetVisualDescendants().OfType<AlderButton>()
                .Single(button => AutomationProperties.GetName(button) == "Clear search");
            Assert.Equal(ButtonVariant.Ghost, clear.Variant);
            Assert.Equal(Colors.Transparent, Assert.IsAssignableFrom<ISolidColorBrush>(clear.Background).Color);
            var clearPoint = clear.TranslatePoint(new Rect(clear.Bounds.Size).Center, window)!.Value;
            window.MouseDown(clearPoint, MouseButton.Left);
            window.MouseUp(clearPoint, MouseButton.Left);
            Pump(window);
            Assert.False(grid.Filters!.ContainsKey("id"));
            Assert.Equal([1, 3, 4], DisplayedIds(grid));

            Assert.True(search.Focus());
            window.KeyTextInput("ann");
            Pump(window);
            Assert.Equal("ann", grid.Filters!["name"]);
            Assert.Equal([1, 4], DisplayedIds(grid));
            grid.SortDescriptor = new AlderTableSort("name", TableSortDirection.Ascending);
            Assert.Equal([4, 1], DisplayedIds(grid));

            source.Add(new FilterRow(5, "Annette", false));
            source.Add(new FilterRow(6, "Annie", true));
            Pump(window);
            Assert.Equal([4, 1, 6], DisplayedIds(grid));

            choice.SelectedItems!.Add(choice.ItemsView[1]);
            Pump(window);
            Assert.Equal([true, false], Assert.IsAssignableFrom<IReadOnlyList<object?>>(grid.Filters!["status"]));
            Assert.Equal([4, 1, 5, 6, 2], DisplayedIds(grid));

            choice.SelectedItems!.Remove(choice.ItemsView[0]);
            Pump(window);
            Assert.Equal(false, Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<object?>>(grid.Filters!["status"])));
            Assert.Equal([5, 2], DisplayedIds(grid));

            choice.SelectedItems!.Add(choice.ItemsView[2]);
            Pump(window);
            Assert.Equal([7, 5, 2], DisplayedIds(grid));

            grid.ClearFilters();
            Assert.False(grid.HasActiveFilters);
            Assert.Equal("", search.Text);
            Assert.Empty(choice.SelectedItems!);
            Assert.Equal(7, grid.VisibleRowCount);
            Assert.Equal([2], grid.SelectedKeys);
            Assert.Equal(7, source.Count);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void HeaderFilterKeepsFocusAndKeyedSelectionDuringLargeRefresh()
    {
        var source = new ObservableCollection<FilterRow>(Enumerable.Range(1, 2048)
            .Select(id => new FilterRow(id, id == 2 ? "Match" : $"Member {id}", true)));
        var grid = new AlderDataGrid
        {
            ShowFilterRow = true, RowHeight = 38, ItemsSource = source,
            RowKeySelector = row => ((FilterRow)row).Id,
            SelectionMode = TableSelectionMode.Single, SelectedKeys = [2],
            Columns = { TextFilterColumn() }
        };
        var window = Show(grid);
        try
        {
            Assert.Contains("fixed-rows", View(grid).Classes);
            var search = grid.GetVisualDescendants().OfType<AlderSearchField>().Single();
            Assert.True(search.Focus());
            window.KeyTextInput("mat");
            Pump(window);
            Assert.True(search.IsFocused);
            Assert.Equal([2], DisplayedIds(grid));
            Assert.Equal(0, View(grid).SelectedIndex);

            source.Add(new FilterRow(2049, "Match 2", true));
            Pump(window);
            Assert.Equal([2, 2049], DisplayedIds(grid));

            Press(window, PhysicalKey.Escape);
            Assert.True(search.IsFocused);
            Assert.Equal(source.Count, grid.VisibleRowCount);
            Assert.Equal([2], grid.SelectedKeys);
            Assert.Equal(1, View(grid).SelectedIndex);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void ExternalHeaderFiltersNotifyOnceAndAcceptReplacementResults()
    {
        var source = new[] { new FilterRow(1, "Anne", true), new FilterRow(2, "Ben", false) };
        var grid = new AlderDataGrid { ShowFilterRow = true, FilterMode = DataGridFilterMode.External, ItemsSource = source };
        var name = TextFilterColumn();
        name.FilterValueSelector = null;
        var actions = ChoiceFilterColumn();
        actions.Key = "actions";
        actions.IsActionColumn = true;
        grid.Columns.AddRange([name, ChoiceFilterColumn(), actions]);
        var restoredFilters = new Dictionary<string, object?> { ["actions"] = new object?[] { false } };
        grid.Filters = restoredFilters;
        Assert.False(grid.HasActiveFilters);
        var snapshots = new List<IReadOnlyDictionary<string, object?>>();
        grid.FilterChangedCommand = new CallbackCommand(value => snapshots.Add(Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(value)));
        var window = Show(grid);
        try
        {
            var search = grid.GetVisualDescendants().OfType<AlderSearchField>().Single();
            Assert.True(search.Focus());
            window.KeyTextInput("Ben");
            Pump(window);
            Assert.Same(grid.Filters, Assert.Single(snapshots));
            Assert.Equal("Ben", snapshots[0]["name"]);
            Assert.False(snapshots[0].ContainsKey("actions"));
            Assert.True(restoredFilters.ContainsKey("actions"));
            Assert.Equal([1, 2], DisplayedIds(grid));

            var choice = grid.GetVisualDescendants().OfType<AlderSelect>().Single();
            choice.SelectedItems!.Add(choice.ItemsView[1]);
            Pump(window);
            Assert.Equal(false, Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<object?>>(snapshots[1]["status"])));
            Assert.Equal([1, 2], DisplayedIds(grid));
            choice.SelectedItems!.Add(choice.ItemsView[0]);
            Pump(window);
            Assert.Equal(2, Assert.IsAssignableFrom<IReadOnlyList<object?>>(snapshots[2]["status"]).Count);
            Assert.Single(Assert.IsAssignableFrom<IReadOnlyList<object?>>(snapshots[1]["status"]));

            grid.ItemsSource = source[1..];
            Assert.Equal([2], DisplayedIds(grid));
            Assert.Equal("Ben", search.Text);
            grid.ClearFilters();
            Assert.Equal(4, snapshots.Count);
            Assert.Empty(snapshots[3]);
            Assert.Equal("Ben", snapshots[0]["name"]);
            Assert.Empty(search.Text!);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(DataGridFilterKind.Text)]
    [InlineData(DataGridFilterKind.Choice)]
    public void ActionColumnKeepsItsPinnedCellAndButtonWithoutFilterEditor(DataGridFilterKind filterKind)
    {
        var source = new[] { new FilterRow(1, "Anne", true) };
        object? executedFor = null;
        var action = new CallbackCommand(value => executedFor = value);
        var actions = new AlderTableColumn
        {
            Key = "actions", Header = "Actions", Width = new GridLength(82), IsActionColumn = true,
            Pin = TableColumnPin.End, FilterKind = filterKind,
            FilterValueSelector = row => ((FilterRow)row).Name,
            FilterOptions = [new("missing", "Missing")],
            CellTemplate = new FuncDataTemplate<FilterRow>((row, _) =>
                new AlderButton { Content = "Edit", Command = action, CommandParameter = row })
        };
        var grid = new AlderDataGrid
        {
            ShowFilterRow = true, RowHeight = 38, ItemsSource = source,
            Filters = new Dictionary<string, object?> { ["actions"] = "missing" },
            Columns = { TextFilterColumn(), Column("Notes", 505), actions }
        };
        var window = Show(grid);
        try
        {
            Assert.False(grid.HasActiveFilters);
            Assert.Equal([1], DisplayedIds(grid));
            var filterRow = grid.GetVisualDescendants().OfType<AlderDataGridFilterRow>().Single();
            var actionSlot = Assert.IsType<Border>(filterRow.Children[2]);
            Assert.Null(actionSlot.Child);
            Assert.False(actionSlot.IsHitTestVisible);
            grid.GridScroll!.Offset = new Vector(126, 0);
            Pump(window);
            var heading = Header(View(grid), actions);
            Assert.Equal(Position(heading, grid).X, Position(actionSlot, grid).X, 1);
            Assert.Equal(heading.Bounds.Width, actionSlot.Bounds.Width, 1);

            var button = grid.GetVisualDescendants().OfType<AlderButton>().Single(item => item.Command == action);
            var point = button.TranslatePoint(new Rect(button.Bounds.Size).Center, window)!.Value;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump(window);
            Assert.Same(source[0], executedFor);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(DataGridFilterMode.Local)]
    [InlineData(DataGridFilterMode.External)]
    public void MarkingFilteredColumnAsActionDropsItsConditionOnce(DataGridFilterMode mode)
    {
        var status = ChoiceFilterColumn();
        var grid = new AlderDataGrid
        {
            ShowFilterRow = true, RowHeight = 38, FilterMode = mode,
            ItemsSource = new[] { new FilterRow(1, "Anne", true), new FilterRow(2, "Anne", false), new FilterRow(3, "Ben", true) },
            Filters = new Dictionary<string, object?> { ["name"] = "Anne", ["status"] = new object?[] { false } },
            Columns = { TextFilterColumn(), status }
        };
        var snapshots = new List<IReadOnlyDictionary<string, object?>>();
        grid.FilterChangedCommand = new CallbackCommand(value => snapshots.Add(Assert.IsAssignableFrom<IReadOnlyDictionary<string, object?>>(value)));
        var window = Show(grid);
        try
        {
            Assert.Equal(mode == DataGridFilterMode.Local ? [2] : new[] { 1, 2, 3 }, DisplayedIds(grid));
            var row = grid.GetVisualDescendants().OfType<AlderDataGridFilterRow>().Single();
            Assert.Single(row.GetVisualDescendants().OfType<AlderSelect>());
            status.IsActionColumn = true;
            Pump(window);

            Assert.Empty(row.GetVisualDescendants().OfType<AlderSelect>());
            Assert.Equal(mode == DataGridFilterMode.Local ? [1, 2] : new[] { 1, 2, 3 }, DisplayedIds(grid));
            Assert.True(grid.HasActiveFilters);
            var snapshot = Assert.Single(snapshots);
            Assert.Same(grid.Filters, snapshot);
            Assert.Equal("Anne", snapshot["name"]);
            Assert.False(snapshot.ContainsKey("status"));

            status.IsActionColumn = false;
            Pump(window);
            Assert.Empty(row.GetVisualDescendants().OfType<AlderSelect>().Single().SelectedItems!);
            Assert.Single(snapshots);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void HeaderFilterRowTracksPinnedWidthsAndStaysInteractiveWithNoRows()
    {
        var name = TextFilterColumn();
        name.Pin = TableColumnPin.Start;
        var status = ChoiceFilterColumn();
        status.Pin = TableColumnPin.End;
        var center = Column("Notes", 505);
        var grid = new AlderDataGrid
        {
            ShowFilterRow = true, HeadingHeight = 46, CanResizeColumns = true,
            ItemsSource = new[] { new FilterRow(1, "Anne", true) },
            Columns = { name, center, status }
        };
        var window = Show(grid);
        try
        {
            var row = grid.GetVisualDescendants().OfType<AlderDataGridFilterRow>().Single();
            var search = row.GetVisualDescendants().OfType<AlderSearchField>().Single();
            var select = row.GetVisualDescendants().OfType<AlderSelect>().Single();
            grid.GridScroll!.Offset = new Vector(126, 0);
            Pump(window);
            AssertFilterSlots();
            name.Width = new GridLength(150);
            Pump(window);
            AssertFilterSlots();

            Assert.True(search.Focus());
            window.KeyTextInput("missing");
            Pump(window);
            Assert.Equal(0, grid.VisibleRowCount);
            var empty = grid.GetVisualDescendants().OfType<Border>().Single(item => item.Name == "EmptyState");
            Assert.True(Position(row, grid).Y + row.Bounds.Height <= Position(empty, grid).Y);
            var trigger = select.GetVisualDescendants().OfType<Button>().Single(item => item.Name == "PART_Trigger");
            var point = trigger.TranslatePoint(new Rect(trigger.Bounds.Size).Center, window)!.Value;
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump(window);
            Assert.True(select.IsDropDownOpen);
            var picker = window.GetVisualDescendants().OfType<PickerList>().Single();
            var checks = picker.GetVisualDescendants().OfType<AlderCheckBox>().ToArray();
            Assert.Equal(3, checks.Length);
            Assert.All(checks, check => Assert.False(check.IsChecked));
            var checkboxPoint = checks[0].TranslatePoint(new Rect(checks[0].Bounds.Size).Center, window)!.Value;
            window.MouseDown(checkboxPoint, MouseButton.Left);
            window.MouseUp(checkboxPoint, MouseButton.Left);
            Pump(window);
            Assert.True(checks[0].IsChecked);
            Press(window, PhysicalKey.End);
            Press(window, PhysicalKey.Space);
            Assert.True(checks[2].IsChecked);
            Assert.True(select.IsDropDownOpen);
            Assert.Equal("2 selected", select.SelectionText);
            Assert.Equal(2, Assert.IsAssignableFrom<IReadOnlyList<object?>>(grid.Filters!["status"]).Count);
            Press(window, PhysicalKey.Escape);
            Assert.False(select.IsDropDownOpen);

            grid.ShowColumnHeaders = false;
            Pump(window);
            Assert.False(row.IsVisible);

            void AssertFilterSlots()
            {
                var native = View(grid);
                foreach (var (index, column) in grid.Columns.Index())
                {
                    var heading = Header(native, column);
                    var slot = row.Children[index];
                    Assert.Equal(Position(heading, grid).X, Position(slot, grid).X, 1);
                    Assert.Equal(heading.Bounds.Width, slot.Bounds.Width, 1);
                }
            }
        }
        finally { window.Close(); }
    }

    private sealed record FilterRow(int Id, string Name, bool? Active);

    private static AlderTableColumn TextFilterColumn() => new()
    {
        Header = "Name", Key = "name", Width = new GridLength(132), FilterKind = DataGridFilterKind.Text,
        FilterValueSelector = row => ((FilterRow)row).Name, Binding = CompiledBinding.Create((FilterRow row) => row.Name)
    };

    private static AlderTableColumn ChoiceFilterColumn() => new()
    {
        Header = "Status", Key = "status", Width = new GridLength(112), FilterKind = DataGridFilterKind.Choice,
        FilterValueSelector = row => ((FilterRow)row).Active,
        FilterOptions = [new(true, "Active"), new(false, "Inactive"), new(null, "Unknown")]
    };

    private static int[] DisplayedIds(AlderDataGrid grid) =>
        View(grid).ItemsSource!.Cast<FilterRow>().Select(row => row.Id).ToArray();

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void AutoColumnsFitContentPastTheHorizontalViewport(bool useGrid)
    {
        const string details = "Payment for the quarterly supplier reconciliation";
        const string longer = "Payment for the quarterly supplier reconciliation and audit";
        AlderTable table = useGrid ? new AlderDataGrid() : new AlderTable();
        table.RowHeight = 44;
        var shortColumn = new AlderTableColumn { Header = "ID", Width = GridLength.Auto, Pin = TableColumnPin.Start };
        var longColumn = new AlderTableColumn
        {
            Header = "Details", Width = GridLength.Auto, Binding = CompiledBinding.Create((AutoRow row) => row.Text)
        };
        var limited = new AlderTableColumn
        {
            Header = "Limited", Width = GridLength.Auto, MaxWidth = 96, CellTemplate =
                new FuncDataTemplate<AutoRow>((row, _) => new TextBlock { Text = row?.Text })
        };
        var templated = new AlderTableColumn
        {
            Header = "Template", Width = GridLength.Auto,
            CellTemplate = new FuncDataTemplate<AutoRow>((row, _) => new Border { Width = row?.Id == 59 ? 320 : 40 })
        };
        table.Columns.Add(shortColumn);
        for (int i = 0; i < 7; i++)
            table.Columns.Add(Column($"Field {i}", 80));
        table.Columns.AddRange([limited, templated, longColumn]);
        var items = Enumerable.Range(0, 60).Select(i => new AutoRow(i, i == 59 ? longer : details)).ToArray();
        table.ItemsSource = items;
        var window = Show(table);
        try
        {
            var view = View(table);
            var scroll = Assert.IsType<AlderScrollViewer>(view.Scroll);
            Assert.Null(view.ContainerFromIndex(items.Length - 1));
            double initialWidth = longColumn.ActualWidth;
            double initialTemplateWidth = templated.ActualWidth;
            Assert.True(initialWidth > 210);
            if (useGrid) Assert.Equal(332, initialTemplateWidth);
            Assert.Equal(96, limited.ActualWidth);
            Assert.Equal(GridLength.Auto, longColumn.Width);
            Assert.Equal(initialWidth, longColumn.GetValue(TableViewColumn.ActualWidthProperty));
            Assert.True(scroll.ScrollBarMaximum.X > 0);
            var header = Header(view, longColumn);
            var cell = view.ContainerFromIndex(0)!.GetVisualDescendants().OfType<TableViewCell>()
                .Single(c => c.Column == longColumn);
            Assert.Equal(HorizontalAlignment.Center, header.HorizontalContentAlignment);
            Assert.Equal(HorizontalAlignment.Center, cell.HorizontalContentAlignment);
            Assert.Equal(6, cell.Padding.Left);
            Assert.Equal(6, cell.Padding.Right);
            Assert.Equal(6, header.Padding.Left);
            Assert.Equal(6, header.Padding.Right);

            scroll.Offset = new Vector(scroll.ScrollBarMaximum.X, 0);
            Pump(window);
            Assert.Equal(Position(header, table).X, Position(cell, table).X, 1);
            var text = cell.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == details);
            Assert.All(text.TextLayout.TextLines, line => Assert.False(line.HasCollapsed || line.HasOverflowed));

            scroll.Offset = new Vector(scroll.ScrollBarMaximum.X, scroll.ScrollBarMaximum.Y);
            Pump(window);
            Pump(window);
            var lastRow = Assert.IsType<TableViewRow>(view.ContainerFromIndex(items.Length - 1));
            if (useGrid)
            {
                Assert.Equal(initialWidth, longColumn.ActualWidth);
                Assert.Equal(initialTemplateWidth, templated.ActualWidth);
                var lastText = lastRow.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == longer && t.FindAncestorOfType<TableViewCell>()?.Column == longColumn);
                Assert.All(lastText.TextLayout.TextLines, line => Assert.False(line.HasCollapsed || line.HasOverflowed));
            }
            else
            {
                Assert.True(longColumn.ActualWidth > initialWidth);
            }
            double widthAtEnd = longColumn.ActualWidth;
            scroll.Offset = default;
            Pump(window);
            Assert.Equal(widthAtEnd, longColumn.ActualWidth);
            table.ItemsSource = new[] { new AutoRow(0, "Short") };
            Pump(window);
            Pump(window);
            Assert.True(longColumn.ActualWidth < initialWidth);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void AutoColumnsRecomputeForOffscreenCollectionChanges()
    {
        var source = new ObservableCollection<AutoRow>(Enumerable.Range(0, 60).Select(i => new AutoRow(i, "Short")));
        var column = new AlderTableColumn
        {
            Header = "Details", Width = GridLength.Auto, Binding = CompiledBinding.Create((AutoRow row) => row.Text)
        };
        var grid = CreateGrid(0, column);
        grid.ItemsSource = source;
        var window = Show(grid);
        try
        {
            var view = View(grid);
            double shortWidth = column.ActualWidth;
            var widest = new AutoRow(60, "Quarterly supplier reconciliation and audit details");
            source.Add(widest);
            Pump(window);
            Assert.Null(view.ContainerFromIndex(60));
            double wideWidth = column.ActualWidth;
            Assert.True(wideWidth > shortWidth + 100);

            column.MaxWidth = 120;
            Pump(window);
            Assert.Equal(120, column.ActualWidth);
            column.MaxWidth = double.PositiveInfinity;
            Pump(window);
            Assert.Equal(wideWidth, column.ActualWidth);

            source.Remove(widest);
            Pump(window);
            Assert.Equal(shortWidth, column.ActualWidth);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void AutoHeaderAndConstrainedStarColumnsShareTheAvailableSpace()
    {
        var auto = new AlderTableColumn { Header = "Detailed title", Width = GridLength.Auto };
        var small = new AlderTableColumn { Header = "A", Width = new GridLength(1, GridUnitType.Star), MaxWidth = 70 };
        var large = new AlderTableColumn { Header = "B", Width = new GridLength(2, GridUnitType.Star), MinWidth = 120 };
        var grid = CreateGrid(1, auto, small, large);
        var window = Show(grid);
        try
        {
            var view = View(grid);
            Assert.True(auto.ActualWidth > 120);
            Assert.Equal(70, small.ActualWidth);
            Assert.Equal(view.Bounds.Width - auto.ActualWidth - small.ActualWidth, large.ActualWidth, 1);
            AssertAligned(view, grid, auto, small, large);
            auto.Width = new GridLength(110);
            Pump(window);
            Assert.Equal(110, auto.ActualWidth);
            AssertAligned(view, grid, auto, small, large);
            auto.Width = GridLength.Auto;
            Pump(window);
            Assert.True(auto.ActualWidth > 120);
            AssertAligned(view, grid, auto, small, large);
        }
        finally { window.Close(); }
    }

    private sealed record AutoRow(int Id, string Text)
    {
        public override string ToString() => Id.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    [AvaloniaFact]
    public void FlatAppendHandlesDuplicateKeysAndSubsequentReordering()
    {
        var items = new ObservableCollection<string> { "one", "two" };
        var grid = CreateGrid(0, Column("Name", 100));
        grid.ItemsSource = items;
        var window = Show(grid);
        try
        {
            var view = View(grid);
            var first = view.ContainerFromIndex(0);
            items.Add("two");
            items.Add("three");
            Pump(window);
            Assert.Equal(new[] { "one", "two", "three" }, view.ItemsView.Cast<string>());
            Assert.Same(first, view.ContainerFromIndex(0));
            items.Add("four");
            items.Move(4, 0);
            Pump(window);
            Assert.Equal(new[] { "four", "one", "two", "three" }, view.ItemsView.Cast<string>());
            Assert.Equal(4, grid.VisibleRowCount);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void LastVisibleHeaderHasNoSeparatorAfterColumnChanges()
    {
        var first = Column("First", 100);
        var middle = Column("Middle", 100);
        var last = Column("Last", 100);
        var grid = CreateGrid(1, first, middle, last);
        var window = Show(grid);
        try
        {
            var view = View(grid);
            bool HasSeparator(TableViewColumn column) => Header(view, column)
                .GetVisualDescendants().OfType<Border>().Single(border => border.Name == "Separator").IsVisible;
            Assert.True(HasSeparator(middle));
            Assert.False(HasSeparator(last));
            last.IsVisible = false;
            Pump(window);
            Assert.True(HasSeparator(first));
            Assert.False(HasSeparator(middle));
            last.IsVisible = true;
            grid.Columns.Remove(middle);
            grid.Columns.Add(middle);
            Pump(window);
            Assert.True(HasSeparator(last));
            Assert.False(HasSeparator(middle));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void ReattachingGridReleasesOldColumnHeader()
    {
        var column = Column("Name", 100);
        var grid = CreateGrid(1, column);
        var window = Show(grid);
        try
        {
            var oldHeader = TrackHeader(grid, column);
            window.Content = null;
            Pump(window);
            window.Content = grid;
            Pump(window);
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            Assert.False(oldHeader.IsAlive);
        }
        finally { window.Close(); }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference TrackHeader(AlderDataGrid grid, TableViewColumn column) =>
        new(Header(View(grid), column));

    [AvaloniaFact]
    public void PinnedHeaderAndBodyStayAlignedDuringScrollAndColumnChanges()
    {
        var start = Column("Start", 106, TableColumnPin.Start);
        var center = Column("Center", 317);
        var centerTail = Column("Other", 225);
        var end = Column("End", 108, TableColumnPin.End);
        // The pinned groups can be declared among the scrolling columns.
        var grid = CreateGrid(40, center, end, centerTail, start);
        grid.CanResizeColumns = true;
        var window = Show(grid);
        try
        {
            var view = View(grid);
            var scroll = Assert.IsType<AlderScrollViewer>(view.Scroll);
            var headStart = Header(view, start);
            var headEnd = Header(view, end);
            double startX = Position(headStart, grid).X;
            double endX = Position(headEnd, grid).X;
            double headerY = Position(headStart, grid).Y;
            double centerX = Position(Header(view, center), grid).X;
            Assert.True(startX < centerX && centerX < endX);
            AssertAligned(view, grid, start, end, center, centerTail);
            scroll.Offset = new Vector(135, 270);
            Pump(window);
            Assert.Equal(135, scroll.Offset.X);
            Assert.True(scroll.Offset.Y > 0);
            Assert.True(view.GetRealizedContainers().Min(row => view.IndexFromContainer(row)) > 0);
            Assert.Equal(startX, Position(headStart, grid).X);
            Assert.Equal(endX, Position(headEnd, grid).X);
            Assert.Equal(headerY, Position(headStart, grid).Y);
            Assert.True(Position(Header(view, center), grid).X < centerX);
            AssertAligned(view, grid, start, end, center, centerTail);

            var resize = headStart.GetVisualDescendants().OfType<Thumb>().Single();
            Assert.True(resize.Focus());
            Press(window, PhysicalKey.ArrowRight);
            centerTail.IsVisible = false;
            Pump(window);
            Assert.Equal(114, Header(view, start).Bounds.Width);
            AssertAligned(view, grid, start, end, center);
            Assert.DoesNotContain(view.GetVisualDescendants().OfType<TableViewCell>(), cell => cell.Column == centerTail && cell.IsEffectivelyVisible);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void PointerResizeTracksTheGestureAndStopsAtTheColumnMinimum()
    {
        var customer = Column("Customer", 240);
        customer.MinWidth = 200;
        var secondary = Column("Other", 135);
        var actions = Column("Actions", 75, TableColumnPin.End);
        actions.CanUserResize = false;
        var grid = CreateGrid(30, customer, secondary, Column("Region", 350), actions);
        grid.CanResizeColumns = true;
        var window = Show(grid);
        try
        {
            var view = View(grid);
            var header = Header(view, customer);
            var grip = header.GetVisualDescendants().OfType<Thumb>().Single();
            var point = grip.TranslatePoint(new Point(grip.Bounds.Width / 2 - 3, grip.Bounds.Height / 2), window)!.Value;
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseMove(new Point(point.X + 35, point.Y));
            Pump(window);
            Assert.Equal(275, customer.ActualWidth);
            Assert.Contains("column-resizing", header.Classes);

            window.MouseMove(new Point(point.X + 55, point.Y));
            Pump(window);
            Assert.Equal(295, customer.ActualWidth);
            window.MouseMove(new Point(point.X - 150, point.Y));
            Pump(window);
            Assert.Equal(200, customer.ActualWidth);

            window.MouseMove(new Point(point.X - 60, point.Y));
            Pump(window);
            Assert.Equal(200, customer.ActualWidth);
            var end = new Point(point.X + 12, point.Y);
            window.MouseMove(end);
            Pump(window);
            Assert.Equal(252, customer.ActualWidth);
            AssertAligned(view, grid, customer, secondary, actions);
            window.MouseUp(end + new Vector(18, 0), MouseButton.Left);
            Pump(window);
            Assert.Equal(270, customer.ActualWidth);
            AssertAligned(view, grid, customer, secondary, actions);
            Assert.DoesNotContain("column-resizing", header.Classes);
            Assert.False(Header(view, actions).GetVisualDescendants().OfType<Thumb>().Single().IsVisible);

            var otherGrip = Header(view, secondary).GetVisualDescendants().OfType<Thumb>().Single();
            Assert.True(otherGrip.Focus());
            for (int i = 0; i < 20; i++) Press(window, PhysicalKey.ArrowLeft);
            Assert.Equal(48, secondary.ActualWidth);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void SlimOverlayScrollbarsKeepBothAxesDraggable()
    {
        var grid = CreateGrid(32, Column("Name", 350), Column("Details", 420));
        grid.RowHeight = 36;
        grid.HeadingHeight = 52;
        var window = Show(grid);
        try
        {
            var scroll = Assert.IsType<AlderScrollViewer>(View(grid).Scroll);
            var rows = scroll.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "RowsSurface");
            var rowsTop = Position(rows, scroll).Y;
            Assert.Equal(52, rowsTop, 1);
            var bars = scroll.GetVisualDescendants().OfType<ScrollBar>().ToArray();
            Assert.Equal(2, bars.Length);
            foreach (var bar in bars)
            {
                bool vertical = bar.Orientation == Orientation.Vertical;
                Assert.True(bar.IsVisible);
                Assert.Equal(10, vertical ? bar.Bounds.Width : bar.Bounds.Height);
                Assert.Equal(0, Grid.GetColumn(bar));
                var barTop = Position(bar, scroll).Y;
                Assert.InRange(barTop, rowsTop, rowsTop + rows.Bounds.Height - bar.Bounds.Height);
                Assert.All(bar.GetVisualDescendants().OfType<RepeatButton>(), button => Assert.Contains("Page", button.Name!));
                var thumb = bar.GetVisualDescendants().OfType<Thumb>().Single();
                var fill = thumb.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "ThumbFill");
                Assert.Equal(new CornerRadius(3), fill.CornerRadius);
                Assert.Equal(6, vertical ? fill.Bounds.Width : fill.Bounds.Height);
                var point = thumb.TranslatePoint(new Rect(thumb.Bounds.Size).Center, window)!.Value;
                var end = vertical ? new Point(point.X, point.Y + 40) : new Point(point.X + 40, point.Y);
                window.MouseMove(point);
                window.MouseDown(point, MouseButton.Left);
                window.MouseMove(end);
                Pump(window);
                window.MouseUp(end, MouseButton.Left);
                Pump(window);
                Assert.True(vertical ? scroll.Offset.Y > 0 : scroll.Offset.X > 0);
            }
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(TableVariant.Primary)]
    [InlineData(TableVariant.Secondary)]
    public void TableVerticalScrollbarStartsAtTheFirstDataRow(TableVariant variant)
    {
        var table = new AlderTable
        {
            Variant = variant,
            ItemsSource = Enumerable.Range(1, 40).ToArray(),
            Columns = { Column("Name", 240) },
        };
        var window = new AlderTestWindow { Width = 490, Height = 272, Content = table };
        window.Show();
        try
        {
            Pump(window);
            var view = table.GetVisualDescendants().OfType<TableView>().Single();
            var scroll = Assert.IsType<AlderScrollViewer>(view.Scroll);
            var vertical = ScrollBarFor(scroll, Orientation.Vertical);
            var rows = scroll.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "RowsSurface");
            Assert.True(vertical.IsVisible);
            Assert.True(Position(rows, scroll).Y > 0);
            Assert.Equal(Position(rows, scroll).Y, Position(vertical, scroll).Y, 1);
            Assert.Equal(rows.Bounds.Height, vertical.Bounds.Height, 1);

            table.ShowColumnHeaders = false;
            Pump(window);
            Assert.Equal(0, Position(vertical, scroll).Y, 1);
            Assert.Equal(rows.Bounds.Height, vertical.Bounds.Height, 1);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void PaginatedGridKeepsItsVerticalThumbBetweenTheHeaderAndFooterAtTheFarRight()
    {
        var grid = CreateGrid(10, Column("Member", 528), Column("Country", 149),
            Column("Start date", 160), Column("Teams", 330));
        grid.Height = 614;
        grid.MinRowHeight = 57;
        grid.SelectionMode = TableSelectionMode.Multiple;
        grid.ShowSelectionCheckboxes = true;
        var footer = new AlderPagination { PageCount = 10, Summary = "1 to 10 of 100" };
        grid.Footer = footer;
        var window = new AlderTestWindow { Width = 936, Height = 700, Content = grid };
        AlderMotion.SetReduced(window, true);
        window.Show();
        window.SetRenderScaling(2);
        try
        {
            Pump(window);
            var scroll = Assert.IsType<AlderScrollViewer>(View(grid).Scroll);
            Assert.True(scroll.ScrollBarMaximum.X > 0 && scroll.ScrollBarMaximum.Y > 0);
            var bar = ScrollBarFor(scroll, Orientation.Vertical);
            var rows = scroll.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "RowsSurface");
            var thumb = bar.GetVisualDescendants().OfType<Thumb>().Single();

            scroll.Offset = new Vector(scroll.ScrollBarMaximum.X, 0);
            Pump(window);
            window.MouseMove(Position(thumb, window) + new Vector(thumb.Bounds.Width / 2, thumb.Bounds.Height / 2));
            Pump(window);
            Assert.Equal(1, bar.Opacity);
            Assert.True(Position(thumb, window).Y >= Position(rows, window).Y);

            scroll.Offset = scroll.ScrollBarMaximum;
            Pump(window);
            Assert.True(Position(thumb, window).Y + thumb.Bounds.Height <= Position(footer, window).Y);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task OverlayScrollbarsRevealOnlyTheHoveredOrRecentlyScrolledAxis()
    {
        var grid = CreateGrid(50, Column("Wide", 800));
        grid.Margin = new Thickness(16);
        var window = new AlderTestWindow { Width = 490, Height = 272, Content = grid };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump(window);
            var scroll = Assert.IsType<AlderScrollViewer>(View(grid).Scroll);
            var horizontal = ScrollBarFor(scroll, Orientation.Horizontal);
            var vertical = ScrollBarFor(scroll, Orientation.Vertical);
            Assert.True(horizontal.IsVisible && vertical.IsVisible);

            void Check(double horizontalOpacity, double verticalOpacity) =>
                Assert.Equal((horizontalOpacity, verticalOpacity), (horizontal.Opacity, vertical.Opacity));

            Check(0, 0);

            var header = scroll.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "HeaderSurface");
            window.MouseMove(new Point(Position(vertical, window).X + vertical.Bounds.Width / 2,
                Position(header, window).Y + header.Bounds.Height / 2));
            Pump(window);
            Check(0, 0);

            var inside = grid.TranslatePoint(new Point(30, 60), window)!.Value;
            window.MouseMove(inside);
            Pump(window);
            Check(0, 0);

            window.MouseMove(horizontal.TranslatePoint(new Rect(horizontal.Bounds.Size).Center, window)!.Value);
            Pump(window);
            Check(1, 0);
            var verticalTrack = vertical.TranslatePoint(new Rect(vertical.Bounds.Size).Center, window)!.Value;
            window.MouseMove(verticalTrack);
            Pump(window);
            Check(0, 1);
            window.MouseMove(inside);
            Pump(window);
            Check(0, 0);

            scroll.Offset = new Vector(60, 0);
            Pump(window);
            Check(1, 0);
            window.MouseWheel(inside, new Vector(0, -1));
            Pump(window);
            Assert.True(scroll.Offset.Y > 0);
            Check(1, 1);
            window.MouseMove(verticalTrack);
            await Task.Delay(720);
            Pump(window);
            Check(0, 1);
            window.MouseMove(inside);
            Pump(window);
            Check(0, 0);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(0, 180, false, false)]
    [InlineData(2, 180, false, false)]
    [InlineData(2, 800, true, false)]
    [InlineData(50, 180, false, true)]
    public void OverlayScrollbarsRequireOverflowOnTheirOwnAxis(int rowCount, double columnWidth, bool horizontal, bool vertical)
    {
        var column = Column("Task", columnWidth);
        var grid = CreateGrid(rowCount, column);
        grid.RowHeight = 42;
        var window = Show(grid);
        try
        {
            var scroll = Assert.IsType<AlderScrollViewer>(View(grid).Scroll);
            var horizontalBar = ScrollBarFor(scroll, Orientation.Horizontal);
            var verticalBar = ScrollBarFor(scroll, Orientation.Vertical);
            scroll.Offset = new Vector(65, 65);
            Pump(window);
            Assert.Equal(horizontal, horizontalBar.IsVisible);
            Assert.Equal(vertical, verticalBar.IsVisible);

            grid.ItemsSource = new[] { 1, 2 };
            column.Width = new GridLength(180);
            Pump(window);
            Assert.Equal(default, scroll.ScrollBarMaximum);
            Assert.False(horizontalBar.IsVisible);
            Assert.False(verticalBar.IsVisible);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void VirtualizationRecyclesRowsAndUsesAnExplicitRowHeight()
    {
        var start = Column("Name", 100, TableColumnPin.Start);
        var end = Column("Actions", 90, TableColumnPin.End);
        var grid = CreateGrid(100_000, start, Column("Description", 580), end);
        grid.RowHeight = 40;
        grid.HeadingHeight = 48;
        var window = Show(grid);
        try
        {
            var view = View(grid);
            Assert.Equal(100_000, grid.VisibleRowCount);
            Assert.InRange(view.GetRealizedContainers().Count(), 2, 15);
            Assert.All(view.GetRealizedContainers(), row => Assert.Equal(40, row.Bounds.Height));
            Assert.Equal(48, Header(view, grid.Columns[0]).Bounds.Height);
            view.ScrollIntoView(99_999);
            Pump(window);
            Assert.Contains(view.GetRealizedContainers(), row => view.IndexFromContainer(row) == 99_999);
            Assert.InRange(view.GetRealizedContainers().Count(), 2, 15);
            var scroll = Assert.IsType<AlderScrollViewer>(view.Scroll);
            scroll.Offset = new Vector(220, 0);
            Pump(window);
            Assert.Contains(view.GetRealizedContainers(), row => view.IndexFromContainer(row) == 0);
            AssertAligned(view, grid, start, end);

            grid.ItemsSource = Enumerable.Range(1, 24).ToArray();
            grid.Virtualized = false;
            Pump(window);
            Assert.Equal(24, view.GetRealizedContainers().Count());
            Assert.All(view.GetRealizedContainers(), row => Assert.True(double.IsNaN(row.Height)));
            grid.Virtualized = true;
            Pump(window);
            Assert.InRange(view.GetRealizedContainers().Count(), 2, 15);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void FixedHeightRowsDeferOffscreenCellTemplatesAndRestoreThemOnScroll()
    {
        var columns = Enumerable.Range(0, 30).Select(i => Column($"Column {i}", 100)).ToArray();
        var grid = CreateGrid(1000, columns);
        grid.RowHeight = 36;
        var window = Show(grid);
        try
        {
            var view = View(grid);
            var row = Assert.IsType<TableViewRow>(view.ContainerFromIndex(0));
            var cells = row.GetVisualDescendants().OfType<TableViewCell>().ToArray();
            Assert.Equal(30, cells.Length);
            Assert.True(cells[0].IsVisible);
            Assert.False(cells[^1].IsVisible);
            Assert.Empty(cells[^1].GetVisualChildren());
            var scroll = Assert.IsType<AlderScrollViewer>(view.Scroll);
            scroll.Offset = new Vector(scroll.Extent.Width - scroll.Viewport.Width, 0);
            Pump(window);
            Assert.False(cells[0].IsVisible);
            Assert.True(cells[^1].IsVisible);
            Assert.NotEmpty(cells[^1].GetVisualChildren());
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void TableAutoHeightMeasuresWideCellsAndFixedHeightDefersTheirTemplates()
    {
        var table = new AlderTable { ItemsSource = new[] { 1, 2, 3 } };
        var columns = Enumerable.Range(0, 12).Select(i => Column($"Column {i}", 100)).ToArray();
        columns[^1].CellTemplate = new FuncDataTemplate<int>((_, _) => new Border { Height = 90 });
        table.Columns.AddRange(columns);
        var window = Show(table);
        try
        {
            var view = View(table);
            var row = Assert.IsType<TableViewRow>(view.ContainerFromIndex(0));
            var cells = row.GetVisualDescendants().OfType<TableViewCell>().ToArray();
            Assert.True(row.Bounds.Height >= 90);
            Assert.NotEmpty(cells[^1].GetVisualChildren());

            table.RowHeight = 40;
            Pump(window);
            Assert.Equal(40, row.Bounds.Height);
            Assert.False(cells[^1].IsVisible);
            var scroll = Assert.IsType<AlderScrollViewer>(view.Scroll);
            scroll.Offset = new Vector(scroll.Extent.Width - scroll.Viewport.Width, 0);
            Pump(window);
            Assert.True(cells[^1].IsVisible);
            Assert.False(cells[0].IsVisible);

            table.RowHeight = double.NaN;
            Pump(window);
            Assert.True(row.Bounds.Height >= 90);
            Assert.True(cells[0].IsVisible);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void ExternalSortPublishesDescriptorAndPreservesHostOrderAndSelection()
    {
        var column = Column("Amount", 180);
        column.CanSort = true;
        column.SortComparison = (left, right) => ((int)left).CompareTo((int)right);
        var grid = CreateGrid(3, column);
        grid.ItemsSource = new[] { 3, 1, 2 };
        grid.SortMode = DataGridSortMode.External;
        grid.SelectionMode = TableSelectionMode.Multiple;
        grid.SelectedKeys = [2];
        var changed = new List<AlderTableSort>();
        grid.SortChangedCommand = new CallbackCommand(value => changed.Add(Assert.IsType<AlderTableSort>(value)));
        var window = Show(grid);
        try
        {
            var view = View(grid);
            Assert.True(Header(view, column).GetVisualDescendants().OfType<Button>().Single(x => Equals(x.Content, "Amount")).Focus());
            Press(window, PhysicalKey.Enter);
            Assert.Equal(new AlderTableSort(column.Key!, TableSortDirection.Ascending), Assert.Single(changed));
            Assert.Equal(new[] { 3, 1, 2 }, view.ItemsView.OfType<int>());
            grid.ItemsSource = new[] { 1, 2, 3 };
            Pump(window);
            Assert.Equal(2, view.SelectedItem);
            grid.SortMode = DataGridSortMode.Local;
            grid.SortDescriptor = new AlderTableSort(column.Key!, TableSortDirection.Descending);
            Pump(window);
            Assert.Equal(new[] { 3, 2, 1 }, view.ItemsView.OfType<int>());
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void KeyboardAndPointerReorderSendTheSameKeyedMoveAndEscapeCancels()
    {
        var grid = CreateGrid(5, Column("Task", 250));
        grid.RowHeight = 38;
        grid.CanReorderRows = true;
        var moves = new List<DataGridReorderRequest>();
        grid.ReorderCommand = new CallbackCommand(value => moves.Add(Assert.IsType<DataGridReorderRequest>(value)));
        var window = Show(grid);
        try
        {
            var view = View(grid);
            var handle = DragHandle(view, 0);
            Assert.True(handle.Focus());
            Press(window, PhysicalKey.Enter);
            Press(window, PhysicalKey.ArrowDown);
            Assert.Contains(view.GetRealizedContainers(), row => row.Classes.Contains("grid-drop-after"));
            Press(window, PhysicalKey.Escape);
            Assert.Empty(moves);
            Assert.True(handle.IsFocused);

            Press(window, PhysicalKey.Enter);
            Press(window, PhysicalKey.ArrowDown);
            Press(window, PhysicalKey.Enter);
            var move = Assert.Single(moves);
            Assert.Equal(new DataGridReorderRequest(1, 2, DataGridDropPosition.After, null), move);

            var source = handle.TranslatePoint(new Point(handle.Bounds.Width / 2, handle.Bounds.Height / 2), window)!.Value;
            var row = view.ContainerFromIndex(1)!;
            var target = new Point(source.X, row.TranslatePoint(new Point(0, row.Bounds.Height * .8), window)!.Value.Y);
            window.MouseMove(source);
            window.MouseDown(source, MouseButton.Left);
            window.MouseMove(target, RawInputModifiers.LeftMouseButton);
            Pump(window);
            Assert.Equal(0.5, view.ContainerFromIndex(0)!.GetVisualDescendants()
                .Single(control => control.GetType().Name == "AlderDataGridCellsPresenter").Opacity);
            Assert.Contains("grid-drop-after", row.Classes);
            window.MouseUp(target, MouseButton.Left);
            Pump(window);
            Assert.Equal(new[] { move, move }, moves);
            Assert.Equal(1, view.ItemsView[0]);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void RowSurfaceSupportsReorderAndEmbeddedButtonStillClicks()
    {
        int clicks = 0;
        var task = Column("Task", 200);
        var actions = Column("Action", 120);
        actions.CellTemplate = new FuncDataTemplate<int>((_, _) =>
        {
            var button = new AlderButton { Content = "Action" };
            button.Click += (_, _) => clicks++;
            return button;
        });
        var grid = CreateGrid(5, task, actions);
        grid.RowHeight = 42;
        grid.CanReorderRows = true;
        var moves = new List<DataGridReorderRequest>();
        grid.ReorderCommand = new CallbackCommand(value => moves.Add(Assert.IsType<DataGridReorderRequest>(value)));
        var window = Show(grid);
        try
        {
            var view = View(grid);
            var first = view.ContainerFromIndex(0)!;
            var action = first.GetVisualDescendants().OfType<Button>().Single(button => Equals(button.Content, "Action"));
            var click = action.TranslatePoint(new Rect(action.Bounds.Size).Center, window)!.Value;
            window.MouseMove(click);
            window.MouseDown(click, MouseButton.Left);
            window.MouseUp(click, MouseButton.Left);
            Pump(window);
            Assert.Equal(1, clicks);
            Assert.Empty(moves);

            var taskCell = first.GetVisualDescendants().OfType<TableViewCell>().Single(cell => cell.Column == task);
            var origin = taskCell.TranslatePoint(new Rect(taskCell.Bounds.Size).Center, window)!.Value;
            var target = view.ContainerFromIndex(2)!;
            var landing = new Point(origin.X, target.TranslatePoint(new Point(0, target.Bounds.Height * .9), window)!.Value.Y);
            window.MouseMove(origin);
            window.MouseDown(origin, MouseButton.Left);
            window.MouseMove(landing, RawInputModifiers.LeftMouseButton);
            Pump(window);
            Assert.Contains("grid-drag-source", first.Classes);
            Assert.Contains("grid-drop-after", target.Classes);
            window.MouseUp(landing, MouseButton.Left);
            Pump(window);
            Assert.Equal(new DataGridReorderRequest(1, 3, DataGridDropPosition.After, null), Assert.Single(moves));
            Assert.DoesNotContain("grid-drag-source", first.Classes);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public Task DraggedRowPreviewFollowsPointerWhileTheBodyAutoScrolls() => VerifyDraggedRowPreview();

    internal static async Task VerifyDraggedRowPreview(Action<Window>? configureWindow = null)
    {
        var column = Column("Task", 340);
        column.CellTemplate = new FuncDataTemplate<int>((id, _) => new TextBlock { Text = $"Task {id}" });
        var grid = CreateGrid(50, column);
        grid.RowHeight = 42;
        grid.CanReorderRows = true;
        var moves = new List<DataGridReorderRequest>();
        grid.ReorderCommand = new CallbackCommand(value => moves.Add(Assert.IsType<DataGridReorderRequest>(value)));
        var window = Show(grid);
        try
        {
            configureWindow?.Invoke(window);
            Pump(window);
            var view = View(grid);
            var row = view.ContainerFromIndex(0)!;
            var grip = DragHandle(view, 0);
            var origin = grip.TranslatePoint(new Rect(grip.Bounds.Size).Center, window)!.Value;
            window.MouseMove(origin);
            window.MouseDown(origin, MouseButton.Left);
            Assert.DoesNotContain(window.GetVisualDescendants().OfType<Border>(), border => border.Name == "DataGridDragPreview");

            var first = new Point(origin.X + 38, origin.Y + 55);
            window.MouseMove(first, RawInputModifiers.LeftMouseButton);
            Pump(window);
            var preview = window.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "DataGridDragPreview");
            var image = preview.GetVisualDescendants().OfType<Image>().Single();
            var source = Assert.IsType<global::Avalonia.Media.Imaging.RenderTargetBitmap>(image.Source);
            var expected = Position(row, window) + (first - origin);
            Assert.Null(preview.RenderTransform);
            var actual = PreviewPosition(preview, window);
            Assert.Equal(expected.X - 1, actual.X, 1);
            Assert.Equal(expected.Y - 1, actual.Y, 1);
            Assert.False(preview.IsHitTestVisible);

            var nearBottom = new Point(first.X + 45, window.ClientSize.Height - 12);
            window.MouseMove(nearBottom, RawInputModifiers.LeftMouseButton);
            Pump(window);
            var atBottom = PreviewPosition(preview, window);
            Assert.Equal(atBottom.X - actual.X, nearBottom.X - first.X, 1);
            Assert.Equal(atBottom.Y - actual.Y, nearBottom.Y - first.Y, 1);

            await Task.Delay(210);
            Pump(window);
            var scroll = Assert.IsType<AlderScrollViewer>(view.Scroll);
            Assert.True(scroll.Offset.Y > 0);
            Assert.Equal(atBottom, PreviewPosition(preview, window));
            Assert.Same(source, image.Source);

            // Native backends can send the last move without the button flag before dispatching release.
            var released = nearBottom - new Vector(12, 6);
            window.MouseMove(released);
            Pump(window);
            Assert.Equal(atBottom - new Vector(12, 6), PreviewPosition(preview, window));
            window.MouseUp(released, MouseButton.Left);
            Pump(window);
            Assert.Equal(1, Assert.Single(moves).RowKey);
            Assert.Null(preview.GetVisualParent());
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(false, true)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void PointerDropAnimatesOnlyTheAffectedRealizedRows(bool reducedMotion, bool commitMove)
    {
        var rows = new ObservableCollection<int>(Enumerable.Range(1, 500));
        var grid = CreateGrid(0, Column("Task", 340));
        grid.ItemsSource = rows;
        grid.RowHeight = 42;
        grid.CanReorderRows = true;
        grid.ReorderCommand = new CallbackCommand(_ =>
        {
            if (commitMove) Dispatcher.UIThread.Post(() => rows.Move(0, 3), DispatcherPriority.Background);
        });
        var window = Show(grid);
        try
        {
            AlderMotion.SetReduced(window, reducedMotion);
            var view = View(grid);
            var handle = DragHandle(view, 0);
            var origin = handle.TranslatePoint(new Rect(handle.Bounds.Size).Center, window)!.Value;
            var target = view.ContainerFromIndex(3)!;
            var landing = target.TranslatePoint(new Point(20, target.Bounds.Height * .75), window)!.Value;
            window.MouseMove(origin);
            window.MouseDown(origin, MouseButton.Left);
            window.MouseMove(landing, RawInputModifiers.LeftMouseButton);
            window.MouseUp(landing, MouseButton.Left);
            Pump(window);

            Assert.Equal(commitMove ? new[] { 2, 3, 4, 1, 5 } : [1, 2, 3, 4, 5], view.ItemsView.OfType<int>().Take(5));
            var movedRow = view.ContainerFromIndex(commitMove ? 3 : 0)!;
            Assert.Equal(commitMove && !reducedMotion, movedRow.Classes.Contains("grid-drop-settling"));
            var field = typeof(AlderDataGrid).GetField("movingRows", BindingFlags.Instance | BindingFlags.NonPublic)!;
            var moving = Assert.IsType<HashSet<Control>>(field.GetValue(grid));
            Assert.Equal(commitMove && !reducedMotion ? new[] { 2, 3, 4 } : [], moving.Select(row => (int)row.DataContext!).Order());

            var scroll = Assert.IsType<AlderScrollViewer>(view.Scroll);
            scroll.Offset = new Vector(0, 4200);
            Pump(window);
            Assert.Empty(moving);
            Assert.DoesNotContain("grid-drop-settling", movedRow.Classes);
            Assert.DoesNotContain(window.GetVisualDescendants().OfType<Border>(), border => border.Name == "DataGridDragPreview");
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void ScrollingToEndLoadsMoreWithoutReenteringTheCommand()
    {
        var rows = new ObservableCollection<int>(Enumerable.Range(1, 20));
        var grid = CreateGrid(0, Column("Invoice", 250));
        grid.RowHeight = 38;
        grid.ItemsSource = rows;
        grid.HasMoreItems = true;
        int calls = 0;
        grid.LoadMoreCommand = new CallbackCommand(_ =>
        {
            calls++;
            grid.IsLoading = true;
        });
        var window = Show(grid);
        try
        {
            var scroll = Assert.IsType<AlderScrollViewer>(View(grid).Scroll);
            Assert.Equal(0, calls);
            scroll.Offset = new Vector(0, scroll.ScrollBarMaximum.Y);
            Pump(window);
            Assert.Equal(1, calls);
            Pump(window);
            Assert.Equal(1, calls);
            for (int i = 21; i <= 30; i++) rows.Add(i);
            grid.IsLoading = false;
            Pump(window);
            Assert.Equal(30, grid.VisibleRowCount);
            Assert.Equal(1, calls);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void LoadingWaitsUntilGridEntersOuterViewport()
    {
        var grid = CreateGrid(1, Column("Invoice", 250));
        grid.Height = 150;
        grid.HasMoreItems = true;
        int calls = 0;
        grid.LoadMoreCommand = new CallbackCommand(_ => calls++);
        var outer = new AlderScrollViewer
        {
            Content = new StackPanel
            {
                Children = { new Border { Height = 600 }, grid }
            }
        };
        var window = new AlderTestWindow { Width = 490, Height = 272, Content = outer };
        window.Show();
        try
        {
            Pump(window);
            Assert.Equal(0, calls);
            outer.ScrollToEnd();
            Pump(window);
            Assert.Equal(1, calls);
        }
        finally { window.Close(); }
    }

    private static AlderDataGrid CreateGrid(int rows, params AlderTableColumn[] columns)
    {
        var grid = new AlderDataGrid { RowKeySelector = item => item, ItemsSource = Enumerable.Range(1, rows).ToArray() };
        foreach (var column in columns) grid.Columns.Add(column);
        return grid;
    }

    private static AlderTableColumn Column(string title, double width, TableColumnPin pin = TableColumnPin.None) =>
        new() { Header = title, Key = title.ToLowerInvariant(), Width = new GridLength(width), Pin = pin };

    private static TableView View(AlderTable grid) => grid.GetVisualDescendants().OfType<TableView>().Single();
    private static ScrollBar ScrollBarFor(ScrollViewer scroll, Orientation orientation) =>
        scroll.GetVisualDescendants().OfType<ScrollBar>().Single(bar => bar.Orientation == orientation);
    private static TableViewColumnHeader Header(TableView view, TableViewColumn column) =>
        view.GetVisualDescendants().OfType<TableViewColumnHeader>().Single(header => header.Column == column);
    private static Point Position(Control control, Control relativeTo) => control.TranslatePoint(default, relativeTo)!.Value;

    private static Point PreviewPosition(Control preview, Control relativeTo)
    {
        var visual = ElementComposition.GetElementVisual(preview)!;
        return Position(preview, relativeTo) + new Vector(visual.Translation.X, visual.Translation.Y);
    }

    private static Button DragHandle(TableView view, int index) =>
        view.ContainerFromIndex(index)!.GetVisualDescendants().OfType<Button>().Single(button => AutomationProperties.GetName(button) == "Reorder row");

    private static void AssertAligned(TableView view, AlderDataGrid grid, params TableViewColumn[] columns)
    {
        var row = view.GetRealizedContainers().First();
        foreach (var column in columns)
        {
            var cell = row.GetVisualDescendants().OfType<TableViewCell>().Single(item => item.Column == column);
            Assert.Equal(Position(Header(view, column), grid).X, Position(cell, grid).X, 1);
        }
    }

    private static Window Show(AlderTable grid)
    {
        var window = new AlderTestWindow { Width = 490, Height = 272, Content = grid };
        window.Show();
        Pump(window);
        return window;
    }

    private static void Press(Window window, PhysicalKey key)
    {
        window.KeyPressQwerty(key, RawInputModifiers.None);
        window.KeyReleaseQwerty(key, RawInputModifiers.None);
        Pump(window);
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    private sealed class CallbackCommand(Action<object?> callback) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => callback(parameter);
    }
}
