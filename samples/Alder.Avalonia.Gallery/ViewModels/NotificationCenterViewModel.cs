using System.Collections.ObjectModel;
using System.Windows.Input;
using Alder.Avalonia.Controls;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using ReactiveUI;

namespace Alder.Avalonia.Gallery.ViewModels;

public sealed class NotificationCenterViewModel : GalleryViewModel
{
    private const string BuildKey = "gallery-notification-build";
    private int stackSequence;

    public NotificationCenterViewModel()
    {
        ResetHistory = ReactiveCommand.Create(ResetItems);
        OpenInbox = ReactiveCommand.Create(() => { IsHistoryVisible = true; });
        ShowText = ReactiveCommand.Create<Control>(owner => ShowBuild(owner, completed: false));
        UpdateText = ReactiveCommand.Create<Control>(owner => ShowBuild(owner, completed: true));
        ShowCustom = ReactiveCommand.Create<Control>(ShowProgress);
        AddAtTop = ReactiveCommand.Create<Control>(owner => AddStackMessage(owner, NotificationPosition.TopRight));
        AddAtBottom = ReactiveCommand.Create<Control>(owner => AddStackMessage(owner, NotificationPosition.BottomRight));
        ClearWindow = ReactiveCommand.Create<Control>(AlderWindowNotification.CloseAll);
        ResetItems();
    }

    public ObservableCollection<AlderNotificationItem> History { get; } = [];
    public ICommand ResetHistory { get; }
    public ICommand OpenInbox { get; }
    public ICommand ShowText { get; }
    public ICommand UpdateText { get; }
    public ICommand ShowCustom { get; }
    public ICommand AddAtTop { get; }
    public ICommand AddAtBottom { get; }
    public ICommand ClearWindow { get; }
    public decimal? StackMaxCount
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = 3;

    public bool IsHistoryVisible
    {
        get => field;
        private set => this.RaiseAndSetIfChanged(ref field, value);
    }

    private void ResetItems()
    {
        IsHistoryVisible = false;
        History.Clear();
        History.Add(Item("NotificationSampleMention", "NotificationSampleReview", "NotificationSampleToday", Text("NotificationSampleNow"), NotificationType.Information));
        History.Add(Item("NotificationSampleBuild", "NotificationSampleBuildReady", "NotificationSampleToday", Text("NotificationSampleMinutes"), NotificationType.Success));
        History.Add(Item("NotificationSamplePackage", "NotificationSampleDependencies", "AiYesterday", "17:42", NotificationType.Warning, read: true));
        History.Add(Item("NotificationSampleUpload", "NotificationSampleUploadDetail", "AiYesterday", "15:26", NotificationType.Information, read: true));
    }

    private AlderNotificationItem Item(string title, string description, string group, string time, NotificationType type, bool read = false) =>
        new()
        {
            Title = Text(title), Description = Text(description), Group = Text(group),
            TimeText = time, Type = type, IsRead = read
        };

    private void ShowBuild(Control owner, bool completed)
    {
        EnsureHost(owner);
        AlderWindowNotification.Show(
            Text(completed ? "NotificationSampleBuild" : "WindowNotificationFailure"),
            completed ? NotificationType.Success : NotificationType.Error,
            Text(completed ? "NotificationSampleBuildReady" : "WindowNotificationFailureDetail"),
            new WindowNotificationOptions { Key = BuildKey, Owner = owner });
    }

    private void ShowProgress(Control owner)
    {
        EnsureHost(owner);
        var label = new AlderTextBlock { Text = Text("NotificationSampleUploadDetail"), FontSize = 12 };
        label[!AlderTextBlock.ForegroundProperty] = new DynamicResourceExtension("AlderMuted");
        var progress = new AlderProgressBar { Color = FeedbackColor.Accent, Size = AlderSize.Small, Value = 62 };
        var body = new StackPanel
        {
            Spacing = 4,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Children = { label, progress }
        };
        AlderWindowNotification.Show(Text("NotificationSampleUpload"), NotificationType.Information,
            options: new WindowNotificationOptions
            {
                Content = body, Owner = owner, Position = NotificationPosition.TopRight, Key = "gallery-notification-upload"
            });
    }

    private void AddStackMessage(Control owner, NotificationPosition position)
    {
        EnsureHost(owner);
        AlderWindowNotification.SetMaxCount((int)Math.Clamp(StackMaxCount ?? 3, 1, 8), owner);
        AlderWindowNotification.Show(Format("WindowNotificationStackMessage", ++stackSequence), NotificationType.Information,
            options: new WindowNotificationOptions { Owner = owner, Position = position });
    }

    private static void EnsureHost(Control owner)
    {
        if (TopLevel.GetTopLevel(owner) is { } topLevel && topLevel is not AlderWindow)
            AlderWindowNotification.Register(topLevel);
    }
}
