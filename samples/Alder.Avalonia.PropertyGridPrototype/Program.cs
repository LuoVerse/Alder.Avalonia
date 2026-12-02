using Alder.Avalonia.Themes;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace Alder.Avalonia.PropertyGridPrototype;

internal static class Program
{
    [STAThread]
    public static void Main(string[] args) =>
        AppBuilder.Configure<PrototypeApp>().UsePlatformDetect().WithInterFont().StartWithClassicDesktopLifetime(args);
}

public sealed class PrototypeApp : Application
{
    public override void Initialize() => Styles.Add(new AlderTheme());

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            desktop.MainWindow = new PrototypeWindow();

        base.OnFrameworkInitializationCompleted();
    }
}
