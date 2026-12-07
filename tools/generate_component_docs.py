#!/usr/bin/env python3
"""Generate component references from compiled API metadata and Gallery documentation."""
import argparse
from collections import defaultdict
from functools import lru_cache
import json
from pathlib import Path
import posixpath
import re
import subprocess
from tempfile import TemporaryDirectory


from alder_theme_sources import ENTRY, appearance_documents, appearance_source_digest, implementation_sources

ROOT = Path(__file__).resolve().parent.parent
DOCS = ROOT / "docs/components"
GENERATED = DOCS / "generated"
INDEX = DOCS / "index.md"
ENUMS = DOCS / "enums.md"
RELATED = DOCS / "related-types.md"
EXAMPLES = DOCS / "examples.md"
GALLERY = ROOT / "samples/Alder.Avalonia.Gallery"
EXPORTER = "Alder.Avalonia.ComponentDocs"
MANUAL = {"AlderActionBar", "AlderAppLayout", "AlderDataGrid", "AlderForm", "AlderSelect", "AlderTable"}
EXAMPLE_LINK = re.compile(r"\[([^]]+)\]\(\.{2}(?:/\.{2})?/([^()\s]+/Views/([\w]+)Example\.axaml)\)")
# Most example files match Alder{Name}; these entries identify special routes, shared pages,
# and configuration or item types consumers use with the parent control.
EXAMPLE_TYPES = {
    "Accordion": "AlderAccordion AlderAccordionItem AlderAccordionPanel",
    "ActionBar": "AlderActionBar",
    "Agenda": "AlderAgenda AlderAgendaEvent AlderAgendaEdit",
    "Alert": "AlderAlert",
    "AppLayout": "AlderAppLayout AlderWindow AlderScrollViewer",
    "Badge": "AlderBadge AlderBadgeAnchor",
    "BloomMenu": "AlderBloomMenu AlderBloomMenuItem",
    "RadialMenu": "AlderRadialMenu AlderRadialMenuItem",
    "Breadcrumbs": "AlderBreadcrumbs AlderBreadcrumbItem",
    "Button": "AlderButton AlderPathIcon ButtonFeedback ButtonSpinner ButtonTint",
    "Calendar": "AlderCalendar AlderCalendarBase AlderCalendarDayButton",
    "Carousel": "AlderCarousel AlderCarouselItem",
    "ChainOfThought": "AlderChainOfThought AlderChainOfThoughtStep AlderChainOfThoughtSteps",
    "ChatLoader": "AlderChatLoader AlderChatSkeleton",
    "ChatTool": "AlderChatTool AlderChatToolGroup",
    "ChartTooltip": "AlderChartTooltip AlderChartTooltipData AlderChartTooltipEntry AlderChartTooltipItem AlderChartTooltipRow",
    "CheckBox": "AlderCheckBox AlderCheckboxGroup",
    "CheckboxButtonGroup": "AlderCheckboxButtonGroup AlderCheckboxButtonGroupItem",
    "Choice": "AlderChoiceGroup AlderRadioButton AlderRadioGroup",
    "ColorPicker": "AlderColorPicker AlderColorValue AlderColorRendering",
    "ColorSwatchPicker": "AlderColorSwatchPicker AlderColorSwatchPickerItem",
    "Command": "AlderCommand AlderCommandGroup AlderCommandItem",
    "ComposedChart": "AlderComposedChart AlderChartSeries AlderCartesianChart AlderPlotChart",
    "ContextMenu": "AlderContextMenu AlderContextMenuHeading",
    "DataGrid": "AlderDataGrid DataGridReorderRequest",
    "DateField": "AlderDateField AlderTemporalField AlderTemporalInput",
    "DateRangePicker": "AlderDateRangePicker AlderDateRange",
    "Dialog": "Dialog DialogHost DialogOptions DialogAnimation IDialogContext",
    "Drawer": "Drawer DrawerOptions",
    "DropZone": "AlderDropZone AlderDropZoneFile DropZoneFilesChangedEventArgs DropZoneRejectedFile",
    "EmojiPicker": "AlderEmojiPicker AlderEmoji AlderEmojiCategory AlderEmojiPickedEventArgs",
    "ExpandableActionBar": "AlderExpandableActionBar AlderExpandableActionBarItem",
    "FieldMessages": "AlderDescription AlderFieldError AlderErrorMessage AlderLabel",
    "FileTree": "AlderFileTree AlderFileTreeItem AlderFileTreeNode AlderFileTreeMove",
    "FloatingToc": "AlderFloatingToc AlderTocEntry",
    "ImageView": "AlderImageView AlderImageViewItem AlderImage",
    "ItemCard": "AlderItemCard AlderItemCardGroup",
    "Kanban": "AlderKanban AlderKanbanColumn AlderKanbanCard KanbanMoveRequest",
    "Kbd": "AlderKbd AlderKbdKey",
    "Kpi": "AlderKpi AlderKpiGroup",
    "ListView": "AlderListView AlderListViewItem",
    "Map": "AlderMap AlderMapMarker AlderMapPath AlderMapRoadLayer MapCoordinate",
    "Menu": "AlderMenu AlderMenuItem AlderMenuFlyout AlderDropdownFlyout",
    "MessageBox": "MessageBox MessageBoxOptions",
    "MorphingTabs": "AlderTabs AlderTabItem",
    "Navbar": "AlderNavbar AlderNavbarItem",
    "Notification": "AlderSwitch AlderSwitchGroup",
    "NumberStepper": "AlderNumberStepper AlderInputSpinner AlderRepeatButton",
    "NumberValue": "AlderNumberValue NumberValueFormatOptions",
    "OverflowActions": "AlderOverflowActions AlderOverflowAction AlderOverflowActionInvokedEventArgs",
    "Pagination": "AlderPagination AlderPaginationItem",
    "PieChart": "AlderPieChart AlderCircularChart AlderChartSlice",
    "Popover": "AlderPopover AlderPopup",
    "ProgressBar": "AlderProgressBar AlderRangeIndicator AlderProgressIndicator",
    "PromptInput": "AlderPromptInput AlderMentionHighlights",
    "RadialChart": "AlderRadialChart AlderRadialSeries",
    "RadioButtonGroup": "AlderRadioButtonGroup AlderRadioButtonGroupItem",
    "RadioGroup": "AlderRadioGroup AlderRadioButton",
    "Rating": "AlderRating AlderRatingItem RatingItemState",
    "Resizable": "AlderResizable AlderResizablePanel AlderResizableHandle AlderResizableIndicator AlderGridSplitter AlderContentControl",
    "RichTextEditor": "AlderRichTextEditor RichTextGutter RichTextPresenter RichTextSuggestion",
    "ScrollShadow": "AlderScrollShadow AlderScrollViewer AlderScrollBar",
    "Segment": "AlderSegment AlderSegmentItem",
    "Select": "AlderSelect AlderPickerOption AlderPicker AlderListBox AlderListBoxItem",
    "Sheet": "Sheet SheetOptions OverlayOptions",
    "Sidebar": "AlderSidebar AlderSidebarGroup AlderSidebarHost AlderSidebarItem AlderSidebarMenu AlderSidebarPage AlderSidebarPages AlderUserMenu AlderUserThemeChangedEventArgs",
    "Slider": "AlderSlider AlderRangeSlider SliderMark SliderMarkCollection SliderSurface AlderThumb",
    "Stepper": "AlderStepper AlderStepperStep",
    "Table": "AlderTable AlderTableColumn AlderTableSort",
    "Tabs": "AlderTabs AlderTabItem AlderTabReorderRequest",
    "Tag": "AlderTag AlderTagGroup TagRemoveRequestedEventArgs",
    "Timeline": "AlderTimeline AlderTimelineItem",
    "Toast": "Toast ToastHost ToastOptions ToastHandle",
    "NotificationCenter": "AlderNotificationCenter AlderNotificationItem AlderWindowNotification WindowNotificationOptions WindowNotificationHandle WindowNotificationSettings",
    "ToggleButton": "AlderToggleButton AlderToggleButtonGroup",
    "TransitioningContent": "AlderTransitioningContentControl AlderMotion",
    "TreeView": "AlderTreeView AlderTreeViewItem",
    "Typography": "AlderTypography AlderHeading AlderParagraph AlderTextBlock AlderSelectableTextBlock AlderCode AlderProse",
    "Widget": "AlderWidget AlderItemsControl",
    "ReportDesign": "AlderReportDesign AlderReportDocument ReportElement ReportColumn ReportElementKind ReportBand ReportBandEdges ReportPageMargins ReportFontFamily",
    "WorkflowEditor": "AlderWorkflowEditor AlderWorkflowApprovalObject AlderWorkflowAssignee AlderWorkflowCondition AlderWorkflowDeadline AlderWorkflowDefinition AlderWorkflowEdge AlderWorkflowNode WorkflowAssigneeOption WorkflowConditionOption WorkflowEnumOption",
}
TEMPLATE_PARTS = {
    "AlderAccordionPanel", "AlderCalendarDayButton", "AlderInputSpinner", "AlderMentionHighlights",
    "AlderRepeatButton", "AlderThumb", "ButtonFeedback", "ButtonSpinner", "ButtonTint",
    "RichTextGutter", "RichTextPresenter", "SliderSurface",
}
USAGE_NOTES = {
    "AlderContentControl": (
        'Bind `Content` and set `ContentTemplate` on the same host. Declare the item type on that template. '
        '[MVVM detail view](../../guides/mvvm-integration.md#show-a-selected-record-with-a-typed-template)',
        '在同一个宿主绑定 `Content` 和设置 `ContentTemplate`，为模板声明独立的数据类型。'
        '[MVVM 详情区](../../guides/mvvm-integration.zh-CN.md#用带类型的模板展示选中记录)',
    ),
    "AlderGridSplitter": (
        'Use this control for a native split between rows or columns of an Avalonia `Grid`. '
        'Choose `AlderResizable` for a group whose panel sizes are bound and restored.',
        '在 Avalonia `Grid` 的行或列之间使用此控件。需要绑定并恢复整组面板的尺寸时，选用 `AlderResizable`。',
    ),
    "AlderScrollViewer": (
        'Use it to give content a bounded viewport and Alder scrollbars. '
        'For a list or grid with its own viewport, give the control a finite height so it can own scrolling.',
        '用它为内容提供有界视口和 Alder 滚动条。对于自带滚动视口的列表或表格，给控件有限高度，由控件负责滚动。',
    ),
    "AlderListBox": (
        'Use it for a selection list based on native Avalonia ListBox behavior. '
        'Choose `AlderListView` for rows with a title, description, icon, or trailing action.',
        '需要 Avalonia 原生 ListBox 选择行为时使用。行内容包含标题、说明、图标或尾部操作时，选用 `AlderListView`。',
    ),
    "AlderItemsControl": (
        'Use `ItemsSource` and `ItemTemplate` for repeated content that has no selection state. '
        'Declare the item type on the template when using compiled bindings.',
        '无需维护选择状态的重复内容可用 `ItemsSource` 和 `ItemTemplate`。使用编译绑定时，为模板声明数据项类型。',
    ),
}


def types_for_example(stem):
    return EXAMPLE_TYPES.get(stem, f"Alder{stem}").split()


def catalog(locale, marker):
    text = (ROOT / f"docs/COMPONENTS{locale}.md").read_text(encoding="utf-8").split(marker, 1)[1]
    groups = {}
    for line in text.splitlines():
        if line.startswith("### "):
            group = {}
            groups[line[4:]] = group
        elif line.startswith("| "):
            for label, path, stem in EXAMPLE_LINK.findall(line):
                group[stem] = (label, path)
    return groups


def scenario_entries(locale):
    results = defaultdict(list)
    for path in sorted((ROOT / "docs/scenarios").glob("*.md")):
        if path.name.endswith(".zh-CN.md") != bool(locale):
            continue
        for line in path.read_text(encoding="utf-8").splitlines():
            if not line.startswith("| ") or not EXAMPLE_LINK.search(line):
                continue
            _, task, advice, examples, _ = line.split("|")
            for _, _, stem in EXAMPLE_LINK.findall(examples):
                entry = (task.strip(), advice.strip(), path)
                if entry not in results[stem]:
                    results[stem].append(entry)
    return results


def slug(name):
    name = re.sub(r"([A-Z]+)([A-Z][a-z])", r"\1-\2", name)
    return re.sub(r"([a-z0-9])([A-Z])", r"\1-\2", name).lower()


def cell(value):
    return (value or "—").replace("|", r"\|").replace("\n", " ")


def code(value):
    if value is None:
        return "—"
    ticks = "`" * (max((len(run) for run in re.findall(r"`+", value)), default=0) + 1)
    return f"{ticks}{cell(value)}{ticks}"


def link(path, base):
    return posixpath.relpath(path, base.relative_to(ROOT).as_posix())


def references(name):
    if name in MANUAL:
        return (DOCS / f"{slug(name)}.api.md", DOCS / f"{slug(name)}.api.zh-CN.md")
    path = GENERATED / f"{slug(name)}.api.md"
    return (path, path)


@lru_cache(maxsize=1)
def gallery_models():
    views = ROOT / "samples/Alder.Avalonia.Gallery/Views"
    routes = (views / "GalleryView.axaml.cs").read_text(encoding="utf-8")
    return dict(re.findall(r"CreateExamples\(\s*new (\w+Example)\(\),\s*new (\w+)\(", routes))


@lru_cache(maxsize=None)
def gallery_sources(source):
    view = ROOT / source
    folder = view.parent.parent / "ViewModels"
    markup = view.read_text(encoding="utf-8")
    model = gallery_models().get(view.stem)
    # Some standalone examples assign their own typed DataContext in AXAML.
    names = {model} if model else set(re.findall(r'x:DataType="\w+:(\w+ViewModel)"', markup))
    models = sorted({p for name in names for p in folder.glob(name + "*.cs")
                     if p.stem.split(".")[0] == name})
    tokens = set(re.findall(r"\b\w+\b", markup + " " + " ".join(p.read_text(encoding="utf-8") for p in models)))
    data = sorted(p for p in folder.glob("*.cs") if p.stem in tokens and p not in models and
                  not p.stem.endswith("ViewModel"))
    files = [("ViewModel", p) for p in models] + [("Sample data / 示例依赖", p) for p in data]
    behind = view.with_suffix(".axaml.cs")
    if behind.is_file():
        files.append(("Code-behind / 视图代码", behind))
    return files


@lru_cache(maxsize=1)
def gallery_symbols():
    symbols = defaultdict(set)
    paths = list((GALLERY / "ViewModels").glob("*.cs"))
    paths += list((GALLERY / "Views").glob("*Preview*.axaml.cs"))
    paths += list((GALLERY / "Controls").glob("*.cs"))
    for path in paths:
        source = path.read_text(encoding="utf-8")
        for name in re.findall(r"^(?:public |internal |partial |static |abstract |sealed |readonly )+"
                               r"(?:class|record(?: struct| class)?|struct|enum|interface) (\w+)", source, re.M):
            symbols[name].add(path)
            if path.name.endswith(".axaml.cs"):
                symbols[name].add(path.with_suffix(""))
    return symbols


def example_dependencies(source):
    view = ROOT / source
    files = {view, *(path for _, path in gallery_sources(source))}
    pending = list(files)
    symbols = gallery_symbols()
    assets = set()
    while pending:
        contents = pending.pop().read_text(encoding="utf-8")
        tokens = set(re.findall(r"\b\w+\b", contents))
        for name in tokens & symbols.keys():
            for path in symbols[name] - files:
                files.add(path)
                pending.append(path)
        for directory, filename in re.findall(r"avares://Alder\.Avalonia\.Gallery/(Assets/\w+)/([\w.-]*)", contents):
            folder = GALLERY / directory
            if filename and (folder / filename).is_file():
                assets.add(folder / filename)
            elif folder.is_dir():
                assets.update(p for p in folder.iterdir() if p.is_file() and not p.name.startswith("."))
    if view.stem == "ReportDesignExample":
        assets.update((GALLERY / "Assets/ReportDesign").glob("*.json"))
    return files, assets


def render_examples(examples):
    lines = ["# Gallery example sources / Gallery 示例依赖", "",
             "Each entry links the view to its model, supporting source and local assets. "
             "Every versioned ZIP includes the desktop Gallery project, its source generator and its language catalogs. "
             "/ 每个条目列出视图、模型、辅助源码和本地资源。版本 ZIP 包含桌面 Gallery 项目、源码生成器和语言资源。", "",
             "[Gallery.csproj](../../samples/Alder.Avalonia.Gallery/Alder.Avalonia.Gallery.csproj) · "
             "[Offline instructions](../AI-USAGE.md) · [离线运行](../AI-USAGE.zh-CN.md)", ""]
    pages = {}
    for stem, (label, chinese, source, _) in sorted(examples.items()):
        page = DOCS / "examples" / (slug(stem) + ".md")
        title = label if label == chinese else f"{label} / {chinese}"
        lines.append(f"- [{title}]({page.relative_to(DOCS).as_posix()})")
        details = [f"# {title}", "", "[Example sources / Gallery 示例依赖](../examples.md)", ""]
        files, assets = example_dependencies(source)
        direct = [(role, p) for role, p in gallery_sources(source) if role == "ViewModel"]
        behind = (ROOT / source).with_suffix(".axaml.cs")
        direct = [("AXAML", ROOT / source)] + direct
        if behind.is_file():
            direct.append(("Code-behind / 视图代码", behind))
        rest = files - {p for _, p in direct}
        for role, paths in [(role, [p]) for role, p in direct] + [
                ("Supporting source / 辅助源码", sorted(rest)), ("Assets / 示例资源", sorted(assets))]:
            if paths:
                links = [f"[{p.name}]({link(p.relative_to(ROOT).as_posix(), page.parent)})" for p in paths]
                details.append(f"- {role} · " + " · ".join(links))
        pages[page] = "\n".join(details) + "\n"
    pages[EXAMPLES] = "\n".join(lines) + "\n"
    return pages


# ICommand erases its argument type. These contracts follow the control invocation or theme binding.
COMMAND_ARGUMENTS = {
    "EditCommand": "AlderAgendaEdit",
    "MoveCommand": "AlderFileTreeMove",
    "SortChangedCommand": "AlderTableSort",
    "ReorderTabCommand": "AlderTabReorderRequest",
    "FilesChangedCommand": "DropZoneFilesChangedEventArgs",
    "FileRemovedCommand": "AlderDropZoneFile",
    "RemoveFileCommand": "AlderDropZoneFile",
    "RetryFileCommand": "AlderDropZoneFile",
    "RetryRequestedCommand": "AlderDropZoneFile",
    "FileDropCommand": "Avalonia.Platform.Storage.IStorageFile[]",
    "MarkerCommand": "AlderMapMarker",
    "SaveCommand": "AlderWorkflowDefinition",
    "ValueChangedCommand": "double",
    "CompletedCommand": "string",
    "SendCommand": "Text (string?)",
    "NavigateCommand": "string",
    "ActivateCommand": "activated item / 激活的数据项",
    "CloseTabCommand": "tab item / 页签数据项",
    "Submit": "ignored; uses SubmitCommandParameter / 忽略传入值，读取 SubmitCommandParameter",
    "LoadMoreCommand": "null", "AddCommand": "null", "BrowseCommand": "null",
    "AttachCommand": "null", "StopCommand": "null", "LocateCommand": "null", "FullscreenCommand": "null",
}
COMMAND_OVERRIDES = {
    ("AlderDataGrid", "ReorderCommand"): "DataGridReorderRequest",
    ("AlderDataGrid", "FilterChangedCommand"): "IReadOnlyDictionary<string, object?>",
    ("AlderKanban", "ReorderCommand"): "KanbanMoveRequest",
    ("AlderSearchField", "SubmitCommand"): 'Text ?? "" (string)',
    ("AlderTagGroup", "RemoveCommand"): "removed item / 被移除的数据项",
    ("AlderApprovalCard", "DismissCommand"): "null",
}


def command_argument(api, prop):
    name = prop["name"]
    override = COMMAND_OVERRIDES.get((api["name"], name))
    if override:
        return override
    if name in COMMAND_ARGUMENTS:
        return COMMAND_ARGUMENTS[name]
    fields = {p["name"]: p["type"] for p in api["properties"]}
    if name in {"ApproveCommand", "RejectCommand"} and "ApprovalCommandParameter" in fields:
        return "ApprovalCommandParameter (object?)"
    for parameter in [name + "Parameter", "CommandParameter"]:
        if parameter in fields:
            return f"{parameter} ({fields[parameter]})"
    return None


def related_path(name):
    return DOCS / "related" / (name + ".md")


def member_targets(type_names, targets, base):
    found = []
    for name in re.findall(r"[A-Za-z_]\w*(?:\.[A-Za-z_]\w*)*", " ".join(type_names)):
        if name in targets and name not in found:
            found.append(name)
    return [(name, link(targets[name][0].relative_to(ROOT).as_posix(), base) + targets[name][1])
            for name in found]


def type_cell(signature, type_names, targets, base):
    links = member_targets(type_names, targets, base)
    if len(links) == 1:
        return f"[{code(signature)}]({links[0][1]})"
    refs = " · ".join(f"[{code(name.split('.')[-1])}]({url})" for name, url in links)
    return code(signature) + (" · " + refs if refs else "")


def control_sources(paths):
    by_type = defaultdict(list)
    declaration = re.compile(
        r"(?m)^\s*public\s+(?:(?:sealed|abstract|partial|static|readonly)\s+)*"
        r"(?:class|struct|interface|record(?:\s+struct)?|enum)\s+(\w+)"
    )
    for path in paths:
        for name in sorted(set(declaration.findall((ROOT / path).read_text(encoding="utf-8-sig")))):
            by_type[name].append(path)
    return by_type


def render_appearance(name, theme_paths, sources, rows):
    if not (theme_paths or sources):
        return []
    lines = ["## Appearance and motion / 外观与动效", ""]
    if theme_paths:
        links = [f"[{path.name}]({link(str(path), GENERATED)})" for path in sorted(theme_paths | {ENTRY})]
        lines += ["Theme source / 主题源码 · " + " · ".join(links), ""]
    if sources:
        links = [f"[{path.name}]({link(path.as_posix(), GENERATED)})" for path in sources]
        lines += ["Implementation / 控件实现 · " + " · ".join(links), ""]
    guide_sections = {
        "AlderTabs": "aldertabs-and-aldercard", "AlderCard": "aldertabs-and-aldercard",
        "AlderButton": "alderbutton-and-fields", "AlderInput": "alderbutton-and-fields",
        "AlderSelect": "alderbutton-and-fields", "AlderAutocomplete": "alderbutton-and-fields",
        "AlderSidebar": "aldersidebar-and-alderfiletree", "AlderSidebarMenu": "aldersidebar-and-alderfiletree",
        "AlderFileTree": "aldersidebar-and-alderfiletree", "AlderFileTreeItem": "aldersidebar-and-alderfiletree",
        "AlderWorkflowEditor": "alderworkfloweditor",
    }
    if name in guide_sections:
        lines += [f"[Visual behavior / 视觉行为](../appearance.md#{guide_sections[name]})", ""]
    if rows:
        lines += [
            "The declarations below are theme inputs. Selectors identify variants, states, or template parts. "
            "Light and Dark show resolvable resource literals. / 下表为主题声明，选择器对应变体、交互状态或模板部件，"
            "深浅主题列给出可追溯的资源值。", "",
            "| Source / 来源 | Scope / 范围 | Property / 属性 | Declaration / 声明 | Light | Dark |",
            "| --- | --- | --- | --- | --- | --- |",
        ]
        for path, scope, prop, value, (light, dark) in rows:
            selector = " → ".join(map(code, scope)) if scope else "Theme / 主题"
            lines.append(f"| [{path.name}]({link(str(path), GENERATED)}) | {selector} | {code(prop)} | "
                         f"{code(value)} | {code(light)} | {code(dark)} |")
        lines.append("")
    lines += ["[Render a version-matched preview / 按实际版本构建预览](../appearance.md)", ""]
    return lines


def template_context(api, prop):
    name = prop["name"]
    owner = api["name"]
    if prop["type"].rstrip("?") != "IDataTemplate":
        return ""
    if owner == "AlderMap" and name == "MarkerPopupTemplate":
        return "The selected `AlderMapMarker` (its business object can be stored in `Detail`). / 当前选中的 `AlderMapMarker`；可从其 `Detail` 取业务对象。"
    if owner == "AlderTableColumn" and name == "CellTemplate":
        return "The whole row from the table’s `ItemsSource`; takes precedence over column Binding. / 表格数据源中的整行对象，优先于列的 Binding。"
    if name == "SelectionTemplate":
        return "The single selected item from `ItemsSource` when the selected-value presenter is shown. / 单选展示区显示时传入的 SelectedItem，类型与数据源条目一致。"
    if name == "ItemTemplate":
        if owner in {"AlderFileTree", "AlderFileTreeItem"}:
            return "With the built-in node model use `AlderFileTreeNode` and bind TreeDataTemplate.ItemsSource to Children. / 内置文件节点为 AlderFileTreeNode；层级模板的 ItemsSource 绑定 Children。"
        if owner in {"AlderTreeView", "AlderTreeViewItem"}:
            return "The current business node. Set x:DataType to the node type and bind TreeDataTemplate.ItemsSource to its children. / 传入当前业务节点；模板声明节点类型，并绑定子项集合。"
        if owner in {"AlderPicker", "AlderNativeSelect", "AlderSelect", "AlderCellSelect", "AlderInlineSelect", "AlderComboBox", "AlderAutocomplete", "AlderModelPicker"}:
            return "The original option from ItemsSource. Use its type as x:DataType. / 下拉行传入 ItemsSource 中的原始选项，x:DataType 写该选项的类型。"
    # Standard content presenters pass through the matching content property.
    paired = {"ContentTemplate": "Content", "HeaderTemplate": "Header", "FooterTemplate": "Footer",
              "EmptyContentTemplate": "EmptyContent", "OverlayContentTemplate": "OverlayContent"}
    slot = paired.get(name)
    if slot and any(p["name"] == slot for p in api["properties"]):
        return f"The value supplied to `{slot}`. / 模板的数据类型与传给 `{slot}` 的对象一致。"
    return ""


def component_page(api, examples, scenarios, targets, themes, sources, appearance):
    name = api["name"]
    lines = [f"# {name}", "", "<!-- Generated by tools/generate_component_docs.py. -->", "",
             "**Namespace / 命名空间** `Alder.Avalonia.Controls`", ""]
    if api["summary"]:
        lines += [api["summary"], ""]
    if api["remarks"]:
        lines += [api["remarks"], ""]
    if api["baseType"]:
        lines += ["**Base type / 基类** " + type_cell(api["baseType"], [api["baseType"]], targets, GENERATED), ""]
    role = {
        "static": "Static API / 静态 API",
        "abstract": "Abstract base type / 抽象基类",
        "interface": "Interface / 接口",
    }.get(api["kind"])
    if name in TEMPLATE_PARTS:
        role = "Control template implementation / 控件模板实现"
    if role:
        lines += [f"**Role / 用途** {role}", ""]

    lines += ["## Choose and integrate / 选型与接入", ""]
    for locale, heading, notes_index in (("", "English", 0), (".zh-CN", "简体中文", 1)):
        lines += [f"### {heading}", ""]
        if name in USAGE_NOTES:
            lines += [USAGE_NOTES[name][notes_index], ""]
        found = list(dict.fromkeys(entry for stem in examples for entry in scenarios[locale].get(stem, [])))
        direct = [entry for entry in found if re.search(rf"`{re.escape(name)}(?:\.|`)", entry[1])]
        entries = (direct or found)[:2]
        if entries and not direct:
            lines += ["Related scenarios" if not locale else "相关选型", ""]
        for task, advice, path in entries:
            guide = "Scenario guide" if not locale else "选型指南"
            lines.append(f"- **{task}** {advice} [{guide}]({link(path.relative_to(ROOT).as_posix(), GENERATED)})")
        if not entries:
            label = "Scenario selection" if not locale else "场景选型"
            lines.append(f"[{label}](../../SCENARIOS{locale}.md)")
        lines.append("")

    standalone = {"AlderWorkflowEditor": "ApprovalFlow", "AlderChatConversation": "StreamingChat",
                  "AlderMarkdown": "StreamingChat"}.get(name)
    if standalone:
        base = "../../../samples/Alder.Avalonia.Scenarios"
        lines += ["## Standalone NuGet example / 独立 NuGet 示例", "",
                  f"[AXAML]({base}/Views/{standalone}View.axaml) · "
                  f"[ViewModel]({base}/ViewModels/{standalone}ViewModel.cs) · [Run / 运行]({base}/README.md)", ""]
    if examples:
        lines += ["## Gallery examples / Gallery 示例", ""]
        for stem, (en, zh, source, source_types) in examples.items():
            label = en if en == zh else f"{en} / {zh}"
            relation = "" if name in source_types else " (related example / 相关示例)"
            links = [f"[{label} AXAML]({link(source, GENERATED)})"]
            for role, path in gallery_sources(source):
                links.append(f"[{role} · {path.name}]({link(path.relative_to(ROOT).as_posix(), GENERATED)})")
            links.append(f"[Supporting files / 示例依赖](../examples/{slug(stem)}.md)")
            lines.append("- " + " · ".join(links) + relation)
        lines.append("")
    lines += ["[Theme](../../guides/theming.md) · [Motion](../../guides/motion.md) · "
              "[Feedback](../../guides/feedback.md) · [MVVM](../../guides/mvvm-integration.md)", "",
              "[主题](../../guides/theming.zh-CN.md) · [动效](../../guides/motion.zh-CN.md) · "
              "[反馈](../../guides/feedback.zh-CN.md) · [MVVM](../../guides/mvvm-integration.zh-CN.md)", ""]

    if name == "AlderMap":
        lines += ["[Popup data and camera motion / 弹窗数据与镜头动效](../../../src/Alder.Avalonia/Controls/DataDisplay/AlderMap.cs)", ""]
    if any(template_context(api, p) for p in api["properties"]):
        lines += ["[Typed templates and page commands](../../guides/template-bindings.md) · "
                  "[模板类型与页面命令](../../guides/template-bindings.zh-CN.md)", ""]

    if api["properties"]:
        lines += ["## Properties / 属性", "",
                  "Defaults and binding modes come from Avalonia registration, before theme or style setters. "
                  "A dash indicates no displayed registration value. / 默认值和绑定方向取自属性注册，"
                  "主题和样式仍可能改变实际值。横线表示未列出注册值。", "",
                  "| Property / 属性 | Type / 类型 | Access / 访问 | Default / 默认值 | Binding / 绑定 | Notes / 说明 |",
                  "| --- | --- | --- | --- | --- | --- |"]
        for prop in api["properties"]:
            notes = cell(prop["summary"])
            property_type = type_cell(prop["type"], [prop["type"]], targets, GENERATED)
            context = template_context(api, prop)
            if context:
                notes = (notes + " " if notes != "—" else "") + context
            if prop["enumValues"]:
                values = ", ".join(code(value) for value in prop["enumValues"])
                notes = f"{notes} Values / 取值 {values}." if notes != "—" else f"Values / 取值 {values}."
            if prop["type"].rstrip("?") == "ICommand":
                argument = command_argument(api, prop)
                if argument:
                    label = type_cell(argument, [argument], targets, GENERATED)
                    notes = (notes + " " if notes != "—" else "") + f"Command argument / 命令参数 {label}."
            lines.append(f"| {code(prop['name'])} | {property_type} | {prop['access']} | "
                         f"{code(prop['default'])} | {code(prop['binding'])} | {notes} |")
        lines.append("")

    if themes or api["isControl"]:
        lines += render_appearance(name, themes, sources, appearance)

    for key, title in (("events", "Events / 事件"), ("methods", "Declared methods and constructors / 声明的方法与构造器")):
        if api[key]:
            lines += [f"## {title}", "", "| Signature / 签名 | Notes / 说明 |", "| --- | --- |"]
            for action in api[key]:
                signature = f"{action['name']} ({action['signature']})" if key == "events" else action["signature"]
                lines.append(f"| {type_cell(signature, action['types'], targets, GENERATED)} | {cell(action['summary'])} |")
            lines.append("")
    return "\n".join(lines)


def render_index(groups, examples):
    lines = ["# Alder component API / Alder 组件 API", "",
             "<!-- Generated by tools/generate_component_docs.py. -->", "",
             "Find a control by class or Gallery example. References include usage from the scenario guides "
             "and API metadata from the built assembly. / 可按类名或 Gallery 示例查找。参考页复用场景指南，"
             "API 来自实际构建的程序集。", "",
             "[Scenario selection](../SCENARIOS.md) · [Gallery catalog](../COMPONENTS.md) · [Example sources / 示例依赖](examples.md) · "
             "[Enum values / 枚举取值](enums.md) · [Related API types / 关联类型](related-types.md) · "
             "[Appearance and motion / 外观与动效](appearance.md)", "",
             "[场景选型](../SCENARIOS.zh-CN.md) · [组件目录](../COMPONENTS.zh-CN.md)", ""]
    for (en, zh), group in groups.items():
        lines += [f"## {en} / {zh}", "", "| Type / 类型 | API | Gallery examples / Gallery 示例 |", "| --- | --- | --- |"]
        for name in sorted(group):
            english, chinese = references(name)
            api_links = "[Reference / 参考](" + link(english.relative_to(ROOT).as_posix(), DOCS) + ")"
            if english != chinese:
                api_links = f"[English]({english.name}) · [简体中文]({chinese.name})"
            example_names = " · ".join(dict.fromkeys(
                en if en == zh else f"{en} / {zh}" for en, zh, _, _ in examples[name].values()))
            lines.append(f"| `{name}` | {api_links} | {cell(example_names)} |")
        lines.append("")
    return "\n".join(lines)


def render_enums(enums):
    lines = ["# Alder component enums / Alder 组件枚举", "",
             "<!-- Generated by tools/generate_component_docs.py. -->", "",
             "[Component API / 逐控件 API](index.md)", ""]
    for name, api in sorted(enums.items()):
        lines += [f"## {name}", ""]
        if api["summary"]:
            lines += [api["summary"], ""]
        if api["isFlags"]:
            lines += ["Flags can be combined. / 标志值可以组合。", ""]
        for value in api["enumValues"]:
            summary = f" {value['summary']}" if value["summary"] else ""
            lines.append(f"- {code(value['name'])} = {code(value['value'])}{summary}")
        lines.append("")
    return "\n".join(lines)


def render_related(types):
    lines = ["# Related API types / 关联 API 类型", "",
             "Types reached through public signatures, including concrete implementations. "
             "/ 公开签名引用的关联类型及具体实现。", ""]
    for name, api in sorted(types.items()):
        label = api["summary"] or "API"
        lines += [f"## {name}", "", f"[`{name}`](related/{name}.md) · {label}", ""]
    return "\n".join(lines)


def related_page(name, entry, targets, derived):
    base = related_path(name).parent
    lines = [f"# {name}", "", f"**Namespace / 命名空间** `{entry['namespace']}`", ""]
    for description in (entry["summary"], entry["remarks"]):
        if description:
            lines += [description, ""]
    if entry["baseType"]:
        parent = entry["baseType"]
        lines += ["**Base type / 基类** " + type_cell(parent, [parent], targets, base), ""]
    if entry["interfaces"]:
        lines += ["**Interfaces / 接口** " + " · ".join(type_cell(n, [n], targets, base) for n in entry["interfaces"]), ""]
    if derived:
        lines += ["**Derived or implementing types / 派生或实现类型** " + " · ".join(type_cell(n, [n], targets, base) for n in sorted(derived)), ""]
    for title, rows in (
        ("Properties / 属性", [(p["type"] + " " + p["name"], [p["type"]], p["summary"]) for p in entry["properties"]]),
        ("Events / 事件", [(e["name"] + " (" + e["signature"] + ")", e["types"], e["summary"]) for e in entry["events"]]),
        ("Methods and constructors / 方法与构造器", [(m["signature"], m["types"], m["summary"]) for m in entry["methods"]]),
        ("Values / 取值", [(f"{v['name']} = {v['value']}", [], v["summary"]) for v in entry["enumValues"]]),
    ):
        if rows:
            lines += [f"## {title}", ""]
            if title == "Values / 取值" and entry["isFlags"]:
                lines += ["Flags can be combined. / 标志值可以组合。", ""]
            lines.extend(f"- {type_cell(sig, names, targets, base)} {notes or ''}".rstrip() for sig, names, notes in rows)
            lines.append("")
    return "\n".join(lines)


def generate(api, related):
    english = catalog("", "## Gallery example index")
    chinese = catalog(".zh-CN", "## Gallery 示例索引")
    examples = defaultdict(dict)
    groups = {}
    if not english or len(english) != len(chinese):
        raise SystemExit("Gallery category count differs across languages.")
    for (en, en_examples), (zh, zh_examples) in zip(english.items(), chinese.items()):
        if en_examples.keys() != zh_examples.keys():
            raise SystemExit(f"Gallery examples differ across languages for {en} / {zh}")
        group = set()
        groups[en, zh] = group
        for stem, (label, source) in en_examples.items():
            if not (ROOT / source).is_file() or source != zh_examples[stem][1]:
                raise SystemExit(f"Example paths differ or are missing for {stem}")
            axaml = ROOT / source
            code_behind = axaml.with_suffix(".axaml.cs")
            source_types = set(re.findall(r"\b\w+\b", axaml.read_text(encoding="utf-8")))
            if code_behind.is_file():
                source_types.update(re.findall(r"\b\w+\b", code_behind.read_text(encoding="utf-8")))
            for name in types_for_example(stem):
                if name not in api:
                    raise SystemExit(f"Gallery example {stem} maps to unknown public type {name}")
                group.add(name)
                examples[name][stem] = (label, zh_examples[stem][0], source, source_types)
    enums = {name: entry for name, entry in api.items() if entry["kind"] == "enum"}
    additional = api.keys() - enums.keys() - examples.keys()
    if additional:
        groups["Additional public types", "其他公开类型"] = additional
        for name in additional:
            examples[name] = {}
    scenarios = {locale: scenario_entries(locale) for locale in ("", ".zh-CN")}
    output = {}
    targets = {name: (references(name)[0], "") for name in examples}
    targets.update({name: (ENUMS, "#" + name.lower()) for name in enums})
    targets.update({name: (related_path(name), "") for name in related})
    derived = defaultdict(list)
    for name, entry in related.items():
        for parent in [entry["baseType"], *entry["interfaces"]]:
            derived[parent].append(name)
    for name, entry in related.items():
        output[related_path(name)] = related_page(name, entry, targets, derived[name])
    themes, theme_rules, rules_for = appearance_documents(lambda path: (ROOT / path).read_bytes())
    source_paths = implementation_sources(ROOT)
    sources = control_sources(source_paths)
    by_file = defaultdict(list)
    for name in sorted(examples):
        paths = references(name)
        if name in MANUAL:
            if not all(path.is_file() for path in paths):
                raise SystemExit(f"Missing hand-written reference for {name}")
        appearance = list(dict.fromkeys(rules_for(name)))
        paths = {path for path, _ in theme_rules[name]} | {row[0] for row in appearance}
        for path in paths:
            by_file[path].append(name)
        output[GENERATED / f"{slug(name)}.api.md"] = component_page(
            api[name], examples[name], scenarios, targets, paths, sources[name], appearance)
    output.update(render_examples({stem: value for group in examples.values() for stem, value in group.items()}))
    digest = appearance_source_digest([*themes, *source_paths], lambda path: (ROOT / path).read_bytes())
    theme_index = ["# Theme sources / 主题源码", "", f"<!-- Appearance sources SHA-256: {digest} -->", "",
                   "Start with [AlderTheme.axaml](" + link(str(ENTRY), DOCS) +
                   "). Each link opens the same AXAML included in the offline archive. / "
                   "从入口字典开始查找；下列文件随版本离线包一同提供。", "",
                   "| Dictionary / 字典 | Target controls and styles / 控件与样式 |", "| --- | --- |"]
    for path in sorted(themes):
        names = by_file[path]
        controls = ", ".join(type_cell(name, [name], targets, DOCS) for name in names)
        theme_index.append(f"| [{path.name}]({link(str(path), DOCS)}) | {controls or '—'} |")
    output[DOCS / "themes.md"] = "\n".join(theme_index) + "\n"
    output[INDEX] = render_index(groups, examples)
    output[ENUMS] = render_enums(enums)
    output[RELATED] = render_related(related)
    return output, len(enums), len({stem for group in english.values() for stem in group})


def run_exporter(output):
    artifacts = output / "build"
    subprocess.run(["dotnet", "build", f"tools/{EXPORTER}", "-c", "Release",
                    "--artifacts-path", str(artifacts)], cwd=ROOT, check=True)
    export = output / "api.json"
    library = artifacts / "bin" / EXPORTER / "release" / f"{EXPORTER}.dll"
    subprocess.run(["dotnet", str(library), str(export)], cwd=ROOT, check=True)
    return export


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--check", action="store_true", help="fail if tracked references are stale")
    parser.add_argument("--metadata", type=Path, help="reuse output from the compiled metadata exporter")
    args = parser.parse_args()
    with TemporaryDirectory(prefix="alder-component-docs-") as temp:
        metadata = args.metadata or run_exporter(Path(temp).resolve())
        entries = json.loads(metadata.read_text(encoding="utf-8"))
        api = {e["name"]: e for e in entries if e["namespace"] == "Alder.Avalonia.Controls"}
        related = {e["namespace"] + "." + e["name"].split("`")[0]: e for e in entries
                   if e["namespace"] != "Alder.Avalonia.Controls"}
        pages, enum_count, gallery_count = generate(api, related)

    generated_files = set(GENERATED.glob("*.api.md"))
    for folder in ("related", "examples"):
        generated_files.update((DOCS / folder).glob("*.md"))
    extra = generated_files - pages.keys()
    changed = [path for path, contents in pages.items() if not path.is_file() or
               path.read_text(encoding="utf-8") != contents]
    if args.check and (changed or extra):
        for path in sorted(set(changed) | extra):
            print(f"Stale reference: {path.relative_to(ROOT)}")
        raise SystemExit("Run python3 tools/generate_component_docs.py to refresh component references.")
    if not args.check:
        GENERATED.mkdir(parents=True, exist_ok=True)
        for path in changed:
            path.parent.mkdir(parents=True, exist_ok=True)
            path.write_text(pages[path], encoding="utf-8")
        for path in extra:
            path.unlink()
    print(f"{len(api) - enum_count} component references, {len(related)} related types and "
          f"{enum_count} enums cover {gallery_count} Gallery examples.")


if __name__ == "__main__":
    main()
