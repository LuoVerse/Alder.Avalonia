using System.Collections.ObjectModel;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class CompactTabsInteractions
{
    [AvaloniaFact]
    public async Task ReorderKeepsTheCurrentPageAndKeyboardSkipsDisabledHeaders()
    {
        var items = new ObservableCollection<AlderTabItem>(
            new[] { "Overview", "Inventory", "Documents", "Archive" }.Select(title => new AlderTabItem
                { Header = title, Content = title, IsEnabled = title != "Archive", CanClose = title == "Inventory" }));
        var tabs = new AlderTabs { Variant = AlderTabsVariant.Compact, ItemsSource = items, SelectedIndex = 1,
            ReorderTabCommand = new Command(p => { var r = (AlderTabReorderRequest)p!; items.Move(r.OldIndex, r.NewIndex); }),
            CloseTabCommand = new Command(p => items.Remove((AlderTabItem)p!)) };
        var window = new AlderTestWindow { Width = 620, Height = 200, Content = tabs };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            var moving = items[0];
            var current = items[1];
            Assert.Equal(30, moving.Bounds.Height);
            var from = moving.TranslatePoint(new Rect(moving.Bounds.Size).Center, window)!.Value;
            var to = items[2].TranslatePoint(new Rect(items[2].Bounds.Size).Center, window)!.Value;

            Drag();
            window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Escape, RawInputModifiers.None);
            window.MouseUp(to, MouseButton.Left);
            Assert.Same(moving, items[0]);
            Drag();
            window.MouseUp(to, MouseButton.Left);
            Assert.Same(moving, items[2]);
            Assert.Same(current, tabs.SelectedItem);
            window.UpdateLayout();

            var strip = tabs.GetVisualDescendants().OfType<Panel>().Single(p => p.Name == "PART_TabStrip");
            Assert.False(current.Focus(NavigationMethod.Tab));
            strip.Focus(NavigationMethod.Tab);
            window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.Alt);
            window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.Alt);
            Assert.Same(current, items[1]);
            Assert.Same(current, tabs.SelectedItem);
            tabs.SelectedIndex = 2;
            strip.Focus(NavigationMethod.Tab);
            window.KeyPressQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.ArrowRight, RawInputModifiers.None);
            Assert.Same(items[0], tabs.SelectedItem);
            Assert.True(strip.IsFocused);
            current.Focus(NavigationMethod.Tab);
            window.KeyPressQwerty(PhysicalKey.Delete, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Delete, RawInputModifiers.None);
            Assert.DoesNotContain(current, items);
            await Task.Delay(180);

            void Drag()
            {
                window.MouseMove(from); window.MouseDown(from, MouseButton.Left);
                window.MouseMove(from + new Point(3, 0), RawInputModifiers.LeftMouseButton);
                Assert.DoesNotContain("alder-tab-dragging", moving.Classes);
                window.MouseMove(to, RawInputModifiers.LeftMouseButton);
                Assert.Contains("alder-tab-dragging", moving.Classes);
            }
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void SelectedHeaderSkipsFocusWhileTheKeyboardCanStillSwitchAndEnterThePage()
    {
        var before = new AlderButton { Content = "Before" };
        var tabs = new AlderTabs { Variant = AlderTabsVariant.Compact };
        foreach (string title in new[] { "Overview", "Stock", "Movement" })
            tabs.Items.Add(new AlderTabItem { Header = title, Content = new AlderButton { Content = title } });
        var window = new AlderTestWindow { Width = 850, Height = 220, Content = new StackPanel { Children = { before, tabs } } };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            var first = (AlderTabItem)tabs.Items[0]!;
            var second = (AlderTabItem)tabs.Items[1]!;
            var third = (AlderTabItem)tabs.Items[2]!;
            Assert.False(first.Focus(NavigationMethod.Tab));
            before.Focus();
            Press(PhysicalKey.Tab);
            Assert.True(second.IsFocused);
            Press(PhysicalKey.Enter);
            Assert.Same(second, tabs.SelectedItem);
            Assert.False(second.IsFocused);
            Press(PhysicalKey.ArrowRight);
            Assert.Same(third, tabs.SelectedItem);
            Assert.False(third.IsFocused);
            Press(PhysicalKey.ArrowLeft);
            Assert.Same(second, tabs.SelectedItem);
            Press(PhysicalKey.Tab);
            Assert.True(((AlderButton)second.Content!).IsFocused);
            Press(PhysicalKey.ArrowRight);
            Assert.Same(second, tabs.SelectedItem);
            var point = second.TranslatePoint(new Rect(second.Bounds.Size).Center, window)!.Value;
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Assert.False(second.IsFocused);
            Assert.True(third.Focus(NavigationMethod.Tab));
            tabs.SelectedItem = third;
            Assert.False(third.IsFocused);
        }
        finally { window.Close(); }

        void Press(PhysicalKey key)
        {
            window.KeyPressQwerty(key, RawInputModifiers.None);
            window.KeyReleaseQwerty(key, RawInputModifiers.None);
            window.UpdateLayout();
        }
    }

    [AvaloniaFact]
    public void OverflowArrowsReserveSpaceAndDisappearWhenAllHeadersFit()
    {
        var tabs = new AlderTabs { Variant = AlderTabsVariant.Compact };
        foreach (string title in new[] { "Material overview", "Inventory", "Stock movements", "Related documents", "Archive" })
            tabs.Items.Add(new AlderTabItem { Header = title, Content = title });
        var window = new AlderTestWindow { Width = 220, Height = 180, Content = tabs };
        window.Show();
        try
        {
            Pump();
            var next = tabs.GetVisualDescendants().OfType<AlderButton>().Single(b => b.Name == "PART_ScrollNext");
            var previous = tabs.GetVisualDescendants().OfType<AlderButton>().Single(b => b.Name == "PART_ScrollPrevious");
            Assert.True(next.IsEffectivelyVisible && next.IsEnabled);
            var viewport = tabs.GetVisualDescendants().OfType<AlderScrollViewer>().Single();
            Assert.False(previous.IsEnabled);
            var last = (TabItem)tabs.Items[^1]!;
            tabs.SelectedItem = last;
            Pump();
            Assert.False(next.IsEnabled);
            Assert.True(previous.IsEnabled);
            var end = last.TranslatePoint(new Point(last.Bounds.Width, 0), viewport)!.Value;
            Assert.InRange(end.X, 0, viewport.Bounds.Width + 1);
            window.Width = viewport.Extent.Width + 100;
            Pump();
            Assert.False(next.IsEffectivelyVisible);
            Assert.False(previous.IsEffectivelyVisible);
            Assert.Same(last, tabs.SelectedItem);
        }
        finally { window.Close(); }

        void Pump()
        {
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            global::Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
        }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task InterruptedSwitchEndsOnTheLastPageAndReleasesTheOtherPresenter(bool reduced)
    {
        var tabs = new AlderTabs { Variant = AlderTabsVariant.Compact, SelectedIndex = 0 };
        foreach (string label in new[] { "First", "Second", "Third" })
            tabs.Items.Add(new AlderTabItem { Header = label, Content = new TextBlock { Text = label } });
        var window = new AlderTestWindow { Content = tabs, Width = 250, Height = 180 };
        AlderMotion.SetReduced(window, reduced);
        window.Show();
        try
        {
            foreach (int index in new[] { 1, 0, 2, 1, 2 })
            {
                tabs.SelectedIndex = index;
                window.UpdateLayout();
                await Task.Delay(30);
            }
            await Task.Delay(280);
            var presenters = tabs.GetVisualDescendants().OfType<ContentPresenter>()
                .Where(p => p.Name is "PART_SelectedContentHost" or "PART_SelectedContentHost2").ToArray();
            var visible = Assert.Single(presenters, p => p.IsVisible);
            Assert.Equal("Third", Assert.IsType<TextBlock>(visible.Content).Text);
            Assert.True(visible.IsHitTestVisible);
            Assert.Equal(1, visible.Opacity);
            Assert.Null(Assert.Single(presenters, p => !p.IsVisible).Content);
        }
        finally { window.Close(); }
    }

    private sealed class Command(Action<object?> action) : ICommand
    {
        public bool CanExecute(object? p) => true;
        public void Execute(object? p) => action(p);
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
