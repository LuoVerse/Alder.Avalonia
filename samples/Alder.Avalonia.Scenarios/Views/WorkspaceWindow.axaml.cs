using Alder.Avalonia.Controls;
using AlderScenarioApp.ViewModels;

namespace AlderScenarioApp.Views;

public sealed partial class WorkspaceWindow : AlderWindow
{
    public WorkspaceWindow()
    {
        InitializeComponent();
        var model = new WorkspaceViewModel();
        DataContext = model;
        model.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(WorkspaceViewModel.ActiveRoute) &&
                Shell.ActiveOverlay == AppLayoutOverlay.Sidebar)
                Shell.CloseOverlay();
        };
    }
}
