using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Controls.Documents;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Markup.Xaml.MarkupExtensions;

namespace Alder.Avalonia.Controls;

internal sealed partial class WorkflowCanvas : Canvas
{
    private const double MinimumWidth = 840;
    private const double MinimumHeight = 704;
    private const double NodeMargin = 32;
    private const double WorkspaceMargin = 512;
    internal const double NodeWidth = 166;
    internal const double NodeHeight = 88;
    private const double LegacyNodeWidth = 222;
    private const double LegacyNodeHeight = 78;
    // The renderer uses single-precision coordinates. Keep the card and its margin in the range of exact whole DIPs.
    internal const double MaxNodeCoordinate = (1 << 24) - 512;

    private readonly Wires wires;
    private readonly Ports ports;
    private readonly bool interactive;
    private readonly WorkflowCanvas? routeSource;
    private readonly Dictionary<WorkflowNode, NodeCard> cards = [];

    private WorkflowGraph? workflow;
    private WorkflowNode? selected;
    private WorkflowOutput? inspectedOutput;
    private bool showRejectRoutes;
    private bool showApprovalDeadlines;
    private IReadOnlyDictionary<string, WorkflowConditionOption>? conditions;

    public event Action<WorkflowNode>? NodeSelected;
    public event Action? NodeDragged;
    internal event Action<WorkflowNode>? NodeMoving;
    internal event Action<Rect>? ExtentChanged;

    internal Rect ContentExtent { get; private set; } = new(0, 0, MinimumWidth, MinimumHeight);
    internal Rect Extent { get; private set; }
    internal Rect OverviewExtent => wires.GetOverviewExtent();
    internal Point ToCanvas(Point world) => world - (Vector)Extent.TopLeft;
    internal Point ToWorld(Point local) => local + (Vector)Extent.TopLeft;

    public WorkflowCanvas(bool interactive = true, WorkflowCanvas? routeSource = null)
    {
        this.interactive = interactive;
        this.routeSource = routeSource;
        Extent = ContentExtent.Inflate(WorkspaceMargin);
        ClipToBounds = false;
        wires = new Wires(this) { IsHitTestVisible = false };
        ports = new Ports(this) { IsHitTestVisible = false, ZIndex = 2 };
        Children.Add(wires);
        Children.Add(ports);
        LayoutSurface();
        ActualThemeVariantChanged += (_, _) =>
        {
            foreach (var card in cards.Values) card.UpdateOutline();
            wires.InvalidateVisual();
            ports.InvalidateVisual();
        };
    }

    public void Update(WorkflowGraph value, WorkflowNode? selection, WorkflowAssigneeSources sources,
        bool showRejectRoutes, bool showApprovalDeadlines, WorkflowOutput? inspectedOutput,
        IReadOnlyDictionary<string, WorkflowConditionOption>? conditions = null)
    {
        this.inspectedOutput = inspectedOutput;
        this.showRejectRoutes = showRejectRoutes;
        this.showApprovalDeadlines = showApprovalDeadlines;
        this.conditions = conditions;
        workflow = value;
        selected = selection;
        foreach (var removed in cards.Keys.Except(value.Nodes).ToArray())
        {
            Children.Remove(cards[removed]);
            cards.Remove(removed);
        }

        foreach (var node in value.Nodes)
        {
            if (!cards.TryGetValue(node, out var card))
            {
                card = new NodeCard(this, node);
                cards.Add(node, card);
                Children.Add(card);
            }
            Position(card, node.Position);
            card.Update(node == selection, sources);
        }
        if (routeSource is null) UpdateExtent();
        InvalidateRoutes();
    }

    private void UpdateExtent(bool growOnly = false)
    {
        double left = 0, top = 0, right = MinimumWidth, bottom = MinimumHeight;
        if (workflow is not null)
            foreach (var node in workflow.Nodes)
            {
                if (node.Position.X < 0) left = Math.Min(left, node.Position.X - NodeMargin);
                if (node.Position.Y < 0) top = Math.Min(top, node.Position.Y - NodeMargin);
                right = Math.Max(right, node.Position.X + NodeWidth + NodeMargin);
                bottom = Math.Max(bottom, node.Position.Y + NodeHeight + NodeMargin);
            }
        ContentExtent = new Rect(left, top, right - left, bottom - top);
        var extent = ContentExtent.Inflate(WorkspaceMargin);
        SetExtent(growOnly ? Extent.Union(extent) : extent);
    }

    internal void SetExtent(Rect extent)
    {
        if (Extent == extent) return;
        var previous = Extent;
        Extent = extent;
        LayoutSurface();
        if (previous.TopLeft != extent.TopLeft)
            foreach (var (node, card) in cards) Position(card, node.Position);
        InvalidateRoutes();
        ExtentChanged?.Invoke(previous);
    }

    private void LayoutSurface()
    {
        Width = Extent.Width;
        Height = Extent.Height;
        wires.Width = ports.Width = Extent.Width;
        wires.Height = ports.Height = Extent.Height;
    }

    public void SelectCard(WorkflowNode node)
    {
        if (selected is { } previous && cards.TryGetValue(previous, out var oldCard)) oldCard.SetSelected(false);
        selected = node;
        if (cards.TryGetValue(node, out var newCard)) newCard.SetSelected(true);
        wires.InvalidateVisual();
        ports.InvalidateVisual();
    }

    internal void InspectOutput(WorkflowOutput? output)
    {
        if (ReferenceEquals(inspectedOutput, output)) return;
        inspectedOutput = output;
        wires.InvalidateVisual();
        ports.InvalidateVisual();
    }

    public static Point PlacementPosition(Point center) => ClampPosition(center - new Vector(NodeWidth / 2, NodeHeight / 2));

    private static Point ClampPosition(Point point) => new(
        Math.Clamp(point.X, -MaxNodeCoordinate, MaxNodeCoordinate),
        Math.Clamp(point.Y, -MaxNodeCoordinate, MaxNodeCoordinate));

    private void Select(WorkflowNode node) => NodeSelected?.Invoke(node);

    private void Move(NodeCard card, WorkflowNode node, Point point)
    {
        var position = ClampPosition(ToWorld(point));
        if (node.Position == position) return;
        node.Position = position;
        Position(card, node.Position);
        NodeMoving?.Invoke(node);
        UpdateExtent(growOnly: true);
        InvalidateRoutes();
    }

    internal void SyncPosition(WorkflowNode node)
    {
        if (!cards.TryGetValue(node, out var card)) return;
        Position(card, node.Position);
        InvalidateRoutes();
    }

    private void Position(Control child, Point position)
    {
        var local = ToCanvas(position);
        SetLeft(child, local.X);
        SetTop(child, local.Y);
    }

    private static Rect NodeBounds(WorkflowNode node) => new(node.Position, new Size(NodeWidth, NodeHeight));

    internal static bool ContainsNodePosition(Point position, bool fixedSheet) => fixedSheet
        ? position.X >= 0 && position.X <= MinimumWidth - LegacyNodeWidth &&
          position.Y >= 0 && position.Y <= MinimumHeight - LegacyNodeHeight
        : Math.Abs(position.X) <= MaxNodeCoordinate && Math.Abs(position.Y) <= MaxNodeCoordinate;

    internal static string KindName(WorkflowNodeKind kind) => kind switch
    {
        WorkflowNodeKind.Start => "开始",
        WorkflowNodeKind.SingleApproval => "单人审批",
        WorkflowNodeKind.Countersign => "会签审批",
        WorkflowNodeKind.Condition => "条件分支",
        WorkflowNodeKind.Copy => "抄送",
        _ => "结束"
    };

    internal static string IconKey(WorkflowNodeKind kind) => kind switch
    {
        WorkflowNodeKind.Start => "WorkflowStartIcon",
        WorkflowNodeKind.SingleApproval => "AlderIconAvatarPerson",
        WorkflowNodeKind.Countersign => "AlderIconCheckCircleFilled",
        WorkflowNodeKind.Condition => "WorkflowBranchIcon",
        WorkflowNodeKind.Copy => "AlderIconEnvelope",
        _ => "WorkflowEndIcon"
    };

    internal static string Tone(WorkflowNodeKind kind) => kind switch
    {
        WorkflowNodeKind.Start => "WorkflowGreenInk",
        WorkflowNodeKind.Condition => "WorkflowVioletInk",
        WorkflowNodeKind.SingleApproval => "AlderSoftInk",
        WorkflowNodeKind.Countersign => "WorkflowAmberInk",
        WorkflowNodeKind.Copy => "WorkflowCyanInk",
        _ => "AlderDangerInk"
    };

    internal static string BadgeName(WorkflowNodeKind kind) => kind switch
    {
        WorkflowNodeKind.SingleApproval => "审批",
        WorkflowNodeKind.Countersign => "会签",
        _ => KindName(kind)
    };

    internal static AlderAvatar Tile(WorkflowNodeKind kind)
    {
        var icon = new AlderPathIcon { Width = 16, Height = 16 };
        icon[!PathIcon.DataProperty] = new DynamicResourceExtension(IconKey(kind));
        icon[!AlderPathIcon.ForegroundProperty] = new DynamicResourceExtension("AlderOnAccent");
        icon[!ThemeProperty] = new DynamicResourceExtension("AlderFittedPathIconTheme");
        var tile = new AlderAvatar { Width = 32, Height = 32, CornerRadius = new CornerRadius(8), Fallback = icon };
        tile[!AlderAvatar.BackgroundProperty] = new DynamicResourceExtension(kind switch
        {
            WorkflowNodeKind.Start => "WorkflowGreenTile",
            WorkflowNodeKind.Condition => "WorkflowVioletTile",
            WorkflowNodeKind.SingleApproval => "AlderAccent",
            WorkflowNodeKind.Countersign => "WorkflowAmberTile",
            WorkflowNodeKind.Copy => "WorkflowCyanTile",
            _ => "AlderDanger"
        });
        return tile;
    }

    internal static AlderChip Badge(WorkflowNodeKind kind)
    {
        var badge = new AlderChip
        {
            Content = BadgeName(kind), Size = AlderSize.Small, Variant = ChipVariant.Soft,
            HorizontalAlignment = HorizontalAlignment.Left,
            Color = kind switch
            {
                WorkflowNodeKind.Start => AlderStatusColor.Success,
                WorkflowNodeKind.SingleApproval => AlderStatusColor.Accent,
                WorkflowNodeKind.Countersign => AlderStatusColor.Warning,
                WorkflowNodeKind.End => AlderStatusColor.Danger,
                _ => AlderStatusColor.Default
            }
        };
        if (kind is WorkflowNodeKind.Condition or WorkflowNodeKind.Copy)
        {
            badge[!AlderChip.ForegroundProperty] = new DynamicResourceExtension(Tone(kind));
            badge[!AlderChip.BackgroundProperty] = new DynamicResourceExtension(kind == WorkflowNodeKind.Condition ? "WorkflowVioletSoft" : "WorkflowCyanSoft");
        }
        return badge;
    }

    internal static void ConfigureNodeSurface(AlderCard card, bool bindBackground = true)
    {
        card.SetValue(AlderCard.CornerRadiusProperty, new CornerRadius(10), BindingPriority.Style);
        card.SetValue(AlderCard.PaddingProperty, new Thickness(12, 8), BindingPriority.Style);
        card.BorderThickness = new Thickness(1);
        card[!AlderCard.BorderBrushProperty] = new DynamicResourceExtension("AlderBorder");
        if (bindBackground)
            card[!AlderCard.BackgroundProperty] = new DynamicResourceExtension("WorkflowNodeSurface");
    }

    internal static IBrush Brush(Control control, string key) =>
        control.TryFindResource(key, control.ActualThemeVariant, out var value) && value is IBrush brush ? brush : Brushes.Transparent;

    private string ConditionSummary(WorkflowNode node)
    {
        var outputs = node.Outputs.Where(edge => edge.Route == WorkflowRoute.Match).OrderBy(edge => edge.Priority).ToArray();
        var condition = outputs.SelectMany(output => output.Rules).FirstOrDefault(rule => rule.IsConfigured);
        if (condition?.FieldKey is not { } key)
            return outputs.Length == 0 ? "待配置分支条件" : $"{outputs.Length} 条条件线";

        var field = conditions?.GetValueOrDefault(key);
        var comparison = condition.Operator switch
        {
            WorkflowConditionOperator.Greater => ">",
            WorkflowConditionOperator.AtLeast => "≥",
            WorkflowConditionOperator.Less => "<",
            WorkflowConditionOperator.AtMost => "≤",
            WorkflowConditionOperator.NotEqual => "≠",
            WorkflowConditionOperator.In => "属于",
            _ => "="
        };
        var value = condition.Operator is WorkflowConditionOperator.In
            ? string.Join("、", condition.Values.Select(DisplayValue))
            : DisplayValue(condition.ExpectedValue);
        return $"{field?.DisplayName ?? key} {comparison} {value}";

        string DisplayValue(string expected)
        {
            if (condition.ValueKind == WorkflowConditionValueKind.Enum)
                return field is not null && !field.Options.IsDefaultOrEmpty
                    ? field.Options.FirstOrDefault(option => option.Id == expected)?.DisplayName ?? expected
                    : expected;
            if ((condition.ValueKind is WorkflowConditionValueKind.Number or WorkflowConditionValueKind.Duration)
                && ConditionRule.TryNumber(expected, out var number))
            {
                var formatted = number.ToString("#,0.############################", CultureInfo.CurrentCulture);
                return string.IsNullOrWhiteSpace(field?.Unit) ? formatted : $"{formatted} {field.Unit}";
            }
            return expected;
        }
    }

    private sealed class NodeCard : Decorator
    {
        private readonly WorkflowCanvas owner;
        private readonly WorkflowNode node;
        private readonly TextBlock title;
        private readonly TextBlock details;
        private readonly AlderCard card;
        private readonly AlderChip deadline;
        private readonly SelectionFrame selectionFrame;
        private IPointer? pointer;
        private Point grab;
        private bool isSelected;
        private Point dragStart;

        public NodeCard(WorkflowCanvas owner, WorkflowNode node)
        {
            this.owner = owner;
            this.node = node;
            ClipToBounds = false;
            Width = NodeWidth;
            Height = NodeHeight;
            Cursor = new Cursor(StandardCursorType.Hand);
            Focusable = owner.interactive;
            FocusAdorner = null;
            if (owner.interactive)
            {
                AlderToolTip.SetShowDelay(this, 150);
                AlderToolTip.SetCloseDelay(this, 0);
            }

            deadline = new AlderChip { Size = AlderSize.Small, Variant = ChipVariant.Tertiary, IsVisible = false };
            deadline[!AlderChip.IconProperty] = new DynamicResourceExtension("AlderIconClock");
            var badges = new StackPanel
            {
                Orientation = Orientation.Horizontal, Spacing = 4,
                Children = { Badge(node.Kind), deadline }
            };
            title = new AlderTextBlock { FontWeight = FontWeight.SemiBold, TextTrimming = TextTrimming.CharacterEllipsis };
            details = new AlderDescription { TextWrapping = TextWrapping.NoWrap, TextTrimming = TextTrimming.CharacterEllipsis };
            card = new AlderCard
            {
                Content = new StackPanel
                {
                    Spacing = 1, VerticalAlignment = VerticalAlignment.Center, Children = { badges, title, details }
                }
            };
            ConfigureNodeSurface(card, bindBackground: false);
            selectionFrame = new SelectionFrame(this) { IsHitTestVisible = false, ClipToBounds = false };
            Child = new Grid { ClipToBounds = false, Children = { card, selectionFrame } };
        }

        public void Update(bool selection, WorkflowAssigneeSources sources)
        {
            title.Text = string.IsNullOrWhiteSpace(node.Name) ? "未命名节点" : node.Name;
            details.Text = node.Kind switch
            {
                WorkflowNodeKind.Start => "流程入口",
                WorkflowNodeKind.Condition => owner.ConditionSummary(node),
                WorkflowNodeKind.SingleApproval => node.Assignee.Id is not null ? sources.Name(node.Assignee) : "选择审批对象",
                WorkflowNodeKind.Countersign => node.Signers.Length == 0 ? "选择会签对象" : string.Join("、", node.Signers.Select(sources.Name)),
                WorkflowNodeKind.Copy => node.Recipients.Length > 0 ? string.Join("、", node.Recipients.Select(sources.Name))
                    : node.LegacyRecipients ?? "选择抄送对象",
                _ => "流程终点"
            };

            deadline.IsVisible = node.IsApproval && owner.showApprovalDeadlines && node.HasDeadline;
            deadline.Content = $"{node.Hours} 小时";
            SetSelected(selection);
            if (!owner.interactive) return;
            AutomationProperties.SetName(this, $"{KindName(node.Kind)}，{title.Text}，{details.Text}");
            var duration = deadline.IsVisible ? $"\n审批时限 · {deadline.Content}" : "";
            AlderToolTip.SetTip(this, $"{title.Text}\n{details.Text}{duration}");
        }

        public void SetSelected(bool selection)
        {
            isSelected = selection;
            ZIndex = selection ? 1 : 0;
            UpdateOutline();
        }

        public void UpdateOutline()
        {
            card.Background = Brush(owner, isSelected ? "WorkflowNodeSelectedSurface" : "WorkflowNodeSurface");
            selectionFrame.InvalidateVisual();
        }

        protected override void OnPointerEntered(PointerEventArgs e) { base.OnPointerEntered(e); UpdateOutline(); }
        protected override void OnPointerExited(PointerEventArgs e) { base.OnPointerExited(e); UpdateOutline(); }
        protected override void OnGotFocus(FocusChangedEventArgs e) { base.OnGotFocus(e); UpdateOutline(); }
        protected override void OnLostFocus(FocusChangedEventArgs e) { base.OnLostFocus(e); UpdateOutline(); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Key is Key.Enter or Key.Space)
            {
                owner.Select(node);
                e.Handled = true;
            }
        }

        protected override void OnPointerPressed(PointerPressedEventArgs e)
        {
            base.OnPointerPressed(e);
            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
            Focus(NavigationMethod.Pointer);
            owner.Select(node);
            grab = e.GetPosition(this);
            dragStart = node.Position;
            pointer = e.Pointer;
            pointer.Capture(this);
            e.PreventGestureRecognition();
            e.Handled = true;
        }

        protected override void OnPointerMoved(PointerEventArgs e)
        {
            base.OnPointerMoved(e);
            if (pointer != e.Pointer) return;
            owner.Move(this, node, e.GetPosition(owner) - new Vector(grab.X, grab.Y));
            e.Handled = true;
        }

        protected override void OnPointerReleased(PointerReleasedEventArgs e)
        {
            base.OnPointerReleased(e);
            if (pointer != e.Pointer || e.InitialPressMouseButton != MouseButton.Left) return;
            pointer = null;
            e.Pointer.Capture(null);
            CompleteDrag();
            e.Handled = true;
        }

        protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
        {
            base.OnPointerCaptureLost(e);
            if (pointer != e.Pointer) return;
            pointer = null;
            CompleteDrag();
        }
        private void CompleteDrag()
        {
            if (dragStart != node.Position) owner.NotifyNodeDragged();
        }

        private sealed class SelectionFrame(NodeCard node) : Control
        {
            public override void Render(DrawingContext context)
            {
                bool selected = node.isSelected;
                bool keyboardFocus = node.Classes.Contains(":focus-visible");
                if (!selected && !node.IsPointerOver && !keyboardFocus) return;
                var accent = Brush(this, selected || keyboardFocus ? "AlderAccent" : "AlderMuted");
                var bounds = new Rect(Bounds.Size).Deflate(new Thickness(.7));
                double radius = Math.Max(0, node.card.CornerRadius.TopLeft - .7);
                context.DrawRectangle(null, new Pen(accent, selected ? 1.5 : 1), bounds, radius, radius);
                if (!selected) return;

                var frame = new Rect(Bounds.Size).Inflate(3.5);
                var pen = new Pen(accent, 1);
                context.DrawRectangle(null, pen, frame);
                var fill = Brush(this, "AlderOnAccent");
                foreach (var corner in new[] { frame.TopLeft, frame.TopRight, frame.BottomLeft, frame.BottomRight })
                    context.DrawRectangle(fill, pen, new Rect(corner.X - 2.5, corner.Y - 2.5, 5, 5), .8, .8);
            }
        }
    }

    private void NotifyNodeDragged()
    {
        NodeDragged?.Invoke();
    }

    private void InvalidateRoutes()
    {
        wires.InvalidateRoutes();
        ports.InvalidateVisual();
    }

    private sealed class Wires(WorkflowCanvas owner) : Control
    {
        private sealed record Connection(WorkflowNode Source, WorkflowNode Target, WorkflowOutput Output,
            WorkflowWireRouter.Side Exit, WorkflowWireRouter.Side Entry);

        private sealed class Wire(Connection connection, WorkflowWireRouter.Path? route)
        {
            public WorkflowNode Source => connection.Source;
            public WorkflowNode Target => connection.Target;
            public WorkflowOutput Output => connection.Output;
            public WorkflowWireRouter.Path? Route { get; } = route;
            public StreamGeometry? Path { get; } = route?.BuildGeometry();
            public StreamGeometry? Arrow { get; } = route is not null ? CreateArrow(route.Terminal) : null;
        }
        private List<Wire>? wires;
        private Rect? overviewExtent;

        public void InvalidateRoutes()
        {
            wires = null;
            overviewExtent = null;
            InvalidateVisual();
        }

        private List<Wire> GetWires(WorkflowGraph graph) =>
            owner.routeSource?.wires.GetWires(graph) ?? (wires ??= CreateWires(graph));

        public Rect GetOverviewExtent()
        {
            if (overviewExtent is { } cached) return cached;
            var extent = owner.ContentExtent;
            if (owner.workflow is { } graph)
                foreach (var wire in GetWires(graph))
                    if (wire.Route is { } route)
                        foreach (var segment in route.Segments) extent = extent.Union(segment.Bounds.Inflate(2));
            overviewExtent = extent;
            return extent;
        }

        public CheckPath[] GetCheckPaths() => owner.workflow is { } graph
            ? GetWires(graph).Select(wire => new CheckPath(wire.Source, wire.Target, wire.Output, wire.Route)).ToArray()
            : [];

        public override void Render(DrawingContext context)
        {
            if (owner.workflow is not { } graph) return;
            using var transform = context.PushTransform(Matrix.CreateTranslation(-(Vector)owner.Extent.TopLeft));
            var labels = new List<(Wire Wire, string Text, string Ink, bool Selected)>();
            var activeWires = GetWires(graph);
            foreach (var wire in activeWires)
            {
                if (wire.Path is not { } path || wire.Arrow is not { } arrow) continue;
                bool rejected = wire.Output.Route == WorkflowRoute.Reject;
                bool timeout = wire.Output.Route == WorkflowRoute.Timeout;
                bool selected = IsSelected(wire);
                bool passed = owner.checkedOutputs.Contains(wire.Output);
                var ink = Brush(owner, passed ? "AlderAccent" : rejected ? "WorkflowRejectLine" : timeout ? "WorkflowAmberInk" : selected ? "AlderAccent" : "WorkflowLine");
                var dash = rejected ? new DashStyle([4, 4], 0) : timeout ? new DashStyle([2, 3], 0) : null;
                var pen = new Pen(ink, passed ? 2.5 : selected ? 1.8 : 1.45, dash, PenLineCap.Round, PenLineJoin.Round);
                context.DrawGeometry(null, pen, path);
                context.DrawGeometry(ink, null, arrow);
                string? label = wire.Output.Route switch
                {
                    WorkflowRoute.Match or WorkflowRoute.Otherwise => string.IsNullOrWhiteSpace(wire.Output.Name) ? wire.Output.Code : wire.Output.Name,
                    WorkflowRoute.Timeout => $"超时 · {wire.Source.Hours} 小时",
                    WorkflowRoute.Reject when owner.showApprovalDeadlines && wire.Source.UsesRejectionEndOnTimeout =>
                        owner.showRejectRoutes ? "拒绝 / 超时结束" : "超时结束",
                    WorkflowRoute.Reject => "拒绝",
                    WorkflowRoute.Approve when owner.showRejectRoutes => "同意",
                    _ => null
                };
                if (!string.IsNullOrWhiteSpace(label))
                    labels.Add((wire, label, rejected ? "AlderDangerInk" : timeout ? "WorkflowAmberInk" : selected ? "AlderSoftInk" : "AlderMuted", selected));
            }

            // Paint captions after all strokes. Reserve node bounds and the inspected branch's label first.
            var occupied = graph.Nodes.Select(node => NodeBounds(node).Inflate(3)).ToList();
            foreach (var label in labels.OrderByDescending(label => label.Selected))
            {
                var route = label.Wire.Route!;
                var otherRoutes = activeWires.Where(wire => wire != label.Wire).Select(wire => wire.Route).OfType<WorkflowWireRouter.Path>();
                DrawCaption(context, label.Text, route.CaptionAnchor, label.Ink, occupied, otherRoutes);
            }
        }

        public void RenderPorts(DrawingContext context)
        {
            if (owner.workflow is not { } graph) return;
            foreach (var wire in GetWires(graph))
            {
                if (wire.Route is not { } path) continue;
                var route = wire.Output.Route;
                bool passed = owner.checkedOutputs.Contains(wire.Output);
                string sourceInk = passed ? "AlderAccent" : route switch
                {
                    WorkflowRoute.Reject => "WorkflowRejectLine",
                    WorkflowRoute.Timeout => "WorkflowAmberInk",
                    WorkflowRoute.Otherwise => "WorkflowLine",
                    _ => IsSelected(wire) ? "AlderAccent" : Tone(wire.Source.Kind)
                };
                string targetInk = passed || route is WorkflowRoute.Reject or WorkflowRoute.Timeout || IsSelected(wire)
                    ? sourceInk : Tone(wire.Target.Kind);
                var outline = new Pen(Brush(owner, "WorkflowNodeSurface"), .8);
                context.DrawEllipse(Brush(owner, sourceInk), outline, path.Segments[0].Start, 4, 4);
                context.DrawEllipse(Brush(owner, targetInk), outline, path.Segments[^1].End, 4, 4);
            }
        }

        private bool IsSelected(Wire wire) => !owner.HasCheckHighlights && owner.selected == wire.Source && wire.Output.Route != WorkflowRoute.Reject &&
            (wire.Source.Kind != WorkflowNodeKind.Condition || wire.Output == owner.inspectedOutput);

        private List<Wire> CreateWires(WorkflowGraph graph)
        {
            var nodes = graph.Nodes.ToDictionary(node => node.Id);
            var indices = graph.Nodes.Select((node, index) => (node, index)).ToDictionary(item => item.node, item => item.index);
            var connections = new List<Connection>();
            foreach (var source in graph.Nodes)
            foreach (var output in source.Outputs)
            {
                if (!source.ShowsRoute(output.Route, owner.showRejectRoutes, owner.showApprovalDeadlines) ||
                    !nodes.TryGetValue(output.To, out var target)) continue;
                var delta = target.Position - source.Position;
                // Preserve the usual left-to-right reading direction, with vertical ports for stacked cards.
                bool horizontal = Math.Abs(delta.X) >= NodeWidth + 4 || Math.Abs(delta.Y) < NodeHeight;
                var (exit, entry) = horizontal
                    ? delta.X >= 0 ? (WorkflowWireRouter.Side.Right, WorkflowWireRouter.Side.Left)
                        : (WorkflowWireRouter.Side.Left, WorkflowWireRouter.Side.Right)
                    : delta.Y >= 0 ? (WorkflowWireRouter.Side.Bottom, WorkflowWireRouter.Side.Top)
                        : (WorkflowWireRouter.Side.Top, WorkflowWireRouter.Side.Bottom);
                connections.Add(new(source, target, output, exit, entry));
            }

            var ports = new Dictionary<(Connection, bool Incoming), WorkflowWireRouter.Endpoint>();
            var attachments = connections.SelectMany(connection => new[]
            {
                (Connection: connection, Incoming: false, Node: connection.Source, Other: connection.Target, Side: connection.Exit),
                (Connection: connection, Incoming: true, Node: connection.Target, Other: connection.Source, Side: connection.Entry)
            });
            foreach (var group in attachments.GroupBy(port => (port.Node, port.Side)))
            {
                bool horizontal = group.Key.Side is WorkflowWireRouter.Side.Left or WorkflowWireRouter.Side.Right;
                var ordered = group.OrderBy(port => horizontal ? port.Other.Position.Y : port.Other.Position.X)
                    .ThenBy(port => port.Connection.Output.Priority).ToArray();
                for (int i = 0; i < ordered.Length; i++)
                {
                    var port = ordered[i];
                    ports[(port.Connection, port.Incoming)] = new(indices[port.Node], port.Side, .1 + .8 * (i + 1d) / (ordered.Length + 1));
                }
            }

            var router = new WorkflowWireRouter(owner.Extent, graph.Nodes.Select(NodeBounds).ToArray());
            // Keep the ordinary flow continuous when a reject or deadline line needs an overpass.
            var routed = connections.OrderBy(connection => connection.Output.Route is WorkflowRoute.Reject or WorkflowRoute.Timeout)
                .Select(connection => (Connection: connection, Route: router.Route(ports[(connection, false)], ports[(connection, true)])))
                .ToArray();
            router.FinishRoutes();
            return routed.Select(item => new Wire(item.Connection, item.Route)).ToList();
        }

        private static StreamGeometry CreateArrow(WorkflowWireRouter.Segment last)
        {
            double length = last.Length;
            var direction = (Vector)(last.End - last.Start) / length;
            double scale = Math.Min(1, length / 9.5);
            var end = last.End - direction * (4 * scale);
            var origin = last.Start + direction * (length - 9.5 * scale);
            var side = new Vector(direction.Y, -direction.X) * (3.2 * scale);
            var arrow = new StreamGeometry();
            using (var geometry = arrow.Open())
            {
                geometry.BeginFigure(end, true);
                geometry.LineTo(origin + side);
                geometry.LineTo(origin - side);
                geometry.EndFigure(true);
            }
            return arrow;
        }

        private void DrawCaption(DrawingContext context, string value, Point anchor, string color, List<Rect> occupied,
            IEnumerable<WorkflowWireRouter.Path> otherRoutes)
        {
            var typeface = new Typeface(TextElement.GetFontFamily(owner), weight: FontWeight.Medium);
            var text = new FormattedText(value, System.Globalization.CultureInfo.CurrentCulture, FlowDirection.LeftToRight, typeface, 11, Brush(owner, color))
            {
                MaxTextWidth = 155, MaxLineCount = 1, Trimming = TextTrimming.CharacterEllipsis
            };
            var size = new Size(text.Width + 10, text.Height + 2);
            // Try the two sides of the wire before shifting along it. Extremely crowded graphs can
            // still expose every full caption in the inspector without drawing text over a node.
            foreach (double dy in new[] { -.6, .6, -1.7, 1.7, -2.8, 2.8 })
            foreach (double dx in new[] { 0, -.4, .4 })
            {
                var bounds = new Rect(
                    Math.Clamp(anchor.X + size.Width * (dx - .5), owner.Extent.Left + 1, owner.Extent.Right - size.Width - 1),
                    Math.Clamp(anchor.Y + size.Height * (dy - .5), owner.Extent.Top + 1, owner.Extent.Bottom - size.Height - 1),
                    size.Width, size.Height);
                if (occupied.Any(obstacle => obstacle.Intersects(bounds)) || otherRoutes.Any(route => route.Enters(bounds.Inflate(2)))) continue;
                occupied.Add(bounds.Inflate(2));
                context.DrawRectangle(Brush(owner, "AlderSurfaceSecondary"), new Pen(Brush(owner, "AlderBorder"), .7), bounds, 5, 5);
                context.DrawText(text, bounds.TopLeft + new Vector(5, 1));
                return;
            }
        }
    }

    private sealed class Ports(WorkflowCanvas owner) : Control
    {
        public override void Render(DrawingContext context)
        {
            using var transform = context.PushTransform(Matrix.CreateTranslation(-(Vector)owner.Extent.TopLeft));
            owner.wires.RenderPorts(context);
            owner.RenderCheckFrame(context);
        }
    }
}
