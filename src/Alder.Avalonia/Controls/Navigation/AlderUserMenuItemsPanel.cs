using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;

namespace Alder.Avalonia.Controls;

/// <summary>Keeps the built-in account actions in view while custom entries scroll.</summary>
internal sealed class AlderUserMenuItemsPanel : StackPanel
{
    internal static readonly AttachedProperty<bool> IsFooterProperty =
        AvaloniaProperty.RegisterAttached<AlderUserMenuItemsPanel, Control, bool>("IsFooter");

    private readonly StackPanel actions = new() { Spacing = 2 };
    private StackPanel? footer;

    public AlderUserMenuItemsPanel()
    {
        LogicalChildren.Add(actions);
        VisualChildren.Add(actions);
    }

    protected override void ChildrenChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        // ItemsPresenter owns the containers and StackPanel uses Children for arrow navigation.
        // Route those same containers to their visual hosts so commands and selection stay native.
        if (e.OldItems is { } removed)
        {
            foreach (Control row in removed)
                (row.GetValue(IsFooterProperty) && footer is not null ? footer : actions).Children.Remove(row);
        }
        if (e.NewItems is { } added)
        {
            int index = e.NewStartingIndex;
            foreach (Control row in added)
            {
                if (row.GetValue(IsFooterProperty) && FindFooter() is { } host)
                    host.Children.Insert(index - actions.Children.Count, row);
                else
                    actions.Children.Insert(index, row);
                ++index;
            }
        }
        if (footer is not null)
            footer.Margin = actions.Children.Count > 0 && footer.Children.Count > 0
                ? new Thickness(0, footer.Spacing, 0, 0) : default;
    }

    private StackPanel? FindFooter() => footer ??= (TemplatedParent as TemplatedControl)?
        .GetTemplateDescendants().OfType<StackPanel>().FirstOrDefault(panel => panel.Name == "PART_AccountFooter");

    protected override Size MeasureOverride(Size availableSize)
    {
        actions.Measure(availableSize);
        return actions.DesiredSize;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        actions.Arrange(new Rect(finalSize));
        return finalSize;
    }
}
