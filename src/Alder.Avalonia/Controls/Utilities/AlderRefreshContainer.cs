using System.Diagnostics;
using Avalonia;
using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Input.GestureRecognizers;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

/// <summary>Provides the cancellation token for the current refresh and Avalonia's async completion deferral.</summary>
public sealed class AlderRefreshRequestedEventArgs : RefreshRequestedEventArgs
{
    internal AlderRefreshRequestedEventArgs(RefreshCompletionDeferral deferral, CancellationToken cancellationToken)
        : base(deferral, AlderRefreshContainer.RefreshRequestedEvent) => CancellationToken = cancellationToken;

    /// <summary>Cancelled when the container detaches.</summary>
    public CancellationToken CancellationToken { get; }
}

/// <summary>Refreshes scrollable content from a downward pull or an explicit request.</summary>
public sealed class AlderRefreshContainer : ContentControl
{
    /// <summary>Identifies the routed refresh event.</summary>
    public static readonly RoutedEvent<AlderRefreshRequestedEventArgs> RefreshRequestedEvent =
        RoutedEvent.Register<AlderRefreshContainer, AlderRefreshRequestedEventArgs>(nameof(RefreshRequested), RoutingStrategies.Bubble);
    /// <summary>Identifies the threshold in DIPs for triggering a refresh.</summary>
    public static readonly StyledProperty<double> PullThresholdProperty =
        AvaloniaProperty.Register<AlderRefreshContainer, double>(nameof(PullThreshold), 64, validate: value => double.IsFinite(value) && value > 0);
    /// <summary>Identifies whether desktop mouse dragging can trigger a refresh.</summary>
    public static readonly StyledProperty<bool> IsMouseEnabledProperty =
        AvaloniaProperty.Register<AlderRefreshContainer, bool>(nameof(IsMouseEnabled));
    /// <summary>Identifies whether the content supplies its own scroll viewer.</summary>
    public static readonly StyledProperty<bool> UseContentScrollViewerProperty =
        AvaloniaProperty.Register<AlderRefreshContainer, bool>(nameof(UseContentScrollViewer));
    /// <summary>Identifies whether a refresh is in progress.</summary>
    public static readonly DirectProperty<AlderRefreshContainer, bool> IsRefreshingProperty =
        AvaloniaProperty.RegisterDirect<AlderRefreshContainer, bool>(nameof(IsRefreshing), container => container.IsRefreshing);

    private const double RefreshInset = 40;
    private static readonly TimeSpan SettleDuration = TimeSpan.FromMilliseconds(240);
    private static readonly TimeSpan SettleFrameInterval = TimeSpan.FromSeconds(1d / 60);

    private readonly TranslateTransform pullTranslation = new();
    private readonly SplineEasing settleEasing = new(.25, .1, .28, 1);
    private IDisposable? settleTimer;
    private ScrollViewer? fallbackViewport;
    private InputElement? gestureTarget;
    private RefreshPullGesture? gesture;
    private AlderRefreshIndicator? indicator;
    private CancellationTokenSource? activeRequest;
    private bool isRefreshing;
    private double pullDistance;

    /// <summary>The distance, in DIPs, a downward pull must reach before release.</summary>
    public double PullThreshold { get => GetValue(PullThresholdProperty); set => SetValue(PullThresholdProperty, value); }
    /// <summary>Enables mouse pulls in addition to touch and pen. Use <see cref="RequestRefresh"/> for a desktop button.</summary>
    public bool IsMouseEnabled { get => GetValue(IsMouseEnabledProperty); set => SetValue(IsMouseEnabledProperty, value); }
    /// <summary>Uses an existing scroll viewer inside custom content. ScrollViewer, lists, trees and Alder tables are detected automatically.</summary>
    public bool UseContentScrollViewer { get => GetValue(UseContentScrollViewerProperty); set => SetValue(UseContentScrollViewerProperty, value); }
    /// <summary>Whether a refresh is waiting for its event handlers or deferrals to complete.</summary>
    public bool IsRefreshing => isRefreshing;
    /// <summary>Raised for a completed pull or a call to <see cref="RequestRefresh"/>. Acquire a deferral before awaiting.</summary>
    public event EventHandler<AlderRefreshRequestedEventArgs> RefreshRequested
    {
        add => AddHandler(RefreshRequestedEvent, value);
        remove => RemoveHandler(RefreshRequestedEvent, value);
    }

    private bool HasContentViewport => UseContentScrollViewer || Content is ScrollViewer or ListBox or TreeView or AlderTable;

    /// <summary>Starts a refresh. Returns false if detached, disabled, or already refreshing.</summary>
    public bool RequestRefresh()
    {
        Dispatcher.VerifyAccess();
        if (activeRequest is not null || !IsEffectivelyEnabled || !this.IsAttachedToVisualTree()) return false;

        var request = new CancellationTokenSource();
        activeRequest = request;
        SetAndRaise(IsRefreshingProperty, ref isRefreshing, true);
        SetPull(0, animate: true);
        var deferral = new RefreshCompletionDeferral(() =>
        {
            if (Dispatcher.CheckAccess()) Finish(request);
            else Dispatcher.Post(() => Finish(request));
        });
        deferral.Get();
        try
        {
            RaiseEvent(new AlderRefreshRequestedEventArgs(deferral, request.Token));
        }
        catch
        {
            Finish(request, cancel: true);
            throw;
        }
        finally
        {
            deferral.Complete();
        }
        return true;
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        DetachGesture();
        base.OnApplyTemplate(e);
        fallbackViewport = e.NameScope.Find<ScrollViewer>("PART_ScrollViewer");
        indicator = e.NameScope.Find<AlderRefreshIndicator>("PART_Indicator");
        if (e.NameScope.Find<Panel>("PART_PullSurface") is { } surface)
            surface.SetCurrentValue(RenderTransformProperty, pullTranslation);
        UpdatePresentation();
        ConnectGesture();
    }

    /// <inheritdoc />
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        LayoutUpdated += OnLayoutUpdated;
        ConnectGesture();
    }

    /// <inheritdoc />
    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        LayoutUpdated -= OnLayoutUpdated;
        DetachGesture();
        if (activeRequest is { } request) Finish(request, cancel: true);
        UpdatePresentation();
        base.OnDetachedFromVisualTree(e);
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == ContentProperty || change.Property == UseContentScrollViewerProperty)
        {
            DetachGesture();
            PseudoClasses.Set(":content-scroll", HasContentViewport);
        }
        else if (change.Property == PullThresholdProperty || change.Property == AlderMotion.ReducedProperty)
            UpdatePresentation();
        else if (change.Property == IsEnabledProperty || change.Property == IsMouseEnabledProperty)
            gesture?.Reset();
    }

    private void OnLayoutUpdated(object? sender, EventArgs e)
    {
        if (gestureTarget is null || !gestureTarget.IsAttachedToVisualTree()) ConnectGesture();
    }

    private void ConnectGesture()
    {
        if (gestureTarget?.IsAttachedToVisualTree() == true || !this.IsAttachedToVisualTree()) return;
        var viewport = HasContentViewport
            ? Content as ScrollViewer ?? this.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault()
            : fallbackViewport;
        if (viewport?.Presenter is not InputElement target || !target.IsAttachedToVisualTree()) return;

        DetachGesture();
        gesture = new RefreshPullGesture(this, viewport);
        gestureTarget = target;
        target.GestureRecognizers.Add(gesture);
    }

    private void DetachGesture()
    {
        if (gesture is { } oldGesture)
        {
            oldGesture.Reset();
            gestureTarget?.GestureRecognizers.Remove(oldGesture);
        }
        gestureTarget = null;
        gesture = null;
    }

    private void Finish(CancellationTokenSource request, bool cancel = false)
    {
        if (!ReferenceEquals(activeRequest, request)) return;
        activeRequest = null;
        SetAndRaise(IsRefreshingProperty, ref isRefreshing, false);
        UpdatePresentation(animate: !cancel);
        try
        {
            if (cancel) request.Cancel();
        }
        finally
        {
            request.Dispose();
        }
    }

    private void SetPull(double distance, bool animate = false)
    {
        pullDistance = distance;
        UpdatePresentation(animate);
    }

    private void UpdatePresentation(bool animate = false)
    {
        bool pulling = !IsRefreshing && pullDistance > 0;
        bool armed = pulling && pullDistance >= PullThreshold;
        PseudoClasses.Set(":pulling", pulling);
        PseudoClasses.Set(":armed", armed);
        PseudoClasses.Set(":refreshing", IsRefreshing);
        if (indicator is { } status && (pulling || IsRefreshing))
        {
            status.SetState(armed, IsRefreshing);
            status.IsVisible = true;
        }

        MoveViewport(IsRefreshing ? RefreshInset : GetPullInset(), animate);
    }

    private double GetPullInset()
    {
        double proportion = pullDistance / PullThreshold;
        if (proportion <= 1) return RefreshInset * proportion;

        // Keep resistance continuous at the threshold, then soften further travel toward 10 DIPs.
        double excess = proportion - 1;
        return RefreshInset + (RefreshInset / 4) * (1 - .25 / (excess + .25));
    }

    private void MoveViewport(double target, bool animate)
    {
        settleTimer?.Dispose();
        settleTimer = null;
        double from = pullTranslation.Y;
        if (!animate || from == target || AlderMotion.GetReduced(this) ||
            !this.IsAttachedToVisualTree())
        {
            SetViewportInset(target);
            return;
        }

        // Drive the content and the fading indicator together until the viewport reaches its target.
        var started = Stopwatch.GetTimestamp();
        settleTimer = DispatcherTimer.Run(() =>
        {
            double progress = Stopwatch.GetElapsedTime(started) / SettleDuration;
            if (progress >= 1)
            {
                settleTimer = null;
                SetViewportInset(target);
                return false;
            }

            SetViewportInset(from + (target - from) * settleEasing.Ease(progress));
            return true;
        }, SettleFrameInterval, DispatcherPriority.Render);
    }

    private void SetViewportInset(double inset)
    {
        pullTranslation.Y = inset;
        if (indicator is not { } status) return;
        if (inset <= 0 && pullDistance == 0 && !IsRefreshing)
        {
            status.IsVisible = false;
            return;
        }
        status.SetReveal(inset, RefreshInset);
    }

    private sealed class RefreshPullGesture(AlderRefreshContainer owner, ScrollViewer viewport) : GestureRecognizer
    {
        private const double DragSlop = 8;
        private Point origin;
        private IPointer? pointer;
        private bool pulling;

        protected override void PointerPressed(PointerPressedEventArgs e)
        {
            if (pointer is not null || !CanPull() || e.Pointer.Type == PointerType.Mouse &&
                (!owner.IsMouseEnabled || !e.GetCurrentPoint(owner).Properties.IsLeftButtonPressed)) return;

            if (e.Source is Visual visual && visual.FindAncestorOfType<ScrollViewer>(includeSelf: true) is { } source &&
                !ReferenceEquals(viewport, source)) return;

            pointer = e.Pointer;
            origin = e.GetPosition(owner);
        }

        protected override void PointerMoved(PointerEventArgs e)
        {
            if (!ReferenceEquals(pointer, e.Pointer)) return;
            if (!CanPull())
            {
                Reset();
                return;
            }

            var delta = e.GetPosition(owner) - origin;
            if (!pulling)
            {
                if (Math.Abs(delta.X) > DragSlop && Math.Abs(delta.X) > Math.Abs(delta.Y) || delta.Y < -DragSlop)
                {
                    Reset();
                    return;
                }
                if (delta.Y < DragSlop) return;
                pulling = true;
            }

            Capture(e.Pointer);
            owner.SetPull(Math.Max(0, delta.Y));
            e.Handled = true;
        }

        protected override void PointerReleased(PointerReleasedEventArgs e)
        {
            if (!ReferenceEquals(pointer, e.Pointer)) return;
            var refresh = pulling && CanPull() && owner.pullDistance >= owner.PullThreshold;
            if (pulling) e.Handled = true;
            Reset(keepReveal: refresh);
            if (refresh && !owner.RequestRefresh()) owner.SetPull(0, animate: true);
        }

        protected override void PointerCaptureLost(IPointer lost)
        {
            if (ReferenceEquals(pointer, lost)) Reset();
        }

        internal void Reset(bool keepReveal = false)
        {
            pointer = null;
            pulling = false;
            if (!keepReveal) owner.SetPull(0, animate: true);
        }

        private bool CanPull() => !owner.IsRefreshing && owner.IsEffectivelyEnabled && viewport.Offset.Y <= 0.5;
    }
}

internal sealed class AlderRefreshIndicator : TemplatedControl
{
    private readonly TranslateTransform translation = new();
    private double inset;
    private double fullInset;

    public AlderRefreshIndicator() => RenderTransform = translation;

    internal void SetState(bool armed, bool refreshing)
    {
        PseudoClasses.Set(":armed", armed);
        PseudoClasses.Set(":refreshing", refreshing);
    }

    internal void SetReveal(double revealInset, double refreshInset)
    {
        inset = revealInset;
        fullInset = refreshInset;
        UpdateReveal();
    }

    protected override void OnSizeChanged(SizeChangedEventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateReveal();
    }

    private void UpdateReveal()
    {
        double height = Bounds.Height;
        translation.Y = Math.Max(0, (inset - height) / 2);
        // Fade within the exposed strip, after the entire pill fits above the content.
        double fadeStart = height + 2;
        double progress = Math.Clamp((inset - fadeStart) / Math.Max(1, fullInset - fadeStart), 0, 1);
        Opacity = progress * progress * (3 - 2 * progress);
    }
}
