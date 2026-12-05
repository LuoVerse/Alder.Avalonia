using System.Collections.Specialized;
using System.Globalization;
using System.Windows.Input;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Notifications;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Layout;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

/// <summary>A notification that can be read or opened from a notification center.</summary>
public sealed class AlderNotificationItem : AvaloniaObject
{
    /// <summary>Identifies the observable read state.</summary>
    public static readonly StyledProperty<bool> IsReadProperty = AvaloniaProperty.Register<AlderNotificationItem, bool>(nameof(IsRead));

    /// <summary>The title shown in the list.</summary>
    public string? Title { get; init; }
    /// <summary>Optional supporting text.</summary>
    public string? Description { get; init; }
    /// <summary>An optional heading preceding consecutive items in this group.</summary>
    public string? Group { get; init; }
    /// <summary>The time text, formatted by the application.</summary>
    public string? TimeText { get; init; }
    /// <summary>The notification severity, which controls the icon and its palette.</summary>
    public NotificationType Type { get; init; }
    /// <summary>The command invoked when the item is opened.</summary>
    public ICommand? Command { get; init; }
    /// <summary>The argument passed to the item command, or the item itself if omitted.</summary>
    public object? CommandParameter { get; init; }
    /// <summary>Whether the item has been read. The application may observe and persist this value.</summary>
    public bool IsRead { get => GetValue(IsReadProperty); set => SetValue(IsReadProperty, value); }
}

/// <summary>An anchored notification inbox with unread filtering and read-state management.</summary>
[TemplatePart("PART_Trigger", typeof(AlderButton))]
public sealed class AlderNotificationCenter : TemplatedControl
{
    /// <summary>Identifies the notifications displayed by the center.</summary>
    public static readonly StyledProperty<IEnumerable<AlderNotificationItem>?> ItemsSourceProperty =
        AvaloniaProperty.Register<AlderNotificationCenter, IEnumerable<AlderNotificationItem>?>(nameof(ItemsSource));
    /// <summary>Identifies the two-way open state of the inbox.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<AlderNotificationCenter, bool>(nameof(IsOpen), defaultBindingMode: BindingMode.TwoWay);
    /// <summary>Identifies the optional footer command.</summary>
    public static readonly StyledProperty<ICommand?> OpenInboxCommandProperty =
        AvaloniaProperty.Register<AlderNotificationCenter, ICommand?>(nameof(OpenInboxCommand));
    /// <summary>Identifies the number of unread items.</summary>
    public static readonly DirectProperty<AlderNotificationCenter, int> UnreadCountProperty =
        AvaloniaProperty.RegisterDirect<AlderNotificationCenter, int>(nameof(UnreadCount), owner => owner.UnreadCount);

    private readonly HashSet<AlderNotificationItem> items = [];
    private IReadOnlyList<AlderNotificationItem> ordered = [];
    private INotifyCollectionChanged? collection;
    private AlderPopover? popover;
    private AlderButton? trigger;
    private NotificationFeed? feed;
    private bool changingReadState;
    private int unreadCount;

    /// <summary>The source, in display order. Observable collections and item read-state changes are tracked.</summary>
    public IEnumerable<AlderNotificationItem>? ItemsSource { get => GetValue(ItemsSourceProperty); set => SetValue(ItemsSourceProperty, value); }
    /// <summary>Whether the inbox is open.</summary>
    public bool IsOpen { get => GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }
    /// <summary>An optional command to open a full notification page.</summary>
    public ICommand? OpenInboxCommand { get => GetValue(OpenInboxCommandProperty); set => SetValue(OpenInboxCommandProperty, value); }
    /// <summary>The number of unread items in the source.</summary>
    public int UnreadCount => unreadCount;

    /// <summary>Marks all items in the current source as read.</summary>
    public void MarkAllRead()
    {
        changingReadState = true;
        try
        {
            foreach (var item in ordered)
                if (!item.IsRead) item.SetCurrentValue(AlderNotificationItem.IsReadProperty, true);
        }
        finally
        {
            changingReadState = false;
            UpdateCount();
        }
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        var wanted = IsOpen;
        if (popover is not null)
        {
            popover.Opened -= OnOpened;
            popover.Closed -= OnClosed;
            popover.HideImmediately();
        }
        base.OnApplyTemplate(e);
        trigger = e.NameScope.Find<AlderButton>("PART_Trigger");
        if (trigger is null) return;

        feed = new NotificationFeed(MarkAllRead, () => SetCurrentValue(IsOpenProperty, false))
        {
            FooterCommand = OpenInboxCommand
        };
        popover = new AlderPopover
        {
            Content = feed, ContentPadding = default, SurfaceCornerRadius = new CornerRadius(22),
            Placement = PlacementMode.BottomEdgeAlignedRight, Offset = 8, MaxContentWidth = 396
        };
        popover.Opening += (_, _) => PrepareFeed();
        popover.Opened += OnOpened;
        popover.Closed += OnClosed;
        trigger.Flyout = popover;
        UpdateCount();
        if (wanted && trigger.IsAttachedToVisualTree()) popover.ShowAt(trigger);
    }

    /// <inheritdoc />
    protected override void OnAttachedToLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        base.OnAttachedToLogicalTree(e);
        ObserveSource();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromLogicalTree(LogicalTreeAttachmentEventArgs e)
    {
        Unsubscribe();
        popover?.HideImmediately();
        base.OnDetachedFromLogicalTree(e);
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        if (IsOpen && trigger is not null)
            Dispatcher.UIThread.Post(() =>
            {
                if (IsOpen && trigger?.IsAttachedToVisualTree() == true && popover?.IsOpen == false)
                    popover.ShowAt(trigger);
            }, DispatcherPriority.Loaded);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ItemsSourceProperty)
        {
            if (((ILogical)this).IsAttachedToLogicalTree) ObserveSource();
            else
            {
                ordered = ItemsSource?.ToArray() ?? [];
                UpdateCount();
            }
        }
        else if (change.Property == IsOpenProperty && popover is not null)
        {
            if (IsOpen && trigger?.IsAttachedToVisualTree() == true && !popover.IsOpen) popover.ShowAt(trigger);
            else if (!IsOpen && popover.IsOpen) popover.Hide();
        }
        else if (change.Property == OpenInboxCommandProperty && feed is not null)
            feed.FooterCommand = OpenInboxCommand;
    }

    private void ObserveSource()
    {
        Unsubscribe();
        collection = ItemsSource as INotifyCollectionChanged;
        if (collection is not null) collection.CollectionChanged += OnCollectionChanged;
        ReadSource();
    }

    private void ReadSource()
    {
        foreach (var item in items) item.PropertyChanged -= OnItemChanged;
        items.Clear();
        ordered = ItemsSource?.ToArray() ?? [];
        foreach (var item in ordered)
            if (items.Add(item)) item.PropertyChanged += OnItemChanged;
        UpdateCount();
        if (popover?.IsOpen == true) feed?.SetSource(ordered);
    }

    private void Unsubscribe()
    {
        if (collection is not null) collection.CollectionChanged -= OnCollectionChanged;
        collection = null;
        foreach (var item in items) item.PropertyChanged -= OnItemChanged;
        items.Clear();
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => ReadSource();

    private void OnItemChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property == AlderNotificationItem.IsReadProperty && !changingReadState) UpdateCount();
    }

    private void UpdateCount()
    {
        SetAndRaise(UnreadCountProperty, ref unreadCount, ordered.Count(item => !item.IsRead));
        PseudoClasses.Set(":has-unread", UnreadCount > 0);
        if (trigger is not null)
        {
            var pattern = Resource("AlderText.NotificationTriggerFormat", "Notifications, {0} unread");
            AutomationProperties.SetName(trigger, string.Format(CultureInfo.CurrentCulture, pattern, UnreadCount));
        }
        feed?.SetCount(UnreadCount);
    }

    private void PrepareFeed()
    {
        if (feed is null || popover is null) return;
        if (TopLevel.GetTopLevel(this) is { } root)
        {
            var width = Math.Max(1, Math.Min(396, root.ClientSize.Width - 32));
            popover.MaxContentWidth = feed.Width = width;
            var anchorTop = trigger?.TranslatePoint(default, root)?.Y ?? 40;
            var anchorHeight = trigger?.Bounds.Height ?? 38;
            var room = Math.Max(anchorTop, root.ClientSize.Height - anchorTop - anchorHeight);
            feed.Height = Math.Clamp(room - 24, 128, 455);
        }
        feed.SetSource(ordered);
        UpdateCount();
    }

    private string Resource(string key, string fallback) =>
        this.TryFindResource(key, ActualThemeVariant, out var value) && value is string text ? text : fallback;

    private void OnOpened(object? sender, EventArgs e) => SetCurrentValue(IsOpenProperty, true);
    private void OnClosed(object? sender, EventArgs e) => SetCurrentValue(IsOpenProperty, false);
}

internal sealed class NotificationFeed : Grid
{
    private readonly AlderSegment filter = new() { Size = AlderSegmentSize.Small, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(18, 4, 18, 10) };
    private readonly AlderTextBlock count = Text("", "AlderMuted", 12, 16);
    private readonly AlderButton mark = new() { Size = AlderSize.Small, Variant = ButtonVariant.Ghost, VerticalAlignment = VerticalAlignment.Center };
    private readonly AlderButton footer = new() { Size = AlderSize.Small, Variant = ButtonVariant.Ghost, FullWidth = true, Margin = new Thickness(10, 5) };
    private readonly Border footerRegion;
    private readonly AlderItemsControl rows;
    private readonly AlderEmptyState empty = new() { Size = AlderSize.Small, MediaVariant = EmptyStateMediaVariant.Icon, Margin = new Thickness(12) };
    private IReadOnlyList<AlderNotificationItem> source = [];
    private bool refreshPending;

    public NotificationFeed(Action markAll, Action close)
    {
        RowDefinitions = new RowDefinitions("Auto,Auto,*,Auto");
        var title = Text("", "AlderInk", 20, 27);
        title[!TextBlock.TextProperty] = Resource("AlderText.Notifications");
        title.FontWeight = FontWeight.SemiBold;
        AutomationProperties.SetHeadingLevel(title, 2);
        mark[!ContentControl.ContentProperty] = Resource("AlderText.NotificationMarkAll");
        mark[!AlderButton.IconProperty] = Resource("AlderIconCheck");
        mark.Click += (_, _) => markAll();
        var header = new Grid
        {
            Margin = new Thickness(18, 12, 14, 8),
            ColumnDefinitions = new ColumnDefinitions("*,Auto"),
            Children = { new StackPanel { Spacing = 1, Children = { title, count } }, mark }
        };
        SetColumn(mark, 1);

        var all = new AlderSegmentItem { Key = "all" };
        all[!ContentControl.ContentProperty] = Resource("AlderText.NotificationAll");
        var unread = new AlderSegmentItem { Key = "unread" };
        unread[!ContentControl.ContentProperty] = Resource("AlderText.NotificationUnread");
        filter.Items.Add(all);
        filter.Items.Add(unread);
        filter.SelectedKey = "all";
        filter[!AutomationProperties.NameProperty] = Resource("AlderText.NotificationFilter");
        filter.SelectionChanged += (_, _) => RebuildRows();
        SetRow(filter, 1);

        rows = new AlderItemsControl
        {
            Margin = new Thickness(12, 0),
            ItemsPanel = new FuncTemplate<Panel?>(() => new VirtualizingStackPanel()),
            ItemTemplate = new FuncDataTemplate<object>((row, _) => row switch
            {
                AlderNotificationItem item => BuildRow(item),
                string group => GroupLabel(group),
                _ => null
            })
        };
        rows[!ThemeProperty] = Resource("AlderNotificationFeedListTheme");
        var emptyIcon = new AlderPathIcon { Width = 18, Height = 18 };
        emptyIcon[!AlderPathIcon.DataProperty] = Resource("AlderIconBell");
        empty.Media = emptyIcon;
        var body = new Panel { Children = { rows, empty } };
        SetRow(body, 2);

        footer[!ContentControl.ContentProperty] = Resource("AlderText.NotificationOpenInbox");
        footer.Click += (_, _) => close();
        footerRegion = new Border { BorderThickness = new Thickness(0, 1, 0, 0), Margin = new Thickness(0, 4, 0, 0), Child = footer };
        footerRegion[!Border.BorderBrushProperty] = Resource("AlderSeparator");
        SetRow(footerRegion, 3);
        Children.Add(header);
        Children.Add(filter);
        Children.Add(body);
        Children.Add(footerRegion);
    }

    public ICommand? FooterCommand
    {
        set
        {
            footer.Command = value;
            footerRegion.IsVisible = value is not null;
        }
    }

    public void SetSource(IReadOnlyList<AlderNotificationItem> items)
    {
        source = items;
        RebuildRows();
    }

    public void SetCount(int value)
    {
        var pattern = this.TryFindResource("AlderText.NotificationUnreadFormat", ActualThemeVariant, out var resource) && resource is string format
            ? format : "{0} unread";
        count.Text = string.Format(CultureInfo.CurrentCulture, pattern, value);
        mark.IsEnabled = value > 0;
        if (!Equals(filter.SelectedKey, "unread") || refreshPending) return;
        refreshPending = true;
        Dispatcher.UIThread.Post(() =>
        {
            refreshPending = false;
            RebuildRows();
        });
    }

    private void RebuildRows()
    {
        if (rows is null) return;
        var visible = new List<object>();
        bool unreadOnly = Equals(filter.SelectedKey, "unread");
        string? group = null;
        foreach (var item in source)
        {
            if (unreadOnly && item.IsRead) continue;
            if (!string.Equals(group, item.Group, StringComparison.Ordinal))
            {
                group = item.Group;
                if (!string.IsNullOrWhiteSpace(group)) visible.Add(group);
            }
            visible.Add(item);
        }
        rows.ItemsSource = visible;
        rows.IsVisible = visible.Count > 0;
        empty.IsVisible = visible.Count == 0;
        empty[!AlderEmptyState.TitleProperty] = Resource(unreadOnly ? "AlderText.NotificationNoUnread" : "AlderText.NotificationEmpty");
    }

    private static AlderTextBlock GroupLabel(string group)
    {
        var heading = Text(group, "AlderMuted", 12, 18);
        heading.Margin = new Thickness(6, 5, 6, 0);
        heading.FontWeight = FontWeight.Medium;
        return heading;
    }

    private AlderButton BuildRow(AlderNotificationItem item)
    {
        var icon = new NotificationIcon(32, 16) { VerticalAlignment = VerticalAlignment.Center };
        icon.SetType(item.Type);
        var title = Text(item.Title, "AlderInk", 13, 19);
        title.TextTrimming = TextTrimming.CharacterEllipsis;
        var description = Text(item.Description, "AlderMuted", 12, 17);
        description.TextTrimming = TextTrimming.CharacterEllipsis;
        description.IsVisible = !string.IsNullOrWhiteSpace(item.Description);
        var details = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center, Children = { title, description } };
        SetColumn(details, 1);

        var time = Text(item.TimeText, "AlderMuted", 11, 16);
        time.IsVisible = !string.IsNullOrWhiteSpace(item.TimeText);
        var dot = new Border { Width = 6, Height = 6, CornerRadius = new CornerRadius(3), HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 0, 2, 0) };
        dot[!Border.BackgroundProperty] = Resource("AlderAccent");
        var metadata = new StackPanel { Spacing = 6, VerticalAlignment = VerticalAlignment.Center, Children = { time, dot } };
        SetColumn(metadata, 2);
        var body = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("32,*,Auto"), ColumnSpacing = 10,
            Children = { icon, details, metadata }
        };
        var button = new AlderButton
        {
            Variant = ButtonVariant.Ghost, Content = body, FullWidth = true, CornerRadius = new CornerRadius(12),
            HorizontalContentAlignment = HorizontalAlignment.Stretch, Padding = new Thickness(10, 8),
            Height = double.NaN, MinHeight = 54, Margin = new Thickness(0, 0, 0, 4),
            Command = item.Command, CommandParameter = item.CommandParameter ?? item
        };
        button.Classes.Add("alder-notification-row");
        void ApplyReadState()
        {
            title.FontWeight = item.IsRead ? FontWeight.Medium : FontWeight.SemiBold;
            dot.IsVisible = !item.IsRead;
            if (item.IsRead) button.Background = Brushes.Transparent;
            else button[!AlderButton.BackgroundProperty] = Resource("AlderNotificationUnreadFill");
            var name = string.Join(", ", new[] { item.Title, item.Description, item.TimeText }.Where(text => !string.IsNullOrWhiteSpace(text)));
            if (!item.IsRead && button.TryFindResource("AlderText.NotificationUnread", button.ActualThemeVariant, out var value) && value is string unread)
                name = unread + ", " + name;
            AutomationProperties.SetName(button, name);
        }
        void Changed(object? sender, AvaloniaPropertyChangedEventArgs e)
        {
            if (e.Property == AlderNotificationItem.IsReadProperty) ApplyReadState();
        }
        button.AttachedToVisualTree += (_, _) =>
        {
            item.PropertyChanged += Changed;
            ApplyReadState();
        };
        button.DetachedFromVisualTree += (_, _) => item.PropertyChanged -= Changed;
        button.Click += (_, _) =>
        {
            if (button.IsFocused && Equals(filter.SelectedKey, "unread"))
                (filter.Items[1] as Control)?.Focus();
            item.SetCurrentValue(AlderNotificationItem.IsReadProperty, true);
        };
        ApplyReadState();
        return button;
    }

    private static AlderTextBlock Text(string? value, string brush, double size, double height)
    {
        var text = new AlderTextBlock { Text = value, FontSize = size, LineHeight = height, FontWeight = FontWeight.Normal };
        text[!TextBlock.ForegroundProperty] = Resource(brush);
        return text;
    }

    private static DynamicResourceExtension Resource(string key) => new(key);
}
