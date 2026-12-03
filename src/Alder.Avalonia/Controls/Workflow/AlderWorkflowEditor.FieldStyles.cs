using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;

namespace Alder.Avalonia.Controls;

internal sealed class WorkflowInspectorFieldStyles : Styles
{
    public WorkflowInspectorFieldStyles() => AvaloniaXamlLoader.Load(this);
}

public sealed partial class AlderWorkflowEditor
{
    private const string WorkflowFieldClass = "workflow-field";

    private void InstallWorkflowFieldStyles() =>
        Styles.Add(new WorkflowInspectorFieldStyles());

    private static void StyleWorkflowField(Control control)
    {
        control.Classes.Add(WorkflowFieldClass);
        if (control is not AlderPicker picker) return;
        picker.StyleDropDown = StyleWorkflowDropDown;
        if (picker is AlderSelect select)
        {
            select.DropDownCornerRadius = new CornerRadius(6);
            select.DropDownGap = 3;
            select.DropDownPadding = new Thickness(3);
            select.DropDownBorderThickness = new Thickness(1);
            select[!AlderSelect.DropDownBorderBrushProperty] = new DynamicResourceExtension("AlderBorder");
        }
    }

    private static void StyleWorkflowDropDown(AlderPicker owner, AlderPopover popup, AlderSearchField? search)
    {
        if (owner is AlderSelect)
            popup.Bind(AlderPopover.SurfaceBackgroundProperty, owner.GetResourceObservable("AlderSurfaceSecondary"));
        if (search is not null)
        {
            search.Classes.Add(WorkflowFieldClass);
            search.Styles.Add(new Style(s => s.OfType<AlderSearchField>().Class(WorkflowFieldClass).Template()
                .Is<ScrollViewer>().Name("PART_ScrollViewer"))
            {
                Setters = { new Setter(MarginProperty, new Thickness(5, 0, 3, 0)) }
            });
            search.Height = 26;
            search.MinHeight = 0;
            search.FontSize = 11;
            search.LineHeight = 16;
            search.Variant = InputVariant.Primary;
            search.Padding = new Thickness(8, 0);
            search.Margin = new Thickness(4);
            search.BorderThickness = new Thickness(1);
            search.Bind(AlderInput.BorderBrushProperty, owner.GetResourceObservable("AlderBorder"));
            search.Bind(AlderInput.BackgroundProperty, owner.GetResourceObservable("WorkflowFieldSurface"));
        }

        var rowThemeKey = owner is AlderSelect ? "AlderSelectRowTheme" : "AlderPickerRowTheme";
        if (owner.ItemContainerTheme is null &&
            owner.TryFindResource(rowThemeKey, owner.ActualThemeVariant, out var rowResource) &&
            rowResource is ControlTheme rowTheme)
        {
            owner.ItemContainerTheme = new ControlTheme(typeof(ListBoxItem))
            {
                BasedOn = rowTheme,
                Setters =
                {
                    new Setter(MinHeightProperty, 26d),
                    new Setter(FontSizeProperty, 11d),
                    new Setter(PaddingProperty, new Thickness(8, 2)),
                    new Setter(MarginProperty, new Thickness(0, 1)),
                }
            };
        }
    }

    private static void AddFieldUnit(AlderInput field, string unit)
    {
        var unitText = Text(unit, 10, "AlderMuted");
        unitText.TextTrimming = TextTrimming.CharacterEllipsis;
        var suffix = new Border
        {
            MaxWidth = 44, Padding = new Thickness(5, 0), Margin = new Thickness(3, 0, -4, 0),
            BorderThickness = new Thickness(1, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false, Child = unitText
        };
        suffix[!Border.BorderBrushProperty] = new DynamicResourceExtension("AlderBorder");
        field.InnerRightContent = suffix;
    }
}
