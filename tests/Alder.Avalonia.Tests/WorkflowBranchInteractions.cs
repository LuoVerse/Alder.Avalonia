using System.Windows.Input;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowBranchInteractions
{
    [AvaloniaFact]
    public void ParallelOutputsCreatedInTheInspectorStayIndependentlyEditableAfterSaving()
    {
        var editor = CreateEditor();
        AlderWorkflowDefinition? saved = null;
        editor.SaveCommand = new SaveDraft(snapshot => saved = snapshot);
        var window = new AlderTestWindow { Width = 1200, Height = 760, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        Pump();

        try
        {
            WorkflowPlacementInteractions.Place(editor, window, "添加条件分支节点", new Point(415, 215));
            Input("节点名称", "费用分流");
            WorkflowPlacementInteractions.Place(editor, window, "添加会签审批节点", new Point(470, 460));
            Input("节点名称", "财务会签");
            var roles = Field<AlderAutocomplete>("会签角色");
            roles.SelectedItems = new List<object?> { roles.Items[0] };
            Choose("下一步", "流程结束");

            SelectOnCanvas("费用分流");
            var gate = editor.Workflow!.Value.Nodes.Single(node => node.Name == "费用分流");
            Assert.DoesNotContain(editor.Workflow.Value.Edges, edge => edge.From == gate.Id);
            Click("高级分支配置");
            Click("添加条件线");
            Input("出线名称", "大额");
            Input("出线编码", "large");
            Choose("目标节点", "财务会签");
            Field<AlderNumberField>("优先级").Value = 10;
            var fieldPicker = Field<AlderSelect>("判断字段");
            fieldPicker.BringIntoView();
            Pump();
            fieldPicker.GetVisualDescendants().OfType<Button>().Single(button => button.Name == "PART_Trigger").Focus();
            Press(PhysicalKey.F4);
            Assert.True(fieldPicker.IsDropDownOpen);
            Press(PhysicalKey.Home);
            Press(PhysicalKey.Enter);
            Assert.False(fieldPicker.IsDropDownOpen);
            Assert.Equal("审批金额", fieldPicker.SelectionText);
            Choose("比较方式", "大于（>）");
            Input("比较值", "100000");
            var amount = Field<AlderInput>("比较值");
            var unit = Assert.IsType<Border>(amount.InnerRightContent);
            Assert.Equal("CNY", Assert.IsAssignableFrom<TextBlock>(unit.Child).Text);
            Assert.Equal("单位：CNY", AutomationProperties.GetHelpText(amount));

            Click("添加条件线");
            Input("出线名称", "特殊开支");
            Input("出线编码", "special");
            Choose("目标节点", "财务会签");
            Field<AlderNumberField>("优先级").Value = 3;
            Choose("条件组合", "任一满足");
            Choose("判断字段", "费用类别");
            Choose("比较方式", "属于集合（∈）");
            var values = Field<AlderSelect>("比较值");
            values.SelectedItems = new List<object?> { values.Items[0], values.Items[1] };
            Click("添加判断条件");
            Choose("判断字段", "费用类别", 1);
            Choose("比较值", "差旅", 1);
            Click("添加默认线");
            Assert.False(Field<AlderButton>("添加默认线").IsEnabled);
            Choose("目标节点", "流程结束");
            Assert.Empty(editor.ValidateWorkflow());

            var save = Field<AlderButton>("保存");
            var point = save.TranslatePoint(new Rect(save.Bounds.Size).Center, window)!.Value;
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump();
            var snapshot = Assert.IsType<AlderWorkflowDefinition>(saved);
            var approval = Assert.Single(snapshot.Nodes, node => node.Kind == WorkflowNodeKind.Countersign);
            var signer = Assert.Single(approval.Signers);
            Assert.Equal(WorkflowAssigneeKind.Role, signer.Kind);
            Assert.Equal("finance", signer.Id);
            Assert.Equal(2, snapshot.Edges.Count(edge => edge.To == approval.Id));

            editor = CreateEditor();
            editor.Workflow = AlderWorkflowDefinition.FromJson(snapshot.ToJson());
            window.Content = editor;
            Pump();
            SelectOnCanvas("费用分流");
            Choose("出线", "3 · 特殊开支（special）");
            Assert.Equal("任一满足", Field<AlderSelect>("条件组合").SelectionText);
            Assert.Equal(new[] { "travel", "asset" }, Field<AlderSelect>("比较值").SelectedItems!
                .Cast<WorkflowEnumOption>().Select(option => option.Id));
            Choose("比较值", "资产", 1);
            Choose("出线", "10 · 大额（large）");
            Assert.Equal("100000", Field<AlderInput>("比较值").Text);
            Input("比较值", "200000");
            var edited = editor.Workflow!.Value;
            var special = Assert.Single(edited.Edges, edge => edge.Code == "special");
            Assert.Equal(approval.Id, special.To);
            Assert.Equal(3, special.Priority);
            Assert.Equal(WorkflowConditionMatch.Any, special.MatchMode);
            Assert.Equal(new[] { "travel", "asset" }, special.Conditions[0].Values.ToArray());
            Assert.Equal("asset", special.Conditions[1].Value);
            var large = Assert.Single(edited.Edges, edge => edge.Code == "large");
            Assert.Equal("amountCny", Assert.Single(large.Conditions).FieldKey);
            Assert.Equal("200000", large.Conditions[0].Value);

            // Duplicate codes can occur while typing. Switching branches must still select the exact occurrence.
            Input("出线编码", "special");
            Choose("出线", "3 · 特殊开支（special）");
            Click("删除条件 1");
            Assert.Equal("asset", Assert.Single(editor.Workflow.Value.Edges.Single(edge => edge.Priority == 3).Conditions).Value);
            Assert.Equal("200000", Assert.Single(editor.Workflow.Value.Edges.Single(edge => edge.Priority == 10).Conditions).Value);
            Click("删除出线");
            Assert.DoesNotContain(editor.Workflow.Value.Edges, edge => edge.Name == "特殊开支");
            Assert.Contains(editor.Workflow.Value.Edges, edge => edge.Name == "大额");
        }
        finally { window.Close(); }

        void Pump()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }

        void Press(PhysicalKey key)
        {
            window.KeyPressQwerty(key, RawInputModifiers.None);
            window.KeyReleaseQwerty(key, RawInputModifiers.None);
            Pump();
        }

        T Field<T>(string name, int index = 0) where T : Control =>
            editor.GetVisualDescendants().OfType<T>().Where(item => AutomationProperties.GetName(item) == name).ElementAt(index);

        void SelectOnCanvas(string name)
        {
            var node = WorkflowLayoutInteractions.CanvasNode(editor, name);
            var point = node.TranslatePoint(new Rect(node.Bounds.Size).Center, window)!.Value;
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump();
        }

        void Click(string label)
        {
            var button = Field<AlderButton>(label);
            Assert.True(button.IsEffectivelyEnabled);
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Pump();
        }

        void Input(string name, string text)
        {
            Field<AlderInput>(name).Text = text;
            Pump();
        }

        void Choose(string name, string label, int ordinal = 0)
        {
            var picker = Field<AlderSelect>(name, ordinal);
            picker.SelectedItem = Assert.Single(picker.Items.Cast<object>(),
                item => (picker.TextSelector?.Invoke(item) ?? item.ToString()) == label);
            Pump();
        }
    }

    [AvaloniaFact]
    public void SingleConditionAuthorsYesAndNoTargetsWithoutChangingExistingEdgeMetadata()
    {
        var gate = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Condition, "Amount", 40, 25);
        var done = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "Done", 330, 150);
        var original = new AlderWorkflowEdge(gate.Id, WorkflowRoute.Match, Guid.Empty)
        {
            Code = "threshold-42", Name = "经费超限", Priority = 17, MatchMode = WorkflowConditionMatch.Any, Conditions = []
        };
        var editor = CreateEditor();
        editor.Workflow = new(Guid.NewGuid(), "Draft", [gate, done], [original]);
        var window = new AlderTestWindow { Width = 1344, Height = 756, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump();
            Assert.Single(editor.GetWorkflow().Edges);
            Assert.Empty(editor.GetWorkflow().Edges[0].Conditions);
            Assert.DoesNotContain(editor.GetVisualDescendants().OfType<AlderSelect>(), control => AutomationProperties.GetName(control) == "出线");
            Assert.DoesNotContain(editor.GetVisualDescendants().OfType<AlderButton>(), control => AutomationProperties.GetName(control) == "添加条件线");
            Assert.Contains(editor.GetVisualDescendants().OfType<AlderChip>(), chip => Equals(chip.Content, "满足条件（是）"));
            Assert.Contains(editor.GetVisualDescendants().OfType<AlderChip>(), chip => Equals(chip.Content, "不满足条件（否）"));

            var fields = Named<AlderSelect>("条件类型");
            fields.SelectedItem = fields.Items.Cast<WorkflowConditionOption>().Single(field => field.Id == "amountCny");
            Pump();
            var operators = Named<AlderSelect>("比较关系");
            operators.SelectedItem = "大于等于（≥）";
            Pump();
            var value = Named<AlderInput>("对比数值");
            value.Text = "50000";
            Assert.Equal("CNY", Assert.IsAssignableFrom<TextBlock>(Assert.IsType<Border>(value.InnerRightContent).Child).Text);
            var noTarget = editor.GetVisualDescendants().OfType<AlderSelect>().Single(item => item.Name == "ConditionNoTarget");
            var scroll = noTarget.GetVisualAncestors().OfType<AlderScrollViewer>().First();
            Assert.True(noTarget.TranslatePoint(new Point(0, noTarget.Bounds.Height), scroll)!.Value.Y <= scroll.Bounds.Height,
                "Both paths must fit above the fixed action footer at the reference size.");
            foreach (string name in new[] { "ConditionNoTarget", "ConditionYesTarget" })
            {
                var target = editor.GetVisualDescendants().OfType<AlderSelect>().Single(select => select.Name == name);
                target.SelectedItem = target.Items.Cast<object>().Single(item => target.TextSelector!(item) == done.Name);
            }
            var saved = editor.GetWorkflow();
            var yes = Assert.Single(saved.Edges, edge => edge.Route == WorkflowRoute.Match);
            var no = Assert.Single(saved.Edges, edge => edge.Route == WorkflowRoute.Otherwise);
            Assert.Equal((original.Code, original.Name, original.Priority, original.MatchMode, done.Id),
                (yes.Code, yes.Name, yes.Priority, yes.MatchMode, yes.To));
            Assert.Equal(done.Id, no.To);
            Assert.NotEqual(yes.Code, no.Code);
            var rule = Assert.Single(yes.Conditions);
            Assert.Equal(("amountCny", WorkflowConditionOperator.AtLeast, "50000"), (rule.FieldKey, rule.Operator, rule.Value));

            editor = CreateEditor();
            editor.Workflow = AlderWorkflowDefinition.FromJson(saved.ToJson());
            window.Content = editor;
            Pump();
            Assert.Equal("50000", Named<AlderInput>("对比数值").Text);
            Click("高级分支配置");
            Assert.Equal(original.Code, Named<AlderInput>("出线编码").Text);
            Assert.Equal(original.Name, Named<AlderInput>("出线名称").Text);
            Click("返回单条件配置");
            Assert.Equal(saved.ToJson(), editor.GetWorkflow().ToJson());
        }
        finally { window.Close(); }

        T Named<T>(string label) where T : Control => editor.GetVisualDescendants().OfType<T>()
            .Single(control => AutomationProperties.GetName(control) == label);

        void Click(string label)
        {
            var control = Named<AlderButton>(label);
            control.BringIntoView();
            Pump();
            var point = control.TranslatePoint(new Rect(control.Bounds.Size).Center, window)!.Value;
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump();
        }

        void Pump()
        {
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            AvaloniaHeadlessPlatform.ForceRenderTimerTick();
            Dispatcher.UIThread.RunJobs();
        }
    }

    private static AlderWorkflowEditor CreateEditor() => new()
    {
        ShowRejectRoutes = false, ShowApprovalDeadlines = false,
        UserItems = new[] { new WorkflowAssigneeOption("alice", "Alice") },
        RoleItems = new[] { new WorkflowAssigneeOption("finance", "财务") },
        ConditionalTypes = new WorkflowConditionOption[]
        {
            new("amountCny", "审批金额", WorkflowConditionValueKind.Number) { Unit = "CNY" },
            new("category", "费用类别", WorkflowConditionValueKind.Enum) { Options = [new("travel", "差旅"), new("asset", "资产")] }
        }
    };

    private sealed class SaveDraft(Action<AlderWorkflowDefinition> receive) : ICommand
    {
        public event EventHandler? CanExecuteChanged { add { } remove { } }
        public bool CanExecute(object? parameter) => parameter is AlderWorkflowDefinition;
        public void Execute(object? parameter) => receive((AlderWorkflowDefinition)parameter!);
    }
}
