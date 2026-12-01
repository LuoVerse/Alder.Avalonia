#!/usr/bin/env python3
"""Follow the consumer's public entry points after a Pages deployment."""
import argparse
from io import BytesIO
import json
import posixpath
import re
import time
from urllib.error import HTTPError, URLError
from urllib.parse import unquote, urljoin, urlsplit
from urllib.request import urlopen
from zipfile import ZipFile


from alder_theme_sources import theme_documents


def fetch(url):
    with urlopen(url, timeout=30) as response:
        return response.read()


def follow(url, contents, suffix):
    path = next((p for p in re.findall(r"\]\(([^()\s]+)\)", contents) if p.endswith(suffix)), None)
    if not path:
        raise ValueError(f"Missing link to {suffix} in {url}")
    target = urljoin(url, path)
    return target, fetch(target).decode()


def verify(base, version):
    for prefix in ("", f"versions/{version}/"):
        index = urljoin(base, prefix + "llms.txt")
        contents = fetch(index).decode()
        _, metadata = follow(index, contents, "docs/source.json")
        expected = version if prefix else None
        if json.loads(metadata)["packageVersion"] != expected:
            raise ValueError(f"Wrong package version at {index}")
        api, listing = follow(index, contents, "docs/components/index.md")
        component, usage = follow(api, listing, "alder-workflow-editor.api.md")
        for source in ("WorkflowEditorExample.axaml", "WorkflowEditorViewModel.cs", "WorkflowExampleData.cs"):
            follow(component, usage, source)
        follow(component, usage, "alder-workflow-definition.api.md")
        markdown, usage = follow(api, listing, "alder-markdown.api.md")
        document, contract = follow(markdown, usage, "Alder.NativeMarkdown.Core.Streaming.StreamingDocument.md")
        follow(document, contract, "Alder.NativeMarkdown.Core.Parsing.MarkdownProfile.md")
        examples, names = follow(api, listing, "examples.md")
        map_example, sources = follow(examples, names, "examples/map.md")
        follow(map_example, sources, "TigerCityMaps.json")
        themes, sources = follow(index, contents, "docs/components/themes.md")
        _, table_theme = follow(themes, sources, "Themes/Tables.axaml")
        if "AlderTableRowHover" not in table_theme or "AlderMotion.Reduced" not in table_theme:
            raise ValueError(f"Missing table hover or motion source at {themes}")
        templates, guide = follow(index, contents, "docs/guides/template-bindings.md")
        follow(templates, guide, "DeviceMapView.axaml")
        follow(templates, guide, "DeviceMapViewModel.cs")
    archive = urljoin(base, f"versions/{version}/Alder.Avalonia.Docs-{version}.zip")
    with ZipFile(BytesIO(fetch(archive))) as bundle:
        if json.loads(bundle.read("docs/source.json")) != json.loads(metadata):
            raise ValueError(f"ZIP and versioned site have different source metadata: {archive}")
        verify_bundle(bundle)


def verify_bundle(bundle):
    theme_documents(lambda path: bundle.read(str(path)))
    members = set(bundle.namelist())
    for page in members:
        if not page.endswith(".md") and page != "llms.txt":
            continue
        for href in re.findall(r"\]\(([^()\s]+)\)", bundle.read(page).decode()):
            target = urlsplit(href)
            if target.scheme or target.netloc or not target.path:
                continue
            path = posixpath.normpath(posixpath.join(posixpath.dirname(page), unquote(target.path)))
            if path not in members:
                raise ValueError(f"Broken offline link in {page}: {href}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("base")
    parser.add_argument("--version", required=True)
    args = parser.parse_args()
    for attempt in range(6):
        try:
            verify(args.base.rstrip("/") + "/", args.version)
            break
        except (HTTPError, URLError, ValueError) as error:
            if attempt == 5:
                raise
            print(error, flush=True)
            time.sleep(10)
    print(f"Verified development and {args.version} indexes, example sources and offline archive.")
