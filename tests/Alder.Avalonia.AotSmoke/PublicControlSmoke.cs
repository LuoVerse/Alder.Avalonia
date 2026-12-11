using System.Diagnostics;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Themes;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkiaSharp;

namespace Alder.Avalonia.AotSmoke;

internal static class PublicControlSmoke
{
    public static void Run(ThemeVariant theme, BindingLog bindingLog)
    {
        if (Application.Current?.Styles is not { Count: 1 } styles || styles[0] is not AlderTheme)
            throw new InvalidOperationException("The public control smoke host must load only AlderTheme.");

        var failures = new List<Exception>();
        foreach (var (type, create) in PublicControlFactories.All)
            Verify(type.Name, () => VerifyControl(create(), theme));
        Verify(nameof(ToastHost), () => VerifyToastHost(theme));

        if (failures.Count > 0)
            throw new AggregateException($"Public control smoke failed in {theme}.", failures);

        Console.WriteLine($"{theme.Key}: {PublicControlFactories.All.Count + 1} public controls and flyouts rendered without binding warnings.");

        void Verify(string name, Action exercise)
        {
            bindingLog.Warnings.Clear();
            try
            {
                exercise();
                if (bindingLog.Warnings.Count > 0)
                    throw new InvalidOperationException(string.Join(Environment.NewLine, bindingLog.Warnings));
            }
            catch (Exception error)
            {
                failures.Add(new InvalidOperationException($"{theme.Key} / {name}: {error.Message}", error));
            }
        }
    }

    private static void VerifyControl(AvaloniaObject instance, ThemeVariant theme)
    {
        switch (instance)
        {
            case Window window:
                window.RequestedThemeVariant = theme;
                window.Width = 520;
                window.Height = 360;
                WithWindow(window, () => VerifyFrame(window));
                break;
            case Control child:
                var host = CreateWindow(theme, child);
                WithWindow(host, () =>
                {
                    VerifyFrame(host);
                    if (child is AlderToggleSplitButton split)
                        VerifyToggleSplitMenu(host, split);
                    if (child is AlderRefreshContainer refresh)
                        VerifyRefreshSpinner(host, refresh);
                    // These parts paint through Render and have no control template.
                    if (child is TemplatedControl { Template: null } and not (AlderColorSwatch or AlderMentionHighlights))
                        throw new InvalidOperationException("The control did not get an Alder template.");
                });
                break;
            case FlyoutBase flyout:
                var anchor = new AlderButton { Content = "Open", HorizontalAlignment = HorizontalAlignment.Center };
                var flyoutHost = CreateWindow(theme, anchor);
                WithWindow(flyoutHost, () =>
                {
                    flyout.ShowAt(anchor);
                    if (!flyout.IsOpen) throw new InvalidOperationException("The flyout did not open.");
                    VerifyFrame(flyoutHost);
                    flyout.Hide();
                    Pump(flyoutHost);
                    if (flyout.IsOpen) throw new InvalidOperationException("The flyout did not close.");
                });
                break;
            default:
                throw new InvalidOperationException($"Unexpected type: {instance.GetType().Name}.");
        }
    }

    private static void VerifyRefreshSpinner(Window host, AlderRefreshContainer refresh)
    {
        RefreshCompletionDeferral? completion = null;
        refresh.RefreshRequested += (_, e) => completion = e.GetDeferral();
        if (!refresh.RequestRefresh() || completion is null)
            throw new InvalidOperationException("The refresh did not wait for its deferral.");

        try
        {
            // Keep the spinner at a fixed screen position so pixel changes reflect its rotation.
            AlderMotion.SetReduced(host, false);
            Pump(host);
            var spinner = refresh.GetVisualDescendants().OfType<Alder.Avalonia.Controls.ButtonSpinner>().Single();
            var start = spinner.TranslatePoint(default, host)!.Value;
            var scale = host.RenderScaling;
            var rect = PixelRect.FromRect(new Rect(start, spinner.Bounds.Size), scale);
            var firstFrame = SpinnerPixels();
            var timer = Stopwatch.StartNew();
            while (firstFrame.SequenceEqual(SpinnerPixels()))
            {
                if (timer.Elapsed >= TimeSpan.FromSeconds(1))
                    throw new InvalidOperationException("The refresh spinner rendered a stationary frame.");
                Thread.Sleep(16);
                Pump(host);
            }

            SKColor[] SpinnerPixels()
            {
                using var frame = host.CaptureRenderedFrame() ?? throw new InvalidOperationException("Missing refresh frame.");
                using var png = new MemoryStream();
                frame.Save(png, PngBitmapEncoderOptions.Default);
                png.Position = 0;
                using var bitmap = SKBitmap.Decode(png);
                return Enumerable.Range(rect.Y, rect.Height).SelectMany(y =>
                    Enumerable.Range(rect.X, rect.Width).Select(x => bitmap.GetPixel(x, y))).ToArray();
            }
        }
        finally { completion.Complete(); }
    }

    private static void VerifyToggleSplitMenu(Window host, AlderToggleSplitButton split)
    {
        split.VerticalAlignment = VerticalAlignment.Top;
        split.Margin = new Thickness(48, 28, 0, 8);
        Pump(host);
        var primary = split.GetVisualDescendants().OfType<AlderToggleButton>().Single();
        var trigger = split.GetVisualDescendants().OfType<AlderButton>().Single(button => button.Name == "PART_MenuButton");
        Click(primary);
        if (split.IsChecked || split.Flyout?.IsOpen == true)
            throw new InvalidOperationException("The primary click did not toggle independently.");

        Click(trigger);
        if (split.IsChecked || split.Flyout?.IsOpen != true)
            throw new InvalidOperationException("The arrow did not open the menu independently.");

        var menu = (AlderMenuFlyout)split.Flyout!;
        VerifyFrame(host);
        var surface = menu.Popup.Child!.GetVisualDescendants().OfType<Border>().Single(border => border.Name == "Surface");
        var anchor = split.TranslatePoint(new Point(0, split.Bounds.Height), host)!.Value;
        var menuStart = surface.TranslatePoint(default, host)!.Value;
        if (Math.Abs(menuStart.X - anchor.X) > 1 || Math.Abs(menuStart.Y - anchor.Y - 6) > 1)
            throw new InvalidOperationException($"Menu should align with the whole split button: {menuStart}, anchor {anchor}.");
        Dismiss();

        split.VerticalAlignment = VerticalAlignment.Bottom;
        Pump(host);
        Click(trigger);
        VerifyFrame(host);
        var popupBottom = surface.TranslatePoint(new Point(0, surface.Bounds.Height), host)!.Value;
        var triggerTop = trigger.TranslatePoint(default, host)!.Value;
        if (popupBottom.Y > triggerTop.Y - 5)
            throw new InvalidOperationException($"Menu should flip above the split button: bottom {popupBottom}, trigger {triggerTop}.");
        Dismiss();

        void Dismiss()
        {
            host.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            host.KeyReleaseQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            if (menu.IsOpen || !trigger.IsFocused)
                throw new InvalidOperationException("Dismissing the split menu did not restore focus to its trigger.");
        }

        void Click(Control control)
        {
            var point = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), host)
                ?? throw new InvalidOperationException("The split button is not attached.");
            host.MouseMove(point);
            host.MouseDown(point, MouseButton.Left);
            host.MouseUp(point, MouseButton.Left);
            Pump(host);
        }
    }

    private static void VerifyToastHost(ThemeVariant theme)
    {
        var window = CreateWindow(theme);
        WithWindow(window, () =>
        {
            const string title = "Alder smoke toast";
            var host = Toast.Register(window, "Smoke");
            host.Show(new ToastOptions(title));
            VerifyFrame(window);
            if (!host.GetVisualDescendants().OfType<TextBlock>().Any(text => text.Text == title))
                throw new InvalidOperationException("The toast host did not display the toast.");
        });
    }

    private static AlderWindow CreateWindow(ThemeVariant theme, Control? content = null) => new()
    {
        Width = 520, Height = 360, ShowTitleBar = false, RequestedThemeVariant = theme, Content = content
    };

    private static void WithWindow(Window window, Action exercise)
    {
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump(window);
            exercise();
        }
        finally { window.Close(); }
    }

    private static void VerifyFrame(Window window)
    {
        Pump(window);
        using var frame = window.CaptureRenderedFrame();
        if (frame is null || frame.PixelSize.Width <= 0 || frame.PixelSize.Height <= 0)
            throw new InvalidOperationException("The host did not render a Skia frame.");
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
    }
}
