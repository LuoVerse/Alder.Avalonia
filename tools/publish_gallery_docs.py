#!/usr/bin/env python3
"""Stage browsable documentation and build the same tree as an offline ZIP."""
import argparse
import json
import posixpath
from pathlib import Path
import re
import subprocess
from tempfile import TemporaryDirectory
from urllib.parse import quote, unquote, urlsplit
import xml.etree.ElementTree as ET
from zipfile import ZIP_DEFLATED, ZipFile, ZipInfo

from alder_theme_sources import appearance_source_digest, declared_appearance_digest, implementation_sources, theme_documents

ROOT = Path(__file__).resolve().parent.parent
REPOSITORY = "https://github.com/LuoVerse/Alder.Avalonia"
MARKDOWN_LINK = re.compile(r"\]\((?P<destination>[^()\s<>]+)\)")
GALLERY = "samples/Alder.Avalonia.Gallery"
SCENARIOS = "samples/Alder.Avalonia.Scenarios"
DOC_FILES = (
    "llms.txt", "README*.md", "DESIGN*.md", "LICENSE",
    "docs/AI-USAGE*.md", "docs/COMPONENTS*.md", "docs/SCENARIOS*.md",
    "docs/NuGet*.md", "docs/guides/*.md", "docs/scenarios/*.md",
    "docs/releases/*.md", "docs/components/*.md", "docs/components/generated/*.md",
    "docs/components/related/*.md", "docs/components/examples/*.md", "docs/NuGet.LICENSE.txt", "src/Alder.Avalonia/Assets/*.LICENSE*",
    GALLERY + "/*.csproj", GALLERY + "/*.cs", GALLERY + "/*.axaml",
    GALLERY + "/Views/*.cs", GALLERY + "/Views/*.axaml", GALLERY + "/ViewModels/*.cs",
    GALLERY + "/Controls/*.cs", GALLERY + "/Controls/*.axaml", GALLERY + "/Controls/*.xslt", GALLERY + "/Platform/*.cs",
    GALLERY + "/Localization/*.cs", GALLERY + "/Localization/*.json", GALLERY + "/Assets/*/*",
    GALLERY + ".SourceGenerator/*.cs", GALLERY + ".SourceGenerator/*.csproj",
    "skills/alder-avalonia-consumer/SKILL.md", SCENARIOS + "/*.*",
    SCENARIOS + "/.template.config/template.json", SCENARIOS + "/ViewModels/*.cs", SCENARIOS + "/Views/*.*",
)


def git(*args):
    return subprocess.check_output(["git", *args], cwd=ROOT, text=True).strip()


def publish(root, destination, revision, package_version=None, archive=None):
    files = {source for pattern in DOC_FILES for source in root.glob(pattern) if source.is_file()}
    def read(path):
        return (root / path).read_bytes()

    themes = theme_documents(read)
    files.update(root / path for path in themes)
    theme_index = root / "docs/components/themes.md"
    appearance_digest = declared_appearance_digest(theme_index.read_text(encoding="utf-8")) if theme_index.is_file() else None
    if not appearance_digest and (root / "docs/components/appearance.md").is_file():
        raise ValueError("Appearance documentation lacks a source fingerprint. Run python3 tools/generate_component_docs.py.")
    if appearance_digest:
        controls = implementation_sources(root)
        if appearance_source_digest([*themes, *controls], read) != appearance_digest:
            raise ValueError("Appearance documentation is stale. Run python3 tools/generate_component_docs.py.")
        files.update(root / path for path in controls)
    pending = list(files)
    version = ET.parse(root / "Directory.Build.props").findtext(".//Version")
    if package_version and version != package_version:
        raise ValueError(f"Snapshot version {version} differs from requested {package_version}")
    published = {}

    while pending:
        source = pending.pop()
        relative = source.relative_to(root)
        if source.suffix not in {".md", ".txt"}:
            published[relative] = source.read_bytes()
            continue

        def resolve(match):
            original = match["destination"]
            link = urlsplit(original)
            if link.scheme or not link.path or link.path.startswith("/"):
                return match[0]
            target = (source.parent / unquote(link.path)).resolve()
            if not target.is_relative_to(root) or not target.exists():
                raise ValueError(f"{relative}: broken local link {original}")
            if target == root / GALLERY:
                index = root / "docs/components/examples.md"
                if index in files:
                    return f"]({posixpath.relpath(index, source.parent)})"
            if target.is_dir():
                path = quote(target.relative_to(root).as_posix(), safe="/")
                return f"]({REPOSITORY}/tree/{revision}/{path})"
            if target not in files:
                files.add(target)
                pending.append(target)
            return match[0]

        contents = MARKDOWN_LINK.sub(resolve, source.read_text(encoding="utf-8"))
        if relative == Path("llms.txt"):
            description = f"Documentation for Alder.Avalonia {version}." if package_version else "Gallery development snapshot."
            contents = contents.replace("\n\n", f"\n\n{description} [Source metadata](docs/source.json)\n\n", 1)
        published[relative] = contents.encode()

    metadata = {
        "commit": revision, "sourceVersion": version, "packageVersion": package_version,
        "releaseTags": f"{REPOSITORY}/tags",
    }
    if appearance_digest:
        metadata["appearanceSha256"] = appearance_digest
    published[Path("docs/source.json")] = (json.dumps(metadata, indent=2) + "\n").encode()
    for relative, data in published.items():
        target = destination / relative
        target.parent.mkdir(parents=True, exist_ok=True)
        target.write_bytes(data)
    if archive:
        archive.parent.mkdir(parents=True, exist_ok=True)
        with ZipFile(archive, "w", ZIP_DEFLATED) as bundle:
            for relative, data in sorted(published.items()):
                entry = ZipInfo(relative.as_posix())
                entry.create_system = 3
                entry.external_attr = 0o100644 << 16
                entry.compress_type = ZIP_DEFLATED
                bundle.writestr(entry, data)
    print(f"Staged {len(published)} files from {revision[:12]} for {package_version or 'development'}.")


def publish_versions(destination):
    # Backfilled versions pin a documentation commit with the same library source as the release.
    pins = json.loads((ROOT / "docs/snapshot-commits.json").read_text())
    for tag in git("tag", "--list", "v*").splitlines():
        if not re.fullmatch(r"v[0-9]+\.[0-9]+\.[0-9]+(?:-[\w.-]+)?", tag):
            continue
        version = tag[1:]
        if version not in pins and not git("ls-tree", tag, "--", f"{SCENARIOS}/AGENTS.md"):
            continue
        revision = git("rev-parse", pins.get(version, tag) + "^{commit}")
        if version in pins:
            subprocess.run(["git", "diff", "--exit-code", "--quiet", tag, revision, "--",
                            "src/Alder.Avalonia", "Directory.Build.props"], cwd=ROOT, check=True)
        with TemporaryDirectory() as temp:
            source = Path(temp).resolve()
            tree = source / "source.zip"
            subprocess.run(["git", "archive", "--format=zip", "-o", str(tree), revision], cwd=ROOT, check=True)
            with ZipFile(tree) as checkout:
                checkout.extractall(source)
            target = destination / "versions" / version
            publish(source, target, revision, version, target / f"Alder.Avalonia.Docs-{version}.zip")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("destination", type=Path)
    parser.add_argument("--versions", action="store_true", help="stage snapshots from Git tags and pinned docs commits")
    parser.add_argument("--release", help="create an offline ZIP for the checked-out release")
    args = parser.parse_args()
    destination = args.destination.resolve()
    if destination == ROOT:
        parser.error("destination must differ from the source checkout")
    archive = destination / f"Alder.Avalonia.Docs-{args.release}.zip" if args.release else None
    publish(ROOT, destination, git("rev-parse", "HEAD"), args.release, archive)
    if args.versions:
        publish_versions(destination)


if __name__ == "__main__":
    main()
