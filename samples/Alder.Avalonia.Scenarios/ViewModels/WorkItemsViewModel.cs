using System.Windows.Input;

namespace AlderScenarioApp.ViewModels;

public sealed record WorkItem(int Id, string Title, string Description, bool IsComplete = false)
{
    public string Status => IsComplete ? "Done" : "Open";
}

public sealed class WorkItemsViewModel : ViewModel
{
    private readonly WorkItem[] rows =
    [
        new(1, "Review release notes", "Check the upgrade steps and compatibility notes."),
        new(2, "Verify keyboard navigation", "Check focus order and dismissal in the compact window."),
        new(3, "Update help links", "Point each integration guide at its example."),
        new(4, "Check sample builds", "Build the examples from a separate consumer workspace."),
        new(5, "Review empty states", "Try a search that returns no matches."),
        new(6, "Check theme resources", "Confirm each surface uses the active theme."),
        new(7, "Review table labels", "Check that the status column fits at the minimum width."),
        new(8, "Record smoke results", "Keep the checks together with the release notes.", true)
    ];
    private readonly SampleCommand complete;
    private IReadOnlyList<WorkItem> visibleRows = [];
    private IReadOnlyCollection<object> selectedKeys = [];
    private string? searchText;
    private string statusFilter = "All";

    public WorkItemsViewModel()
    {
        complete = new SampleCommand(CompleteSelected, () =>
            VisibleRows.Any(row => !row.IsComplete && SelectedKeys.Contains(row.Id)));
        ClearSelectionCommand = new SampleCommand(() => SelectedKeys = []);
        RefreshRows();
    }

    public IReadOnlyList<string> StatusFilters { get; } = ["All", "Open", "Done"];
    public Func<object, object> RowKey { get; } = item => ((WorkItem)item).Id;
    public ICommand CompleteCommand => complete;
    public ICommand ClearSelectionCommand { get; }
    public IReadOnlyList<WorkItem> VisibleRows => visibleRows;

    public string? SearchText
    {
        get => searchText;
        set
        {
            if (Set(ref searchText, value))
                RefreshRows();
        }
    }

    public string StatusFilter
    {
        get => statusFilter;
        set
        {
            if (value is not null && Set(ref statusFilter, value))
                RefreshRows();
        }
    }

    public IReadOnlyCollection<object> SelectedKeys
    {
        get => selectedKeys;
        set
        {
            if (Set(ref selectedKeys, value ?? []))
                UpdateSelection();
        }
    }

    public bool HasSelection => SelectedKeys.Count > 0;
    public string SelectionSummary => $"{SelectedKeys.Count} selected";
    public WorkItem? Details => SelectedKeys.Count == 1
        ? VisibleRows.FirstOrDefault(row => SelectedKeys.Contains(row.Id))
        : null;
    public bool HasDetails => Details is not null;

    private void RefreshRows()
    {
        var query = SearchText?.Trim() ?? "";
        visibleRows = rows.Where(row =>
            (StatusFilter == "All" || row.Status == StatusFilter) &&
            row.Title.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
        Notify(nameof(VisibleRows));

        // Bulk commands apply only to visible rows. Retain selection by business ID.
        var keptKeys = VisibleRows.Select(row => (object)row.Id).Where(SelectedKeys.Contains).ToArray();
        if (keptKeys.Length != SelectedKeys.Count)
            SelectedKeys = keptKeys;
        else
            UpdateSelection();
    }

    private void UpdateSelection()
    {
        Notify(nameof(HasSelection));
        Notify(nameof(SelectionSummary));
        Notify(nameof(Details));
        Notify(nameof(HasDetails));
        complete.Refresh();
    }

    private void CompleteSelected()
    {
        for (int index = 0; index < rows.Length; index++)
        {
            if (SelectedKeys.Contains(rows[index].Id))
                rows[index] = rows[index] with { IsComplete = true };
        }

        RefreshRows();
    }

    private sealed class SampleCommand(Action execute, Func<bool>? canExecute = null) : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => canExecute?.Invoke() ?? true;
        public void Execute(object? parameter)
        {
            if (CanExecute(parameter))
                execute();
        }

        public void Refresh() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
