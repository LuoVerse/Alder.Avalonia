using System.Windows.Input;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

/// <summary>Edits a workflow graph and sends immutable workflow snapshots to the host's save command.</summary>
public sealed partial class AlderWorkflowEditor : UserControl
{
    /// <summary>Identifies the <see cref="Workflow"/> Avalonia property.</summary>
    public static readonly StyledProperty<AlderWorkflowDefinition?> WorkflowProperty =
        AvaloniaProperty.Register<AlderWorkflowEditor, AlderWorkflowDefinition?>(nameof(Workflow), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the <see cref="SaveCommand"/> Avalonia property.</summary>
    public static readonly StyledProperty<ICommand?> SaveCommandProperty =
        AvaloniaProperty.Register<AlderWorkflowEditor, ICommand?>(nameof(SaveCommand));

    /// <summary>Identifies the <see cref="ExportCommand"/> Avalonia property.</summary>
    public static readonly StyledProperty<ICommand?> ExportCommandProperty =
        AvaloniaProperty.Register<AlderWorkflowEditor, ICommand?>(nameof(ExportCommand));

    /// <summary>Identifies the <see cref="ShowRejectRoutes"/> property.</summary>
    public static readonly StyledProperty<bool> ShowRejectRoutesProperty =
        AvaloniaProperty.Register<AlderWorkflowEditor, bool>(nameof(ShowRejectRoutes), true);

    /// <summary>Identifies the <see cref="ShowApprovalDeadlines"/> property.</summary>
    public static readonly StyledProperty<bool> ShowApprovalDeadlinesProperty =
        AvaloniaProperty.Register<AlderWorkflowEditor, bool>(nameof(ShowApprovalDeadlines), true);

    /// <summary>Identifies the <see cref="ShowAdvancedBranchConfiguration"/> property.</summary>
    public static readonly StyledProperty<bool> ShowAdvancedBranchConfigurationProperty =
        AvaloniaProperty.Register<AlderWorkflowEditor, bool>(nameof(ShowAdvancedBranchConfiguration), true);

    /// <summary>Identifies the <see cref="AllowedTimeoutActions"/> property.</summary>
    public static readonly StyledProperty<IReadOnlyList<WorkflowTimeoutAction>?> AllowedTimeoutActionsProperty =
        AvaloniaProperty.Register<AlderWorkflowEditor, IReadOnlyList<WorkflowTimeoutAction>?>(nameof(AllowedTimeoutActions));

    /// <summary>Identifies the <see cref="RestrictTimeoutTargetsToApprovals"/> property.</summary>
    public static readonly StyledProperty<bool> RestrictTimeoutTargetsToApprovalsProperty =
        AvaloniaProperty.Register<AlderWorkflowEditor, bool>(nameof(RestrictTimeoutTargetsToApprovals));

    /// <summary>Shows approval rejection outputs and includes them in completeness checks. Existing outputs are retained when hidden.</summary>
    public bool ShowRejectRoutes { get => GetValue(ShowRejectRoutesProperty); set => SetValue(ShowRejectRoutesProperty, value); }

    /// <summary>Shows deadline settings and enables deadlines on newly created approvals.</summary>
    public bool ShowApprovalDeadlines { get => GetValue(ShowApprovalDeadlinesProperty); set => SetValue(ShowApprovalDeadlinesProperty, value); }

    /// <summary>Allows multiple branch outputs and comparison groups. When false, only a single comparison with Match and Otherwise outputs can be edited.</summary>
    public bool ShowAdvancedBranchConfiguration { get => GetValue(ShowAdvancedBranchConfigurationProperty); set => SetValue(ShowAdvancedBranchConfigurationProperty, value); }

    /// <summary>Supplies the selectable deadline policies in order. Null allows every policy supported by the node type. Replace the list to change the options.</summary>
    public IReadOnlyList<WorkflowTimeoutAction>? AllowedTimeoutActions { get => GetValue(AllowedTimeoutActionsProperty); set => SetValue(AllowedTimeoutActionsProperty, value); }

    /// <summary>Limits RouteToNode timeout destinations to other single approvals and countersignatures.</summary>
    public bool RestrictTimeoutTargetsToApprovals { get => GetValue(RestrictTimeoutTargetsToApprovalsProperty); set => SetValue(RestrictTimeoutTargetsToApprovalsProperty, value); }

    /// <summary>Gets or sets the loaded definition. Two-way bindings receive edits and completed node drags.</summary>
    public AlderWorkflowDefinition? Workflow { get => GetValue(WorkflowProperty); set => SetValue(WorkflowProperty, value); }

    /// <summary>Invoked by the Save button with the current <see cref="AlderWorkflowDefinition"/> as its parameter.</summary>
    public ICommand? SaveCommand { get => GetValue(SaveCommandProperty); set => SetValue(SaveCommandProperty, value); }

    /// <summary>Shows an Export action with this editor as its command parameter. Unconnected empty nodes must be resolved before the command is invoked.</summary>
    public ICommand? ExportCommand { get => GetValue(ExportCommandProperty); set => SetValue(ExportCommandProperty, value); }

    private readonly WorkflowCanvas canvas = new() { Name = "WorkflowCanvas" };
    private readonly AlderContentControl paletteHost = new();
    private readonly AlderContentControl inspectorHost = new();
    private readonly AlderNumberField zoomField = new()
    {
        Name = "WorkflowCanvasZoom", Width = 116, Height = 32, FontSize = 12, Padding = new Thickness(0),
        Minimum = 0, Maximum = 1.6m, Value = 1, Increment = .1m, FormatString = "P0",
        ShowButtonSpinner = true, ClipValueToMinMax = true, TextAlignment = TextAlignment.Center
    };
    private readonly StackPanel rejectionLegend;
    private readonly LayoutTransformControl scaledCanvas;
    private readonly AlderScrollViewer viewport;
    private readonly AlderButton saveButton;
    private readonly TextBlock workflowTitle = Text("", 13, weight: FontWeight.SemiBold);
    private readonly TextBlock workflowVersion = Text("", 11, "AlderMuted", FontWeight.Medium);
    private readonly TextBlock workflowBusinessProcess = Text("", 12, "AlderMuted");
    private WorkflowAssigneeSources sources = new([], []);
    private WorkflowGraph workflow = WorkflowGraph.New();
    private WorkflowNode? selected;
    private bool attached;
    private bool publishing;
    private bool fit = true;
    private bool updatingZoomField;
    private double zoom = 1;

    /// <summary>Creates an editor that can be initialized by binding a workflow and the host's catalogs.</summary>
    public AlderWorkflowEditor()
    {
        Resources.MergedDictionaries.Add(WorkflowResources.Create());
        InstallWorkflowFieldStyles();
        this[!ForegroundProperty] = new DynamicResourceExtension("AlderInk");
        selected = workflow.StartNode;
        UpdateWorkflowTitle();

        saveButton = Action("保存", ButtonVariant.Primary, "AlderIconArchive", null);
        saveButton.IsVisible = false;
        saveButton.Click += (_, _) =>
        {
            if (catalogRefreshQueued) saveButton.CommandParameter = GetWorkflow();
            FocusUnconnectedEmptyNode();
        };
        zoomField.Classes.Add("workflow-zoom");
        AutomationProperties.SetName(zoomField, "画布缩放");
        var fitShortcut = OperatingSystem.IsMacOS() ? "⌘+0" : "Ctrl+0";
        var zoomHelp = $"Ctrl + 滚轮缩放，{fitShortcut} 适应画布。";
        AutomationProperties.SetHelpText(zoomField, zoomHelp);
        AlderToolTip.SetTip(zoomField, zoomHelp);
        zoomField.ValueChanged += (_, _) =>
        {
            if (!updatingZoomField && zoomField.Value is { } scale) ChangeZoom((double)scale);
        };
        zoomField.LostFocus += (_, _) =>
        {
            if (zoomField.Value is null) UpdateZoomField();
        };

        scaledCanvas = new LayoutTransformControl
        {
            Child = canvas, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top,
            LayoutTransform = new ScaleTransform(1, 1)
        };
        viewport = Scroll(scaledCanvas, horizontal: true);
        viewport.Name = "GraphViewport";
        viewport.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
        viewport.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
        viewport.SizeChanged += (_, _) => { if (fit) FitCanvas(); };
        canvas.SizeChanged += (_, _) => { if (fit) FitCanvas(); };
        scaledCanvas.SizeChanged += (_, _) => { if (fit) PositionFittedCanvas(); };
        viewport.ScrollChanged += (_, e) =>
        {
            if (fit && (e.ExtentDelta != default || e.ViewportDelta != default)) PositionFittedCanvas();
        };

        rejectionLegend = Row(6, new LineMark { Rejected = true, VerticalAlignment = VerticalAlignment.Center }, Text("拒绝后结束", 11, "AlderMuted"));

        historyCurrent = CaptureHistory();
        const double frameStroke = 1;
        var interior = new AlderRoundedFrame { Child = BuildWorkspace() };
        var card = new AlderCard
        {
            Name = "WorkflowWorkspaceCard", Content = interior, Padding = new Thickness(0), ClipToBounds = false,
            BorderThickness = new Thickness(frameStroke),
            HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch
        };
        card[!BorderBrushProperty] = new DynamicResourceExtension("AlderBorder");
        card.PropertyChanged += (_, change) =>
        {
            if (change.Property != AlderCard.CornerRadiusProperty) return;
            var radius = change.GetNewValue<CornerRadius>();
            interior.CornerRadius = new CornerRadius(
                Math.Max(0, radius.TopLeft - frameStroke), Math.Max(0, radius.TopRight - frameStroke),
                Math.Max(0, radius.BottomRight - frameStroke), Math.Max(0, radius.BottomLeft - frameStroke));
        };
        Content = card;

        canvas.NodeSelected += SelectNode;
        canvas.NodeMoving += _ =>
        {
            fit = false;
            ResetTemplateCheck();
        };
        canvas.ExtentChanged += PreserveCanvasCamera;
        canvas.NodeDragged += () => PublishWorkflow();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        var modifier = OperatingSystem.IsMacOS() ? KeyModifiers.Meta : KeyModifiers.Control;
        if (e.Handled || e.KeyModifiers != modifier || e.Key is not (Key.D0 or Key.NumPad0)) return;
        FitCanvas();
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        attached = true;
        ReadCatalogs();
        RefreshAll();
        UpdateSaveButton();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        attached = false;
        ResetTemplateCheck();
        StopObservingCatalogs();
        base.OnDetachedFromVisualTree(e);
    }

    private void BuildInspector()
    {
        UpdateInspectorHeading(selected);
        var body = new StackPanel { Spacing = 9, Margin = new Thickness(14, 12, 14, 16) };
        if (selected is not { } node)
        {
            body.Children.Add(Text("选中画布上的节点，即可编辑属性。", 13, "AlderMuted", wrap: true));
            ReplaceInspectorContent(inspectorHost, body);
            return;
        }
        if (node.IsApproval) body.Classes.Add("workflow-approval");

        var title = Input(node.Name, "节点名称", text =>
        {
            Edit(() => node.Name = text);
            UpdateInspectorSubtitle(node);
        });
        var description = Input(node.Description ?? "", "输入节点描述", text =>
            Edit(() => node.Description = text.Length == 0 ? null : text), maxLength: 500);
        body.Children.Add(Text("基础信息", 13, weight: FontWeight.SemiBold));
        body.Children.Add(Field("节点名称", title, stacked: true));
        body.Children.Add(Field("节点描述", description, stacked: true));
        BuildNodeSettings(body, node);
        ReplaceInspectorContent(inspectorHost, body);
    }

    private void BuildNodeSettings(StackPanel body, WorkflowNode node)
    {
        switch (node.Kind)
        {
            case WorkflowNodeKind.SingleApproval:
            case WorkflowNodeKind.Countersign:
                BuildApproval(body, node);
                break;
            case WorkflowNodeKind.Condition: BuildCondition(body, node); break;
            case WorkflowNodeKind.Copy: BuildCopyRecipients(body, node); break;
            case WorkflowNodeKind.Start:
                AddSection(body, "流转链路配置");
                body.Children.Add(Field("下一步", RoutePicker(node, WorkflowRoute.Next)));
                break;
        }
    }

    private void BuildCopyRecipients(StackPanel body, WorkflowNode node)
    {
        body.Spacing = 6;
        AddSection(body, "抄送对象设置");
        var recipientField = new AlderContentControl();
        var kinds = RecipientKindChoices(node.CopyRecipientKind, kind =>
        {
            if (node.CopyRecipientKind == kind) return;
            Edit(() =>
            {
                node.CopyRecipientKind = kind;
                node.Recipients = node.Recipients.Where(recipient => recipient.Kind == kind).ToArray();
            });
            RefreshRecipients();
        });
        body.Children.Add(InspectorField("抄送对象类型", "抄送对象类型", kinds));
        body.Children.Add(recipientField);
        RefreshRecipients();

        if (node.LegacyRecipients is { } previous)
        {
            body.Children.Add(Note($"旧版抄送名单：{previous}\n请从目录重新选择对应的人员或角色，核对后清除旧名单。"));
            var clear = Action("清除旧版名单", ButtonVariant.Secondary, null,
                () => Edit(() => node.LegacyRecipients = null, rebuild: true));
            clear.HorizontalAlignment = HorizontalAlignment.Left;
            body.Children.Add(clear);
        }

        var timing = new AlderRadioGroup { Orientation = Orientation.Vertical, Spacing = 5 };
        timing.Children.Add(TimingChoice(WorkflowCopyTiming.OnArrival, "即时抄送（到达此节点立即发送）"));
        timing.Children.Add(TimingChoice(WorkflowCopyTiming.AfterPreviousNode, "前置节点完成后发送"));
        timing.SelectedKeys = [(node.CopyTiming ?? WorkflowCopyTiming.OnArrival).ToString()];
        timing.PropertyChanged += (_, change) =>
        {
            if (change.Property == AlderChoiceGroup.SelectedKeysProperty &&
                Enum.TryParse<WorkflowCopyTiming>(timing.SelectedKeys.FirstOrDefault(), out var value) && value != node.CopyTiming)
                Edit(() => node.CopyTiming = value);
        };
        body.Children.Add(InspectorField("抄送时机", "抄送时机", timing));

        AddSection(body, "流转链路配置");
        body.Children.Add(InspectorField("下一步", "抄送完成后流转至", RoutePicker(node, WorkflowRoute.Next)));

        static AlderRadioButton TimingChoice(WorkflowCopyTiming key, string text)
        {
            var item = new AlderRadioButton { Content = text, FontSize = 11 };
            item.Classes.Add("workflow-copy-timing");
            AlderChoiceGroup.SetKey(item, key.ToString());
            return item;
        }

        void RefreshRecipients()
        {
            if (node.CopyRecipientKind is not { } kind)
            {
                var people = string.Join("、", node.Recipients.Where(item => item.Kind == WorkflowAssigneeKind.Person).Select(sources.Name));
                var roles = string.Join("、", node.Recipients.Where(item => item.Kind == WorkflowAssigneeKind.Role).Select(sources.Name));
                ReplaceInspectorContent(recipientField, Note($"旧版名单含两种类型，选择后保留对应名单。\n人员：{people}\n角色：{roles}"));
                return;
            }

            string label = kind == WorkflowAssigneeKind.Role ? "抄送角色" : "抄送人员";
            var picker = MultiAssigneePicker(kind, node.Recipients, "选择" + label, recipients => node.Recipients = recipients,
                showTags: true);
            ReplaceInspectorContent(recipientField, InspectorField(label, "抄送人员／角色选择", picker,
                picker.Items.Count == 0 ? "此目录暂无可选对象。" : null));
        }
    }

    private void AddSignerFields(StackPanel body, WorkflowNode node)
    {
        var field = new AlderContentControl();
        var initial = node.SignerKind ?? sources.DefaultSignerKind;
        body.Children.Add(InspectorField("会签对象类型", "会签对象类型", RecipientKindChoices(initial, kind =>
        {
            if (node.SignerKind == kind) return;
            Edit(() =>
            {
                node.SignerKind = kind;
                node.Signers = [];
            });
            ShowDirectory(kind);
        })));
        body.Children.Add(field);
        ShowDirectory(initial);

        void ShowDirectory(WorkflowAssigneeKind kind)
        {
            var label = kind == WorkflowAssigneeKind.Role ? "会签角色" : "会签人员";
            var picker = MultiAssigneePicker(kind, node.Signers, "选择" + label, updated =>
            {
                if (node.SignerKind is { } selectedKind && selectedKind != kind) return;
                node.SignerKind = kind;
                node.Signers = updated;
            });
            ReplaceInspectorContent(field, InspectorField(label, "会签人员或角色", picker, picker.Items.Count == 0 ? "此目录暂无可选对象。" : null));
        }
    }

    private AlderAutocomplete MultiAssigneePicker(WorkflowAssigneeKind kind, AlderWorkflowAssignee[] selections, string placeholder,
        Action<AlderWorkflowAssignee[]> update, bool showTags = false)
    {
        var options = AssigneeOptions(kind, selections);
        var byId = options.ToDictionary(option => option.Id, StringComparer.Ordinal);
        var previous = selections.ToDictionary(selection => selection.Id!, StringComparer.Ordinal);
        var picker = AssigneePicker(kind, options, placeholder, out var items);
        picker.ShowSelectionTags = showTags;
        picker.UseCompactSelectionTags = showTags;
        if (showTags) picker.Classes.Add("workflow-compact-selection-tags");
        picker.SelectionMode = SelectionMode.Multiple;
        picker.SelectedItems = selections.Select(selection => byId[selection.Id!].PickerItem).ToList();
        picker.ShowClearButton = true;
        picker.SelectionChanged += (_, e) =>
        {
            if (!ReferenceEquals(e.Source, picker)) return;
            var selected = picker.SelectedItems!.Cast<object>().Select(item => items[item])
                .Select(option => option.IsUnavailable ? previous[option.Id] : new AlderWorkflowAssignee(kind, option.Id, option.DisplayName))
                .ToArray();
            Edit(() => update(selected));
        };
        return picker;
    }

    private void AddAssigneeFields(StackPanel body, bool escalation, AlderWorkflowAssignee selection, Action<AlderWorkflowAssignee> update)
    {
        var assigneeField = new AlderContentControl();
        Action<WorkflowAssigneeKind> changeKind = kind =>
        {
            if (selection.Kind == kind) return;
            SaveSelection(new(kind));
            RefreshAssignee();
        };
        if (escalation)
            body.Children.Add(Field("转交对象类型", AssigneeKindPicker(selection.Kind, changeKind)));
        else
            body.Children.Add(InspectorField("审批对象类型", "审批主体类型", RecipientKindChoices(selection.Kind, changeKind)));
        body.Children.Add(assigneeField);
        RefreshAssignee();

        void SaveSelection(AlderWorkflowAssignee value) => Edit(() =>
        {
            selection = value;
            update(value);
        });

        void RefreshAssignee()
        {
            var kind = selection.Kind;
            string kindLabel = kind == WorkflowAssigneeKind.Role ? "角色" : "人员";
            var options = AssigneeOptions(kind, selection.Id is null ? [] : [selection]);
            var picker = AssigneePicker(kind, options, "选择" + kindLabel, out var optionsByItem);
            picker.ShowClearButton = true;
            picker.SelectedItem = options.FirstOrDefault(option => option.Id == selection.Id)?.PickerItem;
            picker.SelectionChanged += (_, e) =>
            {
                if (!ReferenceEquals(e.Source, picker)) return;
                var option = picker.SelectedItem is { } item ? optionsByItem[item] : null;
                SaveSelection(option switch
                {
                    null => new AlderWorkflowAssignee(kind),
                    { IsUnavailable: true } => selection,
                    _ => new AlderWorkflowAssignee(kind, option.Id, option.DisplayName)
                });
            };
            var name = (escalation ? "转交" : "审批") + kindLabel;
            string? description = options.Length == 0 ? $"目录中没有可选{kindLabel}。" : null;
            ReplaceInspectorContent(assigneeField, escalation ? Field(name, picker, description)
                : InspectorField(name, "审批人员或角色", picker, description));
        }
    }

    private WorkflowAssigneeOption[] AssigneeOptions(WorkflowAssigneeKind kind, IEnumerable<AlderWorkflowAssignee> selections)
    {
        var catalog = sources.For(kind);
        var missing = selections.Where(selection => sources.Find(selection) is null);
        return [.. catalog, .. missing.Select(selection => new WorkflowAssigneeOption(selection.Id!, selection.Label ?? selection.Id!) { IsUnavailable = true })];
    }

    private static AlderAutocomplete AssigneePicker(WorkflowAssigneeKind kind, IReadOnlyList<WorkflowAssigneeOption> options, string placeholder,
        out Dictionary<object, WorkflowAssigneeOption> optionsByItem)
    {
        var repeatedNames = options.GroupBy(option => option.DisplayName).Where(group => group.Count() > 1).Select(group => group.Key).ToHashSet();
        var items = options.ToDictionary(option => option.PickerItem, ReferenceEqualityComparer.Instance);
        optionsByItem = items;
        var optionTemplate = new FuncDataTemplate<object>((item, _) =>
            item is not null && items.TryGetValue(item, out var option)
                ? PickerIdentity(new AlderAvatar
                {
                    Width = 20, Height = 20, Variant = AvatarVariant.Soft,
                    Color = kind == WorkflowAssigneeKind.Person ? AvatarColor.Accent : AvatarColor.Default,
                    Fallback = Glyph("AlderIconAvatarPerson", "AlderMuted", 11), IsHitTestVisible = false
                }, OptionLabel(option))
                : null);
        return new AlderAutocomplete
        {
            ItemsSource = options.Select(option => option.PickerItem).ToArray(),
            ItemTemplate = optionTemplate,
            SelectionTemplate = optionTemplate,
            TextSelector = item => item is not null && items.TryGetValue(item, out var option)
                ? OptionLabel(option)
                : null,
            PlaceholderText = placeholder,
            SearchPlaceholderText = "搜索人员或角色",
            MaxDropDownHeight = 160,
            FullWidth = true
        };

        string OptionLabel(WorkflowAssigneeOption option)
        {
            var label = repeatedNames.Contains(option.DisplayName) ? $"{option.DisplayName}（{option.Id}）" : option.DisplayName;
            return option.IsUnavailable ? label + "（不可用）" : label;
        }
    }

    private static Control PickerIdentity(Control icon, string label)
    {
        var row = new Grid { ColumnDefinitions = new("Auto,*"), ColumnSpacing = 6, VerticalAlignment = VerticalAlignment.Center };
        var caption = Text(label, 11);
        caption.TextTrimming = TextTrimming.CharacterEllipsis;
        Place(row, icon, 0);
        Place(row, caption, 1);
        return row;
    }

    private void Edit(Action apply, bool rebuild = false)
    {
        apply();
        PublishWorkflow();
        UpdateCanvas();
        if (rebuild) BuildInspector();
    }

    private void SelectNode(WorkflowNode node)
    {
        if (ReferenceEquals(selected, node)) return;
        selected = node;
        canvas.SelectCard(node);
        overviewSurface?.SelectNode(node);
        UpdatePaletteToolState();
        BuildInspector();
    }

    private void RefreshAll() { UpdateCanvas(); BuildPalette(); BuildInspector(); }
    private void UpdateCanvas()
    {
        ResetTemplateCheck();
        rejectionLegend.IsVisible = ShowRejectRoutes;
        canvas.Update(workflow, selected, sources, ShowRejectRoutes, ShowApprovalDeadlines, inspectedOutput, conditions);
        overviewSurface?.UpdateScene();
    }

    private void AddNode(WorkflowNodeKind kind, Point position)
    {
        if (!workflow.CanAddNode(kind)) return;
        var node = new WorkflowNode(kind, kind switch
        {
            WorkflowNodeKind.Start => "提交申请",
            WorkflowNodeKind.End => "流程结束",
            _ => $"新{WorkflowCanvas.KindName(kind)}节点"
        }, position)
        {
            SignerKind = kind == WorkflowNodeKind.Countersign ? sources.DefaultSignerKind : null
        };
        if (node.IsApproval)
        {
            var actions = TimeoutActions(node);
            node.HasDeadline = ShowApprovalDeadlines && actions.Length > 0;
            if (actions.Length > 0) node.TimeoutAction = actions[0];
            if (node.UsesTimeoutOutput) node.EnsureOutput(WorkflowRoute.Timeout);
        }
        else if (kind == WorkflowNodeKind.Condition && !ShowAdvancedBranchConfiguration)
        {
            node.EnsureOutput(WorkflowRoute.Match);
            node.EnsureOutput(WorkflowRoute.Otherwise);
        }
        if (selected is { ContinuationRoute: { } route } previous && kind != WorkflowNodeKind.Start)
        {
            var output = previous.EnsureOutput(route);
            if (node.ContinuationRoute is { } continuation && output.To != Guid.Empty)
                node.EnsureOutput(continuation).To = output.To;
            if (node.ContinuationRoute is not null || output.To == Guid.Empty) output.To = node.Id;
        }
        workflow.Nodes.Add(node);
        if (ShowRejectRoutes && workflow.UniqueEndNode is { } end)
        {
            if (kind == WorkflowNodeKind.End)
            {
                foreach (var approval in workflow.Nodes.Where(candidate => candidate.IsApproval))
                {
                    var reject = approval.EnsureOutput(WorkflowRoute.Reject);
                    if (reject.To == Guid.Empty) reject.To = node.Id;
                }
            }
            else if (node.IsApproval)
                node.EnsureOutput(WorkflowRoute.Reject).To = end.Id;
        }
        selected = node;
        PublishWorkflow();
        RefreshAll();
    }

    private void DeleteNode(WorkflowNode node)
    {
        workflow.Nodes.Remove(node);
        foreach (var candidate in workflow.Nodes)
            foreach (var output in candidate.Outputs.Where(output => output.To == node.Id))
                output.To = Guid.Empty;
        selected = workflow.Nodes.FirstOrDefault();
        PublishWorkflow();
        RefreshAll();
    }

    /// <summary>Checks graph completeness against the catalogs currently supplied by the host.</summary>
    public IReadOnlyList<string> ValidateWorkflow() => ReadTemplateIssues().Select(issue => issue.Message).ToArray();

    /// <summary>Returns the current draft with the latest display labels from the bound catalogs.</summary>
    public AlderWorkflowDefinition GetWorkflow() => WorkflowPersistence.Capture(workflow,
        attached && !catalogRefreshQueued ? sources : ReadAssigneeSources(observeLabels: false));

    private void ApplyWorkflow(AlderWorkflowDefinition? definition)
    {
        advancedCondition = null;
        inspectedOutput = null;
        workflow = definition is { } value ? WorkflowPersistence.Restore(value) : WorkflowGraph.New();
        if (attached && !catalogRefreshQueued) sources.RefreshLabels(workflow.Nodes);
        selected = workflow.Nodes.FirstOrDefault(node => node.IsApproval) ?? workflow.StartNode ?? workflow.Nodes.FirstOrDefault();
        ResetHistory();
        UpdateWorkflowTitle();
        UpdateSaveButton();
        if (!attached) return;
        FitCanvas();
        RefreshAll();
    }

    private void PublishWorkflow(bool recordHistory = true)
    {
        workflow.ConnectTimeoutEnds();
        var snapshot = WorkflowPersistence.Capture(workflow, sources);
        if (recordHistory) RecordHistory(snapshot);
        publishing = true;
        try { SetCurrentValue(WorkflowProperty, snapshot); }
        finally { publishing = false; }
        saveButton.CommandParameter = snapshot;
    }

    private void UpdateSaveButton()
    {
        saveButton.CommandParameter = WorkflowPersistence.Capture(workflow, sources);
        saveButton.Command = SaveCommand;
        saveButton.IsVisible = SaveCommand is not null;
    }

    private void UpdateWorkflowTitle()
    {
        string title = string.IsNullOrWhiteSpace(workflow.Name) ? "未命名流程" : workflow.Name;
        string? version = workflow.TemplateVersion?.Trim();
        string? businessProcess = workflow.BusinessProcess?.Trim();
        workflowTitle.Text = title;
        workflowVersion.Text = version;
        workflowVersion.IsVisible = !string.IsNullOrEmpty(version);
        workflowBusinessProcess.Text = businessProcess;
        workflowBusinessProcess.IsVisible = !string.IsNullOrEmpty(businessProcess);
        AlderToolTip.SetTip(workflowTitle, workflowVersion.IsVisible ? $"{title} · {version}" : title);
        AlderToolTip.SetTip(workflowVersion, workflowVersion.IsVisible ? version : null);
        AlderToolTip.SetTip(workflowBusinessProcess, workflowBusinessProcess.IsVisible ? businessProcess : null);
    }

    private void FitCanvas()
    {
        if (cancelCanvasFocus is not null) ResetCanvasPaneMotion();
        FinishCanvasPan();
        fit = true;
        if (viewport.Bounds.Width <= libraryInset + 14 || viewport.Bounds.Height <= 12) return;
        SetZoom(Math.Min(1, FitScale()));
        PositionFittedCanvas();
    }

    private void PositionFittedCanvas()
    {
        if (viewport.Bounds.Width <= libraryInset + 14 || viewport.Bounds.Height <= 12) return;
        var center = new Point((viewport.Bounds.Width + libraryInset) / 2, viewport.Bounds.Height / 2);
        var scaledContentCenter = canvas.ToCanvas(canvas.ContentExtent.Center) * zoom +
            new Vector(scaledCanvas.Margin.Left, scaledCanvas.Margin.Top);
        var requested = (Vector)(scaledContentCenter - center);
        viewport.Offset = requested;
        SetCanvasPan(viewport.Offset - requested);
    }

    private double FitScale() => Math.Min((viewport.Bounds.Width - libraryInset - 14) / canvas.ContentExtent.Width,
        (viewport.Bounds.Height - 12) / canvas.ContentExtent.Height);

    private void ChangeZoom(double scale, Point? anchor = null)
    {
        if (viewport.Bounds.Width <= libraryInset + 14 || viewport.Bounds.Height <= 12)
        {
            UpdateZoomField();
            return;
        }
        scale = Math.Clamp(scale, Math.Min(.45, FitScale()), (double)zoomField.Maximum);
        if (scale == zoom)
        {
            UpdateZoomField();
            return;
        }

        InterruptCanvasFocus();
        var canvasPoint = anchor is { } pointer ? viewport.TranslatePoint(pointer, canvas) : null;
        fit = false;
        SetZoom(scale);

        if (anchor is { } target && canvasPoint is { } point)
        {
            // Layout can realign the scaled sheet or clamp its scroll offset at a new zoom.
            viewport.UpdateLayout();
            if (canvas.TranslatePoint(point, viewport) is { } position) MoveCanvasBy(target - position);
        }
    }

    private void SetZoom(double scale)
    {
        zoom = scale;
        scaledCanvas.LayoutTransform = new ScaleTransform(zoom, zoom);
        UpdateZoomField();
        overviewSurface?.InvalidateViewport();
    }

    private void UpdateZoomField()
    {
        updatingZoomField = true;
        try
        {
            var value = Math.Clamp((decimal)zoom, zoomField.Minimum, zoomField.Maximum);
            zoomField.SetCurrentValue(AlderNumberField.ValueProperty, value);
        }
        finally { updatingZoomField = false; }
    }

    private Control RoutePicker(WorkflowNode from, WorkflowRoute route) =>
        OutputTargetPicker(from, route, from.Output(route)?.To ?? Guid.Empty, to => Edit(() => from.EnsureOutput(route).To = to));

    private static AlderInput Input(string value, string placeholder, Action<string> onChange, int maxLength = 100)
    {
        var input = new AlderInput { Text = value, PlaceholderText = placeholder, MaxLength = maxLength, FullWidth = true };
        input.PropertyChanged += (_, change) =>
        {
            if (change.Property == AlderInput.TextProperty) onChange(change.GetNewValue<string?>() ?? "");
        };
        return input;
    }

    private static AlderSelect Picker(string[] choices, int selected, Action<int> onChange)
    {
        var picker = new AlderSelect { ItemsSource = choices, SelectedIndex = selected, FullWidth = true };
        picker.SelectionChanged += (_, _) => { if (picker.SelectedIndex >= 0) onChange(picker.SelectedIndex); };
        return picker;
    }

    private static AlderSegment AssigneeKindPicker(WorkflowAssigneeKind? selected, Action<WorkflowAssigneeKind> onChange)
    {
        var group = new AlderSegment { Size = AlderSegmentSize.Small, HorizontalAlignment = HorizontalAlignment.Left };
        group.Items.Add(new AlderSegmentItem { Content = "人员", Key = nameof(WorkflowAssigneeKind.Person) });
        group.Items.Add(new AlderSegmentItem { Content = "角色", Key = nameof(WorkflowAssigneeKind.Role) });
        group.SelectedKey = selected?.ToString();
        group.PropertyChanged += (_, change) =>
        {
            if (change.Property == AlderSegment.SelectedKeyProperty &&
                Enum.TryParse<WorkflowAssigneeKind>(group.SelectedKey?.ToString(), out var kind)) onChange(kind);
        };
        return group;
    }

    private static void ReplaceInspectorContent(ContentControl host, Control content)
    {
        if (host.Content is Control previous)
        {
            // Keep the old popup anchor alive through the start of its exit transition.
            foreach (var picker in previous.GetSelfAndVisualDescendants().OfType<AlderPicker>().Where(picker => picker.IsDropDownOpen).ToArray())
                picker.IsDropDownOpen = false;
        }
        host.Content = content;
    }

    private static Grid Field(string label, Control input, string? description = null, bool stacked = false, bool showDescription = true)
    {
        var row = new Grid();
        StyleWorkflowField(input);
        var caption = new AlderLabel
        {
            Content = new AccessText { Text = label, TextWrapping = TextWrapping.Wrap },
            Target = input, FontSize = 11, VerticalAlignment = VerticalAlignment.Center
        };
        AutomationProperties.SetName(caption, label);
        AutomationProperties.SetName(input, label);
        AutomationProperties.SetLabeledBy(input, caption);
        input.VerticalAlignment = VerticalAlignment.Center;
        row.Children.Add(caption);
        row.Children.Add(input);

        // Associate the label with the native control that receives keyboard focus.
        var part = input switch { AlderPicker => "PART_Trigger", AlderNumberField => "PART_TextBox", _ => null };
        if (part is not null && input is TemplatedControl templated)
            templated.TemplateApplied += (_, e) =>
            {
                var target = e.NameScope.Find<Control>(part) ?? input;
                caption.Target = target;
                AutomationProperties.SetLabeledBy(target, caption);
                if (description is not null) AutomationProperties.SetHelpText(target, description);
            };

        if (description is not null)
        {
            AutomationProperties.SetHelpText(input, description);
            if (showDescription) row.Children.Add(new AlderDescription { Text = description });
        }
        ArrangeField(row, stacked);
        return row;
    }

    private static void ArrangeField(Grid row, bool stacked)
    {
        var hasHelp = row.Children.Count > 2;
        row.ColumnSpacing = stacked ? 0 : 9;
        row.RowSpacing = stacked || hasHelp ? 4 : 0;
        row.ColumnDefinitions = stacked ? new("*") : new("*,*");
        if (!stacked) row.ColumnDefinitions[0].MaxWidth = 108;
        row.RowDefinitions = hasHelp
            ? new(stacked ? "Auto,Auto,Auto" : "Auto,Auto")
            : new(stacked ? "Auto,Auto" : "Auto");
        Grid.SetRow(row.Children[1], stacked ? 1 : 0);
        Grid.SetColumn(row.Children[1], stacked ? 0 : 1);
        if (!hasHelp) return;
        Grid.SetRow(row.Children[2], stacked ? 2 : 1);
        Grid.SetColumn(row.Children[2], stacked ? 0 : 1);
    }

    private static void AddSection(StackPanel body, string title)
    {
        body.Children.Add(Separator());
        body.Children.Add(Text(title, 13, weight: FontWeight.SemiBold));
    }

    private static AlderAlert Note(string text) => new() { Description = text, Color = FeedbackColor.Warning };

    private static AlderPathIcon Glyph(string key, string color, double size)
    {
        var icon = new AlderPathIcon { Width = size, Height = size, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false };
        icon[!PathIcon.DataProperty] = new DynamicResourceExtension(key);
        icon[!TemplatedControl.ForegroundProperty] = new DynamicResourceExtension(color);
        icon[!ThemeProperty] = new DynamicResourceExtension("AlderFittedPathIconTheme");
        return icon;
    }

    private AlderButton Action(string label, ButtonVariant variant, string? icon, Action? action, bool iconOnly = false)
    {
        var button = new AlderButton { Content = iconOnly ? null : label, Variant = variant, Size = AlderSize.Small, IsIconOnly = iconOnly, VerticalAlignment = VerticalAlignment.Center };
        if (icon is not null) button[!AlderButton.IconProperty] = new DynamicResourceExtension(icon);
        if (label.Length > 0) AutomationProperties.SetName(button, label);
        if (iconOnly) AlderToolTip.SetTip(button, label);
        if (action is not null) button.Click += (_, _) => action();
        return button;
    }

    private static TextBlock Text(string value, int size, string color = "AlderInk", FontWeight weight = FontWeight.Normal, bool wrap = false)
    {
        var text = new AlderTextBlock { Text = value, FontSize = size, FontWeight = weight, VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = wrap ? TextWrapping.Wrap : TextWrapping.NoWrap };
        text[!TextBlock.ForegroundProperty] = new DynamicResourceExtension(color);
        return text;
    }

    private static AlderSeparator Separator(bool vertical = false) => new()
    {
        Height = vertical ? 20 : 1,
        Orientation = vertical ? Orientation.Vertical : Orientation.Horizontal,
        VerticalAlignment = VerticalAlignment.Center,
        IsDecorative = true
    };

    private static StackPanel Row(int spacing, params Control[] children)
    {
        var panel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = spacing, VerticalAlignment = VerticalAlignment.Center };
        panel.Children.AddRange(children);
        return panel;
    }

    private static void Place(Grid grid, Control child, int column)
    {
        Grid.SetColumn(child, column);
        grid.Children.Add(child);
    }

    private static AlderScrollViewer Scroll(Control content, bool horizontal = false) => new()
    {
        Content = content, HorizontalScrollBarVisibility = horizontal ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled,
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto
    };

    private sealed class LineMark : Control
    {
        public bool Rejected { get; init; }

        public LineMark()
        {
            Width = 19;
            Height = 8;
            ActualThemeVariantChanged += (_, _) => InvalidateVisual();
        }

        public override void Render(DrawingContext context)
        {
            var pen = new Pen(WorkflowCanvas.Brush(this, Rejected ? "WorkflowRejectLine" : "WorkflowLine"), 1.5,
                Rejected ? new DashStyle([3, 2], 0) : null, PenLineCap.Round);
            context.DrawLine(pen, new Point(0, 4), new Point(19, 4));
        }
    }

    private sealed class DotField : Control
    {
        private const double Pitch = 17;
        private Vector phase = new(9, 9);

        public DotField() => ActualThemeVariantChanged += (_, _) => InvalidateVisual();

        public void SetPhase(Vector offset)
        {
            phase = new Vector(Shift(offset.X), Shift(offset.Y));
            InvalidateVisual();
        }

        private static double Shift(double offset) => ((9 + offset) % Pitch + Pitch) % Pitch;

        public override void Render(DrawingContext context)
        {
            context.FillRectangle(WorkflowCanvas.Brush(this, "WorkflowCanvasBrush"), new Rect(Bounds.Size));
            var dot = WorkflowCanvas.Brush(this, "WorkflowDots");
            for (double y = phase.Y; y < Bounds.Height; y += Pitch)
            for (double x = phase.X; x < Bounds.Width; x += Pitch)
                context.DrawEllipse(dot, null, new Point(x, y), .72, .72);
        }
    }
}
