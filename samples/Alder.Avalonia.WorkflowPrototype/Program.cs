using System.Text.Json;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Gallery.ViewModels;
using Alder.Avalonia.Themes;
using AlderScenarioApp.ViewModels;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace Alder.Avalonia.WorkflowPrototype;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) =>
        AppBuilder.Configure<PrototypeApp>().UsePlatformDetect().WithInterFont().StartWithClassicDesktopLifetime(args);
}

public sealed class PrototypeApp : Application
{
    public string? SavedJson { get; private set; }

    public override void Initialize()
    {
        Styles.Add(new AlderTheme());
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            using var stream = typeof(PrototypeApp).Assembly.GetManifestResourceStream("WorkflowExample.zh-CN.json")!;
            using var labels = JsonDocument.Parse(stream);
            string Text(string key) => labels.RootElement.GetProperty(key).GetString()!;

            var savedMessage = Text("WorkflowEditorSaved");
            desktop.MainWindow = new AlderWindow
            {
                Title = "工作流编辑器",
                Width = 1460,
                Height = 920,
                MinWidth = 700,
                MinHeight = 540,
                ShowTitleBar = false,
                CaptionMargin = OperatingSystem.IsMacOS() ? new Thickness(14, 22, 0, 0) : new Thickness(0, 20, 12, 0),
                Content = new AlderWorkflowEditor
                {
                    Workflow = WorkflowExampleData.Create(Text),
                    UserItems = WorkflowExampleData.Users(Text),
                    RoleItems = WorkflowExampleData.Roles(Text),
                    ConditionalTypes = WorkflowExampleData.Conditions(Text),
                    ShowRejectRoutes = false,
                    ShowApprovalDeadlines = true,
                    SaveCommand = new SampleCommand(parameter =>
                    {
                        if (parameter is not AlderWorkflowDefinition snapshot) return;
                        SavedJson = snapshot.ToJson();
                        Toast.Show(new ToastOptions(string.Format(savedMessage, snapshot.Name)) { Variant = ToastVariant.Success }, desktop.MainWindow);
                    })
                }
            };
        }
        base.OnFrameworkInitializationCompleted();
    }
}
