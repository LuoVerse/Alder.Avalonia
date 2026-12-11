using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Presenters;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Alder.Avalonia.Controls;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class FoundationControlInteractions
{
    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MaskedFieldKeepsAlderAppearanceAndValidatesNativeEdits(bool dark)
    {
        var field = new AlderMaskedTextBox { Mask = "000 0000 0000", ShowClearButton = true, IsRequired = true, PlaceholderText = "Phone", Width = 240 };
        var error = new AlderFieldError { Target = field };
        var other = new AlderButton { Content = "Next" };
        var command = new TestCommand();
        var form = new AlderForm { SubmitCommand = command, Content = new StackPanel { Spacing = 8, Children = { field, error, other } } };
        var window = Show(form, dark);
        try
        {
            Assert.Equal(string.Empty, field.UnmaskedText);
            Assert.True(Part<AlderTextBlock>(field, "PART_Placeholder").IsVisible);
            Assert.False(form.TrySubmit());
            Assert.True(error.IsVisible);
            form.ResetValidation();

            Assert.True(field.Focus());
            Pump(window);
            var surface = Part<Border>(field, "FieldSurface");
            var focusedBackground = surface.Background;
            window.KeyTextInput("1380013");
            Pump(window);
            Assert.Equal("1380013", field.UnmaskedText);
            Assert.False(field.MaskCompleted);
            Assert.Same(focusedBackground, surface.Background);
            Assert.True(Part<AlderButton>(field, "PART_ClearButton").IsVisible);

            other.Focus();
            Pump(window);
            Assert.True(error.IsVisible);
            Assert.True(field.HasMaskError);
            Assert.DoesNotContain('_', field.Text!);
            Assert.False(form.TrySubmit());

            field.SelectAll();
            await window.Clipboard!.SetTextAsync("138 0013 8000");
            window.KeyPressQwerty(PhysicalKey.V, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.V, RawInputModifiers.Control);
            await Dispatcher.UIThread.InvokeAsync(() => { }, DispatcherPriority.Background);
            Assert.Equal("13800138000", field.UnmaskedText);
            Assert.True(field.MaskCompleted);
            field.CaretIndex = 4;
            field.SelectionStart = field.SelectionEnd = 4;
            window.KeyPressQwerty(PhysicalKey.Backspace, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Backspace, RawInputModifiers.None);
            Assert.Equal("1300138000", field.UnmaskedText);
            window.KeyPressQwerty(PhysicalKey.Z, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.Z, RawInputModifiers.Control);
            Assert.Equal("13800138000", field.UnmaskedText);
            Assert.True(form.TrySubmit());
            Assert.Equal(1, command.Executions);

            var clear = Part<AlderButton>(field, "PART_ClearButton");
            Click(window, clear);
            Assert.Equal(string.Empty, field.UnmaskedText);
            Assert.True(field.IsFocused);
            Assert.False(clear.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void EmptyMaskedFieldKeepsTheCaretAtItsFirstEditablePosition(bool dark)
    {
        var field = new AlderMaskedTextBox { Mask = "(000) 0000", Width = 240 };
        var window = Show(field, dark);
        try
        {
            var presenter = Part<TextPresenter>(field, "PART_TextPresenter");
            Click(window, field);
            Assert.True(field.IsFocused);
            Assert.Equal(1, field.CaretIndex);

            var start = presenter.TranslatePoint(new Point(3, presenter.Bounds.Height / 2), window)!.Value;
            var end = presenter.TranslatePoint(new Point(100, presenter.Bounds.Height / 2), window)!.Value;
            window.MouseDown(start, MouseButton.Left);
            window.MouseMove(end, RawInputModifiers.LeftMouseButton);
            window.MouseUp(end, MouseButton.Left);
            window.KeyPressQwerty(PhysicalKey.End, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.End, RawInputModifiers.None);
            Pump(window);
            Assert.Equal(1, field.CaretIndex);
            Assert.Equal(1, field.SelectionStart);
            Assert.Equal(1, field.SelectionEnd);
            Assert.Equal(1, presenter.CaretIndex);

            window.KeyTextInput("4");
            Assert.Equal("4", field.UnmaskedText);
            Assert.Equal(2, field.CaretIndex);

            Click(window, field);
            Assert.True(field.CaretIndex > 2);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void RefreshPullPreservesTheViewportAndOnlyRefreshesOnRelease(bool dark)
    {
        var content = new Border { Background = Brushes.Transparent, Height = 480 };
        var refresh = new AlderRefreshContainer { Content = content, Width = 260, Height = 170 };
        var window = Show(refresh, dark);
        try
        {
            var scroll = Part<AlderScrollViewer>(refresh, "PART_ScrollViewer");
            var indicator = Part<AlderRefreshIndicator>(refresh, "PART_Indicator");
            var pullSurface = Part<Panel>(refresh, "PART_PullSurface");
            var motion = Assert.IsType<TranslateTransform>(pullSurface.RenderTransform);
            Assert.Equal(0, motion.Y);
            Assert.False(indicator.IsVisible);
            var layout = content.Bounds;
            var origin = content.TranslatePoint(default, window)!.Value;
            int requests = 0;
            RefreshCompletionDeferral? deferred = null;
            refresh.RefreshRequested += (_, e) =>
            {
                requests++;
                deferred = e.GetDeferral();
            };

            var start = scroll.TranslatePoint(new Point(90, 24), window)!.Value;
            var below = start + new Vector(0, 23);
            var above = start + new Vector(0, 75);
            using (var finger = window.TouchBegin(start))
            {
                window.TouchMove(finger, below);
                Assert.True(indicator.IsVisible);
                Assert.Equal(0, indicator.Opacity);
                Assert.InRange(motion.Y, 10, 25);
                Assert.True(content.TranslatePoint(default, window)!.Value.Y > origin.Y);
                Assert.DoesNotContain(":armed", refresh.Classes);
                window.TouchMove(finger, start + new Vector(0, 54));
                Pump(window);
                Assert.InRange(indicator.Opacity, .01, .99);
                window.TouchEnd(finger, below);
            }
            Assert.Equal(0, requests);
            Assert.False(indicator.IsVisible);
            Assert.Equal(0, motion.Y);

            using (var finger = window.TouchBegin(start))
            {
                window.TouchMove(finger, above);
                Pump(window);
                Assert.Contains(":armed", refresh.Classes);
                var caption = Part<AlderTextBlock>(indicator, "Caption");
                var chevron = Part<AlderPathIcon>(indicator, "PullIcon");
                Assert.Equal("Release to refresh", caption.Text);
                Assert.Equal(Center(caption), Center(chevron), precision: 1);
                Assert.Equal(1, indicator.Opacity);
                Assert.Equal(0, requests);
                window.TouchEnd(finger, above);
            }
            Pump(window);
            Assert.True(refresh.IsRefreshing);
            Assert.Equal(40, motion.Y);
            var busyCaption = Part<AlderTextBlock>(indicator, "Caption");
            var spinner = Part<Alder.Avalonia.Controls.ButtonSpinner>(indicator, "BusyIndicator");
            Assert.Equal("Refreshing", busyCaption.Text);
            Assert.True(spinner.IsVisible);
            Assert.Equal(16, spinner.Bounds.Height);
            Assert.Equal(Center(busyCaption), Center(spinner), precision: 1);
            Assert.Equal(origin.Y + 20, Center(indicator), precision: 1);
            Assert.False(refresh.RequestRefresh());
            Assert.Equal(1, requests);
            Assert.Equal(layout, content.Bounds);
            Assert.Equal(default, scroll.Offset);
            Assert.False(indicator.IsHitTestVisible);
            deferred!.Complete();
            Assert.False(refresh.IsRefreshing);
            Assert.False(indicator.IsVisible);
            Assert.Equal(origin, content.TranslatePoint(default, window)!.Value);

            double Center(Control visual) => visual.TranslatePoint(new Point(0, visual.Bounds.Height / 2), window)!.Value.Y;
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void RefreshReusesTheExistingViewportAndCancelsStaleRequests()
    {
        var list = new AlderListBox { ItemsSource = Enumerable.Range(0, 70).ToArray() };
        var refresh = new AlderRefreshContainer { Content = list, Width = 240, Height = 140 };
        var window = Show(refresh, false);
        try
        {
            var scroll = Assert.Single(refresh.GetVisualDescendants().OfType<ScrollViewer>());
            scroll.Offset = new Vector(0, 60);
            Pump(window);
            Assert.True(scroll.Offset.Y > 0);

            var deferrals = new List<RefreshCompletionDeferral>();
            var tokens = new List<CancellationToken>();
            refresh.RefreshRequested += (_, e) =>
            {
                deferrals.Add(e.GetDeferral());
                tokens.Add(e.CancellationToken);
            };

            var start = scroll.TranslatePoint(new Point(80, 20), window)!.Value;
            using (var finger = window.TouchBegin(start))
            {
                window.TouchMove(finger, start + new Vector(0, 90));
                window.TouchEnd(finger, start + new Vector(0, 90));
            }
            Assert.Empty(deferrals);
            Assert.True(refresh.RequestRefresh());
            window.Content = null;
            Assert.True(tokens[0].IsCancellationRequested);
            Assert.False(refresh.IsRefreshing);
            window.Content = refresh;
            Pump(window);
            Assert.True(refresh.RequestRefresh());
            deferrals[0].Complete();
            Assert.True(refresh.IsRefreshing);
            deferrals[1].Complete();
            Assert.False(refresh.IsRefreshing);
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaFact]
    public void RefreshIgnoresNestedScrollGesturesAndCanRetryAfterFailure()
    {
        var nested = new AlderScrollViewer
        {
            Height = 90, Background = Brushes.Transparent,
            Content = new Border { Height = 240, Background = Brushes.Transparent }
        };
        var refresh = new AlderRefreshContainer
        {
            Width = 240, Height = 180,
            Content = new StackPanel { Children = { nested, new Border { Height = 240 } } }
        };
        var window = Show(refresh, false);
        try
        {
            var requests = 0;
            refresh.RefreshRequested += FailFirst;
            var start = nested.TranslatePoint(new Point(66, 10), window)!.Value;
            var above = start + new Vector(0, 70);
            using (var finger = window.TouchBegin(start))
            {
                window.TouchMove(finger, above);
                window.TouchEnd(finger, above);
            }

            Assert.Equal(0, requests);
            Assert.Throws<InvalidOperationException>(() => refresh.RequestRefresh());
            Assert.False(refresh.IsRefreshing);
            refresh.RefreshRequested -= FailFirst;
            Assert.True(refresh.RequestRefresh());
            Assert.False(refresh.IsRefreshing);

            void FailFirst(object? sender, AlderRefreshRequestedEventArgs e)
            {
                requests++;
                throw new InvalidOperationException("Refresh failed");
            }
        }
        finally
        {
            window.Close();
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void SplitButtonSeparatesToggleCommandMenuAndIconSizes(bool dark)
    {
        var command = new TestCommand();
        var flyout = new AlderMenuFlyout { Items = { new AlderMenuItem { Header = "Round" } } };
        var split = new AlderToggleSplitButton { Content = "Bullets", Icon = StreamGeometry.Parse("M 2,2 L 14,2 L 8,14 Z"), Flyout = flyout, Command = command };
        var source = new AlderToggleSplitButton();
        using var binding = split.Bind(AlderToggleSplitButton.IsCheckedProperty,
            new Binding(nameof(AlderToggleSplitButton.IsChecked)) { Source = source });
        var window = Show(new StackPanel
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Children = { split }
        }, dark);
        try
        {
            var primary = Part<AlderToggleButton>(split, "PART_PrimaryButton");
            var arrow = Part<AlderButton>(split, "PART_MenuButton");
            Assert.True(arrow.Focusable);
            Assert.True(primary.Focusable);
            Assert.True(primary.Focus());
            window.KeyPressQwerty(PhysicalKey.Space, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Space, RawInputModifiers.None);
            Assert.True(split.IsChecked);
            Assert.True(source.IsChecked);
            Assert.Equal(1, command.Executions);
            Assert.False(flyout.IsOpen);

            Assert.True(arrow.Focus());
            window.KeyPressQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
            Assert.True(flyout.IsOpen);
            Assert.True(split.IsChecked);
            Assert.Equal(1, command.Executions);
            window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            Assert.False(flyout.IsOpen);
            Assert.True(arrow.IsFocused);

            primary.Focus();
            window.KeyPressQwerty(PhysicalKey.ArrowDown, RawInputModifiers.Alt);
            Assert.True(flyout.IsOpen);
            flyout.Hide();
            Assert.True(split.IsChecked);
            Assert.Equal(1, command.Executions);
            foreach (var (size, iconSize, targetSize) in new[] { (AlderSize.Small, 12, 32), (AlderSize.Medium, 14, 36), (AlderSize.Large, 16, 40) })
            {
                split.Size = size;
                Pump(window);
                Assert.Equal(iconSize, Part<AlderIconPresenter>(primary, "LeadingIcon").Bounds.Width);
                Assert.Equal(iconSize, Part<AlderIconPresenter>(arrow, "LeadingIcon").Bounds.Width);
                Assert.Equal(targetSize, arrow.Bounds.Width);
            }
        }
        finally
        {
            window.Close();
        }
    }

    private static T Part<T>(Control owner, string name) where T : Control =>
        Assert.Single(owner.GetVisualDescendants().OfType<T>(), control => control.Name == name);

    private static void Click(Window window, Control control)
    {
        var point = control.TranslatePoint(new Point(control.Bounds.Width / 2, control.Bounds.Height / 2), window)!.Value;
        window.MouseMove(point);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Pump(window);
    }

    private static Window Show(Control content, bool dark)
    {
        var window = new AlderTestWindow { Width = 360, Height = 280, Content = content, RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light };
        AlderMotion.SetReduced(window, true);
        window.Show();
        Pump(window);
        return window;
    }

    private static void Pump(Window window)
    {
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    private sealed class TestCommand : ICommand
    {
        public int Executions { get; private set; }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => Executions++;
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
