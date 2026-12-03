using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;

namespace Alder.Avalonia.Controls;

public sealed partial class AlderWorkflowEditor
{
    private static readonly Cursor PaletteCursor = new(StandardCursorType.Hand);
    private readonly List<(WorkflowNodeKind Kind, StackPanel Entry, AlderButton Tool, string SearchText)> paletteEntries = [];
    private readonly AlderSearchField nodeSearch = new() { PlaceholderText = "搜索节点…", FullWidth = true, Height = 28 };
    private readonly TextBlock noComponentMatch = Text("未找到匹配的节点组件。", 12, "AlderMuted", wrap: true);
    private AlderButton exportButton = null!;
    private UniformGrid? paletteGrid;
    private double libraryInset;
    private bool singlePane;

    private enum WorkspacePane { Canvas, Library, Inspector, InspectorWithCanvas }
    private WorkspacePane compactPane;
    private Action? arrangeWorkspace;
    private Action<WorkflowNode>? openInspectorForFailure;

    private void ShowCompactPane(WorkspacePane pane)
    {
        compactPane = pane;
        arrangeWorkspace?.Invoke();
    }

    private Control BuildWorkspace()
    {
        bool libraryOpen = true;
        bool inspectorOpen = true;
        var hideLibrary = Action("收起节点库", ButtonVariant.Secondary, "AlderIconChevronLeft", null, true);
        hideLibrary.Classes.Add("workflow-pane-close");
        hideLibrary.Name = "HideNodeLibrary";
        var hideInspector = Action("关闭节点属性", ButtonVariant.Secondary, "AlderIconXmark", null, true);
        hideInspector.Classes.Add("workflow-pane-close");
        var showLibrary = PaneLauncher("ShowNodeLibrary", "展开节点库", "WorkflowBranchIcon", HorizontalAlignment.Left);
        var showInspector = PaneLauncher("ShowNodeInspector", "展开节点属性", "AlderIconGear", HorizontalAlignment.Right);
        var library = BuildLibraryCard(hideLibrary);
        canvasDots = new DotField { IsHitTestVisible = false };
        var graph = BuildCanvasPanel(library, showLibrary, showInspector, out var canvasTools);
        var inspector = BuildInspectorPane(hideInspector);
        var libraryReveal = new WorkflowPanelReveal(library);
        var inspectorReveal = new WorkflowPanelReveal(inspector);
        Action? restoreGraphClip = null;
        var body = new Grid { ColumnDefinitions = new("*,356") };
        body[!Panel.BackgroundProperty] = new DynamicResourceExtension("WorkflowCanvasBrush");
        Grid.SetColumnSpan(canvasDots, 2);
        body.Children.Add(canvasDots);
        Place(body, graph, 0);
        Grid.SetColumnSpan(inspector, 2);
        body.Children.Add(inspector);
        body.Children.Add(checkNotice);
        AutomationProperties.SetLiveSetting(checkNotice, AutomationLiveSetting.Polite);
        graph.SizeChanged += (_, _) => PlaceCheckNotice();
        canvasTools.SizeChanged += (_, _) => PlaceCheckNotice();
        body.SizeChanged += (_, _) => SettleWorkspace();
        body.DetachedFromVisualTree += (_, _) => SettleWorkspace();
        arrangeWorkspace = ArrangeWorkspace;

        void SettleWorkspace()
        {
            libraryReveal.Reset();
            inspectorReveal.Reset();
            RestoreGraphClip();
            ResetCanvasPaneMotion();
            ArrangeWorkspace();
        }

        WirePaneAction(showLibrary, body, point => TogglePane(WorkspacePane.Library, true, point));
        WirePaneAction(hideLibrary, body, point => TogglePane(WorkspacePane.Library, false, point));
        WirePaneAction(showInspector, body, point => TogglePane(WorkspacePane.Inspector, true, point));
        WirePaneAction(hideInspector, body, point => TogglePane(WorkspacePane.Inspector, false, point));
        openInspectorForFailure = node =>
        {
            if (inspectorReveal.IsRunning) SettleWorkspace();
            if (singlePane ? compactPane == WorkspacePane.InspectorWithCanvas : inspectorOpen)
            {
                bool animate = !AlderMotion.GetReduced(body);
                var previous = animate ? CaptureCanvasFrame(body, canvasTools) : null;
                FinishCanvasPan();
                ResetCanvasPaneMotion();
                fit = false;
                CenterCanvasOn(node);
                if (TweenCanvasToLayout(body, canvasTools, previous) is { } move) AnimateCanvasFocus(body, move);
                return;
            }
            var origin = showInspector.TranslatePoint(new Rect(showInspector.Bounds.Size).Center, body) ??
                new Point(body.Bounds.Width - showInspector.Margin.Right - showInspector.Width / 2,
                    showInspector.Margin.Top + showInspector.Height / 2);
            TogglePane(WorkspacePane.Inspector, true, origin, node);
        };

        var shell = new Grid { RowDefinitions = new("74,*") };
        shell.Children.Add(BuildHeader());
        Grid.SetRow(body, 1);
        shell.Children.Add(body);
        return shell;

        void TogglePane(WorkspacePane pane, bool open, Point point, WorkflowNode? focusNode = null)
        {
            bool isLibrary = pane == WorkspacePane.Library;
            var reveal = isLibrary ? libraryReveal : inspectorReveal;
            var launcher = isLibrary ? showLibrary : showInspector;
            var close = isLibrary ? hideLibrary : hideInspector;
            if (reveal.IsRunning) return;

            var root = TopLevel.GetTopLevel(body);
            bool animate = root is not null && !AlderMotion.GetReduced(body);
            var previousCanvas = animate && (!singlePane || focusNode is not null) ? CaptureCanvasFrame(body, canvasTools) : null;
            ResetCanvasPaneMotion();
            if (focusNode is not null)
            {
                FinishCanvasPan();
                fit = false;
            }
            if (animate && root is not null)
                reveal.BeginAfterLayout(body, open, () => StartReveal(root));
            if (singlePane) compactPane = focusNode is not null ? WorkspacePane.InspectorWithCanvas : open ? pane : WorkspacePane.Canvas;
            else if (isLibrary) libraryOpen = open;
            else inspectorOpen = open;
            ArrangeWorkspace();
            if (!animate)
            {
                if (focusNode is not null)
                {
                    root?.UpdateLayout();
                    CenterCanvasOn(focusNode);
                }
                Finish();
            }

            void StartReveal(TopLevel top)
            {
                if (focusNode is not null) CenterCanvasOn(focusNode);
                // The right launcher's resting position is at the canvas edge after its column is released.
                var origin = open ? point : new Point(isLibrary
                    ? launcher.Margin.Left + launcher.Width / 2
                    : body.Bounds.Width - launcher.Margin.Right - launcher.Width / 2,
                    launcher.Margin.Top + launcher.Height / 2);
                var moveCanvas = TweenCanvasToLayout(body, canvasTools, previousCanvas);
                if (!isLibrary && open && moveCanvas is not null)
                    KeepGraphVisibleBehindInspector();
                reveal.Play(top, body, origin, open, moveCanvas, Finish);
            }

            void Finish()
            {
                if (!isLibrary) RestoreGraphClip();
                ArrangeWorkspace();
                var target = open ? (Button)close : launcher;
                if (target.IsEffectivelyVisible) target.Focus();
            }
        }

        void KeepGraphVisibleBehindInspector()
        {
            if (viewport.GetVisualDescendants().OfType<ScrollContentPresenter>().FirstOrDefault() is not { } presenter) return;
            // The inspector has reserved its final width, but the moving graph still occupies the
            // old right-hand area until the ripple covers it. Keep the vertical scroll clip.
            var previousClip = presenter.Clip;
            bool previousPresenterClip = presenter.ClipToBounds;
            bool previousViewportClip = viewport.ClipToBounds;
            graph.ClipToBounds = false;
            viewport.SetCurrentValue(ClipToBoundsProperty, false);
            presenter.SetCurrentValue(ClipToBoundsProperty, false);
            presenter.Clip = new RectangleGeometry(new Rect(0, 0, body.Bounds.Width, presenter.Bounds.Height));
            restoreGraphClip = () =>
            {
                graph.ClipToBounds = true;
                viewport.SetCurrentValue(ClipToBoundsProperty, previousViewportClip);
                presenter.SetCurrentValue(ClipToBoundsProperty, previousPresenterClip);
                presenter.Clip = previousClip;
            };
        }

        void RestoreGraphClip()
        {
            restoreGraphClip?.Invoke();
            restoreGraphClip = null;
        }

        void ArrangeWorkspace()
        {
            var width = body.Bounds.Width;
            if (width <= 0) return;
            bool compact = singlePane = width < 850;
            bool showLibraryOnly = compact && compactPane == WorkspacePane.Library;
            bool showInspectorOnly = compact && compactPane == WorkspacePane.Inspector;
            bool compactSplit = compact && compactPane == WorkspacePane.InspectorWithCanvas;
            bool showInspectorColumn = compactSplit || !compact && inspectorOpen;
            double inspectorWidth = compactSplit ? Math.Min(302, width * .56) : width >= 1260 ? 356 : width >= 1100 ? 342 : 302;
            body.ColumnDefinitions[1].Width = new GridLength(showInspectorColumn ? inspectorWidth : 0);
            bool fullWidthInspector = compact && !compactSplit;
            inspector.HorizontalAlignment = fullWidthInspector ? HorizontalAlignment.Stretch : HorizontalAlignment.Right;
            inspector.Width = fullWidthInspector ? double.NaN : inspectorWidth - 14;
            inspector.Margin = fullWidthInspector ? new Thickness(12) : new Thickness(0, 14, 14, 14);
            graph.IsVisible = !showInspectorOnly || inspectorReveal.IsRunning;
            inspector.IsVisible = showInspectorColumn || showInspectorOnly || inspectorReveal.IsRunning;
            library.IsVisible = libraryReveal.IsRunning || (compact ? showLibraryOnly : libraryOpen);
            bool compactCanvas = compact && compactPane == WorkspacePane.Canvas &&
                !libraryReveal.IsRunning && !inspectorReveal.IsRunning;
            showLibrary.IsVisible = compactCanvas || !compact && !libraryOpen && !libraryReveal.IsRunning;
            showInspector.IsVisible = compactCanvas || !compact && !inspectorOpen && !inspectorReveal.IsRunning;
            library.Width = compact ? double.NaN : width >= 1260 ? 216 : 196;
            library.HorizontalAlignment = compact ? HorizontalAlignment.Stretch : HorizontalAlignment.Left;
            if (paletteGrid is { } entries) entries.Columns = compact && width >= 380 ? 2 : 1;
            viewport.IsVisible = !showLibraryOnly || libraryReveal.IsRunning;
            canvas.IsHitTestVisible = !compact || compactCanvas || compactSplit;
            checkNotice.IsVisible = checkPassed.HasValue && !showLibraryOnly && !showInspectorOnly;

            // Keep the fitted graph clear of the floating library. The scroll viewport still spans the whole board.
            double inset = !compact && libraryOpen ? library.Margin.Left + library.Width + library.Margin.Right : 0;
            canvasTools.Margin = new Thickness(Math.Min(inset, Math.Max(0, width - inspectorWidth - 330)) + 14, 0, 14, 14);
            PlaceCheckNotice();
            if (inset != libraryInset)
            {
                var margin = scaledCanvas.Margin;
                scaledCanvas.Margin = new Thickness(inset + Math.Max(0, margin.Left - libraryInset), margin.Top, 0, 0);
                libraryInset = inset;
                if (fit) FitCanvas();
            }
        }

        void PlaceCheckNotice()
        {
            double width = graph.Bounds.Width;
            double freeWidth = width - canvasTools.Margin.Left - canvasTools.Bounds.Width - 28;
            bool sameRow = freeWidth >= 120;
            checkNotice.MaxWidth = Math.Clamp(sameRow ? freeWidth : width - 28, 0, 296);
            double bottom = sameRow ? 14 : canvasTools.Margin.Bottom + canvasTools.Bounds.Height + 6;
            checkNotice.Margin = new Thickness(14, 0, 14, bottom);
        }
    }

    private static AlderBloomMenuTrigger PaneLauncher(string name, string label, string icon, HorizontalAlignment side)
    {
        var launcher = new AlderBloomMenuTrigger
        {
            Name = name, Width = 44, Height = 44, CornerRadius = new CornerRadius(22),
            BorderThickness = new Thickness(1), Margin = new Thickness(14), ClipToBounds = false,
            HorizontalAlignment = side, VerticalAlignment = VerticalAlignment.Top, Cursor = PaletteCursor,
            Content = Glyph(icon, "AlderInk", 18), IsVisible = false
        };
        launcher[!ThemeProperty] = new DynamicResourceExtension("AlderBloomMenuTriggerTheme");
        launcher[!BackgroundProperty] = new DynamicResourceExtension("AlderSurface");
        launcher[!BorderBrushProperty] = new DynamicResourceExtension("AlderBorder");
        launcher[!AlderBloomMenuTrigger.BoxShadowProperty] = new DynamicResourceExtension("AlderToolbarShadow");
        AutomationProperties.SetName(launcher, label);
        AlderToolTip.SetTip(launcher, label);
        return launcher;
    }

    private static void WirePaneAction(Button button, Visual coordinateSpace, Action<Point> action)
    {
        Point? pointerOrigin = null;
        button.AddHandler(PointerReleasedEvent, (_, e) =>
        {
            pointerOrigin = new Rect(button.Bounds.Size).Contains(e.GetPosition(button)) ? e.GetPosition(coordinateSpace) : null;
        }, RoutingStrategies.Tunnel);
        button.AddHandler(KeyDownEvent, (_, _) => pointerOrigin = null, RoutingStrategies.Tunnel);
        button.Click += (_, _) =>
        {
            var origin = pointerOrigin ?? button.TranslatePoint(new Rect(button.Bounds.Size).Center, coordinateSpace) ?? default;
            pointerOrigin = null;
            action(origin);
        };
    }

    private static Border Edge(Control child, Thickness thickness)
    {
        var edge = new Border { Child = child, BorderThickness = thickness };
        edge[!Border.BorderBrushProperty] = new DynamicResourceExtension("AlderSeparator");
        return edge;
    }

    private Control BuildHeader()
    {
        var bar = new Grid { ColumnDefinitions = new("Auto,*,Auto"), ColumnSpacing = 14, Margin = new Thickness(18, 0) };
        var mark = new AlderAvatar
        {
            Variant = AvatarVariant.Soft, Color = AvatarColor.Accent,
            Fallback = Glyph("WorkflowBranchIcon", "AlderAccent", 18), Width = 36, Height = 36,
            VerticalAlignment = VerticalAlignment.Center
        };
        var brandText = new StackPanel
        {
            VerticalAlignment = VerticalAlignment.Center,
            Children = { Text("工作流设计器", 16, weight: FontWeight.SemiBold), Text("工作流模板", 11, "AlderMuted") }
        };
        var brand = Row(10, mark, brandText);
        var names = new StackPanel
        {
            Spacing = 3, MaxWidth = 248,
            VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center
        };
        workflowTitle.TextTrimming = TextTrimming.CharacterEllipsis;
        workflowVersion.TextTrimming = TextTrimming.CharacterEllipsis;
        workflowVersion.Margin = new Thickness(7, 0, 0, 0);
        workflowVersion.MaxWidth = 70;
        var nameContent = new Grid { ColumnDefinitions = new("*,Auto"), HorizontalAlignment = HorizontalAlignment.Left };
        Place(nameContent, workflowTitle, 0);
        Place(nameContent, workflowVersion, 1);
        names.Children.Add(nameContent);
        workflowBusinessProcess.HorizontalAlignment = HorizontalAlignment.Left;
        workflowBusinessProcess.TextTrimming = TextTrimming.CharacterEllipsis;
        names.Children.Add(workflowBusinessProcess);
        Place(bar, brand, 0);
        Place(bar, names, 1);

        var check = Action("校验工作流", ButtonVariant.Primary, "AlderIconCheck", RunTemplateCheck);
        check[!BackgroundProperty] = new DynamicResourceExtension("AlderDialogSuccessSoft");
        check[!ForegroundProperty] = new DynamicResourceExtension("AlderDialogSuccessInk");
        undoEdit = Action("撤销", ButtonVariant.Ghost, "AlderIconUndo", () => MoveThroughHistory(historyPosition - 1), true);
        redoEdit = Action("重做", ButtonVariant.Ghost, "AlderIconRedo", () => MoveThroughHistory(historyPosition + 1), true);
        UpdateHistoryActions();
        exportButton = Action("导出", ButtonVariant.Primary, "AlderIconDownload", null);
        exportButton[!BackgroundProperty] = new DynamicResourceExtension("WorkflowCyanSoft");
        exportButton[!ForegroundProperty] = new DynamicResourceExtension("WorkflowCyanInk");
        exportButton.CommandParameter = this;
        exportButton.Click += (_, e) =>
        {
            if (FocusUnconnectedEmptyNode()) e.Handled = true;
        };
        UpdateExportButton();
        var primaryActions = new[] { check, exportButton, saveButton };
        var actions = Row(6, undoEdit, redoEdit, check, exportButton, saveButton);
        actions.HorizontalAlignment = HorizontalAlignment.Right;
        Place(bar, actions, 2);
        var strip = Edge(bar, new Thickness(0, 0, 0, 1));
        strip[!Border.BackgroundProperty] = new DynamicResourceExtension("AlderSurface");
        strip.SizeChanged += (_, e) =>
        {
            double width = e.NewSize.Width - bar.Margin.Left - bar.Margin.Right;
            bool compact = width < 860;
            foreach (var button in primaryActions)
                SetWorkspaceIconOnly(button, compact);
            brandText.IsVisible = !compact;
            mark.IsVisible = width >= 420;
            bar.ColumnSpacing = width < 430 ? 5 : 14;
            actions.Spacing = width < 460 ? 3 : 6;
        };
        strip.AttachedToVisualTree += (_, _) =>
        {
            bool titleBar = TopLevel.GetTopLevel(this) is AlderWindow { ShowTitleBar: false } window && window.Content == this;
            bar.Margin = titleBar ? OperatingSystem.IsMacOS() ? new Thickness(86, 0, 18, 0) : new Thickness(18, 0, 150, 0) : new Thickness(18, 0);
            WindowDecorationProperties.SetElementRole(strip, titleBar ? WindowDecorationsElementRole.TitleBar : WindowDecorationsElementRole.None);
            WindowDecorationProperties.SetElementRole(actions, WindowDecorationsElementRole.User);
        };
        return strip;
    }

    private void UpdateExportButton()
    {
        exportButton.Command = ExportCommand;
        exportButton.IsVisible = ExportCommand is not null;
    }

    private Grid BuildCanvasPanel(AlderCard library, Button showLibrary, Button showInspector, out StackPanel dock)
    {
        var board = new Grid
        {
            Name = "GraphBoard", ClipToBounds = true, Background = Brushes.Transparent,
            Children = { viewport, library, showLibrary, showInspector }
        };
        AutomationProperties.SetName(board, "流程画布");
        var overview = new WorkflowOverview(this);
        var miniMap = PanelCard(overview);
        miniMap.HorizontalAlignment = HorizontalAlignment.Left;
        miniMap.Padding = new Thickness(7);
        var mapButton = Action("隐藏小地图", ButtonVariant.Ghost, null, null, true);
        mapButton.Classes.Add("workflow-map");
        mapButton.Classes.Add("active");
        mapButton.Click += (_, _) =>
        {
            miniMap.IsVisible = !miniMap.IsVisible;
            mapButton.Classes.Set("active", miniMap.IsVisible);
            var label = miniMap.IsVisible ? "隐藏小地图" : "显示小地图";
            AutomationProperties.SetName(mapButton, label);
            AlderToolTip.SetTip(mapButton, label);
            overview.SetOpen(miniMap.IsVisible);
        };
        mapButton.Icon = Geometry.Parse("M2 3 H14 V13 H2 Z M4 6 H7 V9 H4 Z M9 7 H12 V11 H9 Z");
        var bar = Row(6, zoomField, mapButton, rejectionLegend);
        dock = new StackPanel
        {
            Name = "CanvasTools", Spacing = 7, HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Bottom, RenderTransform = canvasToolsPaneTransform, Children = { miniMap, bar }
        };
        dock[!IsVisibleProperty] = viewport[!IsVisibleProperty];
        board.Children.Add(dock);
        board.SizeChanged += (_, e) =>
        {
            library.MaxHeight = Math.Max(0, e.NewSize.Height - 28);
            overview.MaxWidth = Math.Max(0, e.NewSize.Width - 42);
        };
        viewport.ScrollChanged += (_, _) => overview.InvalidateViewport();
        canvas.SizeChanged += (_, _) => overview.InvalidateViewport();
        canvas.NodeMoving += overview.MoveNode;
        canvas.NodeDragged += overview.UpdateScene;
        overviewSurface = overview;
        overview.SetOpen(true);
        ConfigurePlacementBoard(board);
        ConfigureCanvasPan();
        return board;
    }

    private static void StyleWorkspaceAction(AlderButton button)
    {
        button.Classes.Add("workflow-action");
    }

    private static void SetWorkspaceIconOnly(AlderButton button, bool iconOnly)
    {
        var label = AutomationProperties.GetName(button);
        button.IsIconOnly = iconOnly;
        button.Content = iconOnly ? null : label;
        AlderToolTip.SetTip(button, label);
    }

    private static AlderCard PanelCard(Control content)
    {
        var surface = new AlderCard
        {
            Content = content, CornerRadius = new CornerRadius(10), BorderThickness = new Thickness(1)
        };
        surface[!BorderBrushProperty] = new DynamicResourceExtension("AlderBorder");
        return surface;
    }

    private AlderCard BuildLibraryCard(AlderButton hideLibrary)
    {
        var header = new Grid { ColumnDefinitions = new("*,Auto"), MinHeight = 27 };
        Place(header, Text("节点库", 13, weight: FontWeight.SemiBold), 0);
        Place(header, hideLibrary, 1);
        var pane = new StackPanel { Spacing = 10 };
        pane.Children.Add(paletteHost);
        pane.Children.Add(noComponentMatch);
        StyleWorkflowField(nodeSearch);
        AutomationProperties.SetName(nodeSearch, "搜索节点组件");
        nodeSearch.TextChanged += (_, _) => FilterPalette();
        var top = new StackPanel { Spacing = 5, Children = { header, Separator(), nodeSearch } };
        var contents = new Grid { RowDefinitions = new("Auto,*"), RowSpacing = 7 };
        contents.Children.Add(top);
        var scroll = Scroll(pane);
        scroll.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
        scroll.Margin = new Thickness(0, 5, 0, 0);
        Grid.SetRow(scroll, 1);
        contents.Children.Add(scroll);
        var library = PanelCard(contents);
        library.Name = "NodeLibraryCard";
        AutomationProperties.SetHelpText(library, "把节点组件拖到画布，在落点松开鼠标。");
        library.Padding = new Thickness(12, 9, 12, 8);
        library.Margin = new Thickness(13, 14, 13, 14);
        library.Width = 216;
        library.HorizontalAlignment = HorizontalAlignment.Left;
        library.VerticalAlignment = VerticalAlignment.Top;
        library.Styles.Add(new Style(s => s.OfType<AlderButton>().Class("workflow-node-tool"))
        {
            Setters =
            {
                new Setter(BackgroundProperty, new DynamicResourceExtension("AlderSurfaceSecondary")),
                new Setter(BorderBrushProperty, new DynamicResourceExtension("AlderBorder"))
            }
        });
        library.Styles.Add(new Style(s => s.OfType<AlderButton>().Class("workflow-node-tool").Class("active-node-kind"))
        {
            Setters =
            {
                new Setter(BackgroundProperty, new DynamicResourceExtension("WorkflowNodeSelectedSurface")),
                new Setter(BorderBrushProperty, new DynamicResourceExtension("AlderAccent"))
            }
        });
        return library;
    }

    private void BuildPalette()
    {
        var buttons = new UniformGrid { Columns = singlePane && Bounds.Width >= 380 ? 2 : 1 };
        paletteGrid = buttons;
        paletteEntries.Clear();
        foreach (var (kind, title, category, description) in new[]
        {
            (WorkflowNodeKind.Start, "开始", "开始节点", "流程触发起点"),
            (WorkflowNodeKind.Condition, "条件分支", "条件分支", "按条件分流"),
            (WorkflowNodeKind.SingleApproval, "审批", "审批节点", "单选人员或角色"),
            (WorkflowNodeKind.Countersign, "会签", "会签节点", "人员或角色可多选"),
            (WorkflowNodeKind.Copy, "抄送", "抄送节点", "通知相关人员或角色"),
            (WorkflowNodeKind.End, "结束", "结束节点", "流程归档终点")
        })
        {
            var button = Action(title, ButtonVariant.Outline, null, null);
            button.Classes.Add("workflow-node-tool");
            button.FullWidth = true;
            button.Height = 56;
            button.CornerRadius = new CornerRadius(8);
            button.Padding = new Thickness(10, 6);
            button.HorizontalContentAlignment = HorizontalAlignment.Left;
            button.Cursor = PaletteCursor;
            button.IsEnabled = workflow.CanAddNode(kind);
            string addLabel = $"添加{WorkflowCanvas.KindName(kind)}节点";
            AutomationProperties.SetName(button, addLabel);
            AlderToolTip.SetTip(button, $"拖到画布以{addLabel}");
            var caption = new StackPanel
            {
                MinWidth = 0, VerticalAlignment = VerticalAlignment.Center, Spacing = 1,
                Children = {
                    Text(title, 12, weight: FontWeight.SemiBold),
                    new AlderDescription { Text = description, FontSize = 10, TextWrapping = TextWrapping.NoWrap,
                        TextTrimming = TextTrimming.CharacterEllipsis }
                }
            };
            var row = new Grid { ColumnDefinitions = new("Auto,*"), ColumnSpacing = 8 };
            Place(row, WorkflowCanvas.Tile(kind), 0);
            Place(row, caption, 1);
            row.IsHitTestVisible = false;
            button.Content = row;
            var entry = new StackPanel { Spacing = 7, Margin = new Thickness(0, 0, 0, 14),
                Children = { Text(category, 12, "AlderMuted"), button } };
            paletteEntries.Add((kind, entry, button, $"{title} {category} {description} {WorkflowCanvas.KindName(kind)}"));
            buttons.Children.Add(entry);
            EnablePaletteDrag(button, kind);
        }
        paletteHost.Content = buttons;

        UpdatePaletteToolState();
        FilterPalette();
    }

    private void UpdatePaletteToolState()
    {
        foreach (var (kind, _, tool, _) in paletteEntries)
            tool.Classes.Set("active-node-kind", selected?.Kind == kind);
    }

    private void FilterPalette()
    {
        var query = nodeSearch.Text?.Trim() ?? "";
        foreach (var (_, entry, _, searchText) in paletteEntries)
            entry.IsVisible = searchText.Contains(query, StringComparison.CurrentCultureIgnoreCase);
        noComponentMatch.IsVisible = !paletteEntries.Any(item => item.Entry.IsVisible);
    }
}
