using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderSidebarItem
{
    private AlderMenuFlyout? railMenu;

    private bool ShowRailSubmenu(bool toggle)
    {
        if (railMenu is { IsOpen: true } open)
        {
            if (toggle) open.Hide();
            return true;
        }

        if (!this.IsAttachedToVisualTree() || this.FindAncestorOfType<AlderSidebarMenu>() is not { } menu) return false;
        var placement = GetRailPlacement();
        var side = placement == AppLayoutSidebarPlacement.Start ? PlacementMode.RightEdgeAlignedTop : PlacementMode.LeftEdgeAlignedTop;
        var flyout = new AlderMenuFlyout { Placement = side, HorizontalOffset = placement == AppLayoutSidebarPlacement.Start ? 8 : -8 };
        if (this.TryFindResource("AlderSidebarFlyoutTheme", out var theme)) flyout.FlyoutPresenterTheme = theme as ControlTheme;
        foreach (var child in ItemsView.OfType<object>())
            if (CreateRailEntry(menu, child, []) is { } entry) flyout.Items.Add(entry);
        if (flyout.Items.Count == 0) return false;

        flyout.Closed += (_, _) =>
        {
            if (railMenu != flyout) return;
            railMenu = null;
            PseudoClasses.Set(":rail-menu-open", false);
        };
        railMenu = flyout;
        flyout.ShowAt(this);
        if (!flyout.IsOpen) railMenu = null;
        PseudoClasses.Set(":rail-menu-open", flyout.IsOpen);
        return flyout.IsOpen;
    }

    private AppLayoutSidebarPlacement GetRailPlacement() => this.FindAncestorOfType<AlderAppLayout>()?.SidebarPlacement ??
        this.FindAncestorOfType<AlderSidebar>()?.Placement ?? AppLayoutSidebarPlacement.Start;

    private AlderMenuItem? CreateRailEntry(AlderSidebarMenu menu, object item, object[] ancestors)
    {
        if (ancestors.Any(parent => ReferenceEquals(parent, item))) return null;
        var source = item as AlderSidebarItem ?? menu.TreeContainerFromItem(item) as AlderSidebarItem;
        if (source is { IsVisible: false }) return null;

        object? header = source?.Header ?? item;
        var template = source?.HeaderTemplate ?? (source is null ? this.FindDataTemplate(item, menu.ItemTemplate) : null);
        if (header is Control control)
        {
            header = AutomationProperties.GetName(control) ?? (control as TextBlock)?.Text ??
                control.GetVisualDescendants().OfType<TextBlock>().FirstOrDefault()?.Text ?? source?.RailToolTip ?? item.ToString();
            template = null;
        }

        var entry = new AlderMenuItem { Header = header, HeaderTemplate = template };
        if (this.TryFindResource("AlderSidebarFlyoutItemTheme", out var theme)) entry.Theme = theme as ControlTheme;
        if (source is not null)
        {
            entry.IsEnabled = source.IsEnabled;
            entry.Icon = source.Icon switch
            {
                Control visual when visual.IsAttachedToVisualTree() => new Border
                {
                    Width = 16, Height = 16, Background = new VisualBrush(visual)
                },
                Control => null,
                { } icon => new AlderIconPresenter { Content = icon, Width = 16, Height = 16 },
                _ => null
            };
        }

        object[] path = [.. ancestors, item];
        var children = menu.ReadChildren(item);
        if (children.Length > 0)
        {
            foreach (var child in children)
                if (CreateRailEntry(menu, child, path) is { } subitem) entry.Items.Add(subitem);
            return entry.Items.Count > 0 ? entry : null;
        }

        if (source?.Command?.CanExecute(source.CommandParameter) == false) entry.IsEnabled = false;
        if (Equals(menu.SelectedItem, item)) entry.Classes.Add("sidebar-current");
        entry.AddHandler(MenuItem.ClickEvent, (_, e) =>
        {
            if (e.Source == entry) menu.InvokeFromRail(this, path);
        }, handledEventsToo: true);
        return entry;
    }

    private void CloseRailSubmenu() => railMenu?.Hide();
}
