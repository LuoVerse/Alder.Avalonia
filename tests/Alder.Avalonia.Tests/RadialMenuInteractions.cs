using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class RadialMenuInteractions
{
    [AvaloniaFact]
    public async Task OpenDurationControlsClockwiseEntranceAndZeroIsImmediate()
    {
        var item = new AlderRadialMenuItem { Content = "Action" };
        var menu = new AlderRadialMenu { Items = { item } };
        Assert.Equal(TimeSpan.FromMilliseconds(600), menu.OpenDuration);
        Assert.Throws<ArgumentException>(() => menu.OpenDuration = TimeSpan.FromMilliseconds(-1));
        menu.OpenDuration = TimeSpan.FromSeconds(3);
        var window = Show(menu);
        try
        {
            Click(window, Center(Part(menu, "PART_Trigger"), window));
            await WaitFor(window, () => item.IsAttachedToVisualTree() && item.Opacity is > 0 and < 1);
            double initial = Rotation(item);
            Assert.InRange(initial, -54, -.1);
            await WaitFor(window, () => Rotation(item) > initial + 2);
            Assert.InRange(item.Opacity, .01, .96);
            menu.IsOpen = false;
            double reversingAt = Rotation(item);
            await WaitFor(window, () => Rotation(item) < reversingAt - 1 || !item.IsAttachedToVisualTree());
            await WaitFor(window, () => !item.IsAttachedToVisualTree());
            menu.OpenDuration = TimeSpan.Zero;
            menu.IsOpen = true;
            await WaitFor(window, () => item.IsAttachedToVisualTree() && item.IsHitTestVisible);
            Assert.Equal(0, Rotation(item));
            Assert.Equal(1, item.Opacity);
            menu.IsOpen = false;
            Assert.True(item.IsAttachedToVisualTree());
            await WaitFor(window, () => !item.IsAttachedToVisualTree());
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public async Task ReducedMotionKeyboardNavigationUsesGeneratedItemsAndSkipsDisabledActions()
    {
        var disabled = new AlderRadialMenuItem { Content = "Disabled", IsEnabled = false };
        var menu = new AlderRadialMenu { Items = { disabled, "First", "Second" } };
        AlderMotion.SetReduced(menu, true);
        var window = Show(menu, 240);
        try
        {
            var trigger = Part(menu, "PART_Trigger");
            trigger.Focus(NavigationMethod.Tab);
            Key(window, PhysicalKey.Enter);
            var first = Assert.IsType<AlderRadialMenuItem>(menu.ContainerFromIndex(1));
            await WaitFor(window, () => first.IsFocused);
            Assert.Equal(0, Rotation(first));
            Assert.Equal(1, first.Opacity);
            Key(window, PhysicalKey.ArrowRight);
            Assert.True(menu.ContainerFromIndex(2)!.IsFocused);
            Key(window, PhysicalKey.ArrowRight);
            Assert.True(first.IsFocused);
            Key(window, PhysicalKey.Escape);
            Assert.False(menu.IsOpen);
            Assert.True(trigger.IsFocused);
        }
        finally { window.Close(); }
    }

    private static Window Show(Control content, double width = 540)
    {
        var window = new AlderTestWindow { Width = width, Height = 440, Content = content };
        window.Show();
        Pump(window);
        return window;
    }

    private static Control Part(Control owner, string name) => owner.GetVisualDescendants().OfType<Control>().Single(part => part.Name == name);
    private static Point Center(Control control, Window window) => control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;
    private static double Rotation(Control item) => Assert.IsType<RotateTransform>(Assert.IsType<TransformGroup>(item.RenderTransform).Children.Last()).Angle;

    private static void Click(Window window, Point point)
    {
        window.MouseMove(point);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Pump(window);
    }

    private static void Key(Window window, PhysicalKey key)
    {
        window.KeyPressQwerty(key, RawInputModifiers.None);
        window.KeyReleaseQwerty(key, RawInputModifiers.None);
        Pump(window);
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
    }

    private static async Task WaitFor(Window window, Func<bool> condition)
    {
        for (int i = 0; i < 130; i++)
        {
            Pump(window);
            if (condition()) return;
            await Task.Delay(12);
        }
        Assert.True(condition());
    }

}
