using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Themes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (args is ["--info"])
{
    Console.WriteLine(JsonSerializer.Serialize(new
    {
        rid = RuntimeInformation.RuntimeIdentifier,
        os = RuntimeInformation.OSDescription,
        runtime = RuntimeInformation.FrameworkDescription,
        avalonia = typeof(AvaloniaObject).Assembly.GetName().Version?.ToString()
    }));
    return;
}
AppBuilder.Configure<BenchmarkApp>().UseSkia()
    .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false })
    .SetupWithoutStarting();

int trials = args.Length > 0 ? int.Parse(args[0]) : 5;
if (trials < 1) throw new ArgumentOutOfRangeException(nameof(trials));
bool worker = args.Contains("--worker");
Console.WriteLine("trial,stage,template,rows,auto,ms,bytes,builds,width,realized,widths,probes,factory_ms,gen2");
(string Kind, int Auto)[] cases =
[
    ("binding", 0), ("binding", 1), ("binding", 5),
    ("recycling", 0), ("recycling", 1), ("recycling", 5),
    ("template", 0), ("template", 1), ("template", 5),
    ("distinct", 5), ("unique", 5), ("capped", 5),
    ("complex", 1), ("complex-recycling", 1), ("complex-keyed", 1),
    ("complex-header", 1), ("complex-probe", 1), ("complex-unique", 1), ("complex-bounded", 1)
];
foreach (var (kind, auto) in cases) Measure(kind, auto, 500, 0);
for (int trial = 1; trial <= trials; trial++)
    foreach (int count in new[] { 100, 1_000, 10_000 })
        for (int i = 0; i < cases.Length; i++)
        {
            var (kind, auto) = cases[(i + trial) % cases.Length];
            if (worker)
            {
                // Both processes wait at the same boundary. IPC is outside the measured region.
                Console.WriteLine($"@{trial},{count},{kind},{auto}");
                if (Console.ReadLine() != "go") throw new InvalidOperationException("Lost benchmark controller.");
            }
            // Keep deferred cleanup from the previous window outside the next case. Collections
            // triggered by building this grid still count towards its own layout time.
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Measure(kind, auto, count, trial);
            if (count == 1_000 && kind == "complex-header")
                Measure(kind, auto, count, trial, settleBeforeScale: true);
        }

static void Measure(string kind, int auto, int count, int trial, bool settleBeforeScale = false)
{
    var rows = new ObservableCollection<Row>(Enumerable.Range(0, count).Select(i =>
        new Row(i, i == count - 1 ? "The widest entry is last in the list" : $"entry {i}")));
    var grid = new AlderDataGrid { RowHeight = 36, ItemsSource = rows };
    bool complex = kind.StartsWith("complex", StringComparison.Ordinal);
    int builds = 0, probes = 0;
    long factoryTicks = 0;
    for (int c = 0; c < 5; c++)
    {
        var column = new AlderTableColumn { Key = $"c{c}", Header = $"Header {c}",
            Width = c < auto ? GridLength.Auto : new GridLength(150) };
        if (c == 0)
        {
            column.FilterKind = DataGridFilterKind.Text;
            column.FilterValueSelector = item => ((Row)item).Text;
        }
        if (kind == "capped" && c > 0) column.MaxWidth = 48;
        if (kind == "unique")
            column.Binding = c switch
            {
                0 => CompiledBinding.Create((Row row) => row.Text),
                1 => CompiledBinding.Create((Row row) => row.Code),
                2 => CompiledBinding.Create((Row row) => row.Owner),
                3 => CompiledBinding.Create((Row row) => row.City),
                _ => CompiledBinding.Create((Row row) => row.Group)
            };
        else if (complex && c == 0)
        {
            bool recycle = kind == "complex-recycling";
            if (kind == "complex-keyed") column.AutoWidthKeySelector = item => ((Row)item).Status;
            if (kind == "complex-header") column.Header = "Inventory and fulfillment status";
            if (kind is "complex-header" or "complex-bounded") column.MaxWidth = 144;
            column.CellTemplate = Template(recycle, false);
            // Compile the identical harness against the parent, which may predate this optional property.
            if (kind is "complex-probe" or "complex-unique")
                typeof(AlderTableColumn).GetProperty("AutoWidthTemplate")?.SetValue(column, Template(true, true));

            FuncDataTemplate<Row> Template(bool reusable, bool probe) => new((row, _) =>
            {
                long start = Stopwatch.GetTimestamp();
                if (probe) probes++; else builds++;
                var label = new TextBlock();
                if (reusable)
                    label.Bind(TextBlock.TextProperty, kind == "complex-unique"
                        ? CompiledBinding.Create((Row item) => item.Text)
                        : CompiledBinding.Create((Row item) => item.Status));
                else
                    label.Text = kind == "complex-unique" ? row!.Text : row!.Status;
                var result = new Border
                {
                    Padding = new Thickness(6, 1), Child = new StackPanel
                    {
                        Orientation = Orientation.Horizontal, Spacing = 4,
                        Children = { new Border { Width = 8, Height = 8, Background = Brushes.Green }, label }
                    }
                };
                factoryTicks += Stopwatch.GetTimestamp() - start;
                return result;
            }, supportsRecycling: reusable);
        }
        else if (kind == "distinct")
            column.Binding = c % 2 == 0 ? CompiledBinding.Create((Row row) => row.Text)
                : CompiledBinding.Create((Row row) => row.Code);
        else if (kind == "binding" || complex)
            column.Binding = CompiledBinding.Create((Row row) => row.Text);
        else
            column.CellTemplate = new FuncDataTemplate<Row>((row, _) =>
            {
                builds++;
                var text = new TextBlock { TextTrimming = TextTrimming.CharacterEllipsis };
                if (kind == "recycling")
                    text.Bind(TextBlock.TextProperty, CompiledBinding.Create((Row item) => item.Text));
                else
                    text.Text = row?.Text;
                return text;
            }, supportsRecycling: kind == "recycling");
        grid.Columns.Add(column);
    }
    var window = new Window { Width = 840, Height = 400, Content = grid, RequestedThemeVariant = ThemeVariant.Light };
    AlderMotion.SetReduced(window, true);
    try
    {
        Time("show", () => window.Show());
        if (count == 1_000 && (auto == 5 || complex))
        {
            Time("append", () => rows.Add(new Row(count, "Added row with even wider content at the end")));
            Time("filter", () => grid.Filters = new Dictionary<string, object?> { ["c0"] = "entry" });
            Time("replace", () => rows[2] = new Row(2, "Replacement entry with a new longest description"));
            // Replay in a fresh window to distinguish the continuous interaction from a
            // scale change after prior work has settled. Always retain the original sample.
            if (settleBeforeScale)
            {
                Dispatcher.UIThread.RunJobs();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                Dispatcher.UIThread.RunJobs();
                window.UpdateLayout();
            }
            Time(settleBeforeScale ? "scale-settled" : "scale", () => window.SetRenderScaling(1.25));
            if (kind == "complex-header" && !settleBeforeScale)
            {
                // Keep every transition in the same live window, with no forced collections.
                Time("scale-150", () => window.SetRenderScaling(1.5));
                Time("scale-200", () => window.SetRenderScaling(2));
                Time("return-125", () => window.SetRenderScaling(1.25));
                Time("return-100", () => window.SetRenderScaling(1));
            }
        }
    }
    finally
    {
        window.Close();
        Dispatcher.UIThread.RunJobs();
    }

    void Time(string stage, Action action)
    {
        builds = probes = 0;
        factoryTicks = 0;
        int collections = GC.CollectionCount(2);
        long before = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        action();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        long bytes = GC.GetAllocatedBytesForCurrentThread() - before;
        int gen2 = GC.CollectionCount(2) - collections;
        var view = grid.GetVisualDescendants().OfType<TableView>().Single();
        if (trial == 0 || settleBeforeScale && stage != "scale-settled") return;
        var widths = string.Join('|', grid.Columns.Select(c => c.ActualWidth.ToString("F2")));
        Console.WriteLine($"{trial},{stage},{kind},{grid.VisibleRowCount},{auto},{ms:F3},{bytes},{builds}," +
                          $"{grid.Columns[0].ActualWidth:F2},{view.GetRealizedContainers().Count()},{widths}," +
                          $"{probes},{factoryTicks * 1000d / Stopwatch.Frequency:F4},{gen2}");
    }
}

sealed record Row(int Id, string Text)
{
    public string Code { get; } = $"SKU-{Id:D5}";
    public string Owner { get; } = $"Owner {Id:D4}";
    public string City { get; } = $"City {Id}";
    public string Group { get; } = $"Group-{Id:X}";
    public string Status { get; } = Text.StartsWith("entry ", StringComparison.Ordinal) ? $"Status {Id % 8}" : Text;
}
sealed class BenchmarkApp : Application
{
    public override void Initialize() => Styles.Add(new AlderTheme());
}
