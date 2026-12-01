using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Media;

namespace AlderScenarioApp.ViewModels;

public sealed record WorkspaceRoute(string Key, string Title, Geometry Icon, ViewModel Page);

public sealed class WorkspaceViewModel : ViewModel
{
    private WorkspaceRoute activeRoute;
    private bool isSidebarOpen = true;

    public WorkspaceViewModel()
    {
        Routes =
        [
            new("work-items", "Work items", Geometry.Parse("M2,3 H14 V5 H2 Z M2,7 H14 V9 H2 Z M2,11 H10 V13 H2 Z"), new WorkItemsViewModel()),
            new("settings", "Settings", Geometry.Parse("M2,4 H14 V6 H2 Z M2,10 H14 V12 H2 Z M5,2 H7 V8 H5 Z M9,8 H11 V14 H9 Z"), Settings)
        ];
        activeRoute = Routes[0];
    }

    public IReadOnlyList<WorkspaceRoute> Routes { get; }
    public SettingsViewModel Settings { get; } = new();

    public WorkspaceRoute ActiveRoute
    {
        get => activeRoute;
        set
        {
            if (value is not null)
                Set(ref activeRoute, value);
        }
    }

    public bool IsSidebarOpen
    {
        get => isSidebarOpen;
        set => Set(ref isSidebarOpen, value);
    }
}

public abstract class ViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        Notify(name);
        return true;
    }

    protected void Notify(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
