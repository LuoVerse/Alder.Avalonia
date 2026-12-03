using System.Collections.Immutable;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderWorkflowEditor
{
    private WorkflowOutput? inspectedOutput;
    private WorkflowNode? advancedCondition;

    private void BuildCondition(StackPanel body, WorkflowNode node)
    {
        bool simple = node.SupportsSingleCondition;
        if (!ShowAdvancedBranchConfiguration && !simple)
        {
            AddSection(body, "条件判断配置");
            body.Children.Add(Text(node.SingleConditionIssue, 12, "AlderDangerInk", wrap: true));
            return;
        }
        if (simple && (!ShowAdvancedBranchConfiguration || !ReferenceEquals(advancedCondition, node)))
        {
            inspectedOutput = null;
            UpdateInspectedOutput();
            body.Spacing = 6;
            body.Children.Add(Separator());
            var heading = new Grid { ColumnDefinitions = new("*,Auto"), ColumnSpacing = 6 };
            Place(heading, Text("条件判断配置", 13, weight: FontWeight.SemiBold), 0);
            if (ShowAdvancedBranchConfiguration)
            {
                var advanced = Action("高级分支配置", ButtonVariant.Ghost, "AlderIconGear", () =>
                {
                    advancedCondition = node;
                    BuildInspector();
                });
                StyleWorkspaceAction(advanced);
                Place(heading, advanced, 1);
            }
            body.Children.Add(heading);
            BuildSingleCondition(body, node);
            return;
        }

        advancedCondition = node;
        AddSection(body, "条件判断配置");
        if (simple)
        {
            var basic = Action("返回单条件配置", ButtonVariant.Ghost, "AlderIconChevronLeft", () =>
            {
                advancedCondition = null;
                BuildInspector();
            });
            StyleWorkspaceAction(basic);
            basic.HorizontalAlignment = HorizontalAlignment.Left;
            body.Children.Add(basic);
        }
        BuildAdvancedCondition(body, node);
    }

    private void BuildSingleCondition(StackPanel body, WorkflowNode node)
    {
        body.Children.Add(Text("单一条件设置（是与否二分支）", 11, "AlderMuted"));
        var rule = new StackPanel();
        BuildRuleFields(rule, () => node.Output(WorkflowRoute.Match)?.Rules.FirstOrDefault() ?? ConditionRule.Empty,
            value => Edit(() =>
            {
                var rules = node.EnsureOutput(WorkflowRoute.Match).Rules;
                if (rules.Count == 0) rules.Add(value);
                else rules[0] = value;
            }), singleCondition: true);
        body.Children.Add(InspectorSectionCard("ConditionRules", rule, "AlderSoft", "AlderSoftHover"));

        body.Children.Add(Separator());
        body.Children.Add(new StackPanel { Spacing = 2, Children =
        {
            Text("流转路径配置", 13, weight: FontWeight.SemiBold),
            Text("选择条件满足与不满足时的流向。", 11, "AlderMuted")
        } });
        Destination(WorkflowRoute.Match, "满足条件（是）", "ConditionYesTarget");
        Destination(WorkflowRoute.Otherwise, "不满足条件（否）", "ConditionNoTarget");

        void Destination(WorkflowRoute route, string title, string targetName)
        {
            bool yes = route == WorkflowRoute.Match;
            var caption = new AlderChip
            {
                Content = title, Color = yes ? AlderStatusColor.Success : AlderStatusColor.Default,
                Variant = ChipVariant.Soft, Size = AlderSize.Small, HorizontalAlignment = HorizontalAlignment.Left
            };
            var target = OutputTargetPicker(node, route, node.Output(route)?.To ?? Guid.Empty,
                id => Edit(() => node.EnsureOutput(route).To = id));
            target.Name = targetName;
            var content = new StackPanel { Spacing = 6, Children = { caption, Field("流转至节点", target, stacked: true) } };
            body.Children.Add(InspectorSectionCard("ConditionDestination", content, yes ? "WorkflowCyanSoft" : null,
                yes ? "WorkflowCyanInk" : "AlderBorder"));
        }
    }

    private void BuildAdvancedCondition(StackPanel body, WorkflowNode node)
    {
        var selectorHost = new AlderContentControl();
        var detailsHost = new AlderContentControl();
        var routeCaptions = new Dictionary<WorkflowOutput, AlderChip>();
        var addCondition = Action("添加条件线", ButtonVariant.Secondary, "AlderIconPlus", () => AddOutput(WorkflowRoute.Match));
        var addDefault = Action("添加默认线", ButtonVariant.Ghost, null, () => AddOutput(WorkflowRoute.Otherwise));
        StyleWorkspaceAction(addCondition);
        StyleWorkspaceAction(addDefault);
        addDefault.IsEnabled = node.Output(WorkflowRoute.Otherwise) is null;
        body.Children.Add(selectorHost);
        body.Children.Add(new WrapPanel { ItemSpacing = 6, LineSpacing = 6, Children = { addCondition, addDefault } });
        body.Children.Add(detailsHost);
        RefreshOutputs();

        void AddOutput(WorkflowRoute route)
        {
            bool fallback = route == WorkflowRoute.Otherwise;
            if (fallback && node.Output(route) is not null) return;
            int index = 1;
            string code = fallback ? "default" : "branch1";
            while (node.Outputs.Any(output => output.Code == code))
            {
                index++;
                code = (fallback ? "default" : "branch") + index.ToString(CultureInfo.InvariantCulture);
            }
            var output = new WorkflowOutput(route, code, fallback ? "默认线" : $"条件线 {index}");
            if (!fallback)
            {
                int last = node.Outputs.Where(item => item.Route == WorkflowRoute.Match)
                    .Select(item => item.Priority).DefaultIfEmpty(0).Max();
                output.Priority = last < int.MaxValue ? last + 1 : last;
                output.Rules.Add(ConditionRule.Empty);
            }
            inspectedOutput = output;
            Edit(() => node.Outputs.Add(output));
            BuildInspector();
        }

        void RefreshOutputs()
        {
            if (inspectedOutput is null || !node.Outputs.Contains(inspectedOutput))
                inspectedOutput = node.Outputs.OrderBy(output => output.Route == WorkflowRoute.Otherwise)
                    .ThenBy(output => output.Priority).FirstOrDefault();
            RefreshSelector();
            RefreshDetails();
            UpdateInspectedOutput();
        }

        void RefreshSelector()
        {
            var outputs = node.Outputs.OrderBy(output => output.Route == WorkflowRoute.Otherwise)
                .ThenBy(output => output.Priority).ToArray();
            var picker = new AlderSelect
            {
                ItemsSource = outputs, SelectedItem = inspectedOutput, FullWidth = true,
                PlaceholderText = "尚无出线", IsEnabled = outputs.Length > 0,
                SelectionTemplate = new FuncDataTemplate<WorkflowOutput>((output, _) => output is null
                    ? null : SingleLine($"{(output.Route == WorkflowRoute.Otherwise ? "默认" : output.Priority.ToString(CultureInfo.InvariantCulture))} · {output.Name}")),
                TextSelector = item => item is WorkflowOutput output
                    ? $"{(output.Route == WorkflowRoute.Otherwise ? "默认" : output.Priority.ToString(CultureInfo.InvariantCulture))} · {output.Name}（{output.Code}）"
                    : null
            };
            picker.SelectionChanged += (_, e) =>
            {
                if (!ReferenceEquals(e.Source, picker) || picker.SelectedItem is not WorkflowOutput output ||
                    ReferenceEquals(inspectedOutput, output)) return;
                inspectedOutput = output;
                RefreshDetails();
                UpdateInspectedOutput();
            };
            ReplaceInspectorContent(selectorHost, Field("出线", picker));
        }

        void RefreshDetails()
        {
            routeCaptions.Clear();
            var details = new StackPanel { Spacing = 8 };
            if (inspectedOutput is { Route: WorkflowRoute.Match } ruleOutput)
            {
                var rules = new StackPanel { Spacing = 8 };
                BuildOutputRules(rules, ruleOutput);
                details.Children.Add(InspectorSectionCard("ConditionRules", rules, "AlderSoft"));
            }
            AddSection(details, "流转路径配置");
            var paths = node.Outputs.OrderBy(output => output.Route == WorkflowRoute.Otherwise)
                .ThenBy(output => output.Priority).ToArray();
            foreach (var path in paths)
            {
                bool fallback = path.Route == WorkflowRoute.Otherwise;
                bool isCurrent = ReferenceEquals(path, inspectedOutput);
                var caption = new AlderChip { Content = OutputCaption(path), Color = fallback ? AlderStatusColor.Default : AlderStatusColor.Success,
                    Variant = ChipVariant.Soft, Size = AlderSize.Small, HorizontalAlignment = HorizontalAlignment.Left };
                routeCaptions.Add(path, caption);
                var route = new StackPanel { Spacing = 7, Children =
                {
                    caption, Field(isCurrent ? "目标节点" : "流转至节点", OutputTargetPicker(node, path.Route, path.To, id => Edit(() => path.To = id)))
                } };
                details.Children.Add(InspectorSectionCard("ConditionDestination", route, fallback ? null : "AlderAvatarSuccessSoft"));
            }
            if (inspectedOutput is { } output)
            {
                AddSection(details, "出线设置");
                BuildOutputFields(details, output, () =>
                {
                    if (routeCaptions.TryGetValue(output, out var caption)) caption.Content = OutputCaption(output);
                    RefreshSelector();
                });
                var remove = Action("删除出线", ButtonVariant.DangerSoft, "AlderIconTrash", () =>
                {
                    Edit(() => node.Outputs.Remove(output));
                    BuildInspector();
                });
                remove.HorizontalAlignment = HorizontalAlignment.Left;
                details.Children.Add(remove);
            }
            else details.Children.Add(Text("添加出线后可设置判断与流转目标。", 12, "AlderMuted", wrap: true));
            ReplaceInspectorContent(detailsHost, details);
        }

        string OutputCaption(WorkflowOutput output)
        {
            var title = string.IsNullOrWhiteSpace(output.Name) ? WorkflowGraph.PortName(output.Route) : output.Name;
            if (output.Route == WorkflowRoute.Otherwise) return $"默认流转 · {title}";
            return node.Outputs.Count(edge => edge.Route == WorkflowRoute.Match) == 1 ? $"满足条件 · {title}" : title;
        }
    }

    private void UpdateInspectedOutput()
    {
        canvas.InspectOutput(inspectedOutput);
        overviewSurface?.InspectOutput(inspectedOutput);
    }

    private static AlderCard InspectorSectionCard(string name, Control content, string? background, string border = "AlderBorder")
    {
        var card = new AlderCard { Name = name, Content = content, Padding = new Thickness(9), CornerRadius = new CornerRadius(9),
            Variant = SurfaceVariant.Secondary, BorderThickness = new Thickness(1), BoxShadow = default };
        card[!BorderBrushProperty] = new DynamicResourceExtension(border);
        if (background is not null) card[!BackgroundProperty] = new DynamicResourceExtension(background);
        return card;
    }

    private void BuildOutputFields(StackPanel body, WorkflowOutput output, Action refreshSelector)
    {
        var name = Field("出线名称", Input(output.Name, "输入出线名称", value =>
        {
            Edit(() => output.Name = value);
            refreshSelector();
        }));
        var code = Field("出线编码", Input(output.Code, "节点内唯一", value =>
        {
            Edit(() => output.Code = value);
            refreshSelector();
        }, maxLength: 0));
        body.Children.Add(PropertyPair(name, code));
        if (output.Route == WorkflowRoute.Otherwise) return;

        var priority = new AlderNumberField
        {
            Minimum = int.MinValue, Maximum = int.MaxValue, Value = output.Priority, Increment = 1,
            FormatString = "0", ParsingNumberStyle = NumberStyles.Integer, FullWidth = true
        };
        priority.ValueChanged += (_, _) =>
        {
            if (priority.Value is not { } value || output.Priority == (int)value) return;
            Edit(() => output.Priority = (int)value);
            refreshSelector();
        };
        AlderToolTip.SetTip(priority, "数值越小，优先级越高。");
        var match = Field("条件组合", Picker(["全部满足", "任一满足"], (int)output.MatchMode,
            index => Edit(() => output.MatchMode = (WorkflowConditionMatch)index)));
        body.Children.Add(PropertyPair(Field("优先级", priority), match));
    }

    private void BuildOutputRules(StackPanel body, WorkflowOutput output)
    {
        for (int i = 0; i < output.Rules.Count; i++)
        {
            int index = i;
            var header = new Grid { ColumnDefinitions = new("*,Auto") };
            Place(header, Text($"条件 {index + 1}", 12, weight: FontWeight.SemiBold), 0);
            Place(header, Action($"删除条件 {index + 1}", ButtonVariant.Ghost, "AlderIconTrash",
                () => Edit(() => output.Rules.RemoveAt(index), rebuild: true), iconOnly: true), 1);
            if (i > 0) body.Children.Add(Separator());
            body.Children.Add(header);
            BuildRuleFields(body, () => output.Rules[index], rule => Edit(() => output.Rules[index] = rule));
        }
        var add = Action("添加判断条件", ButtonVariant.Secondary, "AlderIconPlus",
            () => Edit(() => output.Rules.Add(ConditionRule.Empty), rebuild: true));
        add.HorizontalAlignment = HorizontalAlignment.Left;
        body.Children.Add(add);
    }

    private Control OutputTargetPicker(WorkflowNode from, WorkflowRoute route, Guid current, Action<Guid> change)
    {
        bool approvalsOnly = route == WorkflowRoute.Timeout && RestrictTimeoutTargetsToApprovals;
        var candidates = workflow.Nodes.Where(node => route switch
        {
            WorkflowRoute.Reject => node != from && node.Kind == WorkflowNodeKind.End,
            WorkflowRoute.Timeout => from.CanRouteTimeoutTo(node, approvalsOnly),
            _ => node != from && node.Kind != WorkflowNodeKind.Start
        }).ToArray();
        var repeatedNames = candidates.GroupBy(node => node.Name).Where(group => group.Count() > 1).Select(group => group.Key).ToHashSet();
        var options = candidates.Select(node => new WorkflowTargetOption(node.Id,
            repeatedNames.Contains(node.Name) ? $"{node.Name}（{node.Id}）" : node.Name, node.Kind)).ToList();
        bool unavailable = current != Guid.Empty && options.All(option => option.Id != current);
        if (unavailable && !approvalsOnly)
            options.Add(new(current, $"不可用（{current}）", null));

        var template = new FuncDataTemplate<WorkflowTargetOption>((option, _) =>
            option is null ? null : PickerIdentity(option.Kind is { } kind
                ? Glyph(WorkflowCanvas.IconKey(kind), WorkflowCanvas.Tone(kind), 14)
                : Glyph("AlderIconXmark", "AlderDangerInk", 14), option.Label));

        var picker = new AlderSelect
        {
            ItemsSource = options, SelectedItem = options.FirstOrDefault(option => option.Id == current), Variant = InputVariant.Secondary,
            ItemTemplate = template, SelectionTemplate = template,
            TextSelector = item => (item as WorkflowTargetOption)?.Label, FullWidth = true, ShowClearButton = true,
            PlaceholderText = approvalsOnly
                ? unavailable ? $"不可用（{workflow.Nodes.FirstOrDefault(node => node.Id == current)?.Name ?? current.ToString()}）" : "请选择另一审批节点"
                : route == WorkflowRoute.Reject ? "请选择结束节点" : "请选择节点"
        };
        picker.SelectionChanged += (_, e) =>
        {
            if (ReferenceEquals(e.Source, picker)) change((picker.SelectedItem as WorkflowTargetOption)?.Id ?? Guid.Empty);
        };
        return picker;
    }

    private sealed record WorkflowTargetOption(Guid Id, string Label, WorkflowNodeKind? Kind);

    private void BuildRuleFields(StackPanel body, Func<ConditionRule> read, Action<ConditionRule> write, bool singleCondition = false)
    {
        var rule = read();
        var fields = conditions.Values.ToList();
        if (rule.FieldKey is { } key && !conditions.ContainsKey(key))
            fields.Add(new(key, ConditionName(key), rule.ValueKind));
        var repeatedNames = fields.GroupBy(field => field.DisplayName).Where(group => group.Count() > 1).Select(group => group.Key).ToHashSet();
        var fieldPicker = new AlderSelect
        {
            ItemsSource = fields, SelectedItem = fields.FirstOrDefault(field => field.Id == rule.FieldKey),
            TextSelector = item => item is WorkflowConditionOption field
                ? repeatedNames.Contains(field.DisplayName) ? $"{field.DisplayName}（{field.Id}）" : field.DisplayName : null,
            FullWidth = true, ShowClearButton = true, PlaceholderText = "选择判断字段"
        };
        var comparisonHost = new AlderContentControl();
        var valueHost = new AlderContentControl();
        var field = Field(singleCondition ? "条件类型" : "判断字段", fieldPicker, fields.Count == 0 ? "请由宿主提供条件字段。" : null);
        var group = new Grid
        {
            Name = "WorkflowRuleFields", ColumnDefinitions = new("1.1*,1*,1.12*"), RowDefinitions = new("Auto,Auto,Auto"),
            ColumnSpacing = 6, Children = { field, comparisonHost, valueHost }
        };
        bool columns = false;
        ArrangeRule();
        group.SizeChanged += (_, e) =>
        {
            bool spaceForColumns = e.NewSize.Width >= 280;
            if (spaceForColumns == columns) return;
            columns = spaceForColumns;
            ArrangeRule();
            if (comparisonHost.Content is Grid comparison) ArrangeField(comparison, columns);
            if (valueHost.Content is Grid value) ArrangeField(value, columns);
        };
        fieldPicker.SelectionChanged += (_, e) =>
        {
            if (!ReferenceEquals(e.Source, fieldPicker)) return;
            write(fieldPicker.SelectedItem is WorkflowConditionOption field ? ConditionRule.For(field) : ConditionRule.Empty);
            RefreshComparison();
        };
        body.Children.Add(group);
        RefreshComparison();

        void ArrangeRule()
        {
            ArrangeField(field, columns);
            group.RowSpacing = columns ? 0 : 6;
            for (int i = 0; i < group.Children.Count; i++)
            {
                Grid.SetRow(group.Children[i], columns ? 0 : i);
                Grid.SetColumn(group.Children[i], columns ? i : 0);
                Grid.SetColumnSpan(group.Children[i], columns ? 1 : 3);
                group.Children[i].VerticalAlignment = VerticalAlignment.Top;
            }
        }

        void RefreshComparison()
        {
            var current = read();
            var operators = current.Operators.ToArray();
            var comparison = Picker(operators.Select(ConditionRule.OperatorName).ToArray(),
                Array.IndexOf(operators, current.Operator), choice =>
                {
                    var previous = read();
                    var op = operators[choice];
                    var updated = previous with { Operator = op };
                    if (op == WorkflowConditionOperator.In && previous.Operator != op)
                        updated = updated with { Values = previous.ExpectedValue.Length == 0 ? [] : [previous.ExpectedValue], ExpectedValue = "" };
                    else if (previous.Operator == WorkflowConditionOperator.In && previous.Operator != op)
                        updated = updated with { ExpectedValue = previous.Values.FirstOrDefault() ?? "", Values = [] };
                    write(updated);
                    RefreshValue();
                });
            comparison.SelectionTemplate = new FuncDataTemplate<string>((label, _) => label is null ? null : SingleLine(CompactOperator(label)));
            comparison.IsEnabled = current.FieldKey is not null;
            var panel = Field(singleCondition ? "比较关系" : "比较方式", comparison, stacked: columns);
            RefreshValue();
            ReplaceInspectorContent(comparisonHost, panel);

            void RefreshValue()
            {
                var selected = read();
                var field = selected.FieldKey is { } id ? conditions.GetValueOrDefault(id) : null;
                var input = selected.ValueKind == WorkflowConditionValueKind.Enum
                    ? EnumPicker(selected, field, write)
                    : (Control)Input(selected.ExpectedValue, ConditionRule.ValueHint(selected.ValueKind),
                        value => write(read() with { ExpectedValue = value }), maxLength: 0);
                input.IsEnabled = selected.FieldKey is not null;
                string? hint = string.IsNullOrWhiteSpace(field?.Unit) ? null : $"单位：{field.Unit}";
                bool showUnitSuffix = hint is not null && input is AlderInput;
                if (showUnitSuffix && input is AlderInput textInput) AddFieldUnit(textInput, field!.Unit!);
                ReplaceInspectorContent(valueHost, Field(singleCondition ? "对比数值" : "比较值", input, hint, stacked: columns, showDescription: !showUnitSuffix));
            }
        }
    }

    private static TextBlock SingleLine(string value, int fontSize = 11)
    {
        var label = Text(value, fontSize);
        label.TextTrimming = TextTrimming.CharacterEllipsis;
        return label;
    }

    private static string CompactOperator(string value)
    {
        var symbolStart = value.LastIndexOf('（');
        if (symbolStart < 0) return value;
        var name = value[..symbolStart] switch
        {
            "大于等于" => "至少",
            "小于等于" => "至多",
            "属于集合" => "属于",
            var text => text
        };
        return $"{value[(symbolStart + 1)..^1]} {name}";
    }

    private static Grid PropertyPair(Control first, Control second)
    {
        var pair = new Grid { ColumnDefinitions = new("*,*"), RowDefinitions = new("Auto,Auto"), ColumnSpacing = 8 };
        first.VerticalAlignment = second.VerticalAlignment = VerticalAlignment.Top;
        Place(pair, first, 0);
        Place(pair, second, 1);
        pair.SizeChanged += (_, e) =>
        {
            bool stack = e.NewSize.Width < 500;
            if (stack == (Grid.GetRow(second) == 1)) return;
            Grid.SetColumnSpan(first, stack ? 2 : 1);
            Grid.SetColumn(second, stack ? 0 : 1);
            Grid.SetColumnSpan(second, stack ? 2 : 1);
            Grid.SetRow(second, stack ? 1 : 0);
            pair.RowSpacing = stack ? 8 : 0;
        };
        return pair;
    }

    private static AlderSelect EnumPicker(ConditionRule rule, WorkflowConditionOption? field, Action<ConditionRule> change)
    {
        bool multiple = rule.Operator == WorkflowConditionOperator.In;
        ImmutableArray<string> selected = multiple ? rule.Values : rule.ExpectedValue.Length > 0 ? [rule.ExpectedValue] : [];
        var options = field?.Options.ToList() ?? [];
        var byId = options.ToDictionary(item => item.Id, StringComparer.Ordinal);
        foreach (var id in selected)
        {
            if (byId.ContainsKey(id)) continue;
            var missing = new WorkflowEnumOption(id, $"不可用（{id}）");
            options.Add(missing);
            byId.Add(id, missing);
        }
        var repeatedNames = options.GroupBy(item => item.DisplayName).Where(group => group.Count() > 1).Select(group => group.Key).ToHashSet();
        var picker = new AlderSelect
        {
            ItemsSource = options, FullWidth = true, PlaceholderText = multiple ? "选择一个或多个值" : "选择枚举值",
            ShowClearButton = true, SelectionMode = multiple ? SelectionMode.Multiple : SelectionMode.Single,
            TextSelector = item => item is WorkflowEnumOption option
                ? repeatedNames.Contains(option.DisplayName) ? $"{option.DisplayName}（{option.Id}）" : option.DisplayName : null
        };
        if (multiple) picker.SelectedItems = selected.Select(id => byId[id]).ToList();
        else picker.SelectedItem = byId.GetValueOrDefault(rule.ExpectedValue);
        picker.SelectionChanged += (_, e) =>
        {
            if (!ReferenceEquals(e.Source, picker)) return;
            change(multiple
                ? rule with { ExpectedValue = "", Values = [.. picker.SelectedItems!.Cast<WorkflowEnumOption>().Select(item => item.Id)] }
                : rule with { ExpectedValue = (picker.SelectedItem as WorkflowEnumOption)?.Id ?? "", Values = [] });
        };
        return picker;
    }
}
