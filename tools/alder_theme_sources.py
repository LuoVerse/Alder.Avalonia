"""Resolve the resource dictionaries used by the Alder theme, in a checkout or a ZIP."""
from pathlib import PurePosixPath
import posixpath
from urllib.parse import unquote, urlsplit
import xml.etree.ElementTree as ET

LIBRARY = PurePosixPath("src/Alder.Avalonia")
ENTRY = LIBRARY / "Themes/AlderTheme.axaml"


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
            if element.tag.rsplit("}", 1)[-1] not in ("ResourceInclude", "MergeResourceInclude", "StyleInclude"):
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
