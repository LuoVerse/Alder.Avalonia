using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

/// <summary>Selects the visual emphasis and intent of an Alder button.</summary>
public enum ButtonVariant
{
    /// <summary>Uses the highest-emphasis button treatment.</summary>
    Primary,
    /// <summary>Uses the supporting button treatment.</summary>
    Secondary,
    /// <summary>Uses the lower-emphasis button treatment.</summary>
    Tertiary,
    /// <summary>Draws a border around the button.</summary>
    Outline,
    /// <summary>Keeps the resting button surface visually unobtrusive.</summary>
    Ghost,
    /// <summary>Uses a high-emphasis destructive treatment.</summary>
    Danger,
    /// <summary>Uses a quieter destructive treatment.</summary>
    DangerSoft,
    /// <summary>Uses a tinted fill and colored ink from <see cref="AlderButton.Color"/>.</summary>
    Soft,
    /// <summary>Uses a solid fill and light ink from <see cref="AlderButton.Color"/>.</summary>
    Solid
}

/// <summary>Selects the semantic palette used by soft, solid, and icon-only ghost buttons.</summary>
public enum ButtonColor
{
    /// <summary>Uses a neutral gray palette.</summary>
    Neutral,
    /// <summary>Uses a green palette for positive actions.</summary>
    Success,
    /// <summary>Uses a blue palette for informational actions.</summary>
    Info,
    /// <summary>Uses an amber palette for cautionary actions.</summary>
    Warning,
    /// <summary>Uses a red palette for error-related actions.</summary>
    Error
}

/// <summary>Selects how the icon and content are arranged.</summary>
public enum ButtonLayout
{
    /// <summary>Places the icon to the left of the content within the button surface.</summary>
    Horizontal,
    /// <summary>Places the icon on a square tile above the content.</summary>
    Vertical
}

/// <summary>Selects the rounded shape of an Alder button or input surface.</summary>
public enum ButtonShape
{
    /// <summary>Uses the control theme. An AlderButton uses a capsule horizontally and 12 DIP vertically.</summary>
    Default,
    /// <summary>Uses a 24-DIP corner radius. An AlderButton in vertical layout uses a circular icon tile.</summary>
    Capsule,
    /// <summary>Uses a 12-DIP radius.</summary>
    Rounded,
    /// <summary>Uses a 6-DIP radius.</summary>
    SmallRadius
}
/// <summary>Provides the shared compact, standard, and spacious control sizes.</summary>
public enum AlderSize
{
    /// <summary>Uses the small size.</summary>
    Small,
    /// <summary>Uses the medium size.</summary>
    Medium,
    /// <summary>Uses the large size.</summary>
    Large
}

/// <summary>Extends the native button with Alder variants, optional icon content, and pending and ripple feedback.</summary>
public partial class AlderButton : Button
{
    internal static readonly StyledProperty<ButtonPalette?> PaletteProperty =
        AvaloniaProperty.Register<AlderButton, ButtonPalette?>(nameof(Palette));

    internal static readonly StyledProperty<IBrush?> VerticalLabelForegroundProperty =
        AvaloniaProperty.Register<AlderButton, IBrush?>(nameof(VerticalLabelForeground));

    internal ButtonPalette? Palette
    {
        get => GetValue(PaletteProperty);
        set => SetValue(PaletteProperty, value);
    }

    internal IBrush? VerticalLabelForeground
    {
        get => GetValue(VerticalLabelForegroundProperty);
        set => SetValue(VerticalLabelForegroundProperty, value);
    }

    /// <summary>Identifies the animated feedback settings.</summary>
    public static readonly StyledProperty<AlderPressableFeedback?> FeedbackProperty =
        AvaloniaProperty.Register<AlderButton, AlderPressableFeedback?>(nameof(Feedback));

    /// <summary>Optional motion settings for this control's press and hover feedback.</summary>
    public AlderPressableFeedback? Feedback { get => GetValue(FeedbackProperty); set => SetValue(FeedbackProperty, value); }

    /// <summary>The visual treatment applied to the control.</summary>
    [GeneratedStyledProperty(DefaultValue = ButtonVariant.Primary)]
    public partial ButtonVariant Variant { get; set; }
    /// <summary>The palette for Soft, Solid, and the foreground of icon-only Ghost. Defaults to Neutral.</summary>
    [GeneratedStyledProperty]
    public partial ButtonColor Color { get; set; }
    /// <summary>The icon and content layout. Defaults to Horizontal.</summary>
    [GeneratedStyledProperty]
    public partial ButtonLayout Layout { get; set; }
    /// <summary>The corner preset. Set <see cref="TemplatedControl.CornerRadius"/> directly to use a custom radius.</summary>
    [GeneratedStyledProperty]
    public partial ButtonShape Shape { get; set; }
    /// <summary>The size preset used for the control.</summary>
    [GeneratedStyledProperty(DefaultValue = AlderSize.Medium)]
    public partial AlderSize Size { get; set; }
    /// <summary>Whether the button shows pending feedback and suppresses another click.</summary>
    [GeneratedStyledProperty]
    public partial bool IsPending { get; set; }
    /// <summary>Whether the template uses the icon-only sizing and spacing.</summary>
    [GeneratedStyledProperty]
    public partial bool IsIconOnly { get; set; }
    /// <summary>Whether the control stretches to fill the available width.</summary>
    [GeneratedStyledProperty]
    public partial bool FullWidth { get; set; }
    /// <summary>An optional geometry or icon control displayed with the content.</summary>
    [GeneratedStyledProperty]
    public partial object? Icon { get; set; }
    /// <summary>Whether pointer and keyboard activation can start a ripple when reduced motion is off.</summary>
    [GeneratedStyledProperty]
    public partial bool IsRippleEnabled { get; set; }

    private Popup? menuPopup;

    internal void InvokeConfirmedClick() => OnClick();

    static AlderButton() => ShapeProperty.Changed.AddClassHandler<TemplatedControl>((control, change) =>
    {
        // AlderButton owns separate shape styles for its horizontal and vertical layouts.
        if (control is AlderButton) return;
        var shape = change.GetNewValue<ButtonShape>();
        var classes = (IPseudoClasses)control.Classes;
        classes.Set(":alder-shape-capsule", shape == ButtonShape.Capsule);
        classes.Set(":alder-shape-rounded", shape == ButtonShape.Rounded);
        classes.Set(":alder-shape-small-radius", shape == ButtonShape.SmallRadius);
    });

    /// <inheritdoc />
    protected override void OnPointerEntered(PointerEventArgs e)
    {
        base.OnPointerEntered(e);
        if (IsEffectivelyEnabled) PrepareFlyout();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (IsFocused) PrepareFlyout();
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) PrepareFlyout();
        base.OnPointerPressed(e);
    }

    internal virtual void PrepareFlyout()
    {
        if (Flyout is AlderMenuFlyout menu) menu.PreparePresenter(this);
        else if (Flyout is AlderPopover popover) popover.PreparePresenter(this);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == FlyoutProperty) ObserveMenuPopup(null);
        if (change.Property == IconProperty) PseudoClasses.Set(":has-icon", Icon is not null);
        if (change.Property == IsRippleEnabledProperty) AlderPressableFeedback.RefreshDefaultRipple(this);
        AlderPressableFeedback.OnOwnerPropertyChanged(this, change);
    }

    /// <inheritdoc />
    protected override void OpenFlyout()
    {
        using var rowActionInput = Flyout is MenuFlyout menu && menu is not AlderMenuFlyout
            ? AlderDataGrid.KeepRowActionPointerInput(this, menu)
            : null;
        base.OpenFlyout();
    }

    /// <inheritdoc />
    protected override void OnFlyoutOpened()
    {
        base.OnFlyoutOpened();
        ObserveMenuPopup((Flyout as AlderMenuFlyout)?.Popup);
    }

    /// <inheritdoc />
    protected override void OnFlyoutClosed()
    {
        base.OnFlyoutClosed();
        ObserveMenuPopup(null);
    }

    private void ObserveMenuPopup(Popup? popup)
    {
        menuPopup?.PropertyChanged -= MenuPopupChanged;
        menuPopup = popup;
        menuPopup?.PropertyChanged += MenuPopupChanged;
        PseudoClasses.Set(":flyout-dismissing", popup is { IsHitTestVisible: false });
    }

    private void MenuPopupChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        // Input is disabled when the exit motion starts, before the native Closed event.
        if (change.Property == IsHitTestVisibleProperty && !change.GetNewValue<bool>())
            PseudoClasses.Set(":flyout-dismissing", true);
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ObserveMenuPopup(null);
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnClick()
    {
        if (!IsPending) base.OnClick();
    }
}

internal sealed class ButtonPalette
{
    public IBrush? Soft { get; set; }
    public IBrush? SoftHover { get; set; }
    public IBrush? SoftPressed { get; set; }
    public IBrush? SoftInk { get; set; }
    public IBrush? Solid { get; set; }
    public IBrush? SolidHover { get; set; }
    public IBrush? SolidPressed { get; set; }
}
