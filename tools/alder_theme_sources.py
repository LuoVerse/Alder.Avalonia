"""Resolve the resource dictionaries used by the Alder theme, in a checkout or a ZIP."""
from collections import defaultdict
from hashlib import sha256
from io import BytesIO
from pathlib import PurePosixPath
import posixpath
import re
from urllib.parse import unquote, urlsplit
import xml.etree.ElementTree as ET

LIBRARY = PurePosixPath("src/Alder.Avalonia")
ENTRY = LIBRARY / "Themes/AlderTheme.axaml"
IMPLEMENTATION_DIRS = (LIBRARY / "Controls", LIBRARY / "TextEngine")
XAML_KEY = "{http://schemas.microsoft.com/winfx/2006/xaml}Key"
CONTROL_NAMESPACE = "using:Alder.Avalonia.Controls"
RESOURCE = re.compile(r"\{(?:DynamicResource|StaticResource) ([\w.]+)\}")
VISUAL_PROPERTIES = {
    "Background", "Foreground", "BorderBrush", "BorderThickness", "CornerRadius", "BoxShadow",
    "FontSize", "FontWeight", "Width", "Height", "MinWidth", "MinHeight", "Margin", "Padding", "Spacing",
    "Opacity", "IndicatorBrush", "RenderTransform", "PageTransition", "Transitions", "Palette",
}


def local_name(element):
    return element.tag.rsplit("}", 1)[-1]


def appearance_source_digest(paths, read):
    digest = sha256()
    for path in sorted({path.as_posix() for path in paths}):
        contents = read(PurePosixPath(path)).replace(b"\r\n", b"\n")
        digest.update(path.encode("utf-8") + b"\0" + sha256(contents).digest())
    return digest.hexdigest()


def declared_appearance_digest(text):
    match = re.search(r"^<!-- Appearance sources SHA-256: ([a-f0-9]{64}) -->$", text, re.MULTILINE)
    return match[1] if match else None


def implementation_sources(root):
    return sorted(path.relative_to(root) for directory in IMPLEMENTATION_DIRS for path in (root / directory).rglob("*.cs"))


def theme_documents(read):
    pending = [ENTRY]
    documents = {}
    while pending:
        path = pending.pop()
        if path in documents:
            continue
        root = ET.fromstring(read(path))
        documents[path] = root
        for element in root.iter():
            if local_name(element) not in ("ResourceInclude", "MergeResourceInclude", "StyleInclude"):
                continue
            uri = urlsplit(element.attrib["Source"])
            if uri.scheme and (uri.scheme != "avares" or uri.netloc != "Alder.Avalonia"):
                continue
            parent = LIBRARY if uri.netloc or uri.path.startswith("/") else path.parent
            target = PurePosixPath(posixpath.normpath(parent / unquote(uri.path).lstrip("/")))
            if LIBRARY not in target.parents:
                raise ValueError(f"{path}: invalid theme include {target}")
            pending.append(target)
    return documents


def appearance_documents(read):
    documents = theme_documents(read)
    control_rules = defaultdict(set)
    base_themes = defaultdict(list)
    resources = defaultdict(dict)

    for path, root in documents.items():
        prefixes = {
            prefix for _, (prefix, namespace) in ET.iterparse(BytesIO(read(path)), events=("start-ns",))
            if prefix and namespace == CONTROL_NAMESPACE
        }

        def collect_resources(dictionary, variant=None, inside_resources=True):
            for node in dictionary:
                name = local_name(node)
                key = node.get(XAML_KEY)
                if name.endswith(".ThemeDictionaries"):
                    for entry in node:
                        collect_resources(entry, entry.get(XAML_KEY))
                elif name.endswith(".Resources") or (inside_resources and name == "ResourceDictionary"):
                    collect_resources(node, variant)
                elif inside_resources and key and name in {"SolidColorBrush", "Color", "BoxShadows", "ButtonPalette"}:
                    value = node.get("Color", (node.text or "").strip())
                    if name == "ButtonPalette":
                        value = " · ".join(f"{prop}={value}" for prop, value in node.attrib.items() if prop != XAML_KEY)
                    if value:
                        resources[key][path, variant] = (value, node.get("Opacity"))

        collect_resources(root, inside_resources=local_name(root) == "ResourceDictionary")
        for node in root.iter():
            kind = local_name(node)
            if kind == "ControlTheme":
                target = node.get("TargetType", "")
                key = node.get(XAML_KEY, "")
                # A keyed part theme is linked through BasedOn or the containing template.
                base_themes[key].append((path, node))
                prefix, _, name = target.partition(":")
                if prefix in prefixes and key.startswith("{x:Type "):
                    control_rules[name].add((path, node))
            elif kind == "Style":
                for selector in node.get("Selector", "").split(","):
                    match = re.match(r"\s*(\w+)\|(\w+)", selector)
                    if match and match[1] in prefixes:
                        control_rules[match[2]].add((path, node))

    def resolve_resource(value, variant, path, seen=frozenset()):
        reference = RESOURCE.fullmatch(value)
        if not reference:
            return None if value.startswith("{") else value
        key = reference[1]
        entries = resources.get(key, {})
        if not entries or key in seen:
            return None
        def literal(entry, location):
            text, opacity = entry
            resolved = resolve_resource(text, variant, location, seen | {key})
            return f"{resolved} ({opacity} opacity)" if resolved and opacity else resolved

        for location in (path, ENTRY):
            for theme in (variant, "Default", None):
                if (location, theme) in entries:
                    return literal(entries[location, theme], location)
        for theme in (variant, "Default", None):
            candidates = [(location, text) for (location, scope), text in entries.items() if scope == theme]
            if len(candidates) == 1:
                location, text = candidates[0]
                return literal(text, location)
            if candidates:
                return None
        return None

    def describe(path, scope, prop, value):
        themed = tuple(resolve_resource(value, variant, path) for variant in ("Light", "Dark"))
        return (path, scope, prop, value, themed if RESOURCE.fullmatch(value) else (None, None))

    def transition_value(parts):
        return " · ".join(" ".join([local_name(part), *(
            f"{attribute}={part.get(attribute)}" for attribute in
            ("Property", "Duration", "Delay", "Easing") if part.get(attribute)
        )]) for part in parts)

    def rows(path, rule, scope, seen=frozenset()):
        if rule in seen:
            return
        based_on = rule.get("BasedOn", "")
        if based_on.startswith("{StaticResource ") and based_on.endswith("}"):
            base_key = based_on.removeprefix("{StaticResource ")[:-1]
            candidates = base_themes[base_key]
            if len(candidates) == 1:
                base_path, base_rule = candidates[0]
                yield from rows(base_path, base_rule, (f"BasedOn {base_key}",), seen=seen | {rule})
        for child in rule:
            kind = local_name(child)
            if kind == "Style":
                yield from rows(path, child, (*scope, child.get("Selector", "")), seen=seen | {rule})
            elif kind == "Setter" and child.get("Property") in VISUAL_PROPERTIES:
                prop = child.get("Property")
                value = child.get("Value")
                if value is None:
                    parts = child.findall("./*/*") if prop == "Transitions" else list(child)
                    value = transition_value(parts)
                if value:
                    yield describe(path, scope, prop, value)
            elif kind == "Setter" and child.get("Property") == "Template":
                for part in child.iter():
                    name = part.get("Name") or part.get("{http://schemas.microsoft.com/winfx/2006/xaml}Name")
                    if not name:
                        continue
                    part_scope = (*scope, f"Template #{name}")
                    for prop in sorted(part.attrib.keys() & (VISUAL_PROPERTIES | {"Theme"})):
                        yield describe(path, part_scope, prop, part.get(prop))
                    for prop in part:
                        if local_name(prop).endswith(".Transitions"):
                            value = transition_value(prop.findall("./*/*"))
                            if value:
                                yield describe(path, part_scope, "Transitions", value)

    def rules_for(name):
        rules = []
        ordered = sorted(control_rules[name], key=lambda entry: (
            str(entry[0]), entry[1].get("Selector", ""), entry[1].get(XAML_KEY, ""),
            tuple((local_name(node), sorted(node.attrib.items())) for node in entry[1]),
        ))
        for path, node in ordered:
            selector = node.get("Selector")
            yield from rows(path, node, (selector,) if selector else ())

    return documents, control_rules, rules_for
