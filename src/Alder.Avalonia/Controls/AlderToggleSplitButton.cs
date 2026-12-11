using System.ComponentModel;
using System.Windows.Input;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

/// <summary>Joins an independent toggle and menu trigger in one button group.</summary>
public sealed class AlderToggleSplitButton : ContentControl
{
    /// <summary>Identifies the <see cref="Shape"/> property.</summary>
    public static readonly StyledProperty<ButtonShape> ShapeProperty = AlderButton.ShapeProperty.AddOwner<AlderToggleSplitButton>();

    /// <summary>The corner preset shared by both parts of the split button.</summary>
    public ButtonShape Shape { get => GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }

    /// <summary>Identifies the two-way primary checked state.</summary>
    public static readonly StyledProperty<bool> IsCheckedProperty =
        AvaloniaProperty.Register<AlderToggleSplitButton, bool>(nameof(IsChecked), defaultBindingMode: BindingMode.TwoWay);
    /// <summary>Identifies the command run by the primary button.</summary>
    public static readonly StyledProperty<ICommand?> CommandProperty = Button.CommandProperty.AddOwner<AlderToggleSplitButton>();
    /// <summary>Identifies the parameter passed to the primary command.</summary>
    public static readonly StyledProperty<object?> CommandParameterProperty = Button.CommandParameterProperty.AddOwner<AlderToggleSplitButton>();
    /// <summary>Identifies the flyout shown by the arrow button.</summary>
    public static readonly StyledProperty<FlyoutBase?> FlyoutProperty = Button.FlyoutProperty.AddOwner<AlderToggleSplitButton>();
    /// <summary>Identifies the shared button size.</summary>
    public static readonly StyledProperty<AlderSize> SizeProperty = AlderButton.SizeProperty.AddOwner<AlderToggleSplitButton>();
    /// <summary>Identifies the optional primary button icon.</summary>
    public static readonly StyledProperty<object?> IconProperty = AlderButton.IconProperty.AddOwner<AlderToggleSplitButton>();
    /// <summary>Identifies the accessible name of the menu trigger.</summary>
    public static readonly StyledProperty<string?> MenuButtonNameProperty =
        AvaloniaProperty.Register<AlderToggleSplitButton, string?>(nameof(MenuButtonName));

    private AlderToggleButton? primaryButton;
    private AlderButton? menuButton;

    /// <summary>Whether the primary button is checked. Binds two-way by default.</summary>
    public bool IsChecked { get => GetValue(IsCheckedProperty); set => SetValue(IsCheckedProperty, value); }
    /// <summary>The command invoked after the primary button toggles.</summary>
    public ICommand? Command { get => GetValue(CommandProperty); set => SetValue(CommandProperty, value); }
    /// <summary>The parameter passed to the primary command.</summary>
    public object? CommandParameter { get => GetValue(CommandParameterProperty); set => SetValue(CommandParameterProperty, value); }
    /// <summary>The menu shown by the arrow. Opening or closing it leaves the checked state unchanged.</summary>
    public FlyoutBase? Flyout { get => GetValue(FlyoutProperty); set => SetValue(FlyoutProperty, value); }
    /// <summary>The density applied to both parts.</summary>
    public AlderSize Size { get => GetValue(SizeProperty); set => SetValue(SizeProperty, value); }
    /// <summary>An optional geometry or icon control shown with the primary content.</summary>
    public object? Icon { get => GetValue(IconProperty); set => SetValue(IconProperty, value); }
    /// <summary>The accessible name of the arrow button.</summary>
    public string? MenuButtonName { get => GetValue(MenuButtonNameProperty); set => SetValue(MenuButtonNameProperty, value); }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (primaryButton is not null) primaryButton.IsCheckedChanged -= PrimaryCheckedChanged;
        base.OnApplyTemplate(e);
        primaryButton = e.NameScope.Find<AlderToggleButton>("PART_PrimaryButton");
        menuButton = e.NameScope.Find<AlderButton>("PART_MenuButton");
        if (primaryButton is not null) primaryButton.IsCheckedChanged += PrimaryCheckedChanged;
    }

    private void PrimaryCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (ReferenceEquals(e.Source, primaryButton) && primaryButton is { } button)
            SetCurrentValue(IsCheckedProperty, button.IsChecked == true);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.Handled || e.Key != Key.Down || menuButton is not { IsEffectivelyEnabled: true } button ||
            Flyout is not { } flyout || !(button.IsFocused || e.KeyModifiers.HasFlag(KeyModifiers.Alt))) return;

        if (!flyout.IsOpen)
        {
            button.Focus(NavigationMethod.Directional);
            if (button is AlderSplitMenuButton trigger) trigger.ShowMenu();
            else flyout.ShowAt(button);
        }
        e.Handled = true;
    }
}

internal sealed class AlderSplitMenuButton : AlderButton
{
    protected override Type StyleKeyOverride => typeof(AlderButton);

    internal void ShowMenu() => OpenFlyout();

    protected override void OpenFlyout()
    {
        if (TemplatedParent is not AlderToggleSplitButton split || Flyout is not PopupFlyoutBase flyout)
        {
            base.OpenFlyout();
            return;
        }

        // Keep the flyout owned by the arrow for keyboard focus and pressed states.
        // The positioning rectangle belongs to the complete split button.
        bool useDefaultPlacement = !flyout.IsSet(PopupFlyoutBase.PlacementProperty) &&
            flyout.CustomPopupPlacementCallback is null;
        bool useDefaultGap = useDefaultPlacement && !flyout.IsSet(PopupFlyoutBase.VerticalOffsetProperty) &&
            !flyout.IsSet(PopupFlyoutBase.HorizontalOffsetProperty);
        using var placement = useDefaultPlacement
            ? flyout.SetValue(PopupFlyoutBase.PlacementProperty,
                useDefaultGap ? PlacementMode.Custom : PlacementMode.BottomEdgeAlignedLeft, BindingPriority.Style)
            : null;
        using var callback = useDefaultGap
            ? flyout.SetValue(PopupFlyoutBase.CustomPopupPlacementCallbackProperty, PlaceMenu, BindingPriority.Style)
            : null;

        flyout.Opening += AnchorToSplitButton;
        try { base.OpenFlyout(); }
        finally { flyout.Opening -= AnchorToSplitButton; }

        void AnchorToSplitButton(object? sender, EventArgs e)
        {
            if (e is not CancelEventArgs { Cancel: true })
                flyout.Popup.SetCurrentValue(Popup.PlacementTargetProperty, split);
        }
    }

    private static void PlaceMenu(CustomPopupPlacement placement) =>
        AnchoredPopupPlacement.PlaceVertical(placement, PlacementMode.BottomEdgeAlignedLeft, 6);

    protected override void OnFlyoutClosed()
    {
        base.OnFlyoutClosed();
        if (IsEffectivelyEnabled && IsEffectivelyVisible && this.IsAttachedToVisualTree() &&
            TopLevel.GetTopLevel(this)?.FocusManager?.GetFocusedElement() is null)
            Focus();
    }
}
