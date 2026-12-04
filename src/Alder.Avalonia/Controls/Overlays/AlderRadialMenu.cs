using System.Diagnostics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

/// <summary>An action menu whose items rotate out clockwise around a circular trigger.</summary>
public sealed class AlderRadialMenu : ItemsControl
{
    /// <summary>Identifies the two-way expanded state.</summary>
    public static readonly StyledProperty<bool> IsOpenProperty =
        AvaloniaProperty.Register<AlderRadialMenu, bool>(nameof(IsOpen), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>Identifies the opening transition duration.</summary>
    public static readonly StyledProperty<TimeSpan> OpenDurationProperty =
        AvaloniaProperty.Register<AlderRadialMenu, TimeSpan>(nameof(OpenDuration), TimeSpan.FromMilliseconds(600),
            validate: duration => duration >= TimeSpan.Zero);

    /// <summary>Identifies the accessible name of the icon-only trigger.</summary>
    public static readonly StyledProperty<string> OpenLabelProperty =
        AvaloniaProperty.Register<AlderRadialMenu, string>(nameof(OpenLabel), "Open actions");

    /// <summary>Identifies the visible and accessible text of the close button.</summary>
    public static readonly StyledProperty<string> CloseLabelProperty =
        AvaloniaProperty.Register<AlderRadialMenu, string>(nameof(CloseLabel), "Close");

    /// <summary>Gets or sets whether the menu is open. Binds two-way by default.</summary>
    public bool IsOpen { get => GetValue(IsOpenProperty); set => SetValue(IsOpenProperty, value); }

    /// <summary>Gets or sets the duration of a full opening transition. Defaults to 600 ms. Zero opens immediately.
    /// A change applies on the next opening. The closing duration and reduced-motion behavior are independent.</summary>
    public TimeSpan OpenDuration { get => GetValue(OpenDurationProperty); set => SetValue(OpenDurationProperty, value); }

    /// <summary>Gets or sets the accessible name of the trigger.</summary>
    public string OpenLabel { get => GetValue(OpenLabelProperty); set => SetValue(OpenLabelProperty, value); }

    /// <summary>Gets or sets the visible and accessible text of the close button.</summary>
    public string CloseLabel { get => GetValue(CloseLabelProperty); set => SetValue(CloseLabelProperty, value); }

    private static readonly TimeSpan CloseDuration = TimeSpan.FromMilliseconds(480);
    private static readonly TimeSpan ConfirmDuration = TimeSpan.FromMilliseconds(105);
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(13) };
    private readonly ScaleTransform trayScale = new();
    private readonly RotateTransform glyphTurn = new();
    private readonly TranslateTransform glyphOffset = new();
    private readonly ScaleTransform closeScale = new();
    private readonly TranslateTransform closeOffset = new();
    private AlderButton? trigger;
    private AlderButton? close;
    private AlderPopup? popup;
    private Viewbox? viewport;
    private Grid? surface;
    private Border? tray;
    private Control? closeCaption;
    private TopLevel? host;
    private Point? anchor;
    private AlderRadialMenuItem? confirming;
    private NavigationMethod navigation = NavigationMethod.Tab;
    private long started;
    private long activated;
    private double progress;
    private double from;
    private double destination;
    private double durationMs;
    private bool entering;
    private bool restoreFocus;

    /// <summary>Initializes an action menu.</summary>
    public AlderRadialMenu() => timer.Tick += Tick;

    /// <inheritdoc />
    protected override bool NeedsContainerOverride(object? item, int index, out object? recycleKey) =>
        NeedsContainer<AlderRadialMenuItem>(item, out recycleKey);

    /// <inheritdoc />
    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey) => new AlderRadialMenuItem();

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
    {
        base.PrepareContainerForItemOverride(container, item, index);
        if (container is AlderRadialMenuItem action)
        {
            action.ResetFeedback();
            ApplyItemPose(action, index, RotationForProgress(AlderMotion.GetReduced(this)), AlderMotion.GetReduced(this));
        }
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer() => new RadialMenuPeer(this);

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        if (trigger is not null)
        {
            trigger.Click -= OpenClicked;
            trigger.RemoveHandler(KeyDownEvent, OnKey);
            trigger.RemoveHandler(PointerPressedEvent, OnPointer);
            trigger.LayoutUpdated -= OnLayout;
        }
        if (surface is not null)
        {
            surface.RemoveHandler(Button.ClickEvent, OnAction);
            surface.RemoveHandler(KeyDownEvent, OnKey);
            surface.RemoveHandler(PointerPressedEvent, OnPointer);
        }
        if (popup is not null)
        {
            popup.Closed -= PopupClosed;
            popup.IsOpen = false;
        }
        StopTracking();
        base.OnApplyTemplate(e);
        trigger = e.NameScope.Find<AlderButton>("PART_Trigger");
        close = e.NameScope.Find<AlderButton>("PART_Close");
        popup = e.NameScope.Find<AlderPopup>("PART_Popup");
        viewport = e.NameScope.Find<Viewbox>("PART_Viewport");
        surface = e.NameScope.Find<Grid>("PART_Surface");
        tray = e.NameScope.Find<Border>("PART_Tray");
        closeCaption = e.NameScope.Find<Control>("PART_CloseCaption");
        if (e.NameScope.Find<Control>("PART_CloseGlyph") is { } glyph)
            glyph.RenderTransform = new TransformGroup { Children = { glyphTurn, glyphOffset } };
        if (tray is not null) tray.RenderTransform = trayScale;
        if (close is not null) close.RenderTransform = new TransformGroup { Children = { closeScale, closeOffset } };
        if (trigger is null || popup is null || surface is null) return;
        trigger.Click += OpenClicked;
        trigger.AddHandler(PointerPressedEvent, OnPointer, RoutingStrategies.Tunnel);
        trigger.AddHandler(KeyDownEvent, OnKey, RoutingStrategies.Tunnel);
        surface.AddHandler(Button.ClickEvent, OnAction);
        surface.AddHandler(PointerPressedEvent, OnPointer, RoutingStrategies.Tunnel);
        surface.AddHandler(KeyDownEvent, OnKey, RoutingStrategies.Tunnel);
        popup.PlacementTarget = trigger;
        popup.Closed += PopupClosed;
        UpdateOpenState();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        host = TopLevel.GetTopLevel(this);
        UpdateOpenState();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        StopTracking();
        if (trigger is not null) trigger.LayoutUpdated -= OnLayout;
        if (popup is { IsOpen: true }) popup.IsOpen = false;
        host = null;
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == IsOpenProperty) UpdateOpenState();
        else if (change.Property == IsEffectivelyEnabledProperty && !IsEffectivelyEnabled) Dismiss(false);
        else if (change.Property == AlderMotion.ReducedProperty && AlderMotion.GetReduced(this) && popup?.IsOpen == true)
        {
            if (confirming is not null) Dismiss(true);
            else if (!entering) StartMotion(IsOpen, TimeSpan.Zero);
        }
    }

    private void OpenClicked(object? sender, RoutedEventArgs e) => SetCurrentValue(IsOpenProperty, true);
    private void OnPointer(object? sender, PointerPressedEventArgs e) => navigation = NavigationMethod.Pointer;

    private void UpdateOpenState()
    {
        if (host is null || trigger is null || popup is null || surface is null) return;
        if (!IsOpen)
        {
            trigger.LayoutUpdated -= OnLayout;
            if (popup.IsOpen)
            {
                ClearConfirmation();
                if (surface.IsKeyboardFocusWithin || restoreFocus && host.FocusManager?.GetFocusedElement() is null)
                    trigger.Focus(restoreFocus ? navigation : NavigationMethod.Tab);
                restoreFocus = false;
                StartMotion(false, entering ? TimeSpan.Zero : CloseDuration);
                entering = false;
            }
            return;
        }
        if (!IsEffectivelyEnabled)
        {
            SetCurrentValue(IsOpenProperty, false);
            return;
        }
        if (!trigger.IsArrangeValid)
        {
            trigger.LayoutUpdated -= OnLayout;
            trigger.LayoutUpdated += OnLayout;
            return;
        }
        trigger.LayoutUpdated -= OnLayout;
        ClearConfirmation();
        foreach (var item in GetRealizedContainers().OfType<AlderRadialMenuItem>()) item.ResetFeedback();
        if (popup.IsOpen)
        {
            StartMotion(true, OpenDuration);
            QueueInitialFocus();
            return;
        }
        progress = from = destination = 0;
        durationMs = 0;
        entering = true;
        if (close is not null) close.Opacity = 0;
        FitViewport();
        Draw();
        StartTracking();
        popup.IsOpen = true;
        timer.Start();
    }

    private void OnLayout(object? sender, EventArgs e)
    {
        if (trigger?.IsArrangeValid != true) return;
        trigger.LayoutUpdated -= OnLayout;
        Dispatcher.UIThread.Post(UpdateOpenState, DispatcherPriority.Loaded);
    }

    private void QueueInitialFocus() => Dispatcher.UIThread.Post(() =>
    {
        if (!IsOpen || popup?.IsOpen != true) return;
        if (navigation == NavigationMethod.Pointer || !FocusItem(0, 1, navigation)) close?.Focus(navigation);
    }, DispatcherPriority.Loaded);

    private void StartMotion(bool open, TimeSpan duration)
    {
        long now = Stopwatch.GetTimestamp();
        Sample(now);
        from = progress;
        destination = open ? 1 : 0;
        durationMs = AlderMotion.GetReduced(this) ? 0 : duration.TotalMilliseconds * (.30 + .70 * Math.Abs(destination - from));
        started = now;
        if (durationMs == 0) progress = destination;
        Draw();
        if (progress == 0 && !open) popup?.SetCurrentValue(Popup.IsOpenProperty, false);
        else if (progress != destination) timer.Start();
    }

    private void Sample(long now)
    {
        if (progress == destination) return;
        double fraction = durationMs == 0 ? 1 : Math.Min(1, Stopwatch.GetElapsedTime(started, now).TotalMilliseconds / durationMs);
        progress = fraction == 1 ? destination : from + (destination - from) * fraction;
    }

    private void Tick(object? sender, EventArgs e)
    {
        if (entering)
        {
            if (surface is not { IsArrangeValid: true, Bounds.Width: > 0 } || !surface.IsAttachedToVisualTree()) return;
            entering = false;
            // Swap the hub visuals together. The popup hub stays painted until PopupClosed reveals the trigger.
            if (close is not null) close.ClearValue(OpacityProperty);
            if (trigger is not null) trigger.Opacity = 0;
            StartMotion(true, OpenDuration);
            QueueInitialFocus();
        }
        long now = Stopwatch.GetTimestamp();
        if (confirming is not null && Stopwatch.GetElapsedTime(activated, now) >= ConfirmDuration) Dismiss(true);
        Sample(now);
        Draw();
        if (confirming is not null || progress != destination) return;
        timer.Stop();
        if (!IsOpen) popup?.SetCurrentValue(Popup.IsOpenProperty, false);
    }

    private void Draw()
    {
        bool reduced = AlderMotion.GetReduced(this);
        double turn = RotationForProgress(reduced);
        if (tray is not null) tray.Opacity = Piece(progress, 0, .67);
        trayScale.ScaleX = trayScale.ScaleY = reduced ? 1 : .69 + .31 * EaseOut(Piece(progress, 0, .82));
        double glyph = Piece(progress, .16, .76);
        if (close is not null) close.IsHitTestVisible = IsOpen || progress > 0;
        PositionHub(glyph, reduced);
        glyphTurn.Angle = 45 * glyph;
        glyphOffset.Y = -7 * glyph;
        if (closeCaption is not null) closeCaption.Opacity = Piece(glyph, .30, .88);
        int index = 0;
        foreach (var item in GetRealizedContainers().OfType<AlderRadialMenuItem>())
            ApplyItemPose(item, index++, turn, reduced);
    }

    private void PositionHub(double glyph, bool reduced)
    {
        Vector offset = default;
        double scaleX = 1;
        double scaleY = 1;
        double atTrigger = 1 - glyph;
        if (!reduced && atTrigger > 0 && host is { } top && trigger?.TransformToVisual(top) is { } triggerToHost &&
            surface?.TransformToVisual(top) is { } surfaceToHost && surfaceToHost.TryInvert(out var hostToSurface))
        {
            // Use the shared host coordinates so the Viewbox scale and popup slide are both accounted for.
            var triggerToSurface = triggerToHost * hostToSurface;
            var home = new Rect(trigger.Bounds.Size).Center.Transform(triggerToSurface);
            offset = (home - new Point(AlderRadialMenuPanel.Center, AlderRadialMenuPanel.Center)) * atTrigger;
            scaleX += (new Vector(triggerToSurface.M11, triggerToSurface.M12).Length - 1) * atTrigger;
            scaleY += (new Vector(triggerToSurface.M21, triggerToSurface.M22).Length - 1) * atTrigger;
        }
        closeOffset.X = offset.X;
        closeOffset.Y = offset.Y;
        closeScale.ScaleX = scaleX;
        closeScale.ScaleY = scaleY;
    }

    private double RotationForProgress(bool reduced)
    {
        double phase = Piece(progress, .06, .96);
        return reduced ? 0 : -54 * (1 - phase * phase * (3 - 2 * phase));
    }

    private void ApplyItemPose(AlderRadialMenuItem item, int index, double turn, bool reduced)
    {
        double lag = .135 * index / Math.Max(1, ItemCount - 1);
        double phase = Piece(progress, .11 + lag, .88 + lag * .89);
        item.ApplyPose(turn, EaseOut(phase), Piece(phase, 0, .75), IsOpen && confirming is null, reduced);
    }

    internal static double Piece(double value, double start, double end) => Math.Clamp((value - start) / (end - start), 0, 1);
    internal static double EaseOut(double value) => 1 - Math.Pow(1 - value, 3);

    private void OnAction(object? sender, RoutedEventArgs e)
    {
        if (!IsOpen)
        {
            if (e.Source == close) SetCurrentValue(IsOpenProperty, true);
            return;
        }
        if (e.Source == close) Dismiss(true);
        else if (e.Source is AlderRadialMenuItem item && IndexFromContainer(item) >= 0 && confirming is null)
        {
            if (AlderMotion.GetReduced(this)) Dismiss(true);
            else
            {
                confirming = item;
                item.SetConfirmed(true);
                activated = Stopwatch.GetTimestamp();
                Draw();
                timer.Start();
            }
        }
    }

    private void Dismiss(bool focus)
    {
        if (!IsOpen) return;
        restoreFocus = focus;
        SetCurrentValue(IsOpenProperty, false);
    }

    private void ClearConfirmation()
    {
        confirming?.SetConfirmed(false);
        confirming = null;
    }

    private void OnKey(object? sender, KeyEventArgs e)
    {
        if (e.Key is Key.Enter or Key.Space)
        {
            navigation = NavigationMethod.Tab;
            if (confirming is not null && e.Source is AlderRadialMenuItem)
            {
                e.Handled = true;
                return;
            }
        }
        int step = e.Key switch { Key.Right or Key.Down => 1, Key.Left or Key.Up => -1, _ => 0 };
        if (!IsOpen && sender == trigger && step != 0)
        {
            navigation = NavigationMethod.Directional;
            SetCurrentValue(IsOpenProperty, true);
        }
        else if (!IsOpen) return;
        else if (e.Key == Key.Escape)
        {
            navigation = NavigationMethod.Tab;
            Dismiss(true);
        }
        else if (e.Key == Key.Tab && sender == surface)
        {
            navigation = NavigationMethod.Tab;
            Dismiss(true);
            host?.FocusManager?.TryMoveFocus(e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? NavigationDirection.Previous : NavigationDirection.Next);
        }
        else if (step != 0)
        {
            int origin = e.Source is AlderRadialMenuItem item ? IndexFromContainer(item) + step : 0;
            FocusItem(origin, step, NavigationMethod.Directional);
        }
        else return;
        e.Handled = true;
    }

    private bool FocusItem(int index, int step, NavigationMethod method)
    {
        int count = ItemCount;
        for (int offset = 0; offset < count; offset++)
        {
            int candidate = (index + step * offset + count) % count;
            if (ContainerFromIndex(candidate) is AlderRadialMenuItem { IsEffectivelyEnabled: true } item && item.Focus(method)) return true;
        }
        return false;
    }

    private void StartTracking()
    {
        if (host is null) return;
        anchor = trigger?.TranslatePoint(default, host);
        host.AddHandler(PointerPressedEvent, OutsidePressed, RoutingStrategies.Tunnel, handledEventsToo: true);
        host.LayoutUpdated += HostLayoutUpdated;
        if (host is Window window) window.Deactivated += HostDeactivated;
    }

    private void StopTracking()
    {
        timer.Stop();
        ClearConfirmation();
        if (host is null) return;
        host.RemoveHandler(PointerPressedEvent, OutsidePressed);
        host.LayoutUpdated -= HostLayoutUpdated;
        if (host is Window window) window.Deactivated -= HostDeactivated;
        anchor = null;
    }

    private void PopupClosed(object? sender, EventArgs e)
    {
        StopTracking();
        entering = false;
        if (trigger is not null) trigger.ClearValue(OpacityProperty);
        if (IsOpen) SetCurrentValue(IsOpenProperty, false);
    }

    private void HostDeactivated(object? sender, EventArgs e) => Dismiss(false);

    private void OutsidePressed(object? sender, PointerPressedEventArgs e)
    {
        if (!IsOpen || surface is null) return;
        if (e.Source is Visual visual && (visual == trigger || trigger?.IsVisualAncestorOf(visual) == true || surface.IsVisualAncestorOf(visual))) return;
        var offset = e.GetPosition(surface) - new Point(AlderRadialMenuPanel.Center, AlderRadialMenuPanel.Center);
        if (offset.X * offset.X + offset.Y * offset.Y <= 162 * 162) return;
        Dismiss(false);
    }

    private void HostLayoutUpdated(object? sender, EventArgs e)
    {
        FitViewport();
        if (IsOpen && anchor is { } before && trigger?.TranslatePoint(default, host!) is { } after &&
            (Math.Abs(before.X - after.X) > 1 || Math.Abs(before.Y - after.Y) > 1)) Dismiss(false);
    }

    private void FitViewport()
    {
        if (host is null || viewport is null) return;
        double fit = Math.Clamp(Math.Min(host.ClientSize.Width, host.ClientSize.Height), 1, AlderRadialMenuPanel.Extent);
        viewport.Width = viewport.Height = fit;
    }

    private sealed class RadialMenuPeer(AlderRadialMenu owner) : ControlAutomationPeer(owner), IExpandCollapseProvider
    {
        public ExpandCollapseState ExpandCollapseState => owner.IsOpen ? ExpandCollapseState.Expanded : ExpandCollapseState.Collapsed;
        public bool ShowsMenu => true;
        public void Expand() => owner.SetCurrentValue(IsOpenProperty, true);
        public void Collapse() => owner.SetCurrentValue(IsOpenProperty, false);
        protected override string? GetNameCore() => AutomationProperties.GetName(owner) ?? owner.OpenLabel;
        protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Group;
    }
}
