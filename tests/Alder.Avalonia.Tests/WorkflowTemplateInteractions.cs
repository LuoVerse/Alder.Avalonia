using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Xunit;

namespace Alder.Avalonia.Tests;

public sealed class WorkflowTemplateInteractions
{
    [AvaloniaFact]
    public void CatalogMemberBindingsSupplySavedApprovalIdAndNameForEachType()
    {
        var node = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.SingleApproval, "Review", 60, 140,
            Assignee: new(WorkflowAssigneeKind.Person));
        var host = new CatalogHost { Workflow = new(Guid.NewGuid(), "Approval", [node], []) };
        var editor = CreateEditor();
        var window = new AlderTestWindow { Width = 1280, Height = 820, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump(window);
            var people = Field<AlderAutocomplete>("审批人员");
            Assert.Same(host.Users[0], Assert.Single(people.Items));
            people.SelectedItem = host.Users[0];
            Assert.Equal("Chen Lin", people.SelectionText);
            AssertApproval(Save(), WorkflowApprovalType.User, "User", "42", "Chen Lin");

            Field<AlderRadioGroup>("审批对象类型").SelectedKeys = ["Role"];
            Pump(window);
            var roles = Field<AlderAutocomplete>("审批角色");
            roles.SelectedItem = Assert.Single(roles.Items);
            Assert.Equal("Finance team", roles.SelectionText);
            AssertApproval(Save(), WorkflowApprovalType.Role, "role", "42", "Finance team");

            host.Roles[0] = host.Roles[0] with { RoleName = "Finance directors" };
            Pump(window);
            Assert.Equal("Finance directors", Field<AlderAutocomplete>("审批角色").SelectionText);
            var json = Save().ToJson();
            host.Workflow = AlderWorkflowDefinition.FromJson(json);
            editor = CreateEditor();
            window.Content = editor;
            Pump(window);
            Assert.Same(host.Roles[0], Field<AlderAutocomplete>("审批角色").SelectedItem);
            AssertApproval(Save(), WorkflowApprovalType.Role, "role", "42", "Finance directors");
        }
        finally { window.Close(); }

        AlderWorkflowEditor CreateEditor()
        {
            var control = new AlderWorkflowEditor
            {
                DataContext = host,
                UserKey = nameof(UserDirectoryItem.AccountNumber),
                RoleKey = nameof(RoleDirectoryItem.SecurityCode),
                UserDisplayMemberPath = nameof(UserDirectoryItem.AccountNumber),
                RoleDisplayMemberPath = nameof(RoleDirectoryItem.SecurityCode),
                UserDisplayMemberBinding = new Binding(nameof(UserDirectoryItem.FullName)),
                RoleDisplayMemberBinding = new Binding(nameof(RoleDirectoryItem.RoleName))
            };
            control.Bind(AlderWorkflowEditor.WorkflowProperty, new Binding(nameof(CatalogHost.Workflow)));
            control.Bind(AlderWorkflowEditor.UserItemsProperty, new Binding(nameof(CatalogHost.Users)));
            control.Bind(AlderWorkflowEditor.RoleItemsProperty, new Binding(nameof(CatalogHost.Roles)));
            control.Bind(AlderWorkflowEditor.SaveCommandProperty, new Binding(nameof(CatalogHost.Save)));
            return control;
        }

        T Field<T>(string label) where T : Control => editor.GetVisualDescendants().OfType<T>()
            .Single(item => AutomationProperties.GetName(item) == label);

        AlderWorkflowDefinition Save()
        {
            var point = Center(Field<AlderButton>("保存"), window);
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump(window);
            return host.Saved!.Value;
        }

        static void AssertApproval(AlderWorkflowDefinition snapshot, WorkflowApprovalType type, string jsonType, string id, string name)
        {
            var approval = Assert.Single(snapshot.Nodes);
            Assert.Equal(type, approval.ApprovalType);
            Assert.Equal(new AlderWorkflowApprovalObject(id, name), approval.ApprovalObject);
            using var document = JsonDocument.Parse(snapshot.ToJson());
            var node = document.RootElement.GetProperty("nodes")[0];
            Assert.Equal(jsonType, node.GetProperty("approvalType").GetString());
            var target = node.GetProperty("approvalObject");
            Assert.Equal(2, target.EnumerateObject().Count());
            Assert.Equal(id, target.GetProperty("Id").GetString());
            Assert.Equal(name, target.GetProperty("Name").GetString());
        }
    }

    [AvaloniaFact]
    public void BoundDraftCapturesCanvasAndDirectoryEditsAcrossEditorInstances()
    {
        var host = new Host { Workflow = new(Guid.NewGuid(), "Expense", [], []) };
        var editor = BindEditor(host);
        var window = new AlderTestWindow { Width = 1280, Height = 820, Content = editor };
        AlderMotion.SetReduced(window, true);
        window.Show();
        try
        {
            Pump(window);
            WorkflowPlacementInteractions.Place(editor, window, "添加开始节点", new Point(165, 90));
            WorkflowPlacementInteractions.Place(editor, window, "添加单人审批节点", new Point(380, 230));
            Field<AlderInput>("节点名称").Text = "Manager";
            Assert.DoesNotContain(editor.GetVisualDescendants().OfType<AlderSegment>(),
                field => AutomationProperties.GetName(field) == "审批分类");
            AssertNoApprovalMode();
            var singleRole = Field<AlderAutocomplete>("审批角色");
            Assert.Equal(SelectionMode.Single, singleRole.SelectionMode);
            singleRole.SelectedItem = Assert.Single(singleRole.Items);
            Assert.Equal(WorkflowAssigneeKind.Role, host.Workflow!.Value.Nodes.Single(node => node.Name == "Manager").Assignee?.Kind);
            var directory = Field<AlderRadioGroup>("审批对象类型");
            ClickControl(directory.Children.OfType<AlderRadioButton>().Single(item => Equals(item.Content, "指定人员")));
            var singlePerson = Field<AlderAutocomplete>("审批人员");
            Assert.Equal(SelectionMode.Single, singlePerson.SelectionMode);
            singlePerson.SelectedItem = Assert.Single(singlePerson.Items);

            WorkflowPlacementInteractions.Place(editor, window, "添加会签审批节点", new Point(570, 340));
            Field<AlderInput>("节点名称").Text = "Finance";
            AssertNoApprovalMode();
            var roles = Field<AlderAutocomplete>("会签角色");
            Assert.Equal(SelectionMode.Multiple, roles.SelectionMode);
            SelectFirst(roles);
            WorkflowPlacementInteractions.Place(editor, window, "添加抄送节点", new Point(380, 467));
            var people = Field<AlderAutocomplete>("抄送人员");
            SelectFirst(people);
            WorkflowPlacementInteractions.Place(editor, window, "添加结束节点", new Point(380, 602));
            Assert.Empty(editor.ValidateWorkflow());

            var initial = host.Workflow!.Value.Nodes.Single(node => node.Name == "Finance");
            var card = editor.GetVisualDescendants().OfType<Decorator>().Single(item =>
                AutomationProperties.GetName(item)?.StartsWith("会签审批，Finance，", StringComparison.Ordinal) == true);
            var from = Center(card, window);
            var to = from + new Vector(42, 36);
            window.MouseMove(from);
            window.MouseDown(from, MouseButton.Left);
            window.MouseMove(to);
            window.MouseUp(to, MouseButton.Left);
            Pump(window);
            var moved = host.Workflow.Value.Nodes.Single(node => node.Id == initial.Id);
            Assert.True(moved.X > initial.X && moved.Y > initial.Y);
            Assert.Equal("Finance", moved.Name);
            Assert.Single(moved.Signers);
            Assert.DoesNotContain(host.Workflow.Value.Edges, edge => edge.Route == WorkflowRoute.Reject);
            Assert.False(moved.Deadline!.Enabled);

            host.Roles[0] = new("finance", "Finance directors");
            host.Users[0] = new("chao", "Chao Li");
            Pump(window);
            Click("保存");
            var saved = host.Saved!.Value;
            var approval = saved.Nodes.Single(node => node.Id == initial.Id);
            Assert.Equal(WorkflowNodeKind.Countersign, approval.Kind);
            var manager = Assert.Single(saved.Nodes, node => node.Kind == WorkflowNodeKind.SingleApproval);
            Assert.Equal(new AlderWorkflowAssignee(WorkflowAssigneeKind.Person, "chao", "Chao Li"), manager.Assignee);
            Assert.Equal(new AlderWorkflowAssignee(WorkflowAssigneeKind.Role, "finance", "Finance directors"), Assert.Single(approval.Signers));
            Assert.Null(approval.ApprovalCategory);
            var copy = saved.Nodes.Single(node => node.Kind == WorkflowNodeKind.Copy);
            Assert.Equal(new AlderWorkflowAssignee(WorkflowAssigneeKind.Person, "chao", "Chao Li"), Assert.Single(copy.CopyRecipients));
            Assert.Equal(moved.X, approval.X);
            Assert.Equal(moved.Y, approval.Y);

            host.Roles.Clear();
            Pump(window);
            Assert.Equal(Assert.Single(approval.Signers),
                Assert.Single(editor.GetWorkflow().Nodes.Single(node => node.Id == approval.Id).Signers));
            var legacy = saved with { Nodes = saved.Nodes.Replace(approval, approval with { ApprovalCategory = "finance" }) };
            host.Workflow = AlderWorkflowDefinition.FromJson(legacy.ToJson());
            editor = BindEditor(host);
            window.Content = editor;
            Pump(window);
            ClickControl(WorkflowLayoutInteractions.CanvasNode(editor, "Finance"));
            var missing = Field<AlderAutocomplete>("会签角色");
            Assert.Contains("不可用", missing.SelectionText);
            Assert.Contains(editor.ValidateWorkflow(), issue => issue.Contains("不可用"));
            Field<AlderInput>("节点名称").Text = "Review expenses";
            Click("保存");
            var reopened = host.Saved!.Value.Nodes.Single(node => node.Id == initial.Id);
            Assert.Equal("Review expenses", reopened.Name);
            Assert.Equal("finance", reopened.ApprovalCategory);
            Assert.Equal(Assert.Single(approval.Signers), Assert.Single(reopened.Signers));
            Assert.Equal(moved.X, reopened.X);
            Assert.Equal(moved.Y, reopened.Y);
            host.Roles.Add(new("finance", "Finance committee"));
            Pump(window);
            Assert.Equal("Finance committee", Field<AlderAutocomplete>("会签角色").SelectionText);
            Assert.Empty(editor.ValidateWorkflow());
        }
        finally { window.Close(); }

        T Field<T>(string label) where T : Control => editor.GetVisualDescendants().OfType<T>()
            .Single(item => AutomationProperties.GetName(item) == label);

        void Click(string label) => ClickControl(Field<AlderButton>(label));

        void AssertNoApprovalMode() => Assert.DoesNotContain(editor.GetVisualDescendants().OfType<AlderRadioGroup>(),
            field => AutomationProperties.GetName(field) == "审批模式");

        void SelectFirst(AlderAutocomplete picker)
        {
            picker.BringIntoView();
            Pump(window);
            picker.IsDropDownOpen = true;
            Pump(window);
            window.KeyPressQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
            window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);
            picker.IsDropDownOpen = false;
            Pump(window);
            Assert.Single(picker.SelectedItems!.Cast<object>());
        }

        void ClickControl(Control control)
        {
            control.BringIntoView();
            Pump(window);
            var point = Center(control, window);
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump(window);
        }
    }

    [AvaloniaFact]
    public void CountersignDirectorySwitchesClearOtherKindsAndSaveTheSelectedDirectory()
    {
        var person = new AlderWorkflowAssignee(WorkflowAssigneeKind.Person, "chao", "Chao");
        var approval = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.Countersign, "Review", 0, 0, Signers: [person]);
        var host = new Host { Workflow = new(Guid.NewGuid(), "Countersignature", [approval], []) };
        host.Roles.Add(new("risk", "Risk"));
        var editor = BindEditor(host);
        var window = new AlderTestWindow { Width = 1220, Height = 800, Content = editor };
        window.Show();
        try
        {
            Pump(window);
            Assert.Equal("Person", Assert.Single(Group().SelectedKeys));
            Assert.Equal("Chao", CurrentDirectory("会签人员").SelectionText);
            Switch("角色");
            var draft = editor.GetWorkflow();
            Assert.Empty(draft.Nodes[0].Signers);
            Assert.Equal(WorkflowApprovalType.Role, draft.Nodes[0].ApprovalType);
            Reload(AlderWorkflowDefinition.FromJson(draft.ToJson()));
            Assert.Equal("Role", Assert.Single(Group().SelectedKeys));
            var roles = CurrentDirectory("会签角色");
            Assert.Empty(roles.SelectedItems!.Cast<object>());
            roles.SelectedItems = roles.Items.Cast<object>().ToList();
            ClickAction("保存");
            var saved = host.Saved!.Value;
            Assert.Equal(WorkflowApprovalType.Role, saved.Nodes[0].ApprovalType);
            Assert.Equal(new[] { "finance", "risk" }, saved.Nodes[0].Signers.Select(signer => signer.Id));
            Reload(AlderWorkflowDefinition.FromJson(saved.ToJson()));
            Assert.Equal(2, CurrentDirectory("会签角色").SelectedItems!.Count);
            host.Roles[0] = new("finance", "Finance team");
            Pump(window);
            Assert.Contains("Finance team", CurrentDirectory("会签角色").SelectionText);
            Switch("人员");
            Assert.Equal(WorkflowApprovalType.User, editor.GetWorkflow().Nodes[0].ApprovalType);
            Assert.Empty(CurrentDirectory("会签人员").SelectedItems!.Cast<object>());
            Assert.Empty(editor.GetWorkflow().Nodes[0].Signers);
            ClickAction("撤销");
            Assert.Equal(2, CurrentDirectory("会签角色").SelectedItems!.Count);
        }
        finally { window.Close(); }

        AlderRadioGroup Group() => editor.GetVisualDescendants().OfType<AlderRadioGroup>()
            .Single(group => AutomationProperties.GetName(group) == "会签对象类型");

        AlderAutocomplete CurrentDirectory(string label)
        {
            var picker = Assert.Single(editor.GetVisualDescendants().OfType<AlderAutocomplete>(),
                candidate => candidate.SelectionMode == SelectionMode.Multiple && candidate.IsEffectivelyVisible);
            Assert.Equal(label, AutomationProperties.GetName(picker));
            return picker;
        }

        void Switch(string label) => Click(Group().Children.OfType<AlderRadioButton>().Single(item => Equals(item.Content, $"指定{label}")));

        void ClickAction(string label) => Click(editor.GetVisualDescendants().OfType<AlderButton>()
            .Single(button => AutomationProperties.GetName(button) == label));

        void Reload(AlderWorkflowDefinition definition)
        {
            host.Workflow = definition;
            editor = BindEditor(host);
            window.Content = editor;
            Pump(window);
        }

        void Click(Control control)
        {
            var point = Center(control, window);
            window.MouseMove(point);
            window.MouseDown(point, MouseButton.Left);
            window.MouseUp(point, MouseButton.Left);
            Pump(window);
        }
    }

    [AvaloniaFact]
    public void HidingExistingApprovalSettingsPreservesTheirCodesTargetsAndValues()
    {
        var approval = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.SingleApproval, "Review", 120, 140,
            Assignee: new(WorkflowAssigneeKind.Role, "finance"), Deadline: new(true, 72, WorkflowTimeoutAction.Return));
        var end = new AlderWorkflowNode(Guid.NewGuid(), WorkflowNodeKind.End, "End", 120, 400);
        var editor = new AlderWorkflowEditor
        {
            Workflow = new(Guid.NewGuid(), "Draft", [approval, end],
                [new(approval.Id, WorkflowRoute.Reject, end.Id) { Code = "decline", Name = "Declined" }])
        };
        var window = new AlderTestWindow { Width = 1100, Height = 640, Content = editor };
        window.Show();
        try
        {
            Pump(window);
            Assert.True(editor.ShowRejectRoutes && editor.ShowApprovalDeadlines);
            Assert.Contains(editor.GetVisualDescendants().OfType<Grid>(), field => AutomationProperties.GetName(field) == "拒绝");
            Assert.Contains(editor.GetVisualDescendants().OfType<AlderSwitch>(), toggle => AutomationProperties.GetName(toggle) == "启用审批时限");
            editor.ShowRejectRoutes = false;
            editor.ShowApprovalDeadlines = false;
            Pump(window);
            Assert.DoesNotContain(editor.GetVisualDescendants().OfType<Grid>(), field => AutomationProperties.GetName(field) == "拒绝");
            Assert.DoesNotContain(editor.GetVisualDescendants().OfType<AlderSwitch>(), toggle => AutomationProperties.GetName(toggle) == "启用审批时限");
            var draft = AlderWorkflowDefinition.FromJson(editor.GetWorkflow().ToJson());
            var reject = Assert.Single(draft.Edges);
            Assert.Equal(("decline", "Declined", end.Id, WorkflowRoute.Reject), (reject.Code, reject.Name, reject.To, reject.Route));
            Assert.Equal(72, draft.Nodes[0].Deadline!.Hours);
            Assert.True(draft.Nodes[0].Deadline!.Enabled);
            Assert.Equal(WorkflowTimeoutAction.Return, draft.Nodes[0].Deadline!.Action);
        }
        finally { window.Close(); }
    }

    private static AlderWorkflowEditor BindEditor(Host host)
    {
        var editor = new AlderWorkflowEditor { DataContext = host, ShowRejectRoutes = false, ShowApprovalDeadlines = false };
        editor.Bind(AlderWorkflowEditor.WorkflowProperty, new Binding(nameof(Host.Workflow)));
        editor.Bind(AlderWorkflowEditor.SaveCommandProperty, new Binding(nameof(Host.Save)));
        editor.Bind(AlderWorkflowEditor.RoleItemsProperty, new Binding(nameof(Host.Roles)));
        editor.Bind(AlderWorkflowEditor.UserItemsProperty, new Binding(nameof(Host.Users)));
        return editor;
    }

    private static Point Center(Control item, Window window) =>
        item.TranslatePoint(new Rect(item.Bounds.Size).Center, window)!.Value;

    private static void Pump(Window window)
    {
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        AvaloniaHeadlessPlatform.ForceRenderTimerTick();
        Dispatcher.UIThread.RunJobs();
    }

    public sealed class Host : ICommand
    {
        public AlderWorkflowDefinition? Workflow { get; set; }
        public AlderWorkflowDefinition? Saved { get; private set; }
        public ObservableCollection<WorkflowAssigneeOption> Roles { get; } = [new("finance", "Finance")];
        public ObservableCollection<WorkflowAssigneeOption> Users { get; } = [new("chao", "Chao")];
        public ICommand Save => this;
        public bool CanExecute(object? parameter) => parameter is AlderWorkflowDefinition;
        public void Execute(object? parameter) => Saved = Assert.IsType<AlderWorkflowDefinition>(parameter);
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }

    public sealed record UserDirectoryItem(int AccountNumber, string FullName);
    public sealed record RoleDirectoryItem(string SecurityCode, string RoleName);

    public sealed class CatalogHost : ICommand
    {
        public AlderWorkflowDefinition? Workflow { get; set; }
        public AlderWorkflowDefinition? Saved { get; private set; }
        public ObservableCollection<UserDirectoryItem> Users { get; } = [new(42, "Chen Lin")];
        public ObservableCollection<RoleDirectoryItem> Roles { get; } = [new("42", "Finance team")];
        public ICommand Save => this;
        public bool CanExecute(object? parameter) => parameter is AlderWorkflowDefinition;
        public void Execute(object? parameter) => Saved = Assert.IsType<AlderWorkflowDefinition>(parameter);
        public event EventHandler? CanExecuteChanged { add { } remove { } }
    }
}
