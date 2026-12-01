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
            new("record-editor", "Record editor", Geometry.Parse("M2,3 H14 V5 H2 Z M2,7 H8 V13 H2 Z M10,7 H14 V13 H10 Z"), new RecordEditorViewModel()),
            new("setup", "Project setup", Geometry.Parse("M1,7 H4 V10 H1 Z M6,7 H10 V10 H6 Z M12,7 H15 V10 H12 Z"), new ProjectSetupViewModel()),
            new("dashboard", "Dashboard", Geometry.Parse("M2,8 H5 V14 H2 Z M7,5 H10 V14 H7 Z M12,2 H15 V14 H12 Z"), new DashboardViewModel()),
            new("ApprovalFlow", "Approval workflow", Geometry.Parse("M2,3 H14 V5 H2 Z M2,8 H11 V10 H2 Z"), new ApprovalFlowViewModel()),
            new("StreamingChat", "Streaming chat", Geometry.Parse("M2,3 H14 V5 H2 Z M2,8 H11 V10 H2 Z"), new StreamingChatViewModel()),
            new("EditableGrid", "Review checklist", Geometry.Parse("M2,3 H14 V5 H2 Z M2,8 H11 V10 H2 Z"), new EditableGridViewModel()),
            new("device-map", "Device locations", Geometry.Parse("M2,3 H7 V8 H2 Z M9,8 H14 V13 H9 Z"), new DeviceMapViewModel()),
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
