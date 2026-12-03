using Alder.Avalonia.Controls;
using Alder.Avalonia.Samples;
using Alder.Avalonia.Themes;
using Avalonia;
using Avalonia.Browser;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Embedding;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Styling;

await AppBuilder.Configure<PrototypeApp>().WithInterFont()
    .WithAlderPuHuiTiFont(new FontManagerOptions { DefaultFamilyName = "fonts:Inter#Inter" })
    .StartBrowserAppAsync("report", new BrowserPlatformOptions
    {
        RenderingMode = [BrowserRenderingMode.WebGL2, BrowserRenderingMode.Software2D]
    });

public sealed class PrototypeApp : Application
{
    public override void Initialize()
    {
        Styles.Add(new AlderTheme());
        RequestedThemeVariant = ThemeVariant.Light;
        // The browser's embedded top level discovers the named layer to host and dismiss native popups.
        Resources[typeof(EmbeddableControlRoot)] = new ControlTheme(typeof(EmbeddableControlRoot))
        {
            Setters =
            {
                new Setter(TemplatedControl.TemplateProperty,
                    new FuncControlTemplate<EmbeddableControlRoot>((root, scope) => new VisualLayerManager
                    {
                        Name = "PART_VisualLayerManager",
                        Child = new ContentPresenter
                        {
                            Name = "PART_ContentPresenter",
                            [!ContentPresenter.ContentProperty] = root[!ContentControl.ContentProperty]
                        }.RegisterInNameScope(scope)
                    }.RegisterInNameScope(scope)))
            }
        };
        Resources["AlderText.ColorHue"] = "色相";
        Resources["AlderText.ColorArea"] = "颜色区域";
        Resources["AlderText.ColorValue"] = "十六进制颜色";
        Resources["AlderText.ColorInvalid"] = "请输入有效的颜色值。";
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is ISingleViewApplicationLifetime view)
            view.MainView = new AlderReportDesign
            {
                Document = DispatchSample.CreateDocument(), SampleData = DispatchSample.CreateData(), EditorLanguage = "zh-CN"
            };
        base.OnFrameworkInitializationCompleted();
    }
}
