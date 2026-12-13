"""Run the Release DataGrid benchmark and retain a rolling series for one runner."""
import argparse
import hashlib
import json
import os
import subprocess
from datetime import datetime, timezone
from pathlib import Path
from statistics import median

from compare import summarize


HERE = Path(__file__).resolve().parent
HISTORY_LIMIT = 20
WINDOW = 5
REVIEW = 0.10


def capture(files, trials):
    layout, metrics = summarize(files)
    # One trial contains 15 initial layouts at each size, then four updates for nine cases.
    if len(layout) != trials * (15 * 3 + 4 * 9) or len(metrics) != 81:
        raise ValueError("Incomplete DataGrid benchmark matrix")
    for (trial, case), (widths, count) in layout.items():
        stage, kind, rows, auto = case
        if len(widths) != 5 or count >= rows:
            raise ValueError(f"Missing column widths or virtualization for {case}")
        if kind in ("complex-keyed", "complex-recycling"):
            if layout[trial, (stage, "complex", rows, auto)] != (widths, count):
                raise ValueError(f"Inconsistent template widths for {case}")
    cases = {}
    for case, (ms, mib, builds) in sorted(metrics.items()):
        widths, count = layout[1, case]
        cases[" ".join(map(str, case))] = dict(ms=ms, mib=round(mib, 5), builds=builds,
                                              widths=list(widths), realized=count)
    return cases


def collect_history(previous, environment, current):
    reason = None
    runs = []
    if previous is None:
        reason = "No earlier run available."
    elif previous["environment"] != environment:
        reason = "Runner, runtime or benchmark configuration changed."
    else:
        runs = previous["runs"]
        if current["run"]:
            runs = [r for r in runs if r["run"] != current["run"]]
        if runs:
            before = runs[-1]["cases"]
            after = current["cases"]
            if before.keys() != after.keys():
                raise ValueError("Scenario matrix changed without a new benchmark version")
            changed = [k for k in after if any(before[k][p] != after[k][p] for p in ("widths", "realized"))]
            if changed:
                reason = f"Layout changed in {len(changed)} cases, including {changed[0]}. Review the raw CSV."
                runs = []
    return {"environment": environment, "runs": (runs + [current])[-HISTORY_LIMIT:]}, reason


def report(history, reason, *, paired=False):
    env = history["environment"]
    runs = history["runs"]
    latest = runs[-1]
    base = runs[-WINDOW - 1:-1]
    lines = [
        f"## DataGrid · {env['runner']} · {env['rid']}",
        f"{latest['commit']} · {latest['os']} · {env['runtime']} · Avalonia {env['avalonia']}",
        f"Median of {env['runs']} process medians, {env['trials']} trials per process. " +
        (f"Paired with {base[0]['commit']} on this runner." if paired else
         f"Reference uses the last {len(base)} comparable runs."),
        "",
    ]
    if reason:
        lines.extend([f"**New series.** {reason}", ""])
    if paired:
        lines.extend(["### First layout comparison", "",
                      "| Template | Rows | Auto | Before ms | After ms | Δ time | Before MiB | After MiB | Builds |",
                      "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"])
        for key, sample in latest["cases"].items():
            stage, kind, rows, auto = key.split()
            if stage != "show" or rows == "100":
                continue
            prior = base[0]["cases"][key]
            lines.append(f"| {kind} | {rows} | {auto} | {prior['ms']:.2f} | {sample['ms']:.2f} | "
                         f"{sample['ms'] / prior['ms'] - 1:+.1%} | {prior['mib']:.2f} | {sample['mib']:.2f} | "
                         f"{prior['builds']:g} → {sample['builds']:g} |")
        lines.extend(["", f"All five widths and realized row counts match in "
                      f"{len(latest['cases']) * env['trials'] * env['runs']} samples.", ""])
    lines.extend(["### Initial layout · 10,000 rows", "",
                  "| Template | Auto | ms | Δ time | MiB | Δ allocated | Builds | Realized |",
                  "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"])
    reviews = []
    for key, sample in latest["cases"].items():
        stage, kind, rows, auto = key.split()
        changes = []
        for field in ("ms", "mib"):
            if not base:
                changes.append("—")
                continue
            reference = median(r["cases"][key][field] for r in base)
            delta = sample[field] / reference - 1
            changes.append(f"{delta:+.1%}")
            if delta >= REVIEW and sample[field] - reference >= 1:
                reviews.append(f"- {key} · {field} {delta:+.1%}")
        if stage == "show" and rows == "10000":
            lines.append(f"| {kind} | {auto} | {sample['ms']:.1f} | {changes[0]} | {sample['mib']:.1f} "
                         f"| {changes[1]} | {sample['builds']:g} | {sample['realized']} |")
    lines.extend(["", "### Recent initial layout times · ms, 10,000 rows", "",
                  "| UTC | Commit | Alternating | Unique | Nested | Recycling | Keyed |",
                  "| --- | --- | ---: | ---: | ---: | ---: | ---: |"])
    for run in runs:
        values = [run["cases"][f"show {kind} 10000 {auto}"]["ms"] for kind, auto in
                  [("distinct", 5), ("unique", 5), ("complex", 1), ("complex-recycling", 1), ("complex-keyed", 1)]]
        lines.append(f"| {run['utc']} | {run['commit']} | " + " | ".join(f"{ms:.1f}" for ms in values) + " |")
    if reviews:
        lines.extend(["", f"### Review · increased at least {REVIEW:.0%} and 1 ms or 1 MiB", "", *reviews])
    return "\n".join(lines) + "\n"


def measure_pair(output, before, after, runs, trials):
    """Alternate which build starts first so both see early and late runs."""
    for i in range(runs):
        order = [("before", before), ("after", after)]
        for name, dll in (reversed(order) if i % 2 else order):
            with (output / f"{name}-{i + 1}.csv").open("wb") as stream:
                subprocess.run(["dotnet", str(dll), str(trials)], stdout=stream, check=True)
    results = [capture([output / f"{name}-{i + 1}.csv" for i in range(runs)], trials)
               for name in ("before", "after")]
    left, right = results
    if left.keys() != right.keys():
        raise ValueError("Different benchmark scenarios")
    for key in left:
        for field in ("widths", "realized"):
            if left[key][field] != right[key][field]:
                raise ValueError(f"{key}: {field} changed from {left[key][field]} to {right[key][field]}")
    return left, right


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--dll", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--previous", type=Path)
    mode.add_argument("--base-dll", type=Path, help="Measure another build of this benchmark on the same host")
    parser.add_argument("--base-commit", default="baseline")
    parser.add_argument("--runner", default="local")
    parser.add_argument("--runs", type=int, default=3)
    parser.add_argument("--trials", type=int, default=3)
    args = parser.parse_args()
    if min(args.trials, args.runs) < 1:
        parser.error("Trials and runs must be positive")
    previous = json.loads(args.previous.read_text(encoding="utf-8")) if args.previous else None
    args.output.mkdir(exist_ok=True, parents=True)
    command = ["dotnet", str(args.dll)]
    env = json.loads(subprocess.check_output([*command, "--info"], text=True))
    if args.base_dll and env != json.loads(subprocess.check_output(["dotnet", str(args.base_dll), "--info"], text=True)):
        parser.error("Paired builds must use the same runtime, platform and Avalonia version")
    system = env.pop("os")
    source = (HERE / "Program.cs").read_text(encoding="utf-8")
    env.update(runner=args.runner, trials=args.trials, runs=args.runs,
               benchmark=hashlib.sha256(source.encode()).hexdigest(),
               sdk=subprocess.check_output(["dotnet", "--version"], text=True).strip())
    commit = subprocess.check_output(["git", "rev-parse", "--short=12", "HEAD"], text=True).strip()
    if subprocess.check_output(["git", "status", "--porcelain", "--", "src/Alder.Avalonia", str(HERE)]):
        commit += " (local)"
    entry = dict(utc=datetime.now(timezone.utc).strftime("%Y-%m-%d %H:%M"), commit=commit, os=system,
                 run=os.getenv("GITHUB_RUN_ID"))
    if args.base_dll:
        before, after = measure_pair(args.output, args.base_dll, args.dll, args.runs, args.trials)
        history = dict(environment=env, runs=[dict(entry, commit=args.base_commit, cases=before),
                                               dict(entry, cases=after)])
        reason = None
        filename = "comparison.json"
    else:
        files = []
        for index in range(args.runs):
            path = args.output / f"run-{index + 1}.csv"
            with path.open("wb") as stream:
                subprocess.run([*command, str(args.trials)], stdout=stream, check=True)
            files.append(path)
        entry["cases"] = capture(files, args.trials)
        history, reason = collect_history(previous, env, entry)
        filename = "history.json"
    (args.output / filename).write_text(json.dumps(history, indent=2) + "\n", encoding="utf-8")
    summary = report(history, reason, paired=bool(args.base_dll))
    (args.output / "summary.md").write_text(summary, encoding="utf-8")
    if previous and reason:
        print(f"::warning::{reason}")


if __name__ == "__main__":
    main()
