using System.Globalization;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace Alder.Avalonia.PropertyGridPrototype;

public partial class PrototypeWindow : AlderWindow
{
    private static readonly CultureInfo Chinese = CultureInfo.GetCultureInfo("zh-CN");
    private static readonly DateTime DefaultStart = new(2026, 12, 3, 14, 0, 0);
    private static readonly string[] Statuses = ["已确认", "待确认", "已取消"];
    private const string EventId = "evt-release-review";
    private static readonly AlderAgendaEvent[] ContextEvents =
    [
        new("window", "发布窗口", DefaultStart.Date, DefaultStart.Date.AddDays(1))
            { Color = Color.Parse("#2E9276"), IsReadOnly = true, IsAllDay = true },
        new("test", "回归测试", DefaultStart.Date.AddHours(10.5), DefaultStart.Date.AddHours(11.5))
            { Color = Color.Parse("#398974"), IsReadOnly = true },
        new("materials", "发布材料检查", DefaultStart.Date.AddHours(12), DefaultStart.Date.AddHours(13))
            { Color = Color.Parse("#9772C4"), IsReadOnly = true },
        new("handoff", "值班交接", DefaultStart.Date.AddHours(16), DefaultStart.Date.AddHours(17))
            { Color = Color.Parse("#B78345"), IsReadOnly = true }
    ];
    private readonly List<PropertyEntry> entries = [];
    private readonly Dictionary<string, PropertyGroup> groups = [];
    private readonly PropertyEntry<string?> title;
    private readonly PropertyEntry<string?> location;
    private readonly PropertyEntry<DateTime?> start;
    private readonly PropertyEntry<decimal?> duration;
    private readonly PropertyEntry<bool?> allDay;
    private readonly PropertyEntry<object?> status;
    private readonly PropertyEntry<AlderColorValue> color;
    private PropertyEntry? selected;
    private bool ready;
    private bool searching;
    private bool resetting;
    private bool compact;

    public PrototypeWindow()
    {
        InitializeComponent();
        Schedule.Culture = Chinese;
        title = Add("基本信息", "Title", "标题", "显示在日程卡片上的事件名称。",
            CreateTextInput("输入事件名称"), AlderInput.TextProperty, "发布评审");
        location = Add("基本信息", "Location", "地点", "显示在事件时间下方的会议地点。",
            CreateTextInput("输入地点"), AlderInput.TextProperty, "设计工作室");
        start = Add("时间", "Start", "开始时间", "事件所在日期和开始时刻。全天事件使用日期。",
            new AlderDateTimePicker { Culture = Chinese }, AlderDateTimePicker.ValueProperty, DefaultStart,
            value => value?.ToString("M月d日 HH:mm", Chinese) ?? "未填写");
        duration = Add("时间", "Duration", "时长（分钟）", "结束时间按开始时间加上时长计算。可输入 5 到 480 分钟。",
            new AlderNumberField
            {
                Minimum = 5, Maximum = 480, Increment = 5, ClipValueToMinMax = true,
                FormatString = "0", Variant = InputVariant.Secondary, Width = 160
            }, AlderNumberField.ValueProperty, 30m, value => value is { } minutes ? $"{minutes:0} 分钟" : "未填写");
        allDay = Add("时间", "IsAllDay", "全天事件", "开启后，日程显示为全天，并停用时长编辑。",
            new AlderCellSwitch { Content = "全天事件" }, AlderCellSwitch.IsCheckedProperty, false,
            value => value == true ? "开启" : "关闭");
        status = Add("外观", "Status", "状态", "显示在日程卡片上的确认状态。",
            new AlderCellSelect { Label = "状态", ItemsSource = Statuses },
            AlderCellSelect.SelectedItemProperty, Statuses[0]);
        color = Add("外观", "Color", "标记颜色", "日程卡片左侧的颜色标记。",
            new AlderCellColorPicker
            {
                Label = "标记颜色", ShowField = true, CommitOnApply = true,
                Presets = [AlderColorValue.FromRgb(83, 112, 226), AlderColorValue.FromRgb(57, 137, 116),
                    AlderColorValue.FromRgb(151, 114, 196), AlderColorValue.FromRgb(183, 131, 69)]
            },
            AlderColorPicker.ValueProperty, AlderColorValue.FromRgb(83, 112, 226));
        Add("系统", "Id", "事件 ID", "系统生成的标识符，可选择复制。",
            new AlderSelectableTextBlock { FontSize = 13 },
            TextBlock.TextProperty, EventId, isReadOnly: true);

        duration.Value = 45;
        Search.PropertyChanged += OnSearchChanged;
        SortMode.PropertyChanged += OnSortChanged;
        ThemeMode.PropertyChanged += (_, change) =>
        {
            if (change.Property == AlderSegment.SelectedKeyProperty)
                RequestedThemeVariant = Equals(ThemeMode.SelectedKey, "Dark") ? ThemeVariant.Dark : ThemeVariant.Light;
        };
        CompactView.PropertyChanged += (_, change) =>
        {
            if (change.Property == AlderSegment.SelectedKeyProperty) UpdateWorkspaceVisibility();
        };
        ClearSearch.Click += (_, _) => { Search.Text = ""; Search.Focus(); };
        ResetAll.Click += (_, _) => RestoreDefaults();
        Workspace.SizeChanged += (_, args) => ArrangeWorkspace(args.NewSize.Width);
        ready = true;
        Select(duration);
        UpdateInspector();
    }

    private PropertyEntry<T> Add<T>(string groupName, string key, string name, string description, Control editor,
        AvaloniaProperty<T> property, T defaultValue, Func<T, string>? format = null, bool isReadOnly = false)
    {
        if (!groups.TryGetValue(groupName, out var group))
        {
            var rows = new StackPanel { Spacing = 6 };
            var disclosure = new AlderAccordionItem
            {
                Name = $"Group{groups.Count + 1}", Header = groupName, Content = rows, IsExpanded = true,
                Padding = new Thickness(4, 3, 4, 8)
            };
            GroupedRows.Items.Add(disclosure);
            groups.Add(groupName, group = new PropertyGroup(disclosure, rows));
        }

        editor.Name = key + "Editor";
        AutomationProperties.SetName(editor, name);
        var entry = new PropertyEntry<T>(groupName, key, name, description, editor, property, defaultValue, format, isReadOnly);
        entries.Add(entry);

        entry.Cell = editor is AlderCellSwitch or AlderCellSelect or AlderCellColorPicker
            ? editor : CreateEditorCell(entry);

        var reset = new AlderButton
        {
            Name = key + "Reset", IsIconOnly = true, IsVisible = false,
            Icon = this.FindResource("AlderIconUndo"), Variant = ButtonVariant.Ghost, Size = AlderSize.Small,
            VerticalAlignment = VerticalAlignment.Center
        };
        AutomationProperties.SetName(reset, $"将{name}恢复为默认值");
        AlderToolTip.SetTip(reset, "恢复默认值");
        reset.Click += (_, _) =>
        {
            var trigger = entry.Cell.GetVisualDescendants().OfType<AlderButton>()
                .FirstOrDefault(button => button.Name == "PART_Trigger");
            (trigger ?? entry.Cell).Focus(NavigationMethod.Tab);
            entry.Reset();
        };
        entry.ResetButton = reset;

        entry.Row = new Grid
        {
            Name = key + "Row", ColumnDefinitions = new ColumnDefinitions("*,32"), ColumnSpacing = 5,
            Margin = new Thickness(1, 1, 1, 0), Children = { entry.Cell, reset }
        };
        Grid.SetColumn(reset, 1);
        entry.Row.AddHandler(PointerPressedEvent, (_, _) => Select(entry), RoutingStrategies.Tunnel);
        entry.Row.GotFocus += (_, _) => Select(entry);
        group.Rows.Children.Add(entry.Row);

        editor.PropertyChanged += (_, changed) =>
        {
            if (ready && !resetting &&
                (changed.Property == property || changed.Property == AlderDateTimePicker.HasInvalidInputProperty))
                UpdateInspector();
        };
        return entry;
    }

    private AlderButton CreateEditorCell(PropertyEntry entry)
    {
        var name = new AlderTextBlock { Text = entry.Name, FontWeight = FontWeight.Medium, VerticalAlignment = VerticalAlignment.Center };
        var value = new AlderTextBlock
        {
            Name = entry.Key + "Value", MaxLines = 1, TextTrimming = TextTrimming.CharacterEllipsis,
            TextAlignment = TextAlignment.Right, VerticalAlignment = VerticalAlignment.Center
        };
        value[!TextBlock.ForegroundProperty] = new DynamicResourceExtension("AlderMuted");
        entry.CellValue = value;
        var icon = new AlderPathIcon
        {
            Width = 13, Height = 13, VerticalAlignment = VerticalAlignment.Center,
            Data = (Geometry)this.FindResource(entry.IsReadOnly ? "AlderIconChevronRight" : "AlderIconPencil")!
        };
        icon[!AlderPathIcon.ForegroundProperty] = new DynamicResourceExtension("AlderMuted");
        var content = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"), ColumnSpacing = 10,
            Children = { name, value, icon }
        };
        Grid.SetColumn(value, 1);
        Grid.SetColumn(icon, 2);

        bool usesDateAndTime = entry.Editor is AlderDateTimePicker;
        entry.Editor.MinWidth = usesDateAndTime ? 380 : 160;
        var cell = new AlderButton
        {
            Name = entry.Key + "Cell", Content = content,
            Theme = (ControlTheme)this.FindResource("AlderCellTriggerTheme")!,
            Flyout = new AlderPopover
            {
                Heading = entry.IsReadOnly ? $"{entry.Name} · 只读" : entry.Name,
                Placement = PlacementMode.BottomEdgeAlignedRight, Content = entry.Editor,
                MaxContentWidth = usesDateAndTime ? 440 : 280
            }
        };
        AutomationProperties.SetName(cell, entry.Name);
        return cell;
    }

    private void OnSearchChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == AlderInput.TextProperty) ApplyFilter();
    }

    private void OnSortChanged(object? sender, AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property != AlderSegment.SelectedKeyProperty) return;
        bool sorted = Equals(SortMode.SelectedKey, "Alphabetical");
        foreach (var entry in entries)
        {
            ((Panel)entry.Row.Parent!).Children.Remove(entry.Row);
            if (!sorted) groups[entry.Group].Rows.Children.Add(entry.Row);
        }
        if (sorted)
            foreach (var entry in entries.OrderBy(entry => entry.Key, StringComparer.OrdinalIgnoreCase))
                SortedRows.Children.Add(entry.Row);
        SortedRows.IsVisible = sorted;
        GroupedRows.IsVisible = !sorted;
        WorkspaceScroll.Offset = default;
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        string query = Search.Text?.Trim() ?? "";
        bool hasQuery = query.Length > 0;
        foreach (var entry in entries)
            entry.Row.IsVisible = entry.Key.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                entry.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                entry.Group.Contains(query, StringComparison.OrdinalIgnoreCase);

        foreach (var (name, group) in groups)
        {
            if (hasQuery && !searching) group.WasExpanded = group.Disclosure.IsExpanded;
            bool matches = entries.Any(entry => entry.Group == name && entry.Row.IsVisible);
            group.Disclosure.IsVisible = matches;
            if (hasQuery && matches) group.Disclosure.IsExpanded = true;
            if (!hasQuery && searching) group.Disclosure.IsExpanded = group.WasExpanded;
        }
        searching = hasQuery;

        var firstMatch = entries.FirstOrDefault(entry => entry.Row.IsVisible);
        EmptyResults.IsVisible = firstMatch is null;
        if (selected is null || !selected.Row.IsVisible) Select(firstMatch);
    }

    private void RestoreDefaults()
    {
        resetting = true;
        try
        {
            foreach (var entry in entries) entry.Reset();
        }
        finally { resetting = false; }
        UpdateInspector();
    }

    private void UpdateInspector()
    {
        foreach (var entry in entries)
        {
            entry.ResetButton.IsVisible = entry.IsModified;
            if (entry.CellValue is { } label) label.Text = entry.DisplayValue;
            AutomationProperties.SetHelpText(entry.Cell, entry.IsReadOnly ? $"{entry.DisplayValue}，只读" : entry.DisplayValue);
        }
        int modified = entries.Count(entry => entry.IsModified);
        string modifiedText = modified == 0 ? "全部使用默认值" : $"{modified} 项已修改";
        ResetAll.IsEnabled = modified > 0;
        duration.Cell.IsEnabled = allDay.Value != true;
        UpdatePreview();
        ModifiedCount.Text = $"{PreviewEvent.Title} · {modifiedText}";
        ShowDetails();
    }

    private void UpdatePreview()
    {
        var eventTitle = string.IsNullOrWhiteSpace(title.Value) ? "未命名事件" : title.Value;
        var eventLocation = string.IsNullOrWhiteSpace(location.Value) ? "未指定地点" : location.Value;
        var eventTime = (allDay.Value, start.Value, duration.Value) switch
        {
            (true, _, _) => "全天",
            (_, { } date, { } minutes) => GetEventEnd(date) is { } end
                ? FormatTimeRange(date, end, minutes) : "结束时间超出日期范围",
            _ => "时间未填写完整"
        };
        PreviewEvent.Title = eventTitle;
        PreviewEvent.Description = $"{eventTime} · {eventLocation}";
        PreviewStatus.Content = status.DisplayValue;

        if (start.Value is not { } eventStart || GetEventEnd(eventStart) is not { } eventEnd)
        {
            Schedule.Events = ContextEvents;
            Schedule.SelectedEventId = null;
            return;
        }

        Schedule.DisplayDate = DateOnly.FromDateTime(eventStart);
        if (allDay.Value != true)
        {
            int firstHour = Math.Clamp(eventStart.Hour - 4, 0, 15);
            Schedule.StartHour = firstHour;
            Schedule.EndHour = firstHour + 9;
        }
        Schedule.Events =
        [
            .. ContextEvents,
            new AlderAgendaEvent(EventId, eventTitle, eventStart, eventEnd)
            {
                Color = color.Value.ToColor(), IsReadOnly = true, IsAllDay = allDay.Value == true,
                Status = status.Value switch
                {
                    "待确认" => AlderAgendaEventStatus.Unconfirmed,
                    "已取消" => AlderAgendaEventStatus.Declined,
                    _ => AlderAgendaEventStatus.Confirmed
                }
            }
        ];
        Schedule.SelectedEventId = EventId;
    }

    private DateTime? GetEventEnd(DateTime eventStart)
    {
        if (allDay.Value == true)
            return eventStart.Date == DateTime.MaxValue.Date ? null : eventStart.Date.AddDays(1);
        if (duration.Value is not { } minutes) return null;
        var length = TimeSpan.FromMinutes((double)minutes);
        return eventStart <= DateTime.MaxValue - length ? eventStart + length : null;
    }

    private static string FormatTimeRange(DateTime start, DateTime end, decimal minutes)
    {
        var endText = end.Date == start.Date ? end.ToString("HH:mm") : end.ToString("M月d日 HH:mm", Chinese);
        return $"{start:HH:mm} – {endText} · {minutes:0} 分钟";
    }

    private void Select(PropertyEntry? entry)
    {
        if (selected == entry) return;
        selected = entry;
        ShowDetails();
    }

    private void ShowDetails()
    {
        PropertyDetails.IsVisible = selected is not null;
        if (selected is not { } entry) return;
        DetailName.Text = entry.Name;
        DetailKey.Text = entry.IsReadOnly ? $"{entry.Key} · 只读" : entry.Key;
        DetailDescription.Text = entry.Editor is AlderDateTimePicker { HasInvalidInput: true }
            ? "请填完有效的日期和时间。" : entry.Description;
        DetailValue.Text = entry.DisplayValue;
        DetailDefault.Text = entry.IsReadOnly ? "只读属性" : entry.DisplayDefault;
    }

    private void ArrangeWorkspace(double width)
    {
        bool narrow = width < 830;
        if (narrow == compact) return;
        compact = narrow;
        Workspace.ColumnDefinitions = new ColumnDefinitions(compact ? "*" : "*,448");
        Grid.SetColumn(Inspector, compact ? 0 : 1);
        CompactView.IsVisible = compact;
        UpdateWorkspaceVisibility();
    }

    private void UpdateWorkspaceVisibility()
    {
        bool agenda = Equals(CompactView.SelectedKey, "Agenda");
        ContextPanel.IsVisible = !compact || agenda;
        Inspector.IsVisible = !compact || !agenda;
    }

    private static AlderInput CreateTextInput(string placeholder) =>
        new() { PlaceholderText = placeholder, Variant = InputVariant.Secondary, FullWidth = true };

    private sealed class PropertyGroup(AlderDisclosure disclosure, StackPanel rows)
    {
        public AlderDisclosure Disclosure { get; } = disclosure;
        public StackPanel Rows { get; } = rows;
        public bool WasExpanded { get; set; }
    }

    private abstract class PropertyEntry(string group, string key, string name, string description, Control editor, bool isReadOnly)
    {
        public string Group { get; } = group;
        public string Key { get; } = key;
        public string Name { get; } = name;
        public string Description { get; } = description;
        public Control Editor { get; } = editor;
        public bool IsReadOnly { get; } = isReadOnly;
        public Grid Row { get; set; } = null!;
        public Control Cell { get; set; } = null!;
        public AlderTextBlock? CellValue { get; set; }
        public AlderButton ResetButton { get; set; } = null!;
        public abstract string DisplayValue { get; }
        public abstract string DisplayDefault { get; }
        public abstract bool IsModified { get; }
        public abstract void Reset();
    }

    private sealed class PropertyEntry<T> : PropertyEntry
    {
        private readonly AvaloniaProperty<T> property;
        private readonly T defaultValue;
        private readonly Func<T, string> format;

        public PropertyEntry(string group, string key, string name, string description, Control editor,
            AvaloniaProperty<T> property, T defaultValue, Func<T, string>? format, bool isReadOnly)
            : base(group, key, name, description, editor, isReadOnly)
        {
            this.property = property;
            this.defaultValue = defaultValue;
            this.format = format ?? (value => value?.ToString() ?? "未填写");
            Value = defaultValue;
        }

        public T Value
        {
            get => (T)Editor.GetValue(property)!;
            set => Editor.SetCurrentValue(property, value);
        }

        public override string DisplayValue => format(Value);
        public override string DisplayDefault => format(defaultValue);
        public override bool IsModified => !IsReadOnly && (Value is AlderColorValue actual && defaultValue is AlderColorValue original
            ? actual.ToColor() != original.ToColor()
            : !EqualityComparer<T>.Default.Equals(Value, defaultValue));

        public override void Reset()
        {
            if (!IsReadOnly) Value = defaultValue;
        }
    }
}
