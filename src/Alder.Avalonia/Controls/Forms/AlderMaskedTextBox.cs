using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Presenters;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Alder.Avalonia.Controls;

/// <summary>A fixed-format text editor with the native Avalonia mask and the Alder input theme.</summary>
public sealed class AlderMaskedTextBox : MaskedTextBox
{
    /// <summary>Identifies the <see cref="Shape"/> property.</summary>
    public static readonly StyledProperty<ButtonShape> ShapeProperty = AlderButton.ShapeProperty.AddOwner<AlderMaskedTextBox>();

    /// <summary>The corner preset. Default uses the control theme.</summary>
    public ButtonShape Shape { get => GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }

    /// <summary>Identifies whether an empty value is invalid when the form is submitted.</summary>
    public static readonly StyledProperty<bool> IsRequiredProperty = AlderInput.IsRequiredProperty.AddOwner<AlderMaskedTextBox>();
    /// <summary>Identifies an application-supplied invalid state.</summary>
    public static readonly StyledProperty<bool> IsInvalidProperty = AlderInput.IsInvalidProperty.AddOwner<AlderMaskedTextBox>();
    /// <summary>Identifies whether to show a clear button for editable input.</summary>
    public static readonly StyledProperty<bool> ShowClearButtonProperty = AlderInput.ShowClearButtonProperty.AddOwner<AlderMaskedTextBox>();
    /// <summary>Identifies the message for an empty required field.</summary>
    public static readonly StyledProperty<string> RequiredErrorMessageProperty =
        AlderTextField.RequiredErrorMessageProperty.AddOwner<AlderMaskedTextBox>();
    /// <summary>Identifies the message for a partially entered mask.</summary>
    public static readonly StyledProperty<string?> IncompleteErrorMessageProperty =
        AvaloniaProperty.Register<AlderMaskedTextBox, string?>(nameof(IncompleteErrorMessage));
    /// <summary>Identifies the value without mask literals or prompt characters.</summary>
    public static readonly DirectProperty<AlderMaskedTextBox, string?> UnmaskedTextProperty =
        AvaloniaProperty.RegisterDirect<AlderMaskedTextBox, string?>(nameof(UnmaskedText), field => field.UnmaskedText);
    /// <summary>Identifies whether the value fails required or mask validation.</summary>
    public static readonly DirectProperty<AlderMaskedTextBox, bool> HasMaskErrorProperty =
        AvaloniaProperty.RegisterDirect<AlderMaskedTextBox, bool>(nameof(HasMaskError), field => field.HasMaskError);
    /// <summary>Identifies the current required or incomplete-mask error message.</summary>
    public static readonly DirectProperty<AlderMaskedTextBox, string?> MaskErrorMessageProperty =
        AvaloniaProperty.RegisterDirect<AlderMaskedTextBox, string?>(nameof(MaskErrorMessage), field => field.MaskErrorMessage);

    private Button? clearButton;
    private Grid? fieldColumns;
    private TextPresenter? presenter;
    private string? unmaskedText;
    private string? maskErrorMessage;
    private bool hasMaskError;
    private bool validateEmpty;
    private bool leftEditor;
    private bool positioningEmptyCaret;
    private bool HasEnteredText => MaskProvider is { } provider ? provider.AssignedEditPositionCount > 0 : !string.IsNullOrEmpty(Text);
    private bool CanClear => ShowClearButton && !IsReadOnly && HasEnteredText;

    static AlderMaskedTextBox() => HidePromptOnLeaveProperty.OverrideDefaultValue<AlderMaskedTextBox>(true);

    /// <summary>Whether a value is required when validating the form.</summary>
    public bool IsRequired { get => GetValue(IsRequiredProperty); set => SetValue(IsRequiredProperty, value); }
    /// <summary>Whether to display an application-supplied invalid state.</summary>
    public bool IsInvalid { get => GetValue(IsInvalidProperty); set => SetValue(IsInvalidProperty, value); }
    /// <summary>Whether to offer a clear button when the editor contains input.</summary>
    public bool ShowClearButton { get => GetValue(ShowClearButtonProperty); set => SetValue(ShowClearButtonProperty, value); }
    /// <summary>Text shown when required validation finds an empty value.</summary>
    public string RequiredErrorMessage { get => GetValue(RequiredErrorMessageProperty); set => SetValue(RequiredErrorMessageProperty, value); }
    /// <summary>Text shown after leaving or validating an incomplete mask.</summary>
    public string? IncompleteErrorMessage { get => GetValue(IncompleteErrorMessageProperty); set => SetValue(IncompleteErrorMessageProperty, value); }
    /// <summary>The entered characters in mask order. Null when the text is password-protected.</summary>
    public string? UnmaskedText => unmaskedText;
    /// <summary>Whether the value fails required or mask validation.</summary>
    public bool HasMaskError => hasMaskError;
    /// <summary>The current required or incomplete-mask message.</summary>
    public string? MaskErrorMessage => maskErrorMessage;

    /// <summary>Validates the current value, including an empty value when required.</summary>
    public bool Validate()
    {
        validateEmpty = true;
        UpdateState();
        return !FormValidation.IsInvalid(this);
    }

    internal void ResetValidation()
    {
        validateEmpty = leftEditor = false;
        UpdateState();
    }

    /// <inheritdoc />
    protected override Type StyleKeyOverride => typeof(AlderMaskedTextBox);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (clearButton is not null) clearButton.Click -= ClearClicked;
        base.OnApplyTemplate(e);
        clearButton = e.NameScope.Find<Button>("PART_ClearButton");
        fieldColumns = e.NameScope.Find<Grid>("PART_FieldColumns");
        presenter = e.NameScope.Find<TextPresenter>("PART_TextPresenter");
        if (clearButton is not null) clearButton.Click += ClearClicked;
        UpdateState();
    }

    /// <inheritdoc />
    protected override string? CoerceText(string? text)
    {
        var coerced = base.CoerceText(text);
        if (IsFocused || !HidePromptOnLeave || MaskProvider is not { } provider) return coerced;
        return provider.AssignedEditPositionCount == 0
            ? string.Empty
            : provider.ToString(false, false, true, 0, provider.Length);
    }

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        if (e.Source != this) return;
        base.OnGotFocus(e);
        PositionEmptyCaret();
        UpdateState();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(FocusChangedEventArgs e)
    {
        if (e.Source != this) return;
        base.OnLostFocus(e);
        leftEditor = true;
        UpdateState();
    }

    /// <inheritdoc />
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        PositionEmptyCaret();
    }

    /// <inheritdoc />
    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);
        PositionEmptyCaret();
    }

    /// <inheritdoc />
    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        PositionEmptyCaret();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (MaskProvider is not { } provider)
        {
            base.OnKeyDown(e);
            return;
        }

        var paste = Application.Current?.PlatformSettings?.HotkeyConfiguration.Paste.Any(gesture => gesture.Matches(e)) == true;
        if (paste)
        {
            if (!IsReadOnly) Paste();
            e.Handled = true;
            return;
        }

        if (IsReadOnly && e.Key is Key.Back or Key.Delete or Key.Space)
        {
            e.Handled = true;
            return;
        }

        // The native mask erases at the caret. Skip fixed separators when there is no selection.
        if (SelectionStart == SelectionEnd && e.KeyModifiers == KeyModifiers.None)
        {
            if (e.Key == Key.Back && provider.FindEditPositionFrom(CaretIndex - 1, false) is >= 0 and var previous)
                SetCurrentValue(CaretIndexProperty, previous + 1);
            else if (e.Key == Key.Delete && provider.FindEditPositionFrom(CaretIndex, true) is >= 0 and var next)
                SetCurrentValue(CaretIndexProperty, next);
        }
        base.OnKeyDown(e);
        PositionEmptyCaret();
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == CaretIndexProperty || change.Property == SelectionStartProperty ||
            change.Property == SelectionEndProperty || change.Property == TextProperty || change.Property == MaskProperty)
            PositionEmptyCaret();

        if (change.Property == TextProperty || change.Property == MaskProperty || change.Property == PromptCharProperty ||
            change.Property == PasswordCharProperty || change.Property == MaskCompletedProperty || change.Property == CultureProperty ||
            change.Property == AsciiOnlyProperty || change.Property == IsReadOnlyProperty || change.Property == IsRequiredProperty ||
            change.Property == IsInvalidProperty || change.Property == ShowClearButtonProperty ||
            change.Property == IncompleteErrorMessageProperty || change.Property == RequiredErrorMessageProperty ||
            change.Property == InnerRightContentProperty || change.Property == PaddingProperty)
            UpdateState();
    }

    private void ClearClicked(object? sender, RoutedEventArgs e)
    {
        if (!CanClear || !IsEffectivelyEnabled) return;
        Focus();
        SetCurrentValue(TextProperty, string.Empty);
        if (MaskProvider is null)
            SetCurrentValue(CaretIndexProperty, 0);
        else
            PositionEmptyCaret();
        UpdateState();
        e.Handled = true;
    }

    private void PositionEmptyCaret()
    {
        if (!IsFocused || positioningEmptyCaret ||
            MaskProvider is not { AssignedEditPositionCount: 0 } provider ||
            provider.FindEditPositionFrom(0, true) is not (>= 0 and var first)) return;

        positioningEmptyCaret = true;
        try
        {
            SetCurrentValue(CaretIndexProperty, first);
            SetCurrentValue(SelectionStartProperty, first);
            SetCurrentValue(SelectionEndProperty, first);
            // Native hit testing also moves the presenter directly, even if the field value is already at the first slot.
            presenter?.SetCurrentValue(TextPresenter.CaretIndexProperty, first);
            presenter?.SetCurrentValue(TextPresenter.SelectionStartProperty, first);
            presenter?.SetCurrentValue(TextPresenter.SelectionEndProperty, first);
        }
        finally
        {
            positioningEmptyCaret = false;
        }
    }

    private void UpdateState()
    {
        var raw = PasswordChar != '\0' ? null : MaskProvider is { } provider
            ? provider.ToString(false, false, false, 0, provider.Length)
            : Text;
        SetAndRaise(UnmaskedTextProperty, ref unmaskedText, raw);

        var missing = !IsReadOnly && validateEmpty && IsRequired && !HasEnteredText;
        var incomplete = !IsReadOnly && (validateEmpty || leftEditor && !IsFocused) && HasEnteredText && MaskCompleted == false;
        var message = missing ? RequiredErrorMessage : incomplete ? IncompleteErrorMessage : null;
        SetAndRaise(MaskErrorMessageProperty, ref maskErrorMessage, message);
        SetAndRaise(HasMaskErrorProperty, ref hasMaskError, missing || incomplete);
        PseudoClasses.Set(":alder-invalid", IsInvalid || HasMaskError);
        PseudoClasses.Set(":clearable", CanClear);
        if (fieldColumns is not { } columns) return;
        if (CanClear && InnerRightContent is null)
            columns.Margin = new Thickness(Padding.Left, Padding.Top, 3, Padding.Bottom);
        else
            columns.ClearValue(MarginProperty);
    }
}
