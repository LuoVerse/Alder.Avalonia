using System.Runtime.InteropServices;
using System.Runtime.InteropServices.JavaScript;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

/// <summary>Selects the visual treatment of a text input.</summary>
public enum InputVariant
{
    /// <summary>Uses the primary treatment.</summary>
    Primary,
    /// <summary>Uses the secondary treatment.</summary>
    Secondary
}
/// <summary>Specifies the expected text and whether the input should mask it.</summary>
public enum InputType
{
    /// <summary>Accepts ordinary visible text.</summary>
    Text,
    /// <summary>Marks the value as an email address for input handling.</summary>
    Email,
    /// <summary>Masks the entered text.</summary>
    Password
}

/// <summary>Extends the native text box with Alder field styling and validation states.</summary>
public class AlderInput : TextBox
{
    /// <summary>Identifies the <see cref="Shape"/> property.</summary>
    public static readonly StyledProperty<ButtonShape> ShapeProperty = AlderButton.ShapeProperty.AddOwner<AlderInput>();

    /// <summary>The corner preset. Default uses the control theme.</summary>
    public ButtonShape Shape { get => GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }

    /// <summary>Identifies the <see cref="Variant"/> Avalonia property.</summary>
    public static readonly StyledProperty<InputVariant> VariantProperty =
        AvaloniaProperty.Register<AlderInput, InputVariant>(nameof(Variant));
    /// <summary>Identifies the <see cref="Type"/> Avalonia property.</summary>
    public static readonly StyledProperty<InputType> TypeProperty =
        AvaloniaProperty.Register<AlderInput, InputType>(nameof(Type));
    /// <summary>Identifies the <see cref="FullWidth"/> Avalonia property.</summary>
    public static readonly StyledProperty<bool> FullWidthProperty =
        AvaloniaProperty.Register<AlderInput, bool>(nameof(FullWidth));
    /// <summary>Identifies the <see cref="IsInvalid"/> Avalonia property.</summary>
    public static readonly StyledProperty<bool> IsInvalidProperty =
        AvaloniaProperty.Register<AlderInput, bool>(nameof(IsInvalid));
    /// <summary>Identifies the <see cref="IsRequired"/> Avalonia property.</summary>
    public static readonly StyledProperty<bool> IsRequiredProperty =
        AvaloniaProperty.Register<AlderInput, bool>(nameof(IsRequired));
    /// <summary>Identifies the <see cref="ShowClearButton"/> Avalonia property.</summary>
    public static readonly StyledProperty<bool> ShowClearButtonProperty =
        AvaloniaProperty.Register<AlderInput, bool>(nameof(ShowClearButton));
    /// <summary>Identifies the <see cref="ShowPasswordToggle"/> Avalonia property.</summary>
    public static readonly StyledProperty<bool> ShowPasswordToggleProperty =
        AvaloniaProperty.Register<AlderInput, bool>(nameof(ShowPasswordToggle));
    /// <summary>Identifies the <see cref="ShowCopyButton"/> Avalonia property.</summary>
    public static readonly StyledProperty<bool> ShowCopyButtonProperty =
        AvaloniaProperty.Register<AlderInput, bool>(nameof(ShowCopyButton));

    /// <summary>The visual treatment applied to the control.</summary>
    public InputVariant Variant { get => GetValue(VariantProperty); set => SetValue(VariantProperty, value); }
    /// <summary>The expected input kind and the corresponding password masking behavior.</summary>
    public InputType Type { get => GetValue(TypeProperty); set => SetValue(TypeProperty, value); }
    /// <summary>Whether the control stretches to fill the available width.</summary>
    public bool FullWidth { get => GetValue(FullWidthProperty); set => SetValue(FullWidthProperty, value); }
    /// <summary>Whether the control presents its invalid state.</summary>
    public bool IsInvalid { get => GetValue(IsInvalidProperty); set => SetValue(IsInvalidProperty, value); }
    /// <summary>Whether the field is presented as required.</summary>
    public bool IsRequired { get => GetValue(IsRequiredProperty); set => SetValue(IsRequiredProperty, value); }
    /// <summary>Shows a clear button when the editable input contains text.</summary>
    public bool ShowClearButton { get => GetValue(ShowClearButtonProperty); set => SetValue(ShowClearButtonProperty, value); }
    /// <summary>Shows a button that toggles <see cref="TextBox.RevealPassword"/> on password fields.</summary>
    public bool ShowPasswordToggle { get => GetValue(ShowPasswordToggleProperty); set => SetValue(ShowPasswordToggleProperty, value); }
    /// <summary>Shows a button that copies the current text of a non-password field to the clipboard.</summary>
    public bool ShowCopyButton { get => GetValue(ShowCopyButtonProperty); set => SetValue(ShowCopyButtonProperty, value); }

    private Button? clearButton;
    private Button? passwordToggle;
    private Button? copyButton;
    private Grid? fieldColumns;
    private IDisposable? copyFeedbackTimer;
    private int copyVersion;
    private bool IsPasswordField => Type == InputType.Password || PasswordChar != '\0';
    private bool HasCopyAction => ShowCopyButton && !IsPasswordField;

    static AlderInput() => AffectsMeasure<AlderInput>(FullWidthProperty);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (clearButton is not null) clearButton.Click -= OnClearClick;
        if (passwordToggle is not null) passwordToggle.Click -= OnPasswordClick;
        if (copyButton is not null) copyButton.Click -= OnCopyClick;
        ClearCopyFeedback();
        base.OnApplyTemplate(e);
        clearButton = e.NameScope.Find<Button>("PART_ClearButton");
        passwordToggle = e.NameScope.Find<Button>("PART_PasswordToggle");
        copyButton = e.NameScope.Find<Button>("PART_CopyButton");
        fieldColumns = e.NameScope.Find<Grid>("PART_FieldColumns");
        if (clearButton is not null) clearButton.Click += OnClearClick;
        if (passwordToggle is not null) passwordToggle.Click += OnPasswordClick;
        if (copyButton is not null) copyButton.Click += OnCopyClick;
        UpdateActions();
    }

    // Accessory buttons have their own focus and keyboard handling.
    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        if (e.Source == this) base.OnGotFocus(e);
    }

    /// <inheritdoc />
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        if (e.Source == this) base.OnLostFocus(e);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (IsFocused) base.OnKeyDown(e);
    }

    /// <inheritdoc />
    protected override void OnTextInput(TextInputEventArgs e)
    {
        if (IsFocused) base.OnTextInput(e);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var desired = base.MeasureOverride(availableSize);
        return FullWidth && double.IsFinite(availableSize.Width) ? desired.WithWidth(availableSize.Width) : desired;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == VariantProperty)
            PseudoClasses.Set(":secondary", Variant == InputVariant.Secondary);
        else if (change.Property == IsInvalidProperty || change.Property == FormValidation.RequiredCheckProperty)
            PseudoClasses.Set(":alder-invalid", IsInvalid || FormValidation.HasRequiredError(this));
        bool textOrActionChanged = change.Property == ShowPasswordToggleProperty || change.Property == ShowCopyButtonProperty ||
            change.Property == TypeProperty || change.Property == PasswordCharProperty || change.Property == TextProperty;
        if (textOrActionChanged)
            ClearCopyFeedback();
        if (textOrActionChanged || change.Property == IsReadOnlyProperty || change.Property == ShowClearButtonProperty ||
            change.Property == InnerRightContentProperty || change.Property == PaddingProperty)
            UpdateActions();
    }

    internal virtual bool UsesTemplateClearButton => true;
    private bool CanClear => UsesTemplateClearButton && ShowClearButton && !IsReadOnly && !string.IsNullOrEmpty(Text);

    private void OnClearClick(object? sender, RoutedEventArgs e)
    {
        if (!CanClear || !IsEffectivelyEnabled) return;
        Focus();
        SetCurrentValue(TextProperty, string.Empty);
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        ClearCopyFeedback();
        base.OnDetachedFromVisualTree(e);
    }

    private void UpdateActions()
    {
        bool clear = CanClear;
        bool reveal = ShowPasswordToggle && IsPasswordField;
        bool copy = HasCopyAction;
        if (!clear && clearButton?.IsFocused == true) Focus();
        PseudoClasses.Set(":clearable", clear);
        PseudoClasses.Set(":password-toggle", reveal);
        PseudoClasses.Set(":copy-action", copy);
        PseudoClasses.Set(":copy-ready", copy && !string.IsNullOrEmpty(Text));

        if (fieldColumns is not { } columns) return;
        if (InnerRightContent is null && (clear || reveal || copy))
        {
            var padding = Padding;
            columns.Margin = new Thickness(padding.Left, padding.Top, 3, padding.Bottom);
        }
        else
        {
            columns.ClearValue(MarginProperty);
        }
    }

    private void OnPasswordClick(object? sender, RoutedEventArgs e)
    {
        if (!ShowPasswordToggle || !IsPasswordField || !IsEffectivelyEnabled) return;
        Focus();
        SetCurrentValue(RevealPasswordProperty, !RevealPassword);
        e.Handled = true;
    }

    private async void OnCopyClick(object? sender, RoutedEventArgs e)
    {
        if (!HasCopyAction || !IsEffectivelyEnabled || Text is not { Length: > 0 } text) return;
        e.Handled = true;
        ClearCopyFeedback();
        int version = copyVersion;
        bool copied = false;
        try
        {
            if (TopLevel.GetTopLevel(this)?.Clipboard is { } clipboard)
            {
                await clipboard.SetTextAsync(text);
                copied = true;
            }
        }
        catch (Exception error) when (error is InvalidOperationException or ExternalException or NotSupportedException ||
                                      OperatingSystem.IsBrowser() && error is JSException)
        {
            // Clipboard availability can change between displaying the action and clicking it.
        }

        if (version != copyVersion || !this.IsAttachedToVisualTree()) return;
        PseudoClasses.Set(copied ? ":copied" : ":copy-unavailable", true);
        copyFeedbackTimer = DispatcherTimer.RunOnce(ClearCopyFeedback, TimeSpan.FromSeconds(2));
    }

    private void ClearCopyFeedback()
    {
        copyVersion++;
        copyFeedbackTimer?.Dispose();
        copyFeedbackTimer = null;
        PseudoClasses.Set(":copied", false);
        PseudoClasses.Set(":copy-unavailable", false);
    }
}
