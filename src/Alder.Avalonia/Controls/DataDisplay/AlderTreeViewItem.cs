using System.Collections;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

/// <summary>An explicitly declared or generated item in an <see cref="AlderTreeView"/>.</summary>
public sealed class AlderTreeViewItem : TreeViewItem
{
    private Control? subtree;
    private Grid? headerGrid;
    private StackPanel? actions;
    private AlderCheckBox? check;
    private Control? status;
    private AlderTreeView? tree;
    private object? node;
    private IEnumerable? suppliedSource;
    private CancellationTokenSource? request;
    private string? error;

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new AlderTreeViewItem();

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is AlderTreeViewItem child) child.SetNode(item);
    }

    internal void SetNode(object? item)
    {
        if (ReferenceEquals(node, item)) return;
        tree?.Remove(this, node);
        ResetLoad();
        node = item;
        if (item is not null) tree?.Attach(this, item);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        tree = this.FindAncestorOfType<AlderTreeView>();
        node ??= ItemsControl.ItemsControlFromItemContainer(this)?.ItemFromContainer(this) ?? this;
        tree?.Attach(this, node);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        tree?.Remove(this, node);
        tree = null;
        CancelRequest();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        subtree = e.NameScope.Find<Control>("Subtree");
        headerGrid = e.NameScope.Find<Grid>("PART_HeaderGrid");
        actions = null;
        check = null;
        status = null;
        Refresh();
        UpdateStatus();
    }

    internal void Refresh()
    {
        if (tree is null || node is null) return;
        var source = tree.SourceFor(node);
        if (source is not null && !ReferenceEquals(source, ItemsSource))
        {
            suppliedSource = source;
            SetCurrentValue(ItemsSourceProperty, source);
        }
        else if (source is null) ClearSuppliedSource();

        bool loadable = tree.CanLoad(node);
        PseudoClasses.Set(":loadable", loadable);
        if (tree.ShowCheckBoxes) EnsureActions();
        if (actions is not null)
        {
            if (tree.ShowCheckBoxes)
            {
                if (check is null)
                {
                    check = new AlderCheckBox { Focusable = false, MinWidth = 20, Padding = default, Margin = new Thickness(0, 0, 4, 0) };
                    check.Click += CheckClicked;
                    actions.Children.Insert(0, check);
                }
                check.IsChecked = tree.GetCheckState(node);
                var name = AutomationProperties.GetName(this);
                AutomationProperties.SetName(check, string.IsNullOrEmpty(name) ? Header?.ToString() ?? node.ToString() : name);
            }
            else if (check is not null)
            {
                actions.Children.Remove(check);
                check = null;
            }
        }
        if (IsExpanded && loadable && request is null && error is null) StartLoad();
    }

    private void CheckClicked(object? sender, RoutedEventArgs e)
    {
        if (tree is not null && node is not null) tree.SetChecked(node, tree.GetCheckState(node) != true);
        e.Handled = true;
    }

    internal void ResetLoad()
    {
        CancelRequest();
        error = null;
        ClearSuppliedSource();
        UpdateStatus();
    }

    private void ClearSuppliedSource()
    {
        if (suppliedSource is not null && ReferenceEquals(suppliedSource, ItemsSource)) SetCurrentValue(ItemsSourceProperty, null);
        suppliedSource = null;
    }

    private void CancelRequest()
    {
        var previous = request;
        request = null;
        previous?.Cancel();
    }

    private async void StartLoad()
    {
        if (tree is not { LoadChildrenAsync: { } loader } owner || node is not { } item || request is not null) return;
        using var pending = new CancellationTokenSource();
        request = pending;
        error = null;
        UpdateStatus();
        try
        {
            var children = await loader(item, pending.Token);
            if (ReferenceEquals(request, pending)) owner.AcceptChildren(item, children);
        }
        catch (Exception ex)
        {
            if (ReferenceEquals(request, pending)) error = ex.Message;
        }
        finally
        {
            if (ReferenceEquals(request, pending))
            {
                request = null;
                UpdateStatus();
            }
        }
    }

    private void EnsureActions()
    {
        if (actions is not null || headerGrid is null) return;
        actions = new StackPanel { Orientation = global::Avalonia.Layout.Orientation.Horizontal, VerticalAlignment = global::Avalonia.Layout.VerticalAlignment.Center };
        Grid.SetColumn(actions, 1);
        headerGrid.Children.Add(actions);
    }

    private void UpdateStatus()
    {
        if (request is not null || error is not null) EnsureActions();
        if (actions is null) return;
        if (status is not null) actions.Children.Remove(status);
        status = null;
        if (!IsExpanded) return;
        if (request is not null)
        {
            var spinner = new AlderSpinner { Width = 16, Height = 16, Size = SpinnerSize.Small };
            spinner[!AutomationProperties.NameProperty] = new DynamicResourceExtension("AlderText.Loading");
            status = spinner;
        }
        else if (error is not null)
        {
            var retry = new AlderButton { Size = AlderSize.Small, Variant = ButtonVariant.Ghost };
            retry[!ContentControl.ContentProperty] = new DynamicResourceExtension("AlderText.DropRetry");
            ToolTip.SetTip(retry, error);
            AutomationProperties.SetHelpText(retry, error);
            retry.Click += (_, e) => { e.Handled = true; Focus(NavigationMethod.Tab); StartLoad(); };
            status = retry;
        }
        if (status is not null) actions.Children.Add(status);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Source == this && e.Key == Key.Space && tree is { ShowCheckBoxes: true } && node is not null)
        {
            tree.SetChecked(node, tree.GetCheckState(node) != true);
            e.Handled = true;
        }
        else if (e.Source == this && e.Key == Key.Right && !IsExpanded && node is not null && tree?.CanLoad(node) == true)
        {
            SetCurrentValue(IsExpandedProperty, true);
            e.Handled = true;
        }
        else base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == IsExpandedProperty && !IsExpanded && subtree?.IsKeyboardFocusWithin == true) Focus(NavigationMethod.Tab);
        base.OnPropertyChanged(change);
        if (change.Property == IsExpandedProperty)
        {
            if (!IsExpanded) { CancelRequest(); error = null; }
            UpdateStatus();
            Refresh();
        }
    }
}
