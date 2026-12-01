#!/usr/bin/env python3
"""Follow the consumer's public entry points after a Pages deployment."""
import argparse
from io import BytesIO
import json
import re
import time
from urllib.error import HTTPError, URLError
from urllib.parse import urljoin
from urllib.request import urlopen
from zipfile import ZipFile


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
    archive = urljoin(base, f"versions/{version}/Alder.Avalonia.Docs-{version}.zip")
    with ZipFile(BytesIO(fetch(archive))) as bundle:
        if json.loads(bundle.read("docs/source.json"))["packageVersion"] != version:
            raise ValueError(f"Wrong package version in {archive}")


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
