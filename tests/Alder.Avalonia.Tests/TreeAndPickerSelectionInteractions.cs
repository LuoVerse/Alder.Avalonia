using System.Collections.ObjectModel;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public class TreeAndPickerSelectionInteractions
{
    private sealed record Node(string Id, string Caption, params Node[] Children);

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void PickerKeepsAHighlightWhileThePointerCrossesAnOptionGap(bool autocomplete)
    {
        AlderPicker picker = autocomplete ? new AlderAutocomplete() : new AlderSelect();
        picker.ItemsSource = new[] { "First", "Second" };
        var window = Show(picker);
        try
        {
            picker.IsDropDownOpen = true;
            Pump(window);
            var list = Assert.Single(window.GetVisualDescendants().OfType<PickerList>());
            var first = Assert.IsType<ListBoxItem>(list.ContainerFromIndex(0));
            var second = Assert.IsType<ListBoxItem>(list.ContainerFromIndex(1));
            var from = first.TranslatePoint(new Rect(first.Bounds.Size).Center, window)!.Value;
            var to = second.TranslatePoint(new Rect(second.Bounds.Size).Center, window)!.Value;

            for (int step = 0; step <= 64; step++)
            {
                window.MouseMove(from + (to - from) * (step / 64d));
                Assert.NotEqual(first.Classes.Contains("picker-hover"), second.Classes.Contains("picker-hover"));
            }
            Assert.Contains("picker-hover", second.Classes);

            window.MouseMove(new Point(2, 2));
            Assert.DoesNotContain("picker-hover", first.Classes);
            Assert.DoesNotContain("picker-hover", second.Classes);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void SelectUsesCurrentOptionsAndHeaderAfterPreparingOnHover()
    {
        var picker = new AlderSelect { ItemsSource = new[] { "Original" } };
        var window = Show(picker);
        try
        {
            var trigger = picker.GetVisualDescendants().OfType<Button>().Single(c => c.Name == "PART_Trigger");
            var point = trigger.TranslatePoint(new Rect(trigger.Bounds.Size).Center, window)!.Value;
            window.MouseMove(point);
            Pump(window);
            Assert.False(picker.IsDropDownOpen);

            var header = new AlderTextBlock { Text = "Available now" };
            picker.DropDownHeader = header;
            picker.ItemsSource = new[] { "Updated" };
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump(window);

            Assert.True(picker.IsDropDownOpen);
            Assert.Contains(header, window.GetVisualDescendants());
            Press(window, PhysicalKey.ArrowDown);
            Press(window, PhysicalKey.Enter);
            Assert.Equal("Updated", picker.SelectedItem);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void PreparedSelectReturnsToVirtualizedRowsWhenItsCollectionGrows()
    {
        var options = new ObservableCollection<string> { "First", "Second" };
        var picker = new AlderSelect { ItemsSource = options, MaxDropDownHeight = 120 };
        var window = Show(picker);
        try
        {
            var trigger = picker.GetVisualDescendants().OfType<Button>().Single(c => c.Name == "PART_Trigger");
            var point = trigger.TranslatePoint(new Rect(trigger.Bounds.Size).Center, window)!.Value;
            window.MouseMove(point);
            Pump(window);
            Assert.False(picker.IsDropDownOpen);
            Assert.Empty(window.GetVisualDescendants().OfType<ListBox>());

            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump(window);
            var list = Assert.Single(window.GetVisualDescendants().OfType<ListBox>());
            Assert.IsType<StackPanel>(list.ItemsPanelRoot);
            var firstRow = Assert.IsType<ListBoxItem>(list.ContainerFromIndex(0));
            Assert.True(picker.TryFindResource("AlderSelectTextRowTemplate", out var textTemplate));
            Assert.Same(textTemplate, firstRow.ContentTemplate);

            for (int i = 0; i < 40; i++) options.Add($"Option {i}");
            Pump(window);
            Assert.IsType<VirtualizingStackPanel>(list.ItemsPanelRoot);
            Press(window, PhysicalKey.End);
            Press(window, PhysicalKey.Enter);
            Assert.Equal("Option 39", picker.SelectedItem);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void CheckboxesCascadeIndependentlyOfRowSelectionAndSupportSpace()
    {
        var a = new Node("a", "A");
        var b = new Node("b", "B");
        var root = new Node("p", "Parent", a, b);
        var tree = new AlderTreeView
        {
            ItemsSource = new[] { root }, NodeKeySelector = item => ((Node)item).Id,
            ChildrenSelector = item => ((Node)item).Children, ShowCheckBoxes = true, SelectedItem = root
        };
        var window = Show(tree);
        try
        {
            var parent = Assert.IsType<AlderTreeViewItem>(tree.ContainerFromIndex(0));
            parent.IsExpanded = true;
            Pump(window);
            var child = Assert.IsType<AlderTreeViewItem>(parent.ContainerFromIndex(0));
            var box = child.GetVisualDescendants().OfType<AlderCheckBox>().First();
            var position = box.TranslatePoint(new Rect(box.Bounds.Size).Center, window)!.Value;
            window.MouseMove(position);
            window.MouseDown(position, MouseButton.Left);
            window.MouseUp(position, MouseButton.Left);
            Assert.Same(root, tree.SelectedItem);
            Assert.True(tree.GetCheckState(a));
            Assert.Null(tree.GetCheckState(root));
            Assert.True(parent.Focus());
            Press(window, PhysicalKey.Space);
            Assert.True(tree.GetCheckState(b));
            Assert.Equal(3, tree.CheckedKeys!.Count);
            tree.CheckedKeys = ["p"];
            tree.SetChecked(a, false);
            Assert.True(tree.GetCheckState(b));
            Assert.Null(tree.GetCheckState(root));
            tree.CascadeChecks = false;
            tree.SetChecked(root, true);
            Assert.False(tree.GetCheckState(a));
            Assert.True(tree.GetCheckState(root));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void LazyTreeCancelsStaleRequestsAndAllowsRetryWithoutPlaceholderNodes()
    {
        var requests = new List<(TaskCompletionSource<IReadOnlyList<object>> Result, CancellationToken Token)>();
        var tree = new AlderTreeView
        {
            ItemsSource = new[] { "Parent" }, ShowCheckBoxes = true, CheckedKeys = ["Parent"],
            CanLoadChildren = n => Equals(n, "Parent"),
            LoadChildrenAsync = (_, token) =>
            {
                var result = new TaskCompletionSource<IReadOnlyList<object>>();
                requests.Add((result, token));
                return result.Task;
            }
        };
        var window = Show(tree);
        try
        {
            var parent = Assert.IsType<AlderTreeViewItem>(tree.ContainerFromIndex(0));
            Assert.Empty(requests);
            parent.Focus();
            Press(window, PhysicalKey.ArrowRight);
            Assert.Single(requests);
            Assert.Contains(parent.GetVisualDescendants(), c => c is AlderSpinner);
            parent.IsExpanded = false;
            Assert.True(requests[0].Token.IsCancellationRequested);
            parent.IsExpanded = true;
            requests[0].Result.SetResult(["Obsolete"]);
            requests[1].Result.SetException(new InvalidOperationException("offline"));
            Pump(window);
            Assert.Empty(parent.ItemsView);
            var retry = Assert.Single(parent.GetVisualDescendants().OfType<AlderButton>(), b => AutomationProperties.GetHelpText(b) == "offline");
            retry.Focus();
            Press(window, PhysicalKey.Space);
            Assert.Equal(3, requests.Count);
            requests[2].Result.SetResult(["Child"]);
            Pump(window);
            Assert.Equal("Child", Assert.Single(parent.ItemsView));
            Assert.Contains("Child", tree.CheckedKeys!);
            parent.IsExpanded = false;
            parent.IsExpanded = true;
            Assert.Equal(3, requests.Count);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void SelectedTagsSurviveNewResultsAndCanBeRemovedWhileOffPage()
    {
        var a = new Node("a", "Alpha");
        var b = new Node("b", "Bravo");
        var picker = new AlderAutocomplete
        {
            SelectionMode = SelectionMode.Multiple, ShowSelectionTags = true, IsRequired = true,
            ItemKeySelector = n => ((Node)n).Id, TextSelector = n => ((Node)n!).Caption,
            ItemsSource = new[] { a }, SelectedKeys = ["a"], IsExternallyFiltered = true
        };
        var form = new AlderForm { Content = picker, SubmitCommand = new ActionCommand(() => { }) };
        var window = Show(form);
        try
        {
            picker.Text = "server-side code";
            picker.ItemsSource = new[] { b };
            Assert.Empty(picker.SelectedItems!);
            Assert.True(form.TrySubmit());
            Assert.Equal("Alpha", picker.SelectionText);
            picker.IsDropDownOpen = true;
            Pump(window);
            Press(window, PhysicalKey.ArrowDown);
            Press(window, PhysicalKey.Enter);
            Assert.Equal(new object[] { "a", "b" }, picker.SelectedKeys);
            picker.IsDropDownOpen = false;
            Pump(window);
            var remove = Assert.Single(picker.GetVisualDescendants().OfType<Button>(), btn => AutomationProperties.GetName(btn) == "Alpha");
            remove.Focus();
            Press(window, PhysicalKey.Space);
            Assert.Equal(new object[] { "b" }, picker.SelectedKeys);

            var sameKey = new Node("b", "Bravo updated");
            var results = new ObservableCollection<Node> { sameKey };
            picker.ItemsSource = results;
            Assert.Same(sameKey, picker.SelectedItem);
            Assert.Equal("Bravo updated", picker.SelectionText);
            results.Clear();
            Assert.Equal("Bravo updated", picker.SelectionText);
            results.Add(a);
            results.Add(sameKey);
            Pump(window);
            Assert.Same(sameKey, picker.SelectedItem);
            picker.SelectedKeys = [];
            Assert.False(form.TrySubmit());
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void AutocompleteRequestsMoreResultsNearTheEnd()
    {
        int calls = 0;
        var picker = new AlderAutocomplete
        {
            ItemsSource = Enumerable.Range(1, 80).ToArray(), MaxDropDownHeight = 160,
            LoadMoreCommand = new ActionCommand(() => calls++)
        };
        var window = Show(picker);
        try
        {
            picker.IsDropDownOpen = true;
            Pump(window);
            Assert.Equal(0, calls);
            var scroll = window.GetVisualDescendants().OfType<ScrollViewer>().Single(s => s.Name == "PART_PickerScroll");
            Assert.True(scroll.Extent.Height > scroll.Viewport.Height);
            picker.IsLoading = true;
            scroll.ScrollToEnd();
            Pump(window);
            Assert.Equal(0, calls);
            scroll.ScrollToHome();
            Pump(window);
            picker.IsLoading = false;
            scroll.ScrollToEnd();
            Pump(window);
            Assert.True(calls > 0);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void SelectCanEnablePopupSearchAndRetainsKeyboardNavigation()
    {
        var picker = new AlderSelect { ItemsSource = new[] { "Alpha", "Bravo", "Charlie" } };
        var window = Show(picker);
        try
        {
            picker.IsDropDownOpen = true;
            Pump(window);
            Assert.DoesNotContain(window.GetVisualDescendants(), c => c is AlderSearchField);
            picker.IsSearchEnabled = true;
            Pump(window);
            window.KeyTextInput("br");
            Pump(window);
            Assert.Equal("br", picker.Text);
            Press(window, PhysicalKey.ArrowDown);
            Press(window, PhysicalKey.Enter);
            Assert.Equal("Bravo", picker.SelectedItem);
            Assert.False(picker.IsDropDownOpen);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void RemovingALoadingBranchDiscardsItsLateCompletion()
    {
        var roots = new ObservableCollection<string> { "root" };
        var old = new TaskCompletionSource<IReadOnlyList<object>>();
        var token = CancellationToken.None;
        int calls = 0;
        var tree = new AlderTreeView
        {
            ItemsSource = roots, CanLoadChildren = n => Equals(n, "root"),
            LoadChildrenAsync = (_, cancel) =>
            {
                token = cancel;
                return ++calls == 1 ? old.Task : Task.FromResult<IReadOnlyList<object>>(["new"]);
            }
        };
        var window = Show(tree);
        try
        {
            Assert.IsType<AlderTreeViewItem>(tree.ContainerFromIndex(0)).IsExpanded = true;
            roots.Clear();
            Pump(window);
            Assert.True(token.IsCancellationRequested);
            roots.Add("root");
            Pump(window);
            var current = Assert.IsType<AlderTreeViewItem>(tree.ContainerFromIndex(0));
            current.IsExpanded = true;
            old.SetResult(["old"]);
            Pump(window);
            Assert.Equal("new", Assert.Single(current.ItemsView));
        }
        finally { window.Close(); }
    }

    private sealed class ActionCommand(Action run) : ICommand
    {
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter) => run();
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }

    private static Window Show(Control content)
    {
        var window = new AlderTestWindow { Content = content, Width = 480, Height = 480 };
        AlderMotion.SetReduced(window, true);
        window.Show();
        Pump(window);
        return window;
    }

    private static void Pump(Window window)
    {
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick(1);
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }

    private static void Press(Window window, PhysicalKey key)
    {
        window.KeyPressQwerty(key, RawInputModifiers.None);
        window.KeyReleaseQwerty(key, RawInputModifiers.None);
        Pump(window);
    }
}
