using System.Collections;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.LogicalTree;
using Avalonia.Threading;

namespace Alder.Avalonia.Controls;

/// <summary>Displays hierarchical data with independent selection, optional checkboxes and on-demand children.</summary>
public sealed partial class AlderTreeView : TreeView
{
    /// <summary>Displays checkboxes alongside node headers.</summary>
    [GeneratedStyledProperty] public partial bool ShowCheckBoxes { get; set; }
    /// <summary>Propagates checks to descendants and displays partially checked ancestors.</summary>
    [GeneratedStyledProperty(DefaultValue = true)] public partial bool CascadeChecks { get; set; }
    /// <summary>Returns a stable, unique identity for a data item. Defaults to the item itself.</summary>
    [GeneratedStyledProperty] public partial Func<object, object>? NodeKeySelector { get; set; }
    /// <summary>Supplies known children for data-bound nodes, including collapsed branches.</summary>
    [GeneratedStyledProperty] public partial Func<object, IEnumerable?>? ChildrenSelector { get; set; }
    /// <summary>Identifies branches that can be expanded before their children are available.</summary>
    [GeneratedStyledProperty] public partial Func<object, bool>? CanLoadChildren { get; set; }
    /// <summary>Returns children on expansion. Collapsing or removing the container cancels its outstanding request.</summary>
    [GeneratedStyledProperty] public partial Func<object, CancellationToken, Task<IReadOnlyList<object>>>? LoadChildrenAsync { get; set; }
    /// <summary>Identifies the two-way checked key collection.</summary>
    public static readonly StyledProperty<IReadOnlyCollection<object>?> CheckedKeysProperty =
        AvaloniaProperty.Register<AlderTreeView, IReadOnlyCollection<object>?>(nameof(CheckedKeys), defaultBindingMode: BindingMode.TwoWay);
    /// <summary>Gets or replaces the checked keys independently of SelectedItem.</summary>
    public IReadOnlyCollection<object>? CheckedKeys { get => GetValue(CheckedKeysProperty); set => SetValue(CheckedKeysProperty, value); }

    private readonly Dictionary<object, AlderTreeViewItem> containers = [];
    private bool hierarchyUpdateQueued;
    private readonly HashSet<INotifyCollectionChanged> observedChildren = [];
    private readonly record struct NodeState(object Node, object? ParentKey, bool? Checked);
    private readonly Dictionary<object, NodeState> states = [];
    private HashSet<object> checkedSet = [];
    private readonly Dictionary<object, IReadOnlyList<object>> loaded = [];
    private bool refreshing;
    private bool refreshPending;

    /// <summary>Initializes the native tree item generator.</summary>
    public AlderTreeView() => ItemsView.CollectionChanged += (_, _) =>
    {
        if (ShowCheckBoxes || CheckedKeys is not null || loaded.Count > 0) RefreshChecks();
    };

    /// <summary>Returns true, false or an indeterminate state for a node.</summary>
    public bool? GetCheckState(object node)
    {
        var key = Key(node);
        return CascadeChecks && states.TryGetValue(key, out var state) ? state.Checked : checkedSet.Contains(key);
    }

    /// <summary>Checks or unchecks a node and publishes the resulting keys.</summary>
    public void SetChecked(object node, bool value)
    {
        var next = new HashSet<object>(checkedSet);
        if (CascadeChecks)
        {
            var key = Key(node);
            if (!states.ContainsKey(key))
                foreach (var root in ItemsView.OfType<object>()) ComputeState(root, null, false);
            // Materialize inherited checks before clearing a descendant so its siblings stay checked.
            foreach (var pair in states)
                if (pair.Value.Checked == true) next.Add(pair.Key);
            SetBranch(node, value, next, []);
            while (states.TryGetValue(key, out var state) && state.ParentKey is { } parent && states.TryGetValue(parent, out var ancestor))
            {
                key = parent;
                if (Children(ancestor.Node).OfType<object>().All(child => next.Contains(Key(child)))) next.Add(parent);
                else next.Remove(parent);
            }
        }
        else if (value) next.Add(Key(node));
        else next.Remove(Key(node));
        SetCurrentValue(CheckedKeysProperty, next.ToArray());
    }

    private object Key(object node) => NodeKeySelector?.Invoke(node) ?? node;
    internal IEnumerable Children(object node) => SourceFor(node) ??
        (IEnumerable?)((node as TreeViewItem) ?? containers.GetValueOrDefault(node))?.ItemsView ?? Array.Empty<object>();
    internal bool CanLoad(object node) => LoadChildrenAsync is not null && !loaded.ContainsKey(Key(node)) &&
        CanLoadChildren?.Invoke(node) == true;
    internal IEnumerable? SourceFor(object node) => loaded.TryGetValue(Key(node), out var children) ? children :
        ChildrenSelector?.Invoke(node);

    private void SetBranch(object node, bool value, HashSet<object> keys, HashSet<object> visited)
    {
        var key = Key(node);
        if (!visited.Add(key)) return;
        if (value) keys.Add(key);
        else keys.Remove(key);
        foreach (object child in Children(node)) SetBranch(child, value, keys, visited);
    }

    internal void AcceptChildren(object node, IReadOnlyList<object> children)
    {
        loaded[Key(node)] = children;
        if (CascadeChecks && checkedSet.Contains(Key(node))) SetChecked(node, true);
        else RefreshChecks();
    }

    private void RefreshChecks()
    {
        if (refreshing) { refreshPending = true; return; }
        refreshing = true;
        try
        {
            do
            {
                refreshPending = false;
                StopObserving();
                states.Clear();
                if ((ShowCheckBoxes || CheckedKeys is not null) && CascadeChecks || loaded.Count > 0)
                {
                    foreach (var root in ItemsView.OfType<object>()) ComputeState(root, null, false);
                    foreach (var key in loaded.Keys.Where(key => !states.ContainsKey(key)).ToArray()) loaded.Remove(key);
                }
                foreach (var item in containers.Values.ToArray()) item.Refresh();
            } while (refreshPending);
        }
        finally { refreshing = false; }
    }

    private bool? ComputeState(object node, object? parentKey, bool inherited)
    {
        var key = Key(node);
        if (!states.TryAdd(key, new(node, parentKey, false))) return states[key].Checked;
        var children = Children(node);
        if (children is INotifyCollectionChanged observable && ((ILogical)this).IsAttachedToLogicalTree && observedChildren.Add(observable))
            observable.CollectionChanged += OnChildrenChanged;
        bool selected = inherited || checkedSet.Contains(key);
        bool any = false, all = true, some = false;
        foreach (object child in children)
        {
            var state = ComputeState(child, key, selected);
            any = true;
            some |= state != false;
            all &= state == true;
        }
        bool? result = selected || any && all ? true : some ? null : false;
        states[key] = new(node, parentKey, result);
        return result;
    }

    private void OnChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e) => RefreshChecks();
    private void StopObserving()
    {
        foreach (var source in observedChildren) source.CollectionChanged -= OnChildrenChanged;
        observedChildren.Clear();
    }

    internal void Attach(AlderTreeViewItem item, object model)
    {
        containers[model] = item;
        item.Refresh();
        // A native TreeDataTemplate may supply its child collection only after realization.
        if (!ShowCheckBoxes || !CascadeChecks || ChildrenSelector is not null || hierarchyUpdateQueued) return;
        hierarchyUpdateQueued = true;
        Dispatcher.UIThread.Post(() =>
        {
            hierarchyUpdateQueued = false;
            if (((ILogical)this).IsAttachedToLogicalTree) RefreshChecks();
        }, DispatcherPriority.Loaded);
    }

    internal void Remove(AlderTreeViewItem item, object? model)
    {
        if (model is not null && ReferenceEquals(containers.GetValueOrDefault(model), item)) containers.Remove(model);
    }

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new AlderTreeViewItem();

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is AlderTreeViewItem child) child.SetNode(item);
    }

    /// <inheritdoc />
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        RefreshChecks();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        StopObserving();
        base.OnDetachedFromLogicalTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CheckedKeysProperty) checkedSet = CheckedKeys?.ToHashSet() ?? [];
        if (change.Property == LoadChildrenAsyncProperty || change.Property == CanLoadChildrenProperty || change.Property == NodeKeySelectorProperty)
        {
            loaded.Clear();
            foreach (var item in containers.Values.ToArray()) item.ResetLoad();
        }
        if (change.Property == CheckedKeysProperty || change.Property == NodeKeySelectorProperty ||
            change.Property == CascadeChecksProperty || change.Property == ShowCheckBoxesProperty ||
            change.Property == ChildrenSelectorProperty || change.Property == CanLoadChildrenProperty || change.Property == LoadChildrenAsyncProperty)
            RefreshChecks();
    }
}
