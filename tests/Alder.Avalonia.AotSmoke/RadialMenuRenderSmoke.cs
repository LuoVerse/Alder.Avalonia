using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using SkiaSharp;

namespace Alder.Avalonia.AotSmoke;

internal static class RadialMenuRenderSmoke
{
    internal static void Run()
    {
        Verify(ThemeVariant.Light, 1.5, 540);
        Verify(ThemeVariant.Dark, 2, 300);
        VerifyCloseFace(ThemeVariant.Light, 1.5, 540, HorizontalAlignment.Center);
        VerifyCloseFace(ThemeVariant.Dark, 2, 300, HorizontalAlignment.Left);
        foreach (var theme in new[] { ThemeVariant.Light, ThemeVariant.Dark })
        foreach (double scale in new[] { 1d, 1.25d, 2d })
        {
            VerifyHubAndActionFeedback(theme, scale, reducedMotion: false);
            VerifyHubAndActionFeedback(theme, scale, reducedMotion: true);
        }
        Console.WriteLine("Radial Menu action, shadow, reopening, close transition, and pointer and keyboard feedback checks passed.");
    }

    private static void Verify(ThemeVariant theme, double scale, int width)
    {
        int invoked = 0;
        var menu = new AlderRadialMenu();
        for (int i = 0; i < 6; i++) menu.Items.Add(new AlderRadialMenuItem { Content = $"Action {i}", Command = new ActionCommand(() => invoked++) });
        var window = new AlderTestWindow { Width = width, Height = 420, Content = menu, RequestedThemeVariant = theme };
        AlderMotion.SetReduced(window, true);
        window.Show();
        window.SetRenderScaling(scale);
        try
        {
            Pump(window);
            var trigger = menu.GetVisualDescendants().OfType<Control>().Single(part => part.Name == "PART_Trigger");
            Point center = trigger.TranslatePoint(new Rect(trigger.Bounds.Size).Center, window)!.Value;
            Click(window, center);
            Wait(window, () => menu.IsOpen && menu.ContainerFromIndex(1) is { IsHitTestVisible: true });
            var action = (AlderRadialMenuItem)menu.ContainerFromIndex(1)!;
            var point = action.TranslatePoint(AlderRadialMenuPanel.Polar(107, -30), window)!.Value;
            var face = action.TranslatePoint(AlderRadialMenuPanel.Polar(130, -30), window)!.Value;
            var shaded = action.TranslatePoint(AlderRadialMenuPanel.Polar(153, -30), window)!.Value;
            var tray = action.TranslatePoint(AlderRadialMenuPanel.Polar(158, -30), window)!.Value;
            window.MouseMove(new Point(4, 4));
            var first = Pixel(window, face, scale);
            var under = Pixel(window, shaded, scale);
            var clear = Pixel(window, tray, scale);
            Check(Lightness(first) > Lightness(clear) + 7, "The action surface separates from its tray.");
            Check(Lightness(clear) > Lightness(under) + 1, "The action shadow falls off outside its edge.");
            Click(window, point);
            Check(invoked == 1, $"The wedge must invoke its own command once. Hit {window.InputHitTest(point)?.GetType()}; invoked {invoked}.");
            Wait(window, () => !menu.IsOpen && !action.IsAttachedToVisualTree());
            Click(window, center);
            Wait(window, () => menu.IsOpen && action.IsHitTestVisible && action.IsAttachedToVisualTree());
            window.MouseMove(new Point(4, 4));
            var reopened = Pixel(window, face, scale);
            Check(Math.Abs(Lightness(first) - Lightness(reopened)) <= 2 && Math.Abs(first.Blue - reopened.Blue) <= 2,
                $"Reopening must restore the action's resting color. First {first}, reopened {reopened}.");
        }
        finally { window.Close(); }
    }

    private static void VerifyCloseFace(ThemeVariant theme, double scale, int width, HorizontalAlignment alignment)
    {
        var menu = new AlderRadialMenu
        {
            OpenDuration = TimeSpan.Zero,
            HorizontalAlignment = alignment,
            Margin = new Thickness(20, 0, 20, 0),
            Items = { "Select", "Brush", "Eraser", "Hand", "Zoom", "Eyedropper" },
        };
        var background = new SolidColorBrush(Color.Parse("#657386"));
        var content = new Border { Background = background, Child = menu };
        var window = new AlderTestWindow { Width = width, Height = 420, Content = content, RequestedThemeVariant = theme };
        window.Show();
        window.SetRenderScaling(scale);
        try
        {
            Pump(window);
            var trigger = menu.GetVisualDescendants().OfType<Control>().Single(part => part.Name == "PART_Trigger");
            var face = trigger.TranslatePoint(new Point(56, 30), window)!.Value;
            window.MouseMove(new Point(4, 4));
            var restingFace = Pixel(window, face, scale);
            Check(Math.Abs(Lightness(restingFace) - Lightness(new SKColor(101, 115, 134))) > 30,
                "The test backdrop must make a fading button face visible.");
            menu.IsOpen = true;
            Wait(window, () => trigger.Opacity == 0 && menu.ContainerFromIndex(1) is { Opacity: 1 });
            var tray = window.GetVisualDescendants().OfType<Border>().Single(part => part.Name == "PART_Tray");
            if (alignment == HorizontalAlignment.Center)
            {
                var close = window.GetVisualDescendants().OfType<Control>().Single(part => part.Name == "PART_Close");
                Click(window, close.TranslatePoint(new Rect(close.Bounds.Size).Center, window)!.Value);
                window.MouseMove(new Point(4, 4));
                Check(!menu.IsOpen, "Clicking the popup hub starts the closing transition.");
            }
            else menu.IsOpen = false;
            var timer = GetMotionTimer(menu);
            timer.Stop();
            Check(tray.IsAttachedToVisualTree(), $"{theme.Key} / {scale}x: the popup must stay attached during closing.");
            // Sample the last part of the close independently of the CI host's dispatcher timing.
            GetMotionProgress(menu) = .06;
            DrawMotionFrame(menu);
            var closingFace = Pixel(window, face, scale);
            Check(Math.Abs(Lightness(restingFace) - Lightness(closingFace)) < 8,
                $"{theme.Key} / {scale}x: button fill flashed during the closing handoff. Resting {restingFace}, closing {closingFace}.");
            timer.Start();
            Wait(window, () => !tray.IsAttachedToVisualTree());
            Check(trigger.Opacity == 1, "The original trigger is visible after the popup closes.");
            var restoredFace = Pixel(window, face, scale);
            Check(Math.Abs(Lightness(restingFace) - Lightness(restoredFace)) < 2,
                "The trigger surface returns to its resting fill when the popup detaches.");
        }
        finally { window.Close(); }
    }

    private static void VerifyHubAndActionFeedback(ThemeVariant theme, double scale, bool reducedMotion)
    {
        var menu = new AlderRadialMenu { OpenDuration = TimeSpan.Zero, Items = { "Select", "Brush", "Zoom" } };
        var window = new AlderTestWindow { Width = 540, Height = 420, Content = menu, RequestedThemeVariant = theme };
        AlderMotion.SetReduced(window, reducedMotion);
        window.Show();
        window.SetRenderScaling(scale);
        try
        {
            Pump(window);
            var trigger = menu.GetVisualDescendants().OfType<AlderButton>().Single(part => part.Name == "PART_Trigger");
            Point center = trigger.TranslatePoint(new Rect(trigger.Bounds.Size).Center, window)!.Value;
            Point face = trigger.TranslatePoint(new Point(49, 35), window)!.Value;
            Point outside = new(4, 4);
            window.MouseMove(outside);
            SKColor resting = Pixel(window, face, scale);
            window.MouseMove(center);
            Check(trigger.IsPointerOver && Math.Abs(Lightness(resting) - Lightness(Pixel(window, face, scale))) < 2,
                $"{theme.Key} / {scale}x: the trigger must keep its resting fill under the pointer.");
            Click(window, center);
            Wait(window, () => trigger.Opacity == 0 && menu.ContainerFromIndex(0) is { Opacity: 1 });
            var close = window.GetVisualDescendants().OfType<AlderButton>().Single(part => part.Name == "PART_Close");
            Check(close.IsPointerOver, "The stationary pointer must hover the close button.");
            SKColor closeFill = Pixel(window, face, scale);
            window.MouseMove(outside);
            Check(!close.IsPointerOver && Math.Abs(Lightness(closeFill) - Lightness(Pixel(window, face, scale))) < 2,
                $"{theme.Key} / {scale}x: the close button must keep its resting fill under the pointer.");

            var action = (AlderRadialMenuItem)menu.ContainerFromIndex(0)!;
            var part = action.GetVisualDescendants().OfType<Canvas>().Single(canvas => canvas.Name == "PART_Face");
            var translate = ((TransformGroup)part.RenderTransform!).Children.OfType<TranslateTransform>().Single();
            var highlight = part.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "PART_Hover");
            var outline = part.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "PART_Outline");
            var confirmation = part.GetVisualDescendants().OfType<Control>().Single(control => control.Name == "PART_Confirmation");
            Point actionFace = action.TranslatePoint(AlderRadialMenuPanel.Polar(130, -90), window)!.Value;
            SKColor actionFill = Pixel(window, actionFace, scale);
            window.MouseMove(actionFace);
            Check(action.IsPointerOver && highlight.Opacity == 1 &&
                Math.Abs(Lightness(actionFill) - Lightness(Pixel(window, actionFace, scale))) > 3,
                $"{theme.Key} / {scale}x: pointer hover must highlight the action.");
            double hoverLift = translate.GetBaseValue(TranslateTransform.YProperty).GetValueOrDefault();
            Check(reducedMotion ? hoverLift == 0 : hoverLift < 0, "The action must honor reduced motion when hovering.");
            window.MouseMove(outside);
            Check(!action.IsPointerOver && highlight.Opacity == 0 &&
                translate.GetBaseValue(TranslateTransform.YProperty).GetValueOrDefault() == 0,
                "The action must release its hover highlight and lift when the pointer leaves.");
            Check(action.Focus(NavigationMethod.Directional), "The action must accept keyboard focus.");
            Pump(window);
            Check(highlight.Opacity == 1 && outline.Opacity == 1, "The action must still show its keyboard focus outline.");

            Click(window, center);
            Check(!menu.IsOpen, "The second click must start closing the menu.");
            Wait(window, () => !close.IsAttachedToVisualTree());
            Check(trigger.Opacity == 1 && Math.Abs(Lightness(resting) - Lightness(Pixel(window, face, scale))) < 2,
                $"{theme.Key} / {scale}x: the trigger must return to its resting fill after closing.");

            Click(window, center);
            Wait(window, () => action.IsAttachedToVisualTree() && action.IsHitTestVisible);
            actionFace = action.TranslatePoint(AlderRadialMenuPanel.Polar(130, -90), window)!.Value;
            window.MouseMove(actionFace);
            window.MouseDown(actionFace, MouseButton.Left);
            Check(action.IsPressed && confirmation.Opacity > 0 && outline.Opacity == 0,
                $"{theme.Key} / {scale}x: a mouse press must tint the action without an outline.");
            var popupSurface = action.GetVisualAncestors().OfType<Grid>().Single(grid => grid.Name == "PART_Surface");
            (bool Confirmed, double Tint, double Outline)? releasedFeedback = null;
            // Sample after the menu's click handler, before the headless MouseUp pumps the closing timer.
            popupSurface.AddHandler(Button.ClickEvent, CaptureConfirmation);
            long releaseStarted = Stopwatch.GetTimestamp();
            try { window.MouseUp(actionFace, MouseButton.Left); }
            finally { popupSurface.RemoveHandler(Button.ClickEvent, CaptureConfirmation); }
            if (!reducedMotion)
                Check(releasedFeedback is (true, 1, 0),
                    $"{theme.Key} / {scale}x: confirming a mouse click must keep the tint without an outline. " +
                    $"Feedback={releasedFeedback}, MouseUp={Stopwatch.GetElapsedTime(releaseStarted).TotalMilliseconds:F1}ms.");
            Wait(window, () => !action.IsAttachedToVisualTree());

            void CaptureConfirmation(object? sender, RoutedEventArgs args)
            {
                if (ReferenceEquals(args.Source, action))
                    releasedFeedback = (action.Classes.Contains(":confirmed"), confirmation.Opacity, outline.Opacity);
            }
        }
        finally { window.Close(); }
    }

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "timer")]
    private static extern ref DispatcherTimer GetMotionTimer(AlderRadialMenu menu);

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "progress")]
    private static extern ref double GetMotionProgress(AlderRadialMenu menu);

    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Draw")]
    private static extern void DrawMotionFrame(AlderRadialMenu menu);

    private static double Lightness(SKColor color) => (color.Red + color.Green + color.Blue) / 3d;

    private static SKColor Pixel(Window window, Point point, double scale)
    {
        Pump(window);
        using var frame = window.CaptureRenderedFrame() ?? throw new InvalidOperationException("Missing radial menu frame.");
        using var png = new MemoryStream();
        frame.Save(png, PngBitmapEncoderOptions.Default);
        png.Position = 0;
        using var raster = SKBitmap.Decode(png);
        return raster.GetPixel((int)(point.X * scale), (int)(point.Y * scale));
    }

    private static void Click(Window window, Point point)
    {
        window.MouseMove(point);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Pump(window);
    }

    private static void Wait(Window window, Func<bool> condition)
    {
        for (int i = 0; i < 100 && !condition(); i++)
        {
            using var wait = new CancellationTokenSource(13);
            Dispatcher.UIThread.MainLoop(wait.Token);
            Pump(window);
        }
        Check(condition(), "The radial menu did not reach its expected state.");
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private sealed class ActionCommand(Action execute) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => execute();
    }
}
