using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.LogicalTree;
using Avalonia.Data;

namespace Alder.Avalonia.Controls;

internal static class FormValidation
{
    internal enum RequiredCheck { Inactive, Valid, Missing }

    internal static readonly AttachedProperty<RequiredCheck> RequiredCheckProperty =
        AvaloniaProperty.RegisterAttached<AlderForm, Control, RequiredCheck>("RequiredCheck");

    internal static readonly AttachedProperty<bool> InFormProperty =
        AvaloniaProperty.RegisterAttached<AlderForm, Control, bool>("InForm", inherits: true);

    internal static bool HasRequiredError(Control field) => field.GetValue(RequiredCheckProperty) == RequiredCheck.Missing;

    internal static bool Validate(Control field)
    {
        if (field is AlderTextField text)
            text.Validate();
        else if (field is AlderMaskedTextBox masked)
            masked.Validate();
        else if (field is AlderCheckBox { IsRequired: true } or AlderChoiceGroup { IsRequired: true } ||
            (field is AlderInput or AlderNumberField or AlderPicker or AlderTemporalInput) && field.GetValue(AlderInput.IsRequiredProperty))
        {
            if (field.GetValue(RequiredCheckProperty) == RequiredCheck.Inactive)
            {
                field.PropertyChanged += OnFieldChanged;
                field.DetachedFromLogicalTree += OnFieldDetached;
            }
            UpdateRequiredCheck(field);
        }
        return !IsInvalid(field);
    }

    internal static void Reset(Control field)
    {
        if (field is AlderTextField text)
            text.ResetValidation();
        else if (field is AlderMaskedTextBox masked)
            masked.ResetValidation();
        else if (field.GetValue(RequiredCheckProperty) != RequiredCheck.Inactive)
        {
            field.PropertyChanged -= OnFieldChanged;
            field.DetachedFromLogicalTree -= OnFieldDetached;
            field.ClearValue(RequiredCheckProperty);
        }
    }

    private static void OnFieldDetached(object? sender, LogicalTreeAttachmentEventArgs e) => Reset((Control)sender!);

    private static void OnFieldChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        var property = e.Property;
        if (sender is AlderPicker && AlderPicker.AffectsFormValue(property) ||
            property == TextBox.TextProperty || property == NumericUpDown.ValueProperty || property == ToggleButton.IsCheckedProperty ||
            property == AlderDateField.ValueProperty || property == AlderTimeField.ValueProperty ||
            property == AlderDateRangePicker.ValueProperty || property == AlderTemporalField.HasIncompleteInputProperty ||
            property == AlderInput.IsRequiredProperty || property == AlderCheckBox.IsRequiredProperty ||
            property == TextBox.IsReadOnlyProperty || property == NumericUpDown.IsReadOnlyProperty ||
            property == AlderCheckBox.IsReadOnlyProperty || property == AlderChoiceGroup.SelectedKeysProperty ||
            property == AlderChoiceGroup.IsRequiredProperty || property == AlderRadioGroup.IsReadOnlyProperty ||
            property == AlderCheckboxButtonGroup.IsReadOnlyProperty)
            UpdateRequiredCheck((Control)sender!);
        else if (property == InFormProperty && !e.GetNewValue<bool>())
            Reset((Control)sender!);
    }

    internal static void UpdateRequiredCheck(Control field)
    {
        bool missing = field switch
        {
            AlderInput { IsRequired: true, IsReadOnly: false } input => string.IsNullOrWhiteSpace(input.Text),
            AlderNumberField { IsRequired: true, IsReadOnly: false } number => number.Value is null,
            AlderPicker { IsRequired: true, IsReadOnly: false } picker => !picker.HasFormValue,
            AlderChoiceGroup group => group.IsMissingRequiredSelection,
            AlderCheckBox { IsRequired: true, IsReadOnly: false } check => check.IsChecked != true,
            AlderDateField { IsRequired: true, IsReadOnly: false } date => date.Value is null || date.HasIncompleteInput,
            AlderTimeField { IsRequired: true, IsReadOnly: false } time => time.Value is null || time.HasIncompleteInput,
            AlderDateRangePicker { IsRequired: true, IsReadOnly: false } range => !range.HasCompleteRange,
            _ => false
        };
        field.SetValue(RequiredCheckProperty, missing ? RequiredCheck.Missing : RequiredCheck.Valid);
    }

    internal static bool IsInvalid(Control control) =>
        control is not Label && (control is AlderTextField { HasValidationError: true } or AlderMaskedTextBox { HasMaskError: true } or AlderCheckBox { IsInvalid: true } or
            AlderChoiceGroup { IsInvalid: true } or AlderTemporalInput { HasInvalidInput: true } || HasRequiredError(control) ||
            DataValidationErrors.GetHasErrors(control) || AlderLabel.GetIsInvalid(control) ||
            (AvaloniaPropertyRegistry.Instance.IsRegistered(control, AlderInput.IsInvalidProperty) && control.GetValue(AlderInput.IsInvalidProperty)));

    // A template or application can also supply the attached label state.
    internal static void SetLabelError(Control field, bool invalid, ref IDisposable? indicator)
    {
        if (invalid)
            indicator ??= field.SetValue(AlderLabel.IsInvalidProperty, true, BindingPriority.Style);
        else
        {
            indicator?.Dispose();
            indicator = null;
        }
    }

    internal static string? GetErrorText(Control control)
    {
        if (DataValidationErrors.GetErrors(control) is not { } errors)
            return null;

        var messages = string.Join(Environment.NewLine, errors
            .Select(error => error is Exception exception ? exception.Message : error?.ToString())
            .Where(message => !string.IsNullOrWhiteSpace(message)));
        return messages.Length == 0 ? null : messages;
    }
}
