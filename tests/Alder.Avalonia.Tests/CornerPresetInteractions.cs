using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless.XUnit;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class CornerPresetInteractions
{
    [AvaloniaTheory]
    [InlineData(ButtonShape.Capsule, 24, false)]
    [InlineData(ButtonShape.Rounded, 12, false)]
    [InlineData(ButtonShape.SmallRadius, 6, true)]
    public void PresetsReachTheFacesAndKeepJoinedEdgesSquare(ButtonShape preset, int radius, bool dark)
    {
        var start = new AlderButton { Content = "First" };
        var middle = new AlderToggleButton { Content = "Second" };
        var end = new AlderButton { Content = "Third" };
        var group = new AlderButtonGroup { Children = { start, middle, end } };
        var split = new AlderToggleSplitButton { Content = "Split", Flyout = new AlderDropdownFlyout() };
        var field = new AlderTextField { Text = "Value", Label = "Name" };
        var number = new AlderNumberField { Value = 16, ShowButtonSpinner = true };
        var stepper = new AlderNumberStepper { Value = 16 };
        var dateTime = new AlderDateTimePicker();
        var otp = new AlderInputOtp { Text = "1234", MaxLength = 4 };
        var select = new AlderSelect { ItemsSource = new[] { "Choice" } };
        var radiusOverride = new AlderInput { CornerRadius = new CornerRadius(9) };
        var cardButton = new AlderButton { Content = "Unscoped" };
        var card = new AlderCard { Content = cardButton };
        var controls = new StackPanel
        {
            Children = { group, split, field, number, stepper, dateTime, otp, select, radiusOverride, card }
        };
        var window = new AlderWindow
        {
            Width = 630, Height = 750, Content = controls,
            RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light
        };
        try
        {
            window.Show();
            Layout(window);
            var defaultCardRadius = card.CornerRadius;
            var defaultButtonRadius = cardButton.CornerRadius;
            var defaultPopupRadius = select.DropDownCornerRadius;
            group.Shape = split.Shape = field.Shape = number.Shape = stepper.Shape = preset;
            dateTime.Shape = otp.Shape = select.Shape = radiusOverride.Shape = preset;
            Layout(window);

            var allCorners = new CornerRadius(radius);
            var leading = new CornerRadius(radius, 0, 0, radius);
            var trailing = new CornerRadius(0, radius, radius, 0);
            Assert.Equal(leading, Part<Border>(start, "Face").CornerRadius);
            Assert.Equal(default, Part<Border>(middle, "Face").CornerRadius);
            Assert.Equal(trailing, Part<Border>(end, "Face").CornerRadius);
            Assert.Equal(leading, Part<Button>(split, "PART_PrimaryButton").CornerRadius);
            Assert.Equal(trailing, Part<Button>(split, "PART_MenuButton").CornerRadius);

            Assert.Equal(allCorners, Part<Border>(field, "FieldSurface").CornerRadius);
            Assert.Equal(allCorners, Part<InputFocusRing>(field, "FieldRing").CornerRadius);
            Assert.Equal(allCorners, Part<Border>(number, "FieldSurface").CornerRadius);
            Assert.Equal(leading, Part<Button>(number, "PART_DecreaseButton").CornerRadius);
            Assert.Equal(trailing, Part<Button>(number, "PART_IncreaseButton").CornerRadius);
            Assert.Equal(allCorners, Part<Button>(stepper, "PART_DecreaseButton").CornerRadius);
            Assert.Equal(allCorners, Part<AlderDatePicker>(dateTime, "PART_DatePicker").CornerRadius);
            Assert.Equal(allCorners, Part<AlderTimePicker>(dateTime, "PART_TimePicker").CornerRadius);
            Assert.Equal(allCorners, Part<Border>(otp, "SlotFace").CornerRadius);
            Assert.Equal(allCorners, Part<Border>(select, "FieldFill").CornerRadius);
            Assert.Equal(defaultPopupRadius, select.DropDownCornerRadius);
            Assert.Equal(new CornerRadius(9), Part<Border>(radiusOverride, "FieldSurface").CornerRadius);
            Assert.Equal(defaultCardRadius, card.CornerRadius);
            Assert.Equal(defaultButtonRadius, cardButton.CornerRadius);

            group.Joined = false;
            number.VerticalStepper = true;
            field.Shape = ButtonShape.Default;
            Layout(window);
            Assert.Equal(allCorners, Part<Border>(start, "Face").CornerRadius);
            Assert.Equal(new CornerRadius(0, radius, 0, 0), Part<Button>(number, "PART_IncreaseButton").CornerRadius);
            Assert.Equal(new CornerRadius(0, 0, radius, 0), Part<Button>(number, "PART_DecreaseButton").CornerRadius);
            Assert.Equal(new CornerRadius(12), Part<Border>(field, "FieldSurface").CornerRadius);
        }
        finally
        {
            window.Close();
        }
    }

    private static T Part<T>(Control root, string name) where T : Control =>
        root.GetVisualDescendants().OfType<T>().First(control => control.Name == name);

    private static void Layout(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }
}
