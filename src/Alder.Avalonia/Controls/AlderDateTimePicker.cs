using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;

namespace Alder.Avalonia.Controls;

/// <summary>Edits a date and time together using Alder's date and time pickers.</summary>
[TemplatePart("PART_DatePicker", typeof(AlderDatePicker), IsRequired = true)]
[TemplatePart("PART_TimePicker", typeof(AlderTimePicker), IsRequired = true)]
public sealed class AlderDateTimePicker : TemplatedControl
{
    /// <summary>Identifies the <see cref="Shape"/> property.</summary>
    public static readonly StyledProperty<ButtonShape> ShapeProperty = AlderButton.ShapeProperty.AddOwner<AlderDateTimePicker>();

    /// <summary>The corner preset shared by the date and time fields.</summary>
    public ButtonShape Shape { get => GetValue(ShapeProperty); set => SetValue(ShapeProperty, value); }

    /// <summary>Identifies the <see cref="Value"/> Avalonia property.</summary>
    public static readonly StyledProperty<DateTime?> ValueProperty =
        AvaloniaProperty.Register<AlderDateTimePicker, DateTime?>(nameof(Value),
            defaultBindingMode: BindingMode.TwoWay, enableDataValidation: true);

    /// <summary>Identifies the <see cref="Culture"/> Avalonia property.</summary>
    public static readonly StyledProperty<CultureInfo?> CultureProperty =
        AlderTemporalInput.CultureProperty.AddOwner<AlderDateTimePicker>();

    /// <summary>Identifies the <see cref="IsReadOnly"/> Avalonia property.</summary>
    public static readonly StyledProperty<bool> IsReadOnlyProperty =
        AlderTemporalInput.IsReadOnlyProperty.AddOwner<AlderDateTimePicker>();

    /// <summary>Identifies the <see cref="HasInvalidInput"/> Avalonia property.</summary>
    public static readonly DirectProperty<AlderDateTimePicker, bool> HasInvalidInputProperty =
        AvaloniaProperty.RegisterDirect<AlderDateTimePicker, bool>(nameof(HasInvalidInput), picker => picker.HasInvalidInput);

    private AlderDatePicker? datePicker;
    private AlderTimePicker? timePicker;
    private DateOnly? date;
    private TimeOnly? time;
    private DateTimeKind kind;
    private bool updatingParts;
    private bool hasInvalidInput;

    static AlderDateTimePicker()
    {
        FocusableProperty.OverrideDefaultValue<AlderDateTimePicker>(true);
        IsTabStopProperty.OverrideDefaultValue<AlderDateTimePicker>(false);
    }

    /// <summary>The combined committed value. Both a date and a time are needed to produce a value.</summary>
    public DateTime? Value { get => GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    /// <summary>The culture used by both pickers to format and interpret input.</summary>
    public CultureInfo? Culture { get => GetValue(CultureProperty); set => SetValue(CultureProperty, value); }

    /// <summary>Whether both pickers are protected from user edits.</summary>
    public bool IsReadOnly { get => GetValue(IsReadOnlyProperty); set => SetValue(IsReadOnlyProperty, value); }

    /// <summary>Whether either picker contains an incomplete or invalid edit.</summary>
    public bool HasInvalidInput => hasInvalidInput;

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (datePicker is not null) datePicker.PropertyChanged -= OnPartChanged;
        if (timePicker is not null) timePicker.PropertyChanged -= OnPartChanged;
        base.OnApplyTemplate(e);

        datePicker = e.NameScope.Find<AlderDatePicker>("PART_DatePicker");
        timePicker = e.NameScope.Find<AlderTimePicker>("PART_TimePicker");
        if (datePicker is not null) datePicker.PropertyChanged += OnPartChanged;
        if (timePicker is not null) timePicker.PropertyChanged += OnPartChanged;
        UpdateParts();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        base.OnGotFocus(e);
        if (e.Source == this) datePicker?.Focus(e.NavigationMethod);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != ValueProperty || Value == CombineParts()) return;

        var value = Value;
        date = value is { } dateTime ? DateOnly.FromDateTime(dateTime) : null;
        time = value is { } timeOfDay ? TimeOnly.FromDateTime(timeOfDay) : null;
        kind = value?.Kind ?? DateTimeKind.Unspecified;
        UpdateParts();
    }

    /// <inheritdoc />
    protected override void UpdateDataValidation(AvaloniaProperty property, BindingValueType state, Exception? error)
    {
        base.UpdateDataValidation(property, state, error);
        if (property == ValueProperty) DataValidationErrors.SetError(this, error);
    }

    private DateTime? CombineParts() =>
        date is { } day && time is { } timeOfDay ? day.ToDateTime(timeOfDay, kind) : null;

    private void UpdateParts()
    {
        updatingParts = true;
        try
        {
            datePicker?.SetCurrentValue(AlderDateField.ValueProperty, date);
            timePicker?.SetCurrentValue(AlderTimeField.ValueProperty, time);
            datePicker?.ResetPendingInput();
            timePicker?.ResetPendingInput();
        }
        finally { updatingParts = false; }
        UpdateInputState();
    }

    private void OnPartChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (updatingParts) return;
        if (change.Property == AlderDateField.ValueProperty || change.Property == AlderTimeField.ValueProperty)
        {
            date = datePicker?.Value;
            time = timePicker?.Value;
            SetCurrentValue(ValueProperty, CombineParts());
        }
        else if (change.Property != AlderTemporalInput.HasInvalidInputProperty &&
                 change.Property != AlderTemporalField.HasIncompleteInputProperty) return;
        UpdateInputState();
    }

    private void UpdateInputState() =>
        SetAndRaise(HasInvalidInputProperty, ref hasInvalidInput,
            datePicker is { HasInvalidInput: true } or { HasIncompleteInput: true } ||
            timePicker is { HasInvalidInput: true } or { HasIncompleteInput: true } ||
            date.HasValue != time.HasValue);
}
