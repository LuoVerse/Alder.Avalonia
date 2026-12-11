using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.LogicalTree;
using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Alder.Avalonia.Controls;
using Alder.Avalonia.Gallery.Controls;
using Alder.Avalonia.Gallery.ViewModels;

namespace Alder.Avalonia.Gallery.Views;

public partial class GalleryView : UserControl
{
    private const double InitialCalendarCardHeight = 430;
    private const double InitialFieldCardHeight = 215;

    private static readonly Dictionary<string, Func<ScrollViewer>> PageFactories = new(StringComparer.Ordinal)
    {
        ["Button"] = () => CreateGroupedPage(
            () => CreateExamples(new ButtonExample(), new ButtonViewModel(), "Button"),
            () => CreateExamples(new ButtonGroupExample(), new ButtonGroupViewModel(), "ButtonGroup")),
        ["ToggleButton"] = () => CreatePage(CreateExamples(new ToggleButtonExample(), new ToggleButtonViewModel())),
        ["ToggleSplitButton"] = () => CreatePage(CreateExamples(new ToggleSplitButtonExample(), new ToggleSplitButtonViewModel())),
        ["MaskedTextBox"] = () => CreatePage(CreateExamples(new MaskedTextBoxExample(), new MaskedTextBoxViewModel())),
        ["RefreshContainer"] = () => CreatePage(CreateExamples(new RefreshContainerExample(), new RefreshContainerViewModel())),
        ["NumberValue"] = () => CreatePage(new NumberValueExample()),
        ["PressableFeedback"] = () => CreatePage(new PressableFeedbackExample()),
        ["Rating"] = () => CreatePage(new RatingExample()),
        ["TrendChip"] = () => CreatePage(new TrendChipExample()),
        ["EmojiReactionButton"] = () => CreatePage(CreateExamples(new EmojiReactionButtonExample(), new EmojiReactionButtonViewModel())),
        ["ApprovalCard"] = () => CreatePage(CreateExamples(new ApprovalCardExample(), new AiExampleViewModel())),
        ["ChainOfThought"] = () => CreatePage(CreateExamples(new ChainOfThoughtExample(), new AiExampleViewModel())),
        ["ChatAttachment"] = () => CreatePage(CreateExamples(new ChatAttachmentExample(), new ChatAttachmentViewModel())),
        ["ChatConversation"] = () => CreatePage(CreateExamples(new ChatConversationExample(), new AiExampleViewModel())),
        ["ChatListView"] = () => CreatePage(CreateExamples(new ChatListViewExample(), new AiExampleViewModel())),
        ["ChatLoader"] = () => CreatePage(CreateExamples(new ChatLoaderExample(), new AiExampleViewModel())),
        ["ChatMessage"] = () => CreatePage(CreateExamples(new ChatMessageExample(), new AiExampleViewModel())),
        ["ChatMessageActions"] = () => CreatePage(CreateExamples(new ChatMessageActionsExample(), new AiExampleViewModel())),
        ["ChatSource"] = () => CreatePage(CreateExamples(new ChatSourceExample(), new AiExampleViewModel())),
        ["ChatTool"] = () => CreatePage(CreateExamples(new ChatToolExample(), new AiExampleViewModel())),
        ["CodeBlock"] = () => CreatePage(CreateExamples(new CodeBlockExample(), new AiExampleViewModel())),
        ["Loader"] = () => CreatePage(CreateExamples(new LoaderExample(), new AiExampleViewModel())),
        ["Markdown"] = () => CreatePage(CreateExamples(new MarkdownExample(), new AiExampleViewModel())),
        ["ModelSelector"] = () => CreatePage(CreateExamples(new ModelSelectorExample(), new AiExampleViewModel())),
        ["PromptInput"] = () => CreatePage(CreateExamples(new PromptInputExample(), new AiExampleViewModel())),
        ["PromptSuggestion"] = () => CreatePage(CreateExamples(new PromptSuggestionExample(), new AiExampleViewModel())),
        ["Reasoning"] = () => CreatePage(CreateExamples(new ReasoningExample(), new AiExampleViewModel())),
        ["TextShimmer"] = () => CreatePage(CreateExamples(new TextShimmerExample(), new AiExampleViewModel())),
        ["EmojiPicker"] = () => CreatePage(CreateExamples(new EmojiPickerExample(), new EmojiPickerViewModel())),
        ["Checkbox"] = () => CreatePage(CreateExamples(new CheckBoxExample(), new CheckBoxViewModel())),
        ["RadioButtonGroup"] = () => CreatePage(CreateExamples(new RadioButtonGroupExample(), new RadioButtonGroupViewModel())),
        ["SalashWindow"] = () => CreatePage(new SalashWindowExample()),
        ["DropZone"] = () => CreatePage(CreateExamples(new DropZoneExample(), new DropZoneViewModel())),
        ["NumberStepper"] = () => CreatePage(CreateExamples(new NumberStepperExample(), new NumberStepperViewModel())),
        ["InlineSelect"] = () => CreatePage(WithCornerExample(new InlineSelectExample(), "InlineSelect")),
        ["NativeSelect"] = () => CreatePage(CreateExamples(new NativeSelectExample(), new FormSelectViewModel())),
        ["TextField"] = () => CreatePage(CreateExamples(new TextFieldExample(), new FormDemoViewModel())),
        ["Fieldset"] = () => CreatePage(CreateExamples(new FieldsetExample(), new FormDemoViewModel())),
        ["Form"] = () => CreatePage(CreateExamples(new FormExample(), new FormDemoViewModel())),
        ["FieldMessages"] = () => CreatePage(CreateExamples(new FieldMessagesExample(), new FormDemoViewModel())),
        ["RichTextEditor"] = () => CreatePage(CreateExamples(new RichTextEditorExample(), new RichTextEditorViewModel())),
        ["CheckboxButtonGroup"] = () => CreatePage(CreateExamples(new CheckboxButtonGroupExample(), new CheckboxButtonGroupViewModel())),
        ["Input"] = () => CreateGroupedPage(
            () => CreateExamples(new InputExample(), new InputViewModel(), "Input"),
            () => CreateExamples(new InputGroupExample(), new InputGroupViewModel(), "InputGroup"),
            () => CreateExamples(new InputOtpExample(), new InputOtpViewModel(), "InputOTP"),
            () => CreateExamples(new NumberFieldExample(), new NumberFieldViewModel(), "NumberField"),
            () => CreateExamples(new SearchFieldExample(), new SearchFieldViewModel(), "SearchField"),
            () => CreateExamples(new TextAreaExample(), new TextAreaViewModel(), "TextArea")),
        ["Selection"] = () => CreateGroupedPage(
            () => CreateExamples(new ChoiceExample(), new ChoiceViewModel(), "Selection"),
            () => CreateExamples(new RadioGroupExample(), new RadioGroupViewModel(), "RadioGroup")),
        ["Switch"] = () => CreatePage(CreateExamples(new NotificationExample(), new NotificationViewModel())),
        ["CellSwitch"] = () => CreatePage(new CellSwitchExample()),
        ["Resizable"] = () => CreatePage(new ResizableExample()),
        ["Toolbar"] = () => CreatePage(CreateExamples(new ToolbarExample(), new ToolbarViewModel())),
        ["Slider"] = () => CreatePage(CreateExamples(new SliderExample(), new SliderViewModel())),
        ["CellSlider"] = () => CreatePage(new CellSliderExample()),
        ["ActionBar"] = () => CreatePage(new ActionBarExample()),
        ["ExpandableActionBar"] = () => CreatePage(CreateExamples(new ExpandableActionBarExample(), new ExpandableActionBarViewModel())),
        ["OverflowActions"] = () => CreatePage(CreateExamples(new OverflowActionsExample(), new OverflowActionsViewModel())),
        ["EmptyState"] = () => CreatePage(new EmptyStateExample()),
        ["FileTree"] = () => CreatePage(new FileTreeExample()),
        ["FloatingToc"] = () => CreatePage(new FloatingTocExample()),
        ["HoloCard"] = () => CreatePage(CreateExamples(new HoloCardExample(), new HoloCardViewModel())),
        ["HoverCard"] = () => CreatePage(CreateExamples(new HoverCardExample(), new HoverCardViewModel())),
        ["ImageView"] = () => CreatePage(new ImageViewExample()),
        ["QrCode"] = () => CreatePage(CreateExamples(new QrCodeExample(), new CodeSizeViewModel(104, 88))),
        ["Barcode"] = () => CreatePage(CreateExamples(new BarcodeExample(), new CodeSizeViewModel(280, 70))),
        ["Kanban"] = () => CreatePage(CreateExamples(new KanbanExample(), new KanbanViewModel())),
        ["ItemCard"] = () => CreatePage(CreateExamples(new ItemCardExample(), new ProDataDisplayViewModel())),
        ["Kpi"] = () => CreatePage(CreateExamples(new KpiExample(), new ProDataDisplayViewModel())),
        ["ListView"] = () => CreatePage(CreateExamples(new ListViewExample(), new ProDataDisplayViewModel())),
        ["Map"] = () => CreatePage(CreateExamples(new MapExample(), new MapViewModel())),
        ["Timeline"] = () => CreatePage(new TimelineExample()),
        ["Widget"] = () => CreatePage(CreateExamples(new WidgetExample(), new ProDataDisplayViewModel())),
        ["Agenda"] = () => CreatePage(new AgendaExample()),
        ["Carousel"] = () => CreatePage(new CarouselExample()),
        ["DateAndTime"] = () => CreateSectionPage(
            ("Calendar", new CalendarExample(), new CalendarViewModel(), InitialCalendarCardHeight),
            ("DateField", new DateFieldExample(), new DateFieldViewModel(), InitialFieldCardHeight),
            ("DatePicker", new DatePickerExample(), new DatePickerViewModel(), InitialFieldCardHeight),
            ("DateRangePicker", new DateRangePickerExample(), new DateRangePickerViewModel(), InitialFieldCardHeight),
            ("RangeCalendar", new RangeCalendarExample(), new RangeCalendarViewModel(), InitialCalendarCardHeight),
            ("TimeField", new TimeFieldExample(), new TimeFieldViewModel(), InitialFieldCardHeight)),
        ["Accordion"] = () => CreatePage(CreateExamples(new AccordionExample(), new AccordionViewModel())),
        ["AppLayout"] = () => CreateDeferredPage(() => [CreateExamples(new AppLayoutExample(), new AppLayoutViewModel(), completeNavigationSources: true)]),
        ["Breadcrumbs"] = () => CreatePage(CreateExamples(new BreadcrumbsExample(), new BreadcrumbsViewModel())),
        ["Command"] = () => CreatePage(CreateExamples(new CommandExample(), new CommandViewModel())),
        ["ContextMenu"] = () => CreatePage(CreateExamples(new ContextMenuExample(), new ContextMenuViewModel())),
        ["Menu"] = () => CreatePage(CreateExamples(new MenuExample(), new MenuViewModel())),
        ["TreeView"] = () => CreatePage(CreateExamples(new TreeViewExample(), new TreeViewExampleViewModel())),
        ["TimePicker"] = () => CreatePage(CreateExamples(new TimePickerExample(), new TimePickerViewModel())),
        ["DateTimePicker"] = () => CreatePage(WithCornerExample(new DateTimePickerExample(), "DateTimePicker")),
        ["Disclosure"] = () => CreateGroupedPage(
            () => CreateExamples(new DisclosureExample(), new DisclosureViewModel(), "Disclosure"),
            () => CreateExamples(new DisclosureGroupExample(), new DisclosureGroupViewModel(), "DisclosureGroup")),
        ["Link"] = () => CreatePage(CreateExamples(new LinkExample(), new LinkViewModel())),
        ["Segment"] = () => CreatePage(CreateExamples(new SegmentExample(), new SegmentViewModel())),
        ["Navbar"] = () => CreatePage(CreateExamples(new NavbarExample(), new NavbarViewModel())),
        ["Stepper"] = () => CreatePage(CreateExamples(new StepperExample(), new StepperViewModel())),
        ["Sidebar"] = () => CreateDeferredPage(() => [CreateExamples(new SidebarExample(), new SidebarViewModel(), completeNavigationSources: true)]),
        ["Pagination"] = () => CreatePage(CreateExamples(new PaginationExample(), new PaginationViewModel())),
        ["Tabs"] = () => CreateGroupedPage(
            () => CreateExamples(new ExpandableTabsExample(), new ExpandableTabsViewModel()),
            () => CreateExamples(new MorphingTabsExample(), new MorphingTabsViewModel()),
            () => CreateExamples(new TabsExample(), new TabsViewModel(), "Tabs")),
        ["Dialog"] = () => CreatePage(CreateExamples(new DialogExample(), new DialogViewModel())),
        ["Drawer"] = () => CreatePage(CreateExamples(new DrawerExample(), new DrawerViewModel())),
        ["MessageBox"] = () => CreatePage(CreateExamples(new MessageBoxExample(), new MessageBoxViewModel())),
        ["Popover"] = () => CreatePage(CreateExamples(new PopoverExample(), new PopoverViewModel())),
        ["BloomMenu"] = () => CreatePage(CreateExamples(new BloomMenuExample(), new BloomMenuViewModel())),
        ["RadialMenu"] = () => CreatePage(CreateExamples(new RadialMenuExample(), new RadialMenuViewModel())),
        ["Sheet"] = () => CreatePage(CreateExamples(new SheetExample(), new SheetViewModel())),
        ["Toast"] = () => CreatePage(CreateExamples(new ToastExample(), new ToastViewModel())),
        ["NotificationCenter"] = () => CreatePage(CreateExamples(new NotificationCenterExample(), new NotificationCenterViewModel())),
        ["ToolTip"] = () => CreatePage(CreateExamples(new ToolTipExample(), new ToolTipViewModel())),
        ["Alert"] = () => CreatePage(CreateExamples(new AlertExample(), new FeedbackViewModel())),
        ["Meter"] = () => CreatePage(CreateExamples(new MeterExample(), new FeedbackViewModel())),
        ["Progress"] = () => CreateGroupedPage(
            () => CreateExamples(new ProgressBarExample(), new FeedbackViewModel(), "ProgressBar"),
            () => CreateExamples(new ProgressCircleExample(), new FeedbackViewModel(), "ProgressCircle")),
        ["Skeleton"] = () => CreatePage(CreateExamples(new SkeletonExample(), new FeedbackViewModel())),
        ["Spinner"] = () => CreatePage(CreateExamples(new SpinnerExample(), new FeedbackViewModel())),
        ["Card"] = () => CreatePage(CreateExamples(new CardExample(), new CardViewModel())),
        ["Separator"] = () => CreatePage(CreateExamples(new SeparatorExample(), new LayoutViewModel())),
        ["Surface"] = () => CreatePage(CreateExamples(new SurfaceExample(), new LayoutViewModel())),
        ["TransitioningContent"] = () => CreatePage(CreateExamples(new TransitioningContentExample(), new TransitioningContentViewModel())),
        ["Avatar"] = () =>
        {
            var viewModel = new AvatarViewModel();
            return CreateGroupedPage(() => CreateExamples(new AvatarExample(), viewModel, "Avatar"),
                () => CreateExamples(new AvatarGroupExample(), viewModel, "AvatarGroup"));
        },
        ["Autocomplete"] = () => CreatePage(CreateExamples(new AutocompleteExample(), new AutocompleteViewModel())),
        ["ComboBox"] = () => CreatePage(CreateExamples(new ComboBoxExample(), new ComboBoxViewModel())),
        ["Select"] = () => CreatePage(CreateExamples(new SelectExample(), new SelectViewModel())),
        ["CellSelect"] = () => CreatePage(new CellSelectExample()),
        ["Kbd"] = () => CreatePage(CreateExamples(new KbdExample(), new KbdViewModel())),
        ["Typography"] = () => CreatePage(CreateExamples(new TypographyExample(), new TypographyViewModel())),
        ["ColorArea"] = () => CreatePage(CreateExamples(new ColorAreaExample(), new ColorsViewModel())),
        ["ColorField"] = () => CreatePage(CreateExamples(new ColorFieldExample(), new ColorsViewModel())),
        ["ColorPicker"] = () => CreatePage(CreateExamples(new ColorPickerExample(), new ColorsViewModel())),
        ["CellColorPicker"] = () => CreatePage(new CellColorPickerExample()),
        ["ColorSlider"] = () => CreatePage(CreateExamples(new ColorSliderExample(), new ColorsViewModel())),
        ["ColorSwatch"] = () => CreatePage(CreateExamples(new ColorSwatchExample(), new ColorsViewModel())),
        ["ColorSwatchPicker"] = () => CreatePage(CreateExamples(new ColorSwatchPickerExample(), new ColorsViewModel())),
        ["Badge"] = () => CreatePage(CreateExamples(new BadgeExample(), new StatusIndicatorViewModel())),
        ["Chip"] = () => CreatePage(CreateExamples(new ChipExample(), new StatusIndicatorViewModel())),
        ["TagGroup"] = () => CreatePage(CreateExamples(new TagExample(), new TagViewModel())),
        ["AreaChart"] = () => CreatePage(CreateExamples(new AreaChartExample(), new ChartViewModel())),
        ["BarChart"] = () => CreatePage(CreateExamples(new BarChartExample(), new ChartViewModel())),
        ["ChartTooltip"] = () => CreatePage(CreateExamples(new ChartTooltipExample(), new ChartsViewModel())),
        ["ComposedChart"] = () => CreatePage(CreateExamples(new ComposedChartExample(), new ChartsViewModel())),
        ["LineChart"] = () => CreatePage(CreateExamples(new LineChartExample(), new ChartsViewModel())),
        ["PieChart"] = () => CreatePage(CreateExamples(new PieChartExample(), new ChartsViewModel())),
        ["RadarChart"] = () => CreatePage(CreateExamples(new RadarChartExample(), new ChartsViewModel())),
        ["RadialChart"] = () => CreatePage(CreateExamples(new RadialChartExample(), new ChartsViewModel())),
        ["DataGrid"] = () => CreatePage(CreateExamples(new DataGridExample(), new DataGridViewModel())),
        ["Table"] = () => CreatePage(CreateExamples(new TableExample(), new TableViewModel())),
        ["ScrollShadow"] = () => CreatePage(CreateExamples(new ScrollShadowExample(), new ScrollShadowViewModel())),
        ["ReportDesign"] = () => CreatePage(CreateExamples(new ReportDesignExample(), new ReportDesignViewModel())),
        ["WorkflowEditor"] = () => CreatePage(new WorkflowEditorExample())
    };

    public GalleryView()
    {
        InitializeComponent();

        PageContent.ContentTemplate = new FuncDataTemplate<GalleryNavigationItem>(BuildPage);
        var languageMenu = (AlderMenuFlyout)LanguageButton.Flyout!;
        languageMenu.Popup.ShouldUseOverlayLayer = true;
        languageMenu.Popup.WindowManagerAddShadowHint = false;
        DataContext = new GalleryWindowViewModel();
    }

    private ScrollViewer? BuildPage(GalleryNavigationItem? item, INameScope _)
    {
        if (item?.PageKey == "Home")
        {
            return new GalleryPageScrollViewer
            {
                Content = new GalleryHomeView(OpenHomeExample),
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled
            };
        }

        if (item?.PageKey is not string key || !PageFactories.TryGetValue(key, out var createPage))
            return null;

        var scrollViewer = createPage();
        var stack = (StackPanel)scrollViewer.Content!;
        var title = new AlderTextBlock { FontSize = 30, FontWeight = FontWeight.SemiBold, DataContext = item };
        title[!TextBlock.TextProperty] = CompiledBinding.Create((GalleryNavigationItem selected) => selected.Title);
        title[!TextBlock.ForegroundProperty] = new DynamicResourceExtension("AlderInk");
        stack.Children.Insert(0, title);
        return scrollViewer;
    }

    private void OpenHomeExample(GalleryHomeLink link)
    {
        if (DataContext is not GalleryWindowViewModel model ||
            model.NavigationItems.FirstOrDefault(item => item.PageKey == link.PageKey) is not { } item) return;

        model.SelectedItem = item;
        // Resolve the link after the destination page has been built and laid out.
        Dispatcher.UIThread.Post(() =>
        {
            if (!ReferenceEquals(model.SelectedItem, item) || PageContent.Presenter?.Child is not ScrollViewer root) return;

            if (link.SectionName is { } name && ((StackPanel)root.Content!).Children.OfType<GalleryExampleList>()
                .FirstOrDefault()?.RevealSection(name, link.ExampleName, link.ShowCode) == true)
                return;

            Control section = link.SectionName is null ? root :
                root.GetLogicalDescendants().OfType<StackPanel>().FirstOrDefault(group => group.Name == link.SectionName)
                ?? (Control)root;
            var example = section.GetLogicalDescendants().OfType<ExampleCard>()
                .FirstOrDefault(card => card.Name == link.ExampleName);
            if (example is null)
            {
                section.BringIntoView(new Rect(0, 0, section.Bounds.Width, 48));
                return;
            }

            if (link.ShowCode) example.ShowAxaml();
            root.UpdateLayout();
            example.BringIntoView(new Rect(0, 0, example.Bounds.Width, 48));
        }, DispatcherPriority.ApplicationIdle);
    }

    private static ScrollViewer CreateDeferredPage(Func<Control[]> createExamples)
    {
        var page = CreatePage();
        var stack = (StackPanel)page.Content!;
        var loading = new AlderTextBlock();
        loading[!TextBlock.TextProperty] = new DynamicResourceExtension("GalleryText.Loading");
        loading[!TextBlock.ForegroundProperty] = new DynamicResourceExtension("AlderMuted");
        stack.Children.Add(loading);
        stack.AttachedToVisualTree += LoadExamples;
        return page;

        void LoadExamples(object? sender, VisualTreeAttachmentEventArgs e)
        {
            // Let the new navigation selection and page header render before building the previews.
            Dispatcher.UIThread.Post(() =>
            {
                if (!stack.IsAttachedToVisualTree() || !stack.Children.Contains(loading)) return;
                var examples = createExamples();
                stack.AttachedToVisualTree -= LoadExamples;
                stack.Children.Remove(loading);
                stack.Children.AddRange(examples);
            }, DispatcherPriority.Background);
        }
    }

    private static ScrollViewer CreatePage(params Control[] groups)
    {
        var stack = new StackPanel { Spacing = 20, Classes = { "galleryPage" } };
        stack.AddHandler(RequestBringIntoViewEvent, KeepPreviewScrollLocal);
        stack.Children.AddRange(groups);
        return new GalleryPageScrollViewer { Content = stack, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
    }

    private static void KeepPreviewScrollLocal(object? sender, RequestBringIntoViewEventArgs e)
    {
        // A preview can reveal its own selection. Keyboard focus may also reveal it on the page.
        if (e.TargetObject is not Visual target || target is ExampleCard ||
            target.FindAncestorOfType<ExampleCard>() is null)
            return;

        if (TopLevel.GetTopLevel(target)?.FocusManager?.GetFocusedElement() is not Visual focused ||
            (target != focused && !target.IsVisualAncestorOf(focused)))
            e.Handled = true;
    }

    private static ScrollViewer CreateGroupedPage(params Func<Control>[] groups) =>
        CreatePage(groups.Select(build => build()).ToArray());

    private static ScrollViewer CreateSectionPage(
        params (string Title, GalleryExampleSection Section, object Model, double InitialCardHeight)[] groups)
    {
        var sections = new GalleryExampleList();
        foreach (var (title, section, model, initialCardHeight) in groups)
        {
            section.DataContext = model;
            ExampleSource.Attach(section);
            sections.AddSection(title, CreateSectionHeading(title), section, initialCardHeight, CornerShapesView.CreateCard(title));
        }
        return CreatePage(sections);
    }

    private static Control CreateExamples(UserControl view, object model, string? title = null, bool completeNavigationSources = false)
    {
        view.DataContext = model;
        if (completeNavigationSources) ExampleSource.AttachNavigation(view);
        else ExampleSource.Attach(view);

        string viewName = view.GetType().Name;
        string component = title ?? (viewName.EndsWith("Example", StringComparison.Ordinal) ? viewName[..^7] : viewName);
        var examples = WithCornerExample(view, component);
        if (title is null)
            return examples;

        return new StackPanel { Name = title, Spacing = 12, Children = { CreateSectionHeading(title), examples } };
    }

    private static Control WithCornerExample(Control view, string component) =>
        CornerShapesView.CreateCard(component) is { } card
            ? new StackPanel { Spacing = 12, Children = { card, view } }
            : view;

    private static AlderTextBlock CreateSectionHeading(string title)
    {
        var heading = new AlderTextBlock { FontSize = 20, FontWeight = FontWeight.SemiBold };
        heading[!TextBlock.TextProperty] = new DynamicResourceExtension("GalleryText." + title);
        heading[!TextBlock.ForegroundProperty] = new DynamicResourceExtension("AlderInk");
        return heading;
    }
}
