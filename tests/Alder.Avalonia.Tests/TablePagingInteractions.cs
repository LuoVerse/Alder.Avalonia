using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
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
using Avalonia.Input.Raw;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class TablePagingInteractions(ITestOutputHelper output)
{
    public Action<Window>? RenderFrame { get; init; }
    public Action<Window, AlderPagination>? VerifyPageFrame { get; init; }

    [AvaloniaTheory]
    [InlineData(false, false, 1d)]
    [InlineData(false, true, 1.25d)]
    [InlineData(true, false, 1.25d)]
    [InlineData(true, true, 1d)]
    public void AutoColumnsStayAlignedWhileScrollingTenThousandRows(bool dataGrid, bool dark, double scale)
    {
        const int rowCount = 10_000;
        const int columnCount = 20;
        const double rowHeight = 36;
        int[] autoIndexes = [1, 5, 9, 14, 19];
        var rows = Enumerable.Range(0, rowCount).Select(index =>
        {
            int length = index switch { >= 9_900 => 32, >= 8_900 => 26, >= 4_900 => 19, _ => 10 };
            var id = $"R{index:00000}";
            return new StressRow(id, autoIndexes.Select((_, column) =>
                $"{id} C{column + 1} {new string(column == 2 ? '核' : 'W', length + (index + column) % 5)} tail").ToArray());
        }).ToArray();
        AlderTable table = dataGrid ? new AlderDataGrid() : new AlderTable();
        table.RowHeight = rowHeight;
        table.ItemsSource = rows;
        for (int index = 0; index < columnCount; index++)
        {
            int autoIndex = Array.IndexOf(autoIndexes, index);
            var column = new AlderTableColumn { Header = $"Column {index + 1}" };
            column.Width = autoIndex < 0 ? new GridLength(94) : GridLength.Auto;
            if (index == 0) column.Pin = TableColumnPin.Start;
            if (autoIndex < 0)
                column.Binding = CompiledBinding.Create((StressRow row) => row.Id);
            else
                column.CellTemplate = new FuncDataTemplate<StressRow>((row, _) => new TextBlock
                {
                    Text = row?.Values[autoIndex], TextTrimming = TextTrimming.CharacterEllipsis
                });
            table.Columns.Add(column);
        }

        var window = new AlderTestWindow
        {
            Width = 840, Height = 400, Content = table, RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light
        };
        AlderMotion.SetReduced(window, true);
        window.Show();
        window.SetRenderScaling(scale);
        try
        {
            Pump(window);
            var view = table.GetVisualDescendants().OfType<TableView>().Single();
            var scroll = Assert.IsType<AlderScrollViewer>(view.Scroll);
            var viewport = scroll.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "RowsSurface");
            Assert.Equal(rowCount, table.VisibleRowCount);
            Assert.Null(view.ContainerFromIndex(rowCount - 1));
            double[] initialWidths = autoIndexes.Select(index => table.Columns[index].ActualWidth).ToArray();
            var wheelPoint = viewport.TranslatePoint(new Point(270, 120), window)!.Value;
            window.MouseMove(wheelPoint);

            int maxRealized = 0, cellChecks = 0;
            var wheelSamples = new List<double>();
            var horizontalSamples = new List<double>();
            var verticalSamples = new List<double>();
            int[] targets = [0, 47, 550, 2_300, 4_999, 8_900, rowCount - 1, 740, 0];
            for (int pass = 0; pass < 3; pass++)
            foreach (int target in targets)
            {
                // Jump to the same positions a scrollbar thumb reaches, then exercise actual wheel input between jumps.
                Update(() => scroll.Offset = new Vector(scroll.Offset.X, Math.Min(target * rowHeight, scroll.ScrollBarMaximum.Y)), verticalSamples);
                var row = Assert.IsAssignableFrom<Control>(view.ContainerFromIndex(target));
                Assert.Same(rows[target], row.DataContext);
                var realized = view.GetRealizedContainers().Count();
                Assert.InRange(realized, 1, 50);
                maxRealized = Math.Max(maxRealized, realized);

                for (int i = 0; i < autoIndexes.Length; i++)
                {
                    var column = table.Columns[autoIndexes[i]];
                    var header = view.GetVisualDescendants().OfType<TableViewColumnHeader>().Single(part => part.Column == column);
                    double previousOffset = scroll.Offset.X;
                    double x = header.TranslatePoint(default, viewport)!.Value.X + previousOffset;
                    // Include fractional offsets that land between physical pixels.
                    double offset = Math.Max(0, (Math.Floor((x - 107) * scale) + .5) / scale);
                    Update(() => scroll.Offset = new Vector(offset, scroll.Offset.Y), horizontalSamples);
                    var cell = row.GetVisualDescendants().OfType<TableViewCell>().Single(part => part.Column == column);
                    VerifyAutoCell(window, viewport, header, cell, rows[target].Values[i],
                        $"{table.GetType().Name}, row {target}, column {autoIndexes[i] + 1}, {scroll.Offset}, {scale}×");
                    cellChecks++;
                }
                double xDirection = scroll.Offset.X > scroll.ScrollBarMaximum.X / 2 ? 1 : -1;
                double yDirection = scroll.Offset.Y > scroll.ScrollBarMaximum.Y / 2 ? 1 : -1;
                Vector before = scroll.Offset;
                for (int i = 0; i < 6; i++)
                {
                    var delta = i % 2 == 0 ? new Vector(xDirection, 0) : new Vector(0, yDirection);
                    Update(() => window.MouseWheel(wheelPoint, delta), wheelSamples);
                    VerifyVisibleAlignment();
                }
                Assert.True(Math.Abs(scroll.Offset.X - before.X) > 1 && Math.Abs(scroll.Offset.Y - before.Y) > 1,
                    $"Wheel did not scroll both axes from {before} to {scroll.Offset}.");
            }
            ExerciseThumb(Orientation.Horizontal);
            ExerciseThumb(Orientation.Vertical);
            if (dataGrid)
                Assert.Equal(initialWidths, autoIndexes.Select(index => table.Columns[index].ActualWidth));
            else
                Assert.True(table.Columns[autoIndexes[^1]].ActualWidth > initialWidths[^1] + 50);
            output.WriteLine($"{table.GetType().Name}, {window.RequestedThemeVariant.Key}, {scale}×: " +
                             $"{cellChecks} full Auto cell inspections, at most {maxRealized} realized rows. " +
                             $"Wheel {Timing(wheelSamples)}. Horizontal scrollbar jumps {Timing(horizontalSamples)}. " +
                             $"Vertical scrollbar jumps {Timing(verticalSamples)}.");

            void Update(Action input, List<double> samples)
            {
                long started = Stopwatch.GetTimestamp();
                input();
                Pump(window);
                RenderFrame?.Invoke(window);
                samples.Add(Stopwatch.GetElapsedTime(started).TotalMilliseconds);
            }

            void VerifyVisibleAlignment()
            {
                var visibleRow = Assert.IsAssignableFrom<Control>(view.ContainerFromIndex((int)(scroll.Offset.Y / rowHeight) + 1));
                Assert.Same(rows[view.IndexFromContainer(visibleRow)], visibleRow.DataContext);
                var headers = view.GetVisualDescendants().OfType<TableViewColumnHeader>().ToArray();
                foreach (var cell in visibleRow.GetVisualDescendants().OfType<TableViewCell>().Where(cell => cell.IsVisible))
                {
                    var header = Assert.Single(headers, part => part.Column == cell.Column);
                    VerifyAlignment(window, header, cell, $"{table.GetType().Name}, {scroll.Offset}, {scale}×");
                }
            }

            void ExerciseThumb(Orientation orientation)
            {
                scroll.Offset = default;
                Pump(window);
                var bar = scroll.GetVisualDescendants().OfType<AlderScrollBar>().Single(part => part.Orientation == orientation);
                var track = bar.GetVisualDescendants().OfType<Track>().Single();
                var thumb = track.Thumb!;
                var start = thumb.TranslatePoint(new Rect(thumb.Bounds.Size).Center, window)!.Value;
                bool horizontal = orientation == Orientation.Horizontal;
                double travel = horizontal ? track.Bounds.Width - thumb.Bounds.Width : track.Bounds.Height - thumb.Bounds.Height;
                window.MouseMove(start);
                window.MouseDown(start, MouseButton.Left);
                var position = start;
                foreach (double fraction in new[] { .3, .65, .4, .9 })
                {
                    position = start + (horizontal ? new Vector(travel * fraction, 0) : new Vector(0, travel * fraction));
                    window.MouseMove(position);
                    Pump(window);
                    VerifyVisibleAlignment();
                }
                window.MouseUp(position, MouseButton.Left);
                Pump(window);
                Assert.True(horizontal ? scroll.Offset.X > scroll.ScrollBarMaximum.X * .75
                    : scroll.Offset.Y > scroll.ScrollBarMaximum.Y * .75, $"The {orientation} thumb did not move the viewport.");
            }
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void FixedRowsKeepSelectionAndKeyboardFocusWhenReusedOrShifted(bool dataGrid)
    {
        var items = new ObservableCollection<PageRow>(Enumerable.Range(0, 1_000).Select(index =>
            new PageRow($"Row {index}", "", "", "")));
        var selected = items[500];
        AlderTable table = dataGrid ? new AlderDataGrid() : new AlderTable();
        table.RowHeight = 36;
        table.SelectionMode = TableSelectionMode.Single;
        table.RowKeySelector = static item => ((PageRow)item).Id;
        table.ItemsSource = items;
        table.SelectedKeys = [selected.Id];
        table.Columns.Add(new AlderTableColumn { Header = "Name", Binding = CompiledBinding.Create((PageRow row) => row.Id) });
        var window = new AlderTestWindow { Width = 360, Height = 360, Content = table };
        window.Show();
        try
        {
            Pump(window);
            var view = table.GetVisualDescendants().OfType<TableView>().Single();
            var firstRows = view.GetRealizedContainers().ToHashSet();
            view.ScrollIntoView(500);
            Pump(window);
            Assert.Contains(view.GetRealizedContainers(), row => firstRows.Contains(row));
            var focused = Assert.IsType<TableViewRow>(view.ContainerFromIndex(500));
            Assert.Same(selected, focused.DataContext);
            Assert.True(focused.IsSelected);
            Assert.Equal(selected.Id, Assert.Single(table.SelectedKeys!));
            Assert.True(focused.Focus());
            items.Insert(0, new PageRow("Inserted", "", "", ""));
            Pump(window);
            Assert.Same(focused, view.ContainerFromIndex(501));
            Assert.True(focused.IsFocused);
            Assert.Same(selected, focused.DataContext);
            window.KeyPressQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
            Pump(window);
            var next = Assert.IsType<TableViewRow>(view.ContainerFromIndex(502));
            Assert.True(next.IsFocused);
            Assert.Equal(items[502].Id, Assert.Single(table.SelectedKeys!));
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(false, false, 1d)]
    [InlineData(false, true, 1.25d)]
    [InlineData(true, false, 1.25d)]
    [InlineData(true, true, 1d)]
    public void AutoColumnsStayAlignedWhilePagingTenThousandRows(bool dataGrid, bool dark, double scale)
    {
        const int pageSize = 1_000;
        const int pageCount = 10;
        const double rowHeight = 36;
        var pages = Enumerable.Range(1, pageCount).Select(page =>
            Enumerable.Range(0, pageSize).Select(row =>
            {
                var id = $"{page:00}-{row:000}";
                int extra = row >= 980 ? 9 : row >= 450 ? 4 : 0;
                return new PageRow(id, $"{id} {new string('x', page % 3)}",
                    $"{id} {new string('W', 3 + page + extra)}", $"{id} {new string('核', 1 + page + extra)}");
            }).ToArray()).ToArray();
        AlderTable table = dataGrid ? new AlderDataGrid() : new AlderTable();
        var pager = new AlderPagination
        {
            PageCount = pageCount,
            PageItems = Enumerable.Range(1, pageCount).Select(page => new AlderPaginationItem(page)).ToArray()
        };
        table.Footer = pager;
        table.RowHeight = rowHeight;
        table.ItemsSource = pages[0];
        var idColumn = new AlderTableColumn
        {
            Header = "ID", Width = new GridLength(102), Pin = TableColumnPin.Start,
            Binding = CompiledBinding.Create((PageRow row) => row.Id)
        };
        var codeColumn = new AlderTableColumn
        {
            Header = "Code", Width = GridLength.Auto, Binding = CompiledBinding.Create((PageRow row) => row.Code)
        };
        var detailsColumn = new AlderTableColumn
        {
            Header = "Details", Width = GridLength.Auto, Binding = CompiledBinding.Create((PageRow row) => row.Details)
        };
        var auditColumn = new AlderTableColumn
        {
            Header = "Audit", Width = GridLength.Auto,
            CellTemplate = new FuncDataTemplate<PageRow>((row, _) => new TextBlock
            {
                Text = row?.Audit, TextTrimming = TextTrimming.CharacterEllipsis
            })
        };
        table.Columns.AddRange([idColumn, codeColumn]);
        for (int i = 1; i <= 8; i++)
        {
            table.Columns.Add(new AlderTableColumn
            {
                Header = $"Field {i}", Width = new GridLength(84), Binding = CompiledBinding.Create((PageRow row) => row.Id)
            });
            if (i == 4) table.Columns.Add(detailsColumn);
        }
        table.Columns.Add(auditColumn);

        var window = new AlderTestWindow
        {
            Width = 840, Height = 350, Content = table, RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light
        };
        AlderMotion.SetReduced(window, true);
        window.Show();
        window.SetRenderScaling(scale);
        try
        {
            Pump(window);
            var view = table.GetVisualDescendants().OfType<TableView>().Single();
            var scroll = Assert.IsType<AlderScrollViewer>(view.Scroll);
            var viewport = scroll.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "RowsSurface");
            pager.PropertyChanged += (_, change) =>
            {
                if (change.Property != AlderPagination.CurrentPageProperty) return;
                scroll.Offset = default;
                table.ItemsSource = pages[pager.CurrentPage - 1];
            };

            int maxRealized = 0, horizontalChecks = 0;
            int[] itinerary = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 1, 10, 2, 9, 3, 8, 4, 7, 5, 6, 10, 1];
            var firstWidths = new Dictionary<int, double>();
            foreach (int page in itinerary)
            {
                if (pager.CurrentPage != page)
                {
                    var pageButton = pager.GetVisualDescendants().OfType<AlderButton>().Single(button => Equals(button.Tag, page));
                    var center = pageButton.TranslatePoint(new Rect(pageButton.Bounds.Size).Center, window)!.Value;
                    window.MouseMove(center);
                    window.MouseDown(center, MouseButton.Left);
                    window.MouseUp(center, MouseButton.Left);
                    Pump(window);
                }
                Assert.Equal(page, pager.CurrentPage);
                VerifyCurrentPage(pager, page);
                Assert.Equal(pageSize, table.VisibleRowCount);
                Assert.Same(pages[page - 1][0], view.ItemsView[0]);
                Assert.Same(pages[page - 1][^1], view.ItemsView[pageSize - 1]);
                Assert.Equal(Vector.Zero, scroll.Offset);
                Assert.Null(view.ContainerFromIndex(pageSize - 1));

                foreach (int target in new[] { 0, 210, 500, 780, pageSize - 1, 500, 0 })
                {
                    scroll.Offset = new Vector(scroll.Offset.X, Math.Min(target * rowHeight, scroll.ScrollBarMaximum.Y));
                    Pump(window);
                    var row = Assert.IsAssignableFrom<Control>(view.ContainerFromIndex(target));
                    PageRow expected = pages[page - 1][target];
                    Assert.Same(expected, row.DataContext);
                    maxRealized = Math.Max(maxRealized, view.GetRealizedContainers().Count());
                    Assert.InRange(view.GetRealizedContainers().Count(), 1, 50);
                    VerifyColumn(codeColumn, expected.Code, 0);
                    double halfPixelOffset = (Math.Floor(scroll.ScrollBarMaximum.X * scale / 2) + .5) / scale;
                    VerifyColumn(detailsColumn, expected.Details, halfPixelOffset);
                    VerifyColumn(auditColumn, expected.Audit, scroll.ScrollBarMaximum.X);

                    void VerifyColumn(AlderTableColumn column, string expectedText, double offset)
                    {
                        scroll.Offset = new Vector(offset, scroll.Offset.Y);
                        Pump(window);
                        var header = view.GetVisualDescendants().OfType<TableViewColumnHeader>().Single(part => part.Column == column);
                        var cell = row.GetVisualDescendants().OfType<TableViewCell>().Single(part => part.Column == column);
                        VerifyAutoCell(window, viewport, header, cell, expectedText,
                            $"{table.GetType().Name}, page {page}, row {target}, {scroll.Offset}, {scale}×");
                        horizontalChecks++;
                    }
                }
                if (firstWidths.TryGetValue(page, out double previous))
                    Assert.Equal(previous, detailsColumn.ActualWidth, 1);
                else
                    firstWidths.Add(page, detailsColumn.ActualWidth);
                VerifyCurrentPage(pager, page);
                if (page == pageCount && VerifyPageFrame is { } verifyFrame)
                {
                    var otherPage = pager.GetVisualDescendants().OfType<AlderButton>().Single(button => Equals(button.Tag, 1));
                    window.MouseMove(otherPage.TranslatePoint(new Rect(otherPage.Bounds.Size).Center, window)!.Value);
                    Pump(window);
                    Assert.True(otherPage.IsPointerOver);
                    VerifyCurrentPage(pager, page);
                    verifyFrame(window, pager);
                }
            }
            Assert.True(firstWidths[10] > firstWidths[1]);
            output.WriteLine($"{table.GetType().Name}, {window.RequestedThemeVariant.Key}, {scale}×: {itinerary.Length - 1} page switches, " +
                             $"{horizontalChecks} cell inspections, at most {maxRealized} realized rows.");
        }
        finally { window.Close(); }
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
    }

    private static void VerifyCurrentPage(AlderPagination pager, int page)
    {
        var buttons = pager.GetVisualDescendants().OfType<AlderButton>().Where(button => button.Tag is int).ToArray();
        Assert.Equal(10, buttons.Length);
        var active = Assert.Single(buttons, button => button.Variant == pager.ActivePageVariant);
        Assert.Equal(page, active.Tag);
        var culture = pager.Culture ?? CultureInfo.CurrentCulture;
        Assert.Equal(string.Format(culture, pager.CurrentPageNameFormat, page.ToString(culture)), AutomationProperties.GetName(active));
        Assert.All(buttons.Where(button => button != active), button => Assert.Equal(ButtonVariant.Ghost, button.Variant));
    }

    private static void VerifyAutoCell(Window window, Border viewport, TableViewColumnHeader header, TableViewCell cell,
        string expected, string location)
    {
        Assert.True(cell.Column?.Width.IsAuto, location);
        VerifyAlignment(window, header, cell, location);
        var text = cell.GetVisualDescendants().OfType<TextBlock>().Single();
        Assert.Equal(expected, text.Text);
        double left = text.TranslatePoint(default, viewport)!.Value.X;
        Assert.True(left >= -1 && left + text.Bounds.Width <= viewport.Bounds.Width + 1, $"{location}: text outside viewport.");
        Assert.True(text.Bounds.Height + .1 >= text.TextLayout.Height, $"{location}: text is vertically clipped.");
        Assert.All(text.TextLayout.TextLines, line => Assert.False(line.HasCollapsed || line.HasOverflowed, $"{location}: {expected}"));
    }

    private static void VerifyAlignment(Window window, TableViewColumnHeader header, TableViewCell cell, string location)
    {
        double headerX = header.TranslatePoint(default, window)!.Value.X;
        double cellX = cell.TranslatePoint(default, window)!.Value.X;
        Assert.True(Math.Abs(headerX - cellX) < .1 && Math.Abs(header.Bounds.Width - cell.Bounds.Width) < .1,
            $"{location}, {header.Column?.Header}: header {headerX}:{header.Bounds.Width}, cell {cellX}:{cell.Bounds.Width}.");
    }

    private static string Timing(List<double> samples)
    {
        double[] ordered = samples.Order().ToArray();
        return $"{ordered.Length} samples, p50 {ordered[ordered.Length / 2]:F2} ms, " +
               $"p95 {ordered[(int)Math.Ceiling(ordered.Length * .95) - 1]:F2} ms, " +
               $"max {ordered[^1]:F2} ms, {ordered.Count(time => time > 16.67)} over 16.67 ms";
    }

    private sealed record StressRow(string Id, string[] Values);
    private sealed record PageRow(string Id, string Code, string Details, string Audit);
}
