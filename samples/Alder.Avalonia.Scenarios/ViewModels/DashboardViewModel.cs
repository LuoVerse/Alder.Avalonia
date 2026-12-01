using Alder.Avalonia.Controls;

namespace AlderScenarioApp.ViewModels;

public sealed record DashboardPeriod(string Label, string[] Categories, double?[] Requests,
                                     double?[] Failures, double LatencyMs);

public sealed class DashboardViewModel : ViewModel
{
    private DashboardPeriod period;

    public DashboardViewModel() => period = Periods[0];

    public IReadOnlyList<DashboardPeriod> Periods { get; } =
    [
        new("Today", ["08:00", "10:00", "12:00", "14:00"], [135, 162, 154, 193], [2, 4, 1, 3], 218),
        new("This week", ["Mon", "Tue", "Wed", "Thu", "Fri"], [650, 706, 592, 759, 643], [8, 12, 4, 5, 10], 226)
    ];

    public DashboardPeriod Period
    {
        get => period;
        set
        {
            if (value is null || !Set(ref period, value))
                return;

            Notify(nameof(RequestTotal));
            Notify(nameof(FailureTotal));
            Notify(nameof(RequestSeries));
            Notify(nameof(FailureSeries));
        }
    }

    public double? RequestTotal => Period.Requests.Sum();
    public double? FailureTotal => Period.Failures.Sum();
    public AlderChartSeries[] RequestSeries => [new("Requests", Period.Requests)];
    public AlderChartSeries[] FailureSeries => [new("Failures", Period.Failures)];
}
