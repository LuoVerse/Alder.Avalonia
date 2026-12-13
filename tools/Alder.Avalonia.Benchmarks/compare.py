"""Compare equal sets of DataGrid runs without making machine timing a CI gate."""

import argparse
import csv
import math
from collections import defaultdict
from pathlib import Path
from statistics import median


def summarize(files):
    processes = defaultdict(list)
    reference = None
    for path in files:
        samples = defaultdict(list)
        layout = {}
        with path.open(encoding="utf-8", newline="") as stream:
            for row in csv.DictReader(stream):
                if None in row or None in row.values():
                    raise ValueError(f"{path}: malformed CSV row")
                case = row["stage"], row["template"], int(row["rows"]), int(row["auto"])
                key = int(row["trial"]), case
                if key in layout:
                    raise ValueError(f"{path}: duplicate trial {key}")
                # The original CSV only had the first width. Never compare a partial layout to a full one.
                widths = tuple(map(float, row.get("widths", row["width"]).split("|")))
                realized = int(row["realized"])
                elapsed, allocated, builds = float(row["ms"]), int(row["bytes"]), int(row["builds"])
                if (key[0] < 1 or len(widths) != (5 if "widths" in row else 1)
                        or widths[0] != float(row["width"]) or not 0 < realized <= case[2]
                        or not all(math.isfinite(w) and w > 0 for w in widths)
                        or not math.isfinite(elapsed) or elapsed <= 0 or allocated <= 0 or builds < 0):
                    raise ValueError(f"{path}: invalid sample {key}")
                layout[key] = widths, realized
                samples[case].append((elapsed, allocated / 1048576, builds))
        if not samples:
            raise ValueError(f"{path}: no samples")
        trials = {trial for trial, _ in layout}
        if min(trials) != 1 or max(trials) != len(trials) or len(layout) != len(samples) * len(trials):
            raise ValueError(f"{path}: incomplete trials")
        for (trial, case), result in layout.items():
            if layout[1, case] != result:
                raise ValueError(f"{path}: unstable layout for {case}, trial {trial}")
        if reference is not None:
            check_layout(reference, layout, path)
        reference = layout
        for case, trials in samples.items():
            processes[case].append(tuple(map(median, zip(*trials))))
    return reference, {case: tuple(map(median, zip(*runs))) for case, runs in processes.items()}


def check_layout(before, after, source):
    for key in sorted(before.keys() | after.keys()):
        if before.get(key) != after.get(key):
            raise ValueError(f"{source}: missing trial or changed (width, realized) for {key}: "
                             f"{before.get(key)} -> {after.get(key)}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--before", nargs="+", type=Path, required=True)
    parser.add_argument("--after", nargs="+", type=Path, required=True)
    args = parser.parse_args()
    if len(args.before) != len(args.after):
        parser.error("Supply the same number of independent runs for both builds")
    try:
        layout, before = summarize(args.before)
        candidate, after = summarize(args.after)
        check_layout(layout, candidate, "candidate")
    except (KeyError, ValueError, OSError) as error:
        parser.error(str(error))

    columns = len(next(iter(layout.values()))[0])
    print(f"Matched widths ({columns} columns) and realized counts in {len(layout) * len(args.before)} samples.")
    print("stage template rows auto | ms (change) | MiB (change) | template builds")
    for case in sorted(before):
        ms, mib, builds = before[case]
        new_ms, new_mib, new_builds = after[case]
        print(*case, f"| {ms:.1f} -> {new_ms:.1f} ({new_ms / ms - 1:+.1%})",
              f"| {mib:.1f} -> {new_mib:.1f} ({new_mib / mib - 1:+.1%})",
              f"| {builds:g} -> {new_builds:g}")


if __name__ == "__main__":
    main()
