using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderWorkflowEditor
{
    private readonly AlderContentControl inspectorTile = new() { VerticalAlignment = VerticalAlignment.Center };
    private readonly TextBlock inspectorSubtitle = Text("", 11, "AlderMuted");
    private AlderButton? removeNodeButton;
    private AlderButton? inspectorSaveButton;
    private Grid? inspectorFooter;

    private AlderCard BuildInspectorPane(AlderButton close)
    {
        inspectorSubtitle.TextTrimming = TextTrimming.CharacterEllipsis;
        var heading = new Grid { ColumnDefinitions = new("Auto,*,Auto"), ColumnSpacing = 7, Margin = new Thickness(14, 11) };
        Place(heading, inspectorTile, 0);
        var titles = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center,
            Children = { Text("节点属性", 14, weight: FontWeight.SemiBold), inspectorSubtitle } };
        Place(heading, titles, 1);
        Place(heading, close, 2);

        var save = Action("保存配置", ButtonVariant.Primary, null, null);
        inspectorSaveButton = save;
        save[!Button.CommandProperty] = saveButton[!Button.CommandProperty];
        save[!Button.CommandParameterProperty] = saveButton[!Button.CommandParameterProperty];
        save[!IsVisibleProperty] = saveButton[!IsVisibleProperty];
        save.Click += (_, _) =>
        {
            if (catalogRefreshQueued) save.SetCurrentValue(Button.CommandParameterProperty, GetWorkflow());
            FocusUnconnectedEmptyNode();
        };
        var remove = Action("删除节点", ButtonVariant.DangerSoft, null, () =>
        {
            if (selected is { } node) DeleteNode(node);
        });
        remove.IsEnabled = selected is not null;
        removeNodeButton = remove;

        var pane = new Grid { RowDefinitions = new("Auto,Auto,*,Auto,Auto") };
        pane.Children.Add(heading);
        var headerLine = Separator();
        Grid.SetRow(headerLine, 1);
        pane.Children.Add(headerLine);
        var scroll = Scroll(inspectorHost);
        Grid.SetRow(scroll, 2);
        pane.Children.Add(scroll);
        var footerLine = Separator();
        Grid.SetRow(footerLine, 3);
        pane.Children.Add(footerLine);
        var footer = new Grid { ColumnDefinitions = new("*,Auto"), Margin = new Thickness(14, 9), ColumnSpacing = 8 };
        inspectorFooter = footer;
        Place(footer, save, 0);
        Place(footer, remove, 1);
        Grid.SetRow(footer, 4);
        pane.Children.Add(footer);

        var card = new AlderCard { Name = "WorkflowInspector", Content = pane, Padding = new Thickness(0),
            BorderThickness = new Thickness(1), CornerRadius = new CornerRadius(12) };
        card[!BorderBrushProperty] = new DynamicResourceExtension("AlderBorder");
        card[!BackgroundProperty] = new DynamicResourceExtension("WorkflowInspectorSurface");
        return card;
    }

    private void UpdateInspectorHeading(WorkflowNode? node)
    {
        inspectorTile.Content = node is null ? Glyph("AlderIconGear", "AlderMuted", 26) : WorkflowCanvas.Tile(node.Kind);
        inspectorSubtitle.IsVisible = node is not null;
        UpdateInspectorSubtitle(node);
        if (removeNodeButton is { } remove) remove.IsEnabled = node is not null;
        if (inspectorFooter is { } footer && inspectorSaveButton is { } save)
        {
            bool wideSave = node?.IsApproval == true || node?.Kind == WorkflowNodeKind.Copy;
            footer.ColumnDefinitions[0].Width = wideSave ? new GridLength(1, GridUnitType.Star) : GridLength.Auto;
            save.FullWidth = wideSave;
        }
    }

    private void UpdateInspectorSubtitle(WorkflowNode? node)
    {
        var title = node is null ? "" : node.Kind == WorkflowNodeKind.Condition
            ? $"条件分支：{node.Name}"
            : $"{WorkflowCanvas.BadgeName(node.Kind)}节点：{node.Name}";
        inspectorSubtitle.Text = title;
        AlderToolTip.SetTip(inspectorSubtitle, title);
    }
}
