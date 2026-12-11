using Alder.Avalonia.Controls;
using Alder.Avalonia.Gallery.Localization;
using Alder.Avalonia.Gallery.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;

namespace Alder.Avalonia.Gallery.Views;

internal sealed class CornerShapesView : UserControl
{
    private static readonly (ButtonShape Shape, string Label)[] Shapes =
    [
        (ButtonShape.Capsule, "ButtonCapsule"),
        (ButtonShape.Rounded, "ButtonRounded"),
        (ButtonShape.SmallRadius, "ButtonSmallRadius")
    ];

    private static readonly Dictionary<string, string> ControlTypes = new(StringComparer.Ordinal)
    {
        ["ButtonGroup"] = "AlderButtonGroup", ["ToggleButton"] = "AlderToggleButton",
        ["ToggleSplitButton"] = "AlderToggleSplitButton", ["CheckboxButtonGroup"] = "AlderCheckboxButtonGroupItem",
        ["RadioButtonGroup"] = "AlderRadioButtonGroupItem", ["Input"] = "AlderInput", ["SearchField"] = "AlderSearchField",
        ["InputGroup"] = "AlderInputGroup", ["MaskedTextBox"] = "AlderMaskedTextBox", ["TextField"] = "AlderTextField",
        ["TextArea"] = "AlderTextArea", ["InputOTP"] = "AlderInputOtp", ["NumberField"] = "AlderNumberField",
        ["NumberStepper"] = "AlderNumberStepper", ["Select"] = "AlderSelect", ["NativeSelect"] = "AlderNativeSelect",
        ["InlineSelect"] = "AlderInlineSelect", ["Autocomplete"] = "AlderAutocomplete", ["ComboBox"] = "AlderComboBox",
        ["ColorField"] = "AlderColorField", ["DateField"] = "AlderDateField", ["DatePicker"] = "AlderDatePicker",
        ["DateRangePicker"] = "AlderDateRangePicker", ["TimeField"] = "AlderTimeField", ["TimePicker"] = "AlderTimePicker",
        ["DateTimePicker"] = "AlderDateTimePicker"
    };

    private readonly string component;

    internal static ExampleCard? CreateCard(string component)
    {
        if (!ControlTypes.TryGetValue(component, out string? type)) return null;
        var card = new ExampleCard
        {
            Name = "SampleCornerShapes",
            Preview = new CornerShapesView(component),
            AxamlSource = $"<alder:{type} Shape=\"Capsule\" />\n"
                + $"<alder:{type} Shape=\"Rounded\" />\n"
                + $"<alder:{type} Shape=\"SmallRadius\" />",
            CSharpSource = $"var control = new {type} {{ Shape = ButtonShape.Rounded }};"
        };
        card[!ExampleCard.TitleProperty] = new DynamicResourceExtension("GalleryText.ButtonCornerShapes");
        return card;
    }

    private CornerShapesView(string component)
    {
        this.component = component;
        // The preview presenter already leaves room for the fields’ outer focus rings and shadows.
        ClipToBounds = false;
        var comparison = new StackPanel { Spacing = 12 };
        AddButtons(comparison);
        AddInputs(comparison);
        Content = comparison;
    }

    private void AddButtons(StackPanel comparison)
    {
        AddRow(comparison, "ToggleButton", preset =>
        {
            var toggle = new AlderToggleButton { IsChecked = true, Size = AlderSize.Small };
            SetText(toggle, "Selected");
            return WithShape(toggle, preset);
        });
        AddRow(comparison, "ToggleSplitButton", preset =>
        {
            var action = new AlderMenuItem();
            SetHeader(action, "Settings");
            var split = new AlderToggleSplitButton
            {
                IsChecked = true, Size = AlderSize.Small,
                Flyout = new AlderDropdownFlyout { Items = { action } }
            };
            SetText(split, "Selected");
            return WithShape(split, preset);
        });
        AddRow(comparison, "ButtonGroup", preset =>
        {
            var group = new AlderButtonGroup { Joined = true, Size = AlderSize.Small };
            group.Children.Add(CreateButton("Copy", ButtonVariant.Outline));
            group.Children.Add(CreateButton("Settings", ButtonVariant.Outline));
            return WithShape(group, preset);
        });
        AddRow(comparison, "CornerSeparateButtons", preset =>
        {
            var group = new AlderButtonGroup { Joined = false, Size = AlderSize.Small, Spacing = 6 };
            group.Children.Add(CreateButton("Copy", ButtonVariant.Secondary));
            group.Children.Add(CreateButton("Settings", ButtonVariant.Secondary));
            return WithShape(group, preset);
        });
        AddRow(comparison, "CheckboxButtonGroup", preset =>
        {
            var item = new AlderCheckboxButtonGroupItem { IsChecked = true };
            SetText(item, "Selected");
            return WithShape(item, preset);
        });
        AddRow(comparison, "RadioButtonGroup", preset =>
        {
            var item = new AlderRadioButtonGroupItem { IsChecked = true, GroupName = $"corner-{preset}" };
            SetText(item, "Selected");
            return WithShape(item, preset);
        });
    }

    private void AddInputs(StackPanel comparison)
    {
        AddRow(comparison, "Input", preset =>
        {
            var input = new AlderInput { FullWidth = true };
            input[!TextBox.PlaceholderTextProperty] = new DynamicResourceExtension("GalleryText.CornerProjectName");
            return WithShape(input, preset);
        });
        AddRow(comparison, "SearchField", preset =>
        {
            var field = new AlderSearchField { FullWidth = true, ShowClearButton = true };
            field[!TextBox.PlaceholderTextProperty] = new DynamicResourceExtension("GalleryText.Search");
            return WithShape(field, preset);
        });
        AddRow(comparison, "CornerPassword", preset =>
            WithShape(new AlderInput { FullWidth = true, Type = InputType.Password, Text = "sample01", ShowPasswordToggle = true }, preset));
        AddRow(comparison, "InputGroup", preset => WithShape(new AlderInputGroup
        {
            FullWidth = true, Text = "alder", Prefix = "https://", Suffix = ".dev"
        }, preset));
        AddRow(comparison, "MaskedTextBox", preset => WithShape(new AlderMaskedTextBox { Mask = "000 0000 0000", Text = "13800138000" }, preset));
        AddRow(comparison, "TextField", preset =>
        {
            var field = new AlderTextField { IsInvalid = true, Text = "design@" };
            field[!AlderTextField.LabelProperty] = new DynamicResourceExtension("GalleryText.CornerEmail");
            field[!AlderTextField.ErrorMessageProperty] = new DynamicResourceExtension("GalleryText.CornerEmailError");
            return WithShape(field, preset);
        });
        AddRow(comparison, "TextArea", preset =>
        {
            var field = new AlderTextArea { FullWidth = true, Rows = 2 };
            field[!TextBox.PlaceholderTextProperty] = new DynamicResourceExtension("GalleryText.CornerProjectNotes");
            return WithShape(field, preset);
        });
        AddRow(comparison, "InputOTP", preset => WithShape(new AlderInputOtp { MaxLength = 4, GroupSize = 2, Text = "2846" }, preset));
        AddRow(comparison, "NumberField", preset => WithShape(new AlderNumberField { FullWidth = true, Value = 16, ShowButtonSpinner = true }, preset));
        AddRow(comparison, "NumberStepper", preset => WithShape(new AlderNumberStepper { Value = 16 }, preset));
        AddRow(comparison, "Select", preset => Select(new AlderSelect { FullWidth = true }, preset));
        AddRow(comparison, "NativeSelect", preset => Select(new AlderNativeSelect(), preset));
        AddRow(comparison, "InlineSelect", preset => Select(new AlderInlineSelect(), preset));
        AddRow(comparison, "Autocomplete", preset => Select(new AlderAutocomplete { FullWidth = true }, preset));
        AddRow(comparison, "ComboBox", preset => Select(new AlderComboBox { FullWidth = true }, preset));
        AddRow(comparison, "ColorField", preset => WithShape(new AlderColorField
        {
            FullWidth = true, Value = AlderColorValue.Parse("#0485F7"),
            Prefix = new AlderColorSwatch { Color = Color.Parse("#0485F7"), Size = ColorSwatchSize.ExtraSmall }
        }, preset));
        var date = new DateOnly(2026, 12, 11);
        var time = new TimeOnly(14, 30);
        AddRow(comparison, "DateField", preset => WithShape(new AlderDateField { Value = date, DisplayFormat = "yyyy-MM-dd" }, preset));
        AddRow(comparison, "DatePicker", preset => WithShape(new AlderDatePicker { Value = date, DisplayFormat = "yyyy-MM-dd" }, preset));
        AddRow(comparison, "DateRangePicker", preset => WithShape(new AlderDateRangePicker
        {
            Value = new AlderDateRange(date, date.AddDays(7)), DisplayFormat = "MM-dd"
        }, preset));
        AddRow(comparison, "TimeField", preset => WithShape(new AlderTimeField { Value = time, DisplayFormat = "HH:mm" }, preset));
        AddRow(comparison, "TimePicker", preset => WithShape(new AlderTimePicker { Value = time, DisplayFormat = "HH:mm" }, preset));
        AddRow(comparison, "DateTimePicker", preset => WithShape(new AlderDateTimePicker { Value = date.ToDateTime(time) }, preset));
    }

    private static Control Select(AlderPicker picker, ButtonShape preset)
    {
        picker.ItemsSource = new[]
        {
            GalleryLocalization.Current.Text("CornerTeamWorkspace"), GalleryLocalization.Current.Text("CornerPersonalWorkspace")
        };
        picker.SelectedIndex = 0;
        return WithShape(picker, preset);
    }

    private static AlderButton CreateButton(string label, ButtonVariant variant)
    {
        var button = new AlderButton { Variant = variant, Size = AlderSize.Small };
        SetText(button, label);
        return button;
    }

    private static void SetText(ContentControl control, string key) =>
        control[!ContentControl.ContentProperty] = new DynamicResourceExtension($"GalleryText.{key}");

    private static void SetHeader(HeaderedSelectingItemsControl control, string key) =>
        control[!HeaderedSelectingItemsControl.HeaderProperty] = new DynamicResourceExtension($"GalleryText.{key}");

    private static T WithShape<T>(T control, ButtonShape preset) where T : Control
    {
        control.SetValue(AlderButton.ShapeProperty, preset);
        return control;
    }

    private void AddRow(StackPanel comparison, string name, Func<ButtonShape, Control> create)
    {
        string owner = name switch
        {
            "CornerSeparateButtons" => "ButtonGroup",
            "CornerPassword" => "Input",
            _ => name
        };
        if (owner != component) return;

        if (owner is "Input" or "ButtonGroup")
            comparison.Children.Add(Label(name, 13, "AlderMuted"));

        var row = new WrapPanel { ItemSpacing = 12, LineSpacing = 8 };
        foreach (var (shape, label) in Shapes)
        {
            var example = create(shape);
            var column = new StackPanel
            {
                Width = owner == "DateTimePicker" ? 222 : 198,
                Spacing = 5,
                Children = { Label(label, 12, "AlderMuted"), example }
            };
            row.Children.Add(column);
        }
        comparison.Children.Add(row);
    }

    private static AlderTextBlock Label(string key, double size, string brush)
    {
        var label = new AlderTextBlock
        {
            FontSize = size, VerticalAlignment = VerticalAlignment.Center, TextWrapping = TextWrapping.Wrap
        };
        label[!TextBlock.TextProperty] = new DynamicResourceExtension($"GalleryText.{key}");
        label[!TextBlock.ForegroundProperty] = new DynamicResourceExtension(brush);
        return label;
    }
}
