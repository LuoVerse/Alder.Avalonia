using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using ReactiveUI.Avalonia;

namespace Alder.Avalonia.Gallery;

internal static class Program
{
    [STAThread]
    public static int Main(string[] args)
    {
        var builder = CreateAppBuilder(args.Contains("--system-cjk", StringComparer.Ordinal));
        if (!args.Contains("--verify-nativeaot", StringComparer.Ordinal))
            return builder.StartWithClassicDesktopLifetime(args);

        if (RuntimeFeature.IsDynamicCodeSupported)
            throw new InvalidOperationException("The Gallery was not published with Native AOT.");

        return builder.StartWithClassicDesktopLifetime(args, lifetime =>
        {
            lifetime.Startup += (_, _) => Dispatcher.UIThread.Post(() =>
            {
                if (lifetime.MainWindow is not { IsVisible: true })
                    throw new InvalidOperationException("The Gallery did not open its main window.");
                lifetime.Shutdown();
            }, DispatcherPriority.Background);
        });
    }

    // The Avalonia designer calls this method without starting the desktop lifetime.
    public static AppBuilder BuildAvaloniaApp() =>
        CreateAppBuilder(useSystemCjk: false);

    private static AppBuilder CreateAppBuilder(bool useSystemCjk)
    {
        var fontOptions = new FontManagerOptions { DefaultFamilyName = "fonts:Inter#Inter" };
        var builder = AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .UseReactiveUI(_ => { });

        return useSystemCjk ? builder.With(fontOptions) : builder.WithAlderPuHuiTiFont(fontOptions);
    }
}
