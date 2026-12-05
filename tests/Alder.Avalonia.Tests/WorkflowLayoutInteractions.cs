using System.Windows.Input;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowLayoutInteractions
{
    [AvaloniaTheory]
    [InlineData(1120)]
    [InlineData(620)]
    public void ReducedMotionOpensTheInvalidBranchInTheInspectorWithoutSaving(int width)
    {
        var start = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 30, 60);
        var branch = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, "Expense threshold", 280, 60);
        var finish = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Done", 560, 60);
        var template = new AlderWorkflowDefinition(Guid.NewGuid(), "Expenses", [start, branch, finish],
        [
            new(start.Id, WorkflowRoute.Next, branch.Id),
            new(branch.Id, WorkflowRoute.Match, finish.Id) { Code = "first" },
            new(branch.Id, WorkflowRoute.Match, finish.Id) { Code = "second" },
            new(branch.Id, WorkflowRoute.Otherwise, finish.Id)
        ]);
        var save = new CountSaves();
        var editor = new AlderWorkflowEditor { Workflow = template, SaveCommand = save };
        var window = Show(editor, width);
        try
        {
            var check = Named<AlderButton>(editor, "校验工作流");
            Click(check, window);
            Assert.Null(check.Flyout);
            var notice = editor.GetVisualDescendants().OfType<AlderChip>().Single(chip => chip.Name == "WorkflowCheckNotice");
            Assert.Empty(editor.GetVisualDescendants().OfType<ToastCard>());
            Assert.Equal(AlderSize.Small, notice.Size);
            Assert.Equal(AlderStatusColor.Danger, notice.Color);
            Assert.Contains("缺少判断条件", AutomationProperties.GetName(notice));
            Assert.True(notice.IsEffectivelyVisible);
            var board = editor.GetVisualDescendants().OfType<Grid>().Single(grid => grid.Name == "GraphBoard");
            Assert.True(board.IsEffectivelyVisible);
            var rightEdge = notice.TranslatePoint(new Point(notice.Bounds.Width, 0), board)!.Value.X;
            Assert.InRange(board.Bounds.Width - rightEdge, 13, 15);
            var canvas = editor.GetVisualDescendants().OfType<WorkflowCanvas>().Single(control => control.Name == "WorkflowCanvas");
            Assert.Equal(branch.Id, canvas.CurrentCheckFrame?.FailedNode?.Id);
            Assert.Equal(start.Id, Assert.Single(canvas.CheckedNodes).Id);
            Assert.Single(canvas.CheckedOutputs);
            var inspector = editor.GetVisualDescendants().OfType<AlderCard>().Single(card => card.Name == "WorkflowInspector");
            Assert.True(inspector.IsEffectivelyVisible);
            Assert.Equal(branch.Name, Named<AlderInput>(inspector, "节点名称").Text);
            Assert.Equal(0, save.Executions);
            Named<AlderInput>(inspector, "节点名称").Text = "Revised threshold";
            Pump(window);
            Assert.Null(canvas.CurrentCheckFrame);
            Assert.Empty(canvas.CheckedNodes);
            Assert.Empty(canvas.CheckedOutputs);
            Assert.False(notice.IsEffectivelyVisible);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void HeaderShowsReadOnlyWorkflowMetadataLeftAlignedAtBothWidths()
    {
        var template = new AlderWorkflowDefinition(Guid.NewGuid(), "Quarterly leave review", [], [])
            { TemplateVersion = "v1.2", BusinessProcess = "请假申请" };
        var save = new CountSaves();
        var editor = new AlderWorkflowEditor { Workflow = template, SaveCommand = save };
        var window = Show(editor, 1120);
        try
        {
            Click(AssertHeader(template), window);
            Assert.DoesNotContain(window.GetVisualDescendants().OfType<AlderInput>(),
                input => AutomationProperties.GetName(input) == "模板名称");

            Click(Named<AlderButton>(editor, "保存"), window);
            var snapshot = Assert.IsType<AlderWorkflowDefinition>(save.LastParameter);
            var restored = AlderWorkflowDefinition.FromJson(snapshot.ToJson());
            Assert.Equal((template.Name, template.TemplateVersion, template.BusinessProcess),
                (restored.Name, restored.TemplateVersion, restored.BusinessProcess));
            var revised = restored with { Name = "Expense review", TemplateVersion = "v2.0", BusinessProcess = "费用报销" };
            editor.Workflow = revised;
            window.Width = 620;
            Pump(window);
            AssertHeader(revised);
        }
        finally { window.Close(); }

        TextBlock AssertHeader(AlderWorkflowDefinition expected)
        {
            var labels = editor.GetVisualDescendants().OfType<TextBlock>().Where(text => text.IsEffectivelyVisible).ToArray();
            var name = Assert.Single(labels, text => text.Text == expected.Name);
            var version = Assert.Single(labels, text => text.Text == expected.TemplateVersion);
            var businessProcess = Assert.Single(labels, text => text.Text == expected.BusinessProcess);
            var namePosition = name.TranslatePoint(default, window)!.Value;
            var versionPosition = version.TranslatePoint(default, window)!.Value;
            var businessPosition = businessProcess.TranslatePoint(default, window)!.Value;
            Assert.True(versionPosition.X >= namePosition.X + name.Bounds.Width);
            Assert.Equal(namePosition.X, businessPosition.X);
            Assert.True(businessPosition.Y >= namePosition.Y + name.Bounds.Height);
            Assert.Null(name.FindAncestorOfType<AlderButton>());
            Assert.Null(version.FindAncestorOfType<AlderButton>());
            Assert.DoesNotContain(labels, text => text.Text?.Contains("个节点 ·") == true);
            return name;
        }
    }

    [AvaloniaFact]
    public void SearchFiltersNodeToolsAndCanvasSelectionKeepsItsGeometryIdentity()
    {
        var draft = Draft();
        var end = draft.Nodes.Single(node => node.Kind == WorkflowNodeKind.End);
        var editor = new AlderWorkflowEditor { Workflow = draft };
        var window = Show(editor, 1120);
        try
        {
            var search = Named<AlderSearchField>(editor, "搜索节点组件");
            search.Text = "归档";
            Pump(window);
            Assert.False(Named<AlderButton>(editor, "添加开始节点").IsEffectivelyVisible);
            Assert.True(Named<AlderButton>(editor, "添加结束节点").IsEffectivelyVisible);
            Assert.DoesNotContain(editor.GetVisualDescendants().OfType<TextBlock>(), text => text.Text == "流程大纲");
            Assert.True(CanvasNode(editor, "Intake").IsEffectivelyVisible);
            Click(CanvasNode(editor, end.Name), window);
            Assert.Equal(end.Name, Named<AlderInput>(editor, "节点名称").Text);
            Assert.DoesNotContain(editor.GetVisualDescendants().OfType<AlderButton>(), button =>
                AutomationProperties.GetName(button) == "位置与编码");
            Assert.Equal(end.Id, editor.GetWorkflow().Nodes.Single(node => node.Name == end.Name).Id);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void DesktopLibraryTogglesFitAreaWithoutResizingTheWorkspace()
    {
        var editor = new AlderWorkflowEditor { Workflow = Draft() };
        var window = Show(editor, 1120);
        try
        {
            var hide = Named<AlderButton>(editor, "收起节点库");
            var show = Named<AlderBloomMenuTrigger>(editor, "展开节点库");
            var library = editor.GetVisualDescendants().OfType<AlderCard>().Single(card => card.Name == "NodeLibraryCard");
            var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(view => view.Name == "GraphViewport");
            var sheet = Assert.IsType<LayoutTransformControl>(viewport.Content);
            var inspector = Named<AlderButton>(editor, "删除节点");
            var initialWidth = viewport.Bounds.Width;
            var initialPosition = inspector.TranslatePoint(default, window);
            var initialScale = Scale();
            Assert.True(library.IsEffectivelyVisible && hide.IsEffectivelyVisible);
            Assert.False(show.IsEffectivelyVisible);
            var search = Named<AlderSearchField>(editor, "搜索节点组件");
            search.Text = "条件分支";

            Click(hide, window);
            Assert.False(library.IsEffectivelyVisible);
            Assert.True(show.IsEffectivelyVisible);
            Assert.Equal(initialWidth, viewport.Bounds.Width);
            Assert.Equal(initialPosition, inspector.TranslatePoint(default, window));
            Assert.Equal(0, sheet.Margin.Left);
            Assert.True(Scale() > initialScale);

            window.Width = 500;
            Pump(window);
            Assert.True(show.IsEffectivelyVisible);
            Click(show, window);
            Assert.True(library.IsEffectivelyVisible);
            Assert.True(hide.IsEffectivelyVisible);
            Assert.False(viewport.IsEffectivelyVisible);
            window.Width = 1120;
            Pump(window);
            Assert.True(show.IsEffectivelyVisible);
            Assert.False(library.IsEffectivelyVisible);

            Click(show, window);
            Assert.True(library.IsEffectivelyVisible && hide.IsEffectivelyVisible);
            Assert.Equal("条件分支", search.Text);
            Assert.True(sheet.Margin.Left >= library.Bounds.Right);
            Assert.Equal(initialScale, Scale(), 5);
            Click(WorkflowPlacementInteractions.ZoomIncrease(editor), window);
            var manualScale = Scale();
            Click(hide, window);
            Assert.Equal(manualScale, Scale());

            double Scale() => Assert.IsType<ScaleTransform>(sheet.LayoutTransform).ScaleX;
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void CompactWorkspaceSelectsAnActualCanvasNodeAndOpensItsProperties()
    {
        var editor = new AlderWorkflowEditor { Workflow = Draft() };
        var window = Show(editor, 500);
        try
        {
            var library = Named<AlderBloomMenuTrigger>(editor, "展开节点库");
            var inspector = Named<AlderBloomMenuTrigger>(editor, "展开节点属性");
            Assert.True(library.IsEffectivelyVisible && inspector.IsEffectivelyVisible);
            Assert.True(VisibleViewport());
            Assert.False(VisibleInput("搜索节点组件"));
            Click(library, window);
            Assert.False(VisibleViewport());
            Assert.True(VisibleInput("搜索节点组件"));
            Click(Named<AlderButton>(editor, "收起节点库"), window);
            Assert.True(VisibleViewport());
            Click(CanvasNode(editor, "Audit complete"), window);
            Click(inspector, window);
            Assert.False(VisibleViewport());
            Assert.False(VisibleInput("搜索节点组件"));
            var title = Named<AlderInput>(editor, "节点名称");
            Assert.True(title.IsEffectivelyVisible);
            Assert.Equal("Audit complete", title.Text);
            Click(Named<AlderButton>(editor, "关闭节点属性"), window);
            Assert.True(VisibleViewport());
            Assert.False(title.IsEffectivelyVisible);
        }
        finally { window.Close(); }

        bool VisibleViewport() => editor.GetVisualDescendants().OfType<AlderScrollViewer>()
            .Any(view => view.Name == "GraphViewport" && view.IsEffectivelyVisible);
        bool VisibleInput(string label) => editor.GetVisualDescendants().OfType<AlderSearchField>()
            .Any(input => AutomationProperties.GetName(input) == label && input.IsEffectivelyVisible);
    }

    [AvaloniaTheory]
    [InlineData(1180, true)]
    [InlineData(900, true)]
    [InlineData(360, true)]
    [InlineData(740, false)]
    public void InspectorPlacesLabelsBesideInputsAndStacksPairsWhenTheyDoNotFit(double width, bool stackedPairs)
    {
        var branch = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, "Budget", 20, 20);
        var approve = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Countersign, "Finance", 300, 180,
            Deadline: new(true, 24, WorkflowTimeoutAction.RouteToNode), Signers: [new(WorkflowAssigneeKind.Role, "finance")]);
        var edge = new AlderWorkflowEdge(branch.Id, WorkflowRoute.Match, approve.Id)
        {
            Code = "high", Conditions = [new(WorkflowConditionOperator.Greater, "amount", WorkflowConditionValueKind.Number, "50000")]
        };
        var editor = new AlderWorkflowEditor
        {
            Workflow = new(Guid.NewGuid(), "Expenses", [branch, approve], [edge]),
            RoleItems = new[] { new WorkflowAssigneeOption("finance", "Finance") },
            ConditionalTypes = new[] { new WorkflowConditionOption("amount", "Amount", WorkflowConditionValueKind.Number) { Unit = "CNY" } }
        };
        var window = Show(editor, width);
        try
        {
            var showInspector = Named<AlderBloomMenuTrigger>(editor, "展开节点属性");
            bool compact = showInspector.IsEffectivelyVisible;
            if (compact) Click(showInspector, window);
            Pump(window);
            foreach (string name in new[] { "启用审批时限", "处理时限（小时）", "超时处理", "超时目标节点" })
                VerifyRow(name);
            foreach (string name in new[] { "节点名称", "节点描述", "会签对象类型", "会签角色", "同意", "拒绝" })
                VerifyStackedField(name);
            Assert.True(VerifyStackedField("同意").Bottom < VerifyRow("启用审批时限").Top);
            Named<AlderRadioGroup>(editor, "会签对象类型").SelectedKeys = ["Person"];
            Pump(window);
            VerifyStackedField("会签人员");

            if (compact) Click(Named<AlderButton>(editor, "关闭节点属性"), window);
            Pump(window);
            Click(CanvasNode(editor, branch.Name), window);
            if (compact) Click(showInspector, window);
            Pump(window);
            Click(Named<AlderButton>(editor, "高级分支配置"), window);
            foreach (string name in new[] { "出线", "目标节点" }) VerifyRow(name);
            VerifyPair("出线名称", "出线编码");
            VerifyPair("优先级", "条件组合");
            var ruleGroup = editor.GetVisualDescendants().OfType<Grid>().Single(grid => grid.Name == "WorkflowRuleFields");
            string[] ruleNames = ["判断字段", "比较方式", "比较值"];
            if (ruleGroup.Bounds.Width >= 280)
            {
                Rect? previous = null;
                foreach (var name in ruleNames)
                {
                    var label = Named<AlderLabel>(editor, name);
                    var row = Assert.IsType<Grid>(label.GetVisualParent());
                    var input = Assert.Single(row.Children, child => ReferenceEquals(AutomationProperties.GetLabeledBy(child), label));
                    Assert.True(label.Bounds.Bottom < input.Bounds.Top);
                    var bounds = new Rect(input.TranslatePoint(default, ruleGroup)!.Value, input.Bounds.Size);
                    if (previous is { } last)
                    {
                        Assert.True(last.Right <= bounds.Left);
                        Assert.Equal(last.Top, bounds.Top, 1);
                    }
                    previous = bounds;
                }
            }
            else
            {
                var fields = ruleNames.Select(VerifyRow).ToArray();
                Assert.True(fields[0].Bottom <= fields[1].Top && fields[1].Bottom <= fields[2].Top);
            }
            var value = Named<AlderInput>(editor, "比较值");
            Assert.Equal("单位：CNY", AutomationProperties.GetHelpText(value));
        }
        finally { window.Close(); }

        void VerifyPair(string first, string second)
        {
            var a = VerifyRow(first);
            var b = VerifyRow(second);
            if (stackedPairs)
            {
                Assert.True(a.Bottom <= b.Top);
                Assert.Equal(a.X, b.X, 1);
            }
            else
            {
                Assert.True(a.Right < b.Left);
                Assert.InRange(Math.Abs(a.Center.Y - b.Center.Y), 0, 1);
            }
        }

        Rect VerifyRow(string name)
        {
            var label = Named<AlderLabel>(editor, name);
            Assert.True(label.IsEffectivelyVisible);
            var row = Assert.IsType<Grid>(label.GetVisualParent());
            var input = Assert.Single(row.Children, item => ReferenceEquals(AutomationProperties.GetLabeledBy(item), label));
            var scroll = row.FindAncestorOfType<AlderScrollViewer>()!;
            var left = new Rect(label.TranslatePoint(default, scroll)!.Value, label.Bounds.Size);
            var right = new Rect(input.TranslatePoint(default, scroll)!.Value, input.Bounds.Size);
            Assert.True(left.Left >= 0 && left.Right < right.Left, name);
            Assert.InRange(right.Right, right.Left + 20, scroll.Bounds.Width + 1);
            Assert.True(Math.Abs(left.Center.Y - right.Center.Y) <= 1, $"{name}: {left} / {right}");
            Assert.NotNull(label.Target);
            return right;
        }

        Rect VerifyStackedField(string name)
        {
            var label = Named<AlderLabel>(editor, name);
            Assert.True(label.IsEffectivelyVisible);
            var row = Assert.IsType<Grid>(label.GetVisualParent());
            var input = Assert.Single(row.Children, child => ReferenceEquals(AutomationProperties.GetLabeledBy(child), label));
            var scroll = row.FindAncestorOfType<AlderScrollViewer>()!;
            var left = new Rect(label.TranslatePoint(default, scroll)!.Value, label.Bounds.Size);
            var bounds = new Rect(input.TranslatePoint(default, scroll)!.Value, input.Bounds.Size);
            Assert.True(left.Bottom < bounds.Top);
            Assert.Equal(left.Left, bounds.Left, 1);
            Assert.InRange(bounds.Right, bounds.Left + 20, scroll.Bounds.Width + 1);
            Assert.NotNull(label.Target);
            return bounds;
        }
    }

    [AvaloniaFact]
    public void CopyRecipientSearchRemainsAnchoredToTheInspector()
    {
        var editor = new AlderWorkflowEditor
        {
            Workflow = new(Guid.NewGuid(), "Copy", [
                new(Guid.NewGuid(), WorkflowNodeKind.Copy, "Notify", 20, 20, CopyRecipientKind: WorkflowAssigneeKind.Person)
            ], []),
            UserItems = new[] { new WorkflowAssigneeOption("lin", "林晨"), new WorkflowAssigneeOption("shen", "沈宁") }
        };
        var window = Show(editor, 1344);
        try
        {
            var recipients = Named<AlderAutocomplete>(editor, "抄送人员");
            Assert.Equal("Person", Assert.Single(Named<AlderRadioGroup>(editor, "抄送对象类型").SelectedKeys));
            Click(recipients, window);
            Assert.True(recipients.IsDropDownOpen);
            var search = Named<AlderSearchField>(window, "搜索人员或角色");
            Assert.InRange(search.Bounds.Width, 278, 324);
            Assert.Equal(26, search.Bounds.Height, 1);
            Assert.Equal(new Thickness(1), search.BorderThickness);
            var options = search.GetVisualAncestors().OfType<StackPanel>().First().GetVisualDescendants()
                .OfType<ListBoxItem>().Where(item => item.IsEffectivelyVisible).ToArray();
            Assert.Equal(2, options.Length);
            Assert.All(options, item => Assert.Equal(26, item.Bounds.Height, 1));
            var searchEdge = search.TranslatePoint(new Point(search.Bounds.Width, 0), window)!.Value;
            var pickerEdge = recipients.TranslatePoint(new Point(recipients.Bounds.Width, 0), window)!.Value;
            Assert.InRange(searchEdge.X, pickerEdge.X - 32, pickerEdge.X + 12);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void CopyRoleAndTimingAndTargetSurviveSavingAndReopening()
    {
        var copy = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Copy, "Notify", 20, 20,
            CopyRecipientKind: WorkflowAssigneeKind.Person);
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Done", 440, 180);
        var editor = new AlderWorkflowEditor
        {
            Workflow = new(Guid.NewGuid(), "Copy", [copy, end], []),
            RoleItems = new[] { new WorkflowAssigneeOption("finance", "财务") }
        };
        var command = new CountSaves();
        editor.SaveCommand = command;
        var window = Show(editor, 1344);
        try
        {
            var kinds = Named<AlderRadioGroup>(editor, "抄送对象类型");
            Click(kinds.Children.OfType<AlderRadioButton>().Single(item => AlderChoiceGroup.GetKey(item) == "Role"), window);
            var roles = Named<AlderAutocomplete>(editor, "抄送角色");
            var finance = Assert.Single(roles.Items.Cast<object>());
            roles.SelectedItems = new List<object> { finance };
            Pump(window);
            var tags = Assert.Single(roles.GetVisualDescendants().OfType<StackPanel>(), panel => panel.Name == "PART_SelectionTags");
            Assert.True(tags.IsEffectivelyVisible);
            var remove = Assert.Single(tags.GetVisualDescendants().OfType<AlderButton>(), button => AutomationProperties.GetName(button) == "财务");
            Click(remove, window);
            Assert.Empty(editor.GetWorkflow().Nodes[0].CopyRecipients);
            roles.SelectedItems = new List<object> { finance };
            var timing = Named<AlderRadioGroup>(editor, "抄送时机");
            Assert.Equal("OnArrival", Assert.Single(timing.SelectedKeys));
            Click(timing.Children.OfType<AlderRadioButton>().Single(item => AlderChoiceGroup.GetKey(item) == "AfterPreviousNode"), window);
            var destination = Named<AlderSelect>(editor, "下一步");
            destination.SelectedItem = Assert.Single(destination.Items.Cast<object>(), item => destination.TextSelector?.Invoke(item) == end.Name);
            Pump(window);

            Click(Named<AlderButton>(editor, "保存配置"), window);
            var saved = Assert.IsType<AlderWorkflowDefinition>(command.LastParameter);
            var reloaded = AlderWorkflowDefinition.FromJson(saved.ToJson());
            Assert.Equal(WorkflowCopyTiming.AfterPreviousNode, reloaded.Nodes[0].CopyTiming);
            Assert.Equal(WorkflowAssigneeKind.Role, reloaded.Nodes[0].CopyRecipientKind);
            Assert.Equal(new AlderWorkflowAssignee(WorkflowAssigneeKind.Role, "finance", "财务"), Assert.Single(reloaded.Nodes[0].CopyRecipients));
            Assert.Equal(end.Id, Assert.Single(reloaded.Edges).To);
            editor.Workflow = reloaded;
            Pump(window);
            Assert.Equal("Role", Assert.Single(Named<AlderRadioGroup>(editor, "抄送对象类型").SelectedKeys));
            Assert.Equal("AfterPreviousNode", Assert.Single(Named<AlderRadioGroup>(editor, "抄送时机").SelectedKeys));
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void HeaderUndoRedoAndExportOperateOnTheCurrentDraft()
    {
        var editor = new AlderWorkflowEditor { Workflow = Draft() };
        var export = new CountSaves();
        editor.ExportCommand = export;
        var window = Show(editor, 1344);
        try
        {
            Assert.DoesNotContain(editor.GetVisualDescendants().OfType<AlderButton>(), button =>
                AutomationProperties.GetName(button) is "历史记录" or "预览" or "增大画布比例" or "减小画布比例");
            var canvasTools = editor.GetVisualDescendants().OfType<StackPanel>().Single(panel => panel.Name == "CanvasTools");
            Assert.True(WorkflowPlacementInteractions.ZoomIncrease(editor).IsEffectivelyVisible);
            var map = canvasTools.GetVisualDescendants().Single(control => control.Name == "WorkflowMiniMap");
            var mapButton = Named<AlderButton>(canvasTools, "隐藏小地图");
            Assert.Equal(ButtonVariant.Ghost, mapButton.Variant);
            Assert.True(map.IsEffectivelyVisible);
            Click(mapButton, window);
            Assert.False(map.IsEffectivelyVisible);
            Assert.Equal("显示小地图", AutomationProperties.GetName(mapButton));
            Click(mapButton, window);
            Assert.True(map.IsEffectivelyVisible);
            Assert.DoesNotContain(canvasTools.GetVisualDescendants().OfType<AlderButton>(), button =>
                AutomationProperties.GetName(button) is "适应画布" or "画布工作流检查");
            var undo = Named<AlderButton>(editor, "撤销");
            var redo = Named<AlderButton>(editor, "重做");
            Assert.False(undo.IsEnabled || redo.IsEnabled);
            var original = Named<AlderInput>(editor, "节点名称").Text;
            Named<AlderInput>(editor, "节点名称").Text = "Revised intake";
            Pump(window);
            Click(undo, window);
            Assert.Equal(original, Named<AlderInput>(editor, "节点名称").Text);
            Click(redo, window);
            Assert.Equal("Revised intake", Named<AlderInput>(editor, "节点名称").Text);
            Click(Named<AlderButton>(editor, "导出"), window);
            Assert.Same(editor, export.LastParameter);

            editor.Workflow = Draft();
            Assert.False(undo.IsEnabled || redo.IsEnabled);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void InspectorSaveSendsTheLatestDefinitionToTheHost()
    {
        var editor = new AlderWorkflowEditor { Workflow = Draft() };
        var window = Show(editor, 1100);
        try
        {
            var save = Named<AlderButton>(editor, "保存配置");
            Assert.False(save.IsEffectivelyVisible);
            var command = new CountSaves();
            editor.SaveCommand = command;
            Pump(window);
            Assert.True(save.IsEffectivelyVisible);
            Named<AlderInput>(editor, "节点名称").Text = "Edited intake";
            Named<AlderInput>(editor, "节点描述").Text = "Accept requests from the expense form";
            Pump(window);
            Click(save, window);
            Assert.Equal(1, command.Executions);
            var snapshot = Assert.IsType<AlderWorkflowDefinition>(command.LastParameter);
            var node = Assert.Single(snapshot.Nodes, node => node.Name == "Edited intake");
            Assert.Equal("Accept requests from the expense form", node.Description);
            Assert.Equal(node.Description, AlderWorkflowDefinition.FromJson(snapshot.ToJson()).Nodes.Single(n => n.Id == node.Id).Description);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void WorkflowPartsUseLibraryTemplatesAndAcceptHostStyles(bool dark)
    {
        var editor = new AlderWorkflowEditor { Workflow = Draft(), SaveCommand = new CountSaves(), ExportCommand = new CountSaves() };
        var window = Show(editor, 1120);
        try
        {
            window.RequestedThemeVariant = dark ? ThemeVariant.Dark : ThemeVariant.Light;
            Pump(window);
            Click(CanvasNode(editor, "Intake"), window);
            var button = Named<AlderButton>(editor, "校验工作流");
            var input = Named<AlderInput>(editor, "节点名称");
            var inspector = editor.GetVisualDescendants().OfType<AlderCard>().Single(card => card.Name == "WorkflowInspector");
            Assert.NotEqual(((ISolidColorBrush)inspector.Background!).Color, ((ISolidColorBrush)input.Background!).Color);
            var save = Named<AlderButton>(inspector, "保存配置");
            var delete = Named<AlderButton>(inspector, "删除节点");
            Assert.Equal(ButtonVariant.Primary, save.Variant);
            Assert.Equal(ButtonVariant.DangerSoft, delete.Variant);
            Assert.Equal(AlderSize.Small, save.Size);
            Assert.Equal(save.Size, delete.Size);
            Assert.Equal(32, save.Bounds.Height);
            Assert.Equal(save.Bounds.Height, delete.Bounds.Height);
            var close = Named<AlderButton>(inspector, "关闭节点属性");
            Assert.Equal(new Size(22, 22), close.Bounds.Size);
            Assert.Equal(ButtonVariant.Secondary, close.Variant);
            var toolbar = new[] { button, Named<AlderButton>(editor, "导出"), Named<AlderButton>(editor, "保存") };
            Assert.All(toolbar, action =>
            {
                Assert.Equal(ButtonVariant.Primary, action.Variant);
                Assert.Equal(AlderSize.Small, action.Size);
                Assert.Equal(save.CornerRadius, action.CornerRadius);
            });
            Assert.Equal(3, toolbar.Select(action => ((ISolidColorBrush)action.Background!).Color).Distinct().Count());
            var undo = Named<AlderButton>(editor, "撤销");
            var redo = Named<AlderButton>(editor, "重做");
            Assert.Equal(ButtonVariant.Ghost, undo.Variant);
            Assert.Equal(ButtonVariant.Ghost, redo.Variant);
            Assert.Same(button.Parent, undo.Parent);
            Assert.Same(button.Parent, redo.Parent);
            var route = Named<AlderSelect>(editor, "下一步");
            var routeFace = Assert.Single(route.GetVisualDescendants().OfType<Border>(), part => part.Name == "FieldFill");
            Assert.Equal(26, input.Bounds.Height, 1);
            Assert.Equal(26, routeFace.Bounds.Height, 1);
            Assert.Equal(new CornerRadius(12), input.CornerRadius);
            Assert.Equal(input.CornerRadius, routeFace.CornerRadius);
            Assert.Equal(new Thickness(1), input.BorderThickness);
            Assert.Equal(new Thickness(1), routeFace.BorderThickness);
            var label = Assert.IsType<AlderLabel>(AutomationProperties.GetLabeledBy(input));
            Assert.True(label.IsEffectivelyVisible);
            var canvas = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(v => v.Name == "GraphViewport");
            var card = canvas.GetVisualDescendants().OfType<AlderCard>().First();

            Assert.Same(input, label.Target);
            foreach (var part in new TemplatedControl[] { button, input, route, save, delete, card })
            {
                Assert.True(part.TryFindResource(part.GetType(), part.ActualThemeVariant, out var resource));
                var theme = Assert.IsType<ControlTheme>(resource);
                Assert.Same(TemplateFrom(theme), part.Template);
            }

            var radius = new CornerRadius(7);
            var padding = new Thickness(7, 5);
            button.Classes.Add("custom");
            input.Classes.Add("custom");
            card.Classes.Add("custom");
            editor.Styles.Add(new Style(x => x.OfType<AlderButton>().Class("custom")) { Setters = { new Setter(TemplatedControl.PaddingProperty, padding) } });
            editor.Styles.Add(new Style(x => x.OfType<AlderCard>().Class("custom")) { Setters = { new Setter(TemplatedControl.CornerRadiusProperty, radius) } });
            editor.Styles.Add(new Style(x => x.OfType<AlderInput>().Class("custom")) { Setters = { new Setter(TemplatedControl.PaddingProperty, padding) } });
            Pump(window);
            Assert.Equal(padding, button.Padding);
            Assert.Equal(padding, input.Padding);
            Assert.Equal(radius, card.CornerRadius);
        }
        finally { window.Close(); }

        static object TemplateFrom(ControlTheme theme)
        {
            for (ControlTheme? current = theme; current is not null; current = current.BasedOn)
                if (current.Setters.OfType<Setter>().FirstOrDefault(s => s.Property == TemplatedControl.TemplateProperty)?.Value is { } value)
                    return value;
            throw new InvalidOperationException($"Missing template for {theme.TargetType}.");
        }
    }

    [AvaloniaFact]
    public void ExistingCanvasNodesFollowTheWindowTheme()
    {
        var editor = new AlderWorkflowEditor { Workflow = Draft() };
        var window = Show(editor, 1120);
        try
        {
            window.RequestedThemeVariant = ThemeVariant.Light;
            Pump(window);
            var viewport = editor.GetVisualDescendants().OfType<AlderScrollViewer>().Single(view => view.Name == "GraphViewport");
            var card = viewport.GetVisualDescendants().OfType<AlderCard>().First();
            var label = card.GetVisualDescendants().OfType<TextBlock>().Single(text => text.Text == "Intake");
            var lightSurface = Assert.IsAssignableFrom<ISolidColorBrush>(card.Background).Color;
            var lightInk = Assert.IsAssignableFrom<ISolidColorBrush>(label.Foreground).Color;
            window.RequestedThemeVariant = ThemeVariant.Dark;
            Pump(window);
            Assert.NotEqual(lightSurface, Assert.IsAssignableFrom<ISolidColorBrush>(card.Background).Color);
            Assert.NotEqual(lightInk, Assert.IsAssignableFrom<ISolidColorBrush>(label.Foreground).Color);
        }
        finally { window.Close(); }
    }

    private static AlderWorkflowDefinition Draft() => new(Guid.NewGuid(), "Expenses",
        [new(Guid.NewGuid(), WorkflowNodeKind.Start, "Intake", 85, 40),
         new(Guid.NewGuid(), WorkflowNodeKind.End, "Audit complete", 140, 250)], []);

    private static AlderTestWindow Show(AlderWorkflowEditor editor, double width)
    {
        var window = new AlderTestWindow { Width = width, Height = 720, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        Pump(window);
        return window;
    }

    private static T Named<T>(Control root, string label) where T : Control =>
        root.GetVisualDescendants().OfType<T>().Single(item => AutomationProperties.GetName(item) == label);

    internal static Control CanvasNode(AlderWorkflowEditor editor, string name) =>
        editor.GetVisualDescendants().OfType<Decorator>().Single(node =>
            node.GetVisualParent() is WorkflowCanvas && AutomationProperties.GetName(node) is { } label &&
            label.AsSpan(label.IndexOf('，') + 1).StartsWith($"{name}，", StringComparison.Ordinal));

    private static void Click(Control item, Window window)
    {
        item.BringIntoView();
        Pump(window);
        var point = item.TranslatePoint(new Rect(item.Bounds.Size).Center, window)!.Value;
        window.MouseMove(point);
        window.MouseDown(point, MouseButton.Left);
        window.MouseUp(point, MouseButton.Left);
        Pump(window);
    }

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    private sealed class CountSaves : ICommand
    {
        public int Executions { get; private set; }
        public object? LastParameter { get; private set; }
        public bool CanExecute(object? parameter) => true;
        public void Execute(object? parameter)
        {
            LastParameter = parameter;
            Executions++;
        }
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
