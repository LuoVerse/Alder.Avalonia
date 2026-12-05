using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;

namespace Alder.Avalonia.Controls;

/// <summary>Controls the content, lifetime, position, and owner of a window notification.</summary>
public sealed record WindowNotificationOptions
{
    /// <summary>The layout position within the owner. Defaults to the bottom-right corner.</summary>
    public NotificationPosition Position { get; init; } = NotificationPosition.BottomRight;
    /// <summary>How long the message stays visible. Zero keeps it open until dismissed.</summary>
    public TimeSpan Expiration { get; init; }
    /// <summary>The control whose top level owns the message. Defaults to the active window or single view.</summary>
    public Control? Owner { get; init; }
    /// <summary>A key used to update or close a message in this owner.</summary>
    public string? Key { get; init; }
    /// <summary>Custom content for the body. When supplied, this replaces the message text.</summary>
    public object? Content { get; init; }
    /// <summary>An optional template for the custom body content.</summary>
    public IDataTemplate? ContentTemplate { get; init; }
    /// <summary>Whether to show the close button. Defaults to true.</summary>
    public bool ShowCloseButton { get; init; } = true;
}

/// <summary>Configures the window notification host owned by an <see cref="AlderWindow"/>.</summary>
public sealed class WindowNotificationSettings
{
    private readonly AlderWindow owner;

    internal WindowNotificationSettings(AlderWindow owner) => this.owner = owner;

    /// <summary>The maximum number of notifications per position. The oldest closes when the limit is exceeded.</summary>
    public int MaxCount
    {
        get => owner.WindowNotificationMaxCount;
        set => owner.SetCurrentValue(AlderWindow.WindowNotificationMaxCountProperty, value);
    }
}

/// <summary>Controls one window notification.</summary>
public sealed class WindowNotificationHandle
{
    private readonly ToastHandle toast;
    private readonly WindowNotificationContent content;
    private WindowNotificationOptions options;

    internal WindowNotificationHandle(ToastHandle toast, WindowNotificationContent content, WindowNotificationOptions options)
    {
        this.toast = toast;
        this.content = content;
        this.options = options;
    }

    /// <summary>Completes with the reason the message closed.</summary>
    public Task<ToastCloseReason> Completion => toast.Completion;

    /// <summary>Closes this message without changing the notification list.</summary>
    public void Close() => toast.Close();

    /// <summary>Updates the message in its existing slot. Omitting options retains the current options.</summary>
    public bool TryUpdate(string title, NotificationType type, string? message = null, WindowNotificationOptions? options = null)
    {
        Dispatcher.UIThread.VerifyAccess();
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        var next = options ?? this.options;
        if (!toast.TryUpdate(AlderWindowNotification.CreateOptions(content, title, type, message, next)))
            return false;
        this.options = next;
        content.Update(title, type, message, next);
        return true;
    }
}

/// <summary>Shows compact notifications in a dedicated host inside the owner window.</summary>
public static class AlderWindowNotification
{
    internal const string HostId = "AlderWindowNotification";
    private static readonly ConditionalWeakTable<ToastHost, Dictionary<string, WindowNotificationHandle>> Keyed = new();

    /// <summary>Registers the host in a top level with an overlay. AlderWindow registers it automatically.</summary>
    public static ToastHost Register(TopLevel owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        Dispatcher.UIThread.VerifyAccess();
        if (ToastHost.Find(owner, HostId) is { } registered) return registered;
        var host = ToastHost.Register(owner, HostId);
        host.FlowDirection = FlowDirection.LeftToRight;
        host.IsExpanded = true;
        host.ToastWidth = 304;
        host.Gap = 7;
        host.SafePadding = new Thickness(14);
        return host;
    }

    /// <summary>Sets the maximum number of visible notifications per position for the owner.</summary>
    /// <param name="maxCount">A positive capacity. Lowering it closes the oldest excess notifications.</param>
    /// <param name="owner">The owner control or window. If omitted, the active window or single view is used.</param>
    public static void SetMaxCount(int maxCount, Control? owner = null)
    {
        Dispatcher.UIThread.VerifyAccess();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxCount);
        var topLevel = owner as AlderWindow ?? Toast.ResolveTopLevel(owner);
        if (topLevel is AlderWindow window)
        {
            window.WindowNotification.MaxCount = maxCount;
            return;
        }
        if (topLevel is null || ToastHost.Find(topLevel, HostId) is not { } host)
            throw new InvalidOperationException("No window notification host is available. Open an AlderWindow or register the owner top level.");
        host.MaxVisible = maxCount;
    }

    /// <summary>Shows a message or updates an existing message with the same key in the owner.</summary>
    public static WindowNotificationHandle Show(
        string title, NotificationType type, string? message = null, WindowNotificationOptions? options = null)
    {
        Dispatcher.UIThread.VerifyAccess();
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        options ??= new WindowNotificationOptions();
        var host = FindHost(options.Owner) ?? throw new InvalidOperationException(
            "No window notification host is available. Open an AlderWindow or register the owner top level.");
        var handles = options.Key is null ? null : Keyed.GetValue(host, static _ => new(StringComparer.Ordinal));
        if (options.Key is { } key && handles!.TryGetValue(key, out var current) &&
            current.TryUpdate(title, type, message, options))
            return current;

        var content = new WindowNotificationContent();
        content.Update(title, type, message, options);
        var toastOptions = CreateOptions(content, title, type, message, options) with { Placement = Placement(options.Position) };
        var toast = host.Show(toastOptions);
        var handle = new WindowNotificationHandle(toast, content, options);
        if (options.Key is { } newKey)
        {
            handles![newKey] = handle;
            toast.Closed = () =>
            {
                if (handles.TryGetValue(newKey, out var last) && ReferenceEquals(last, handle))
                    handles.Remove(newKey);
            };
        }
        return handle;
    }

    /// <summary>Closes the message with the given key in the selected owner.</summary>
    public static void Close(string key, Control? owner = null)
    {
        Dispatcher.UIThread.VerifyAccess();
        ArgumentNullException.ThrowIfNull(key);
        if (FindHost(owner) is { } host && Keyed.TryGetValue(host, out var handles) &&
            handles.TryGetValue(key, out var handle))
            handle.Close();
    }

    /// <summary>Closes all window notifications in the selected owner.</summary>
    public static void CloseAll(Control? owner = null)
    {
        Dispatcher.UIThread.VerifyAccess();
        FindHost(owner)?.CloseAll();
    }

    internal static ToastOptions CreateOptions(WindowNotificationContent content,
        string title, NotificationType type, string? message, WindowNotificationOptions options) => new(title)
    {
        Content = content,
        Description = options.Content is null ? message : null,
        Duration = options.Expiration,
        ShowIndicator = false,
        ShowCloseButton = false,
        Variant = type switch
        {
            NotificationType.Information => ToastVariant.Accent,
            NotificationType.Success => ToastVariant.Success,
            NotificationType.Warning => ToastVariant.Warning,
            NotificationType.Error => ToastVariant.Danger,
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        }
    };

    private static ToastHost? FindHost(Control? owner) =>
        Toast.ResolveTopLevel(owner) is { } topLevel ? ToastHost.Find(topLevel, HostId) : null;

    private static ToastPlacement Placement(NotificationPosition position) => position switch
    {
        NotificationPosition.TopLeft => ToastPlacement.TopStart,
        NotificationPosition.TopCenter => ToastPlacement.Top,
        NotificationPosition.TopRight => ToastPlacement.TopEnd,
        NotificationPosition.BottomLeft => ToastPlacement.BottomStart,
        NotificationPosition.BottomCenter => ToastPlacement.Bottom,
        NotificationPosition.BottomRight => ToastPlacement.BottomEnd,
        _ => throw new ArgumentOutOfRangeException(nameof(position))
    };
}

internal sealed class WindowNotificationContent : Grid
{
    private readonly NotificationIcon icon = new(26, 14);
    private readonly AlderTextBlock heading = new() { FontSize = 13, LineHeight = 18, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap };
    private readonly AlderTextBlock message = new() { FontSize = 12, LineHeight = 16, TextWrapping = TextWrapping.Wrap };
    private readonly ContentPresenter custom = new() { HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private readonly AlderButton close = new()
    {
        Name = "PART_WindowNotificationClose",
        VerticalAlignment = VerticalAlignment.Top,
        Margin = new Thickness(0, -2, -2, 0)
    };
    public Action? Dismiss { get; set; }

    public WindowNotificationContent()
    {
        ColumnDefinitions = new ColumnDefinitions("26,*,Auto");
        ColumnSpacing = 8;
        heading[!TextBlock.ForegroundProperty] = new DynamicResourceExtension("AlderInk");
        message[!TextBlock.ForegroundProperty] = new DynamicResourceExtension("AlderMuted");
        close[!ThemeProperty] = new DynamicResourceExtension("AlderWindowNotificationCloseTheme");
        close.Click += (_, _) => Dismiss?.Invoke();

        var body = new StackPanel { Spacing = 2, Margin = new Thickness(0, 2, 0, 0), Children = { heading, message, custom } };
        SetColumn(body, 1);
        SetColumn(close, 2);
        Children.Add(icon);
        Children.Add(body);
        Children.Add(close);
        AutomationProperties.SetLabeledBy(close, heading);
    }

    public void Update(string title, NotificationType type, string? text, WindowNotificationOptions options)
    {
        heading.Text = title;
        icon.SetType(type);
        message.Text = text;
        message.IsVisible = options.Content is null && !string.IsNullOrWhiteSpace(text);
        custom.Content = options.Content;
        custom.ContentTemplate = options.ContentTemplate;
        custom.IsVisible = options.Content is not null;
        close.IsVisible = options.ShowCloseButton;
    }
}

internal sealed class NotificationIcon : Border
{
    private readonly AlderPathIcon glyph;

    public NotificationIcon(double size, double glyphSize)
    {
        Width = Height = size;
        CornerRadius = new CornerRadius(size <= 26 ? 8 : 9);
        VerticalAlignment = VerticalAlignment.Top;
        glyph = new AlderPathIcon { Width = glyphSize, Height = glyphSize };
        Child = glyph;
        IsHitTestVisible = false;
    }

    public void SetType(NotificationType type)
    {
        var (geometry, ink, fill) = type switch
        {
            NotificationType.Success => ("AlderIconCheckCircle", "AlderAlertSuccessInk", "AlderDialogSuccessSoft"),
            NotificationType.Warning => ("AlderIconWarning", "AlderAlertWarningInk", "AlderDialogWarningSoft"),
            NotificationType.Error => ("AlderIconAlert", "AlderDangerInk", "AlderDangerSoft"),
            _ => ("AlderIconInfo", "AlderSoftInk", "AlderSoft")
        };
        glyph[!AlderPathIcon.DataProperty] = new DynamicResourceExtension(geometry);
        glyph[!AlderPathIcon.ForegroundProperty] = new DynamicResourceExtension(ink);
        this[!BackgroundProperty] = new DynamicResourceExtension(fill);
    }
}
