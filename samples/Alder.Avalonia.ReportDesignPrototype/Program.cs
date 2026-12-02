using Alder.Avalonia.Controls;
using Alder.Avalonia.Samples;
using Alder.Avalonia.Themes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media;

namespace Alder.Avalonia.ReportDesignPrototype;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) => AppBuilder.Configure<ReportApp>().UsePlatformDetect().WithInterFont()
        .WithAlderPuHuiTiFont(new FontManagerOptions { DefaultFamilyName = "fonts:Inter#Inter" })
        .StartWithClassicDesktopLifetime(args);
}

public sealed class ReportApp : Application
{
    public override void Initialize() => Styles.Add(new AlderTheme());

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var editor = new AlderReportDesign
            {
                Document = DispatchSample.CreateDocument(),
                SampleData = DispatchSample.CreateData(),
                EditorLanguage = "zh-CN"
            };
            var window = new AlderWindow
            {
                Title = "ReportDesign",
                Width = 1600,
                Height = 1000,
                MinWidth = 700,
                MinHeight = 560,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ShowTitleBar = false,
                CaptionMargin = OperatingSystem.IsMacOS() ? new Thickness(14, 22, 0, 0) : new Thickness(0, 20, 12, 0),
                Content = editor
            };
            if (window.Screens.Primary is { } screen)
            {
                window.Width = Math.Min(window.Width, screen.WorkingArea.Width / screen.Scaling);
                window.Height = Math.Min(window.Height, screen.WorkingArea.Height / screen.Scaling);
            }
            bool closing = false, prompting = false;
            window.Closing += async (_, e) =>
            {
                if (closing || !editor.IsModified) return;
                e.Cancel = true;
                if (prompting) return;
                prompting = true;
                try
                {
                    var answer = await Alder.Avalonia.Controls.MessageBox.ShowAsync("放弃当前模板尚未保存的更改？",
                        new MessageBoxOptions { Title = "关闭报表设计器", Buttons = DialogButtons.OKCancel, PrimaryText = "放弃并关闭", CancelText = "继续编辑" }, editor);
                    if (answer == DialogResult.OK) { closing = true; window.Close(); }
                }
                finally { prompting = false; }
            };
            desktop.MainWindow = window;
        }
        base.OnFrameworkInitializationCompleted();
    }
}
