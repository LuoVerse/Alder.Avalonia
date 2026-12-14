"""Run the Release DataGrid benchmark and retain a rolling series for one runner."""
import argparse
import csv
import hashlib
import json
import math
import os
import subprocess
from collections import defaultdict
from datetime import datetime, timezone
from pathlib import Path
from statistics import median

from compare import summarize
from pairing import analyze, interleave


HERE = Path(__file__).resolve().parent
HISTORY_LIMIT = 20
WINDOW = 5
REVIEW = 0.10
SCALE_STAGES = ("scale", "scale-150", "scale-200", "return-125", "return-100")


def capture(files, trials):
    layout, metrics = summarize(files)
    # The first scale is one of four updates. Add the rest of the cycle and a settled control.
    per_trial = 19 * 3 + 4 * 13 + len(SCALE_STAGES)
    if len(layout) != trials * per_trial or len(metrics) != per_trial:
        raise ValueError("Incomplete DataGrid benchmark matrix")
    for trial in range(1, trials + 1):
        def header_layout(stage):
            return layout.get((trial, (stage, "complex-header", 1000, 1)))

        if any(header_layout(stage) is None for stage in SCALE_STAGES):
            raise ValueError("Incomplete continuous scaling cycle")
        if header_layout("scale") != header_layout("scale-settled"):
            raise ValueError("Missing or inconsistent settled scaling control")
        if (header_layout("scale") != header_layout("return-125") or
                header_layout("replace") != header_layout("return-100")):
            raise ValueError("Layout drift after returning to the same scale")
    for (trial, case), (widths, count) in layout.items():
        stage, kind, rows, auto = case
        if len(widths) != 5 or count >= rows:
            raise ValueError(f"Missing column widths or virtualization for {case}")
        if kind in ("complex-keyed", "complex-recycling", "complex-probe"):
            if layout[trial, (stage, "complex", rows, auto)] != (widths, count):
                raise ValueError(f"Inconsistent template widths for {case}")
    extra = defaultdict(list)
    gen2_samples = defaultdict(int)
    for path in files:
        per_process = defaultdict(list)
        with path.open(encoding="utf-8", newline="") as stream:
            for row in csv.DictReader(stream):
                case = row["stage"], row["template"], int(row["rows"]), int(row["auto"])
                probes, factory = int(row["probes"]), float(row["factory_ms"])
                gen2 = int(row["gen2"])
                if gen2 < 0 or probes < 0 or factory < 0 or not math.isfinite(factory):
                    raise ValueError(f"Invalid benchmark counters for {case}")
                gen2_samples[case] += gen2 > 0
                per_process[case].append((probes, factory))
        for case, samples in per_process.items():
            extra[case].append(tuple(map(median, zip(*samples))))
    cases = {}
    for case, (ms, mib, builds) in sorted(metrics.items()):
        widths, count = layout[1, case]
        probes, factory = map(median, zip(*extra[case]))
        cases[" ".join(map(str, case))] = dict(ms=ms, mib=round(mib, 5), builds=builds, probes=probes, factory_ms=factory,
                                              gen2_samples=gen2_samples[case], widths=list(widths), realized=count)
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
        lines.extend(["### Matched wall-time changes", "",
                      "Each comparison uses adjacent measurements of the same case in separate warm processes. "
                      "Q1 to Q3 covers the middle 50% of changes. A directional signal requires this range to lie "
                      "outside the ±5% margin.",
                      "", "| Template | Rows | Auto | Median | Q1 to Q3 | Faster pairs | Signal |",
                      "| --- | ---: | ---: | ---: | ---: | ---: | --- |"])
        for key, stats in sorted(history["paired"].items()):
            stage, kind, rows, auto = key.split()
            if stage == "show" and rows != "100":
                lines.append(f"| {kind} | {rows} | {auto} | {stats['delta']:+.1%} | "
                             f"{stats['q1']:+.1%} to {stats['q3']:+.1%} | {stats['faster']}/{stats['pairs']} | "
                             f"{signal(stats)} |")
        lines.extend(["", "### Capped header · 1,000 rows · 100 → 125 → 150 → 200 → 125 → 100%", "",
                      "Only the separate 125% control replays the updates, drains pending work and collects "
                      "before timing. Counts show samples overlapping a generation 2 collection.", "",
                      "| Stage | Median | Q1 to Q3 | Gen 2 before → after | Signal |",
                      "| --- | ---: | ---: | ---: | --- |"])
        for stage in (*SCALE_STAGES, "scale-settled"):
            key = f"{stage} complex-header 1000 1"
            stats = history["paired"][key]
            old, new = [run["cases"][key]["gen2_samples"] for run in (base[0], latest)]
            lines.append(f"| {stage} | {stats['delta']:+.1%} | {stats['q1']:+.1%} to {stats['q3']:+.1%} | "
                         f"{old}/{stats['pairs']} → {new}/{stats['pairs']} | {signal(stats)} |")
        lines.extend(["", "### Template construction · 10,000 rows", "",
                      "| Template | Display builds | Probe builds | Combined factory ms |",
                      "| --- | ---: | ---: | ---: |"])
        for key, case in latest["cases"].items():
            stage, kind, rows, auto = key.split()
            if stage == "show" and rows == "10000" and kind.startswith("complex"):
                old = base[0]["cases"][key]
                lines.append(f"| {kind} | {old['builds']:g} → {case['builds']:g} | "
                             f"{old['probes']:g} → {case['probes']:g} | "
                             f"{old['factory_ms']:.2f} → {case['factory_ms']:.2f} |")
        lines.append("")
        lines.extend(["### First layout · separate process medians", "",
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
                  "Time changes use matched samples." if paired else "Time changes use prior runs.", "",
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
            stats = history["paired"][key] if paired and field == "ms" else None
            delta = stats["delta"] if stats else sample[field] / reference - 1
            changes.append(f"{delta:+.1%}")
            if (stats["q1"] if stats else delta) >= REVIEW and sample[field] - reference >= 1:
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


def signal(stats):
    if stats["q3"] <= -0.05:
        return "faster"
    if stats["q1"] >= 0.05:
        return "slower"
    return "inconclusive"


def measure_pair(output, before, after, runs, trials):
    for run in range(1, runs + 1):
        interleave(output, before, after, run, trials)
    results = [capture([output / f"{name}-{i + 1}.csv" for i in range(runs)], trials)
               for name in ("before", "after")]
    left, right = results
    if left.keys() != right.keys():
        raise ValueError("Different benchmark scenarios")
    for key in left:
        for field in ("widths", "realized"):
            if left[key][field] != right[key][field]:
                raise ValueError(f"{key}: {field} changed from {left[key][field]} to {right[key][field]}")
    for kind in ("complex-probe", "complex-unique", "complex-header", "complex-bounded"):
        case = right[f"show {kind} 10000 1"]
        expected_probes = int(kind in ("complex-probe", "complex-unique"))
        if case["builds"] > 2 * case["realized"] or case["probes"] != expected_probes:
            raise ValueError(f"Unexpected template construction count for {kind}: {case}")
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
    parser.add_argument("--trials", type=int)
    args = parser.parse_args()
    if args.trials is None:
        args.trials = 4 if args.base_dll else 3
    if min(args.trials, args.runs) < 1:
        parser.error("Trials and runs must be positive")
    if args.base_dll and args.trials % 2:
        parser.error("Paired runs require an even trial count to balance execution order")
    previous = json.loads(args.previous.read_text(encoding="utf-8")) if args.previous else None
    args.output.mkdir(exist_ok=True, parents=True)
    command = ["dotnet", str(args.dll)]
    env = json.loads(subprocess.check_output([*command, "--info"], text=True))
    if args.base_dll and env != json.loads(subprocess.check_output(["dotnet", str(args.base_dll), "--info"], text=True)):
        parser.error("Paired builds must use the same runtime, platform and Avalonia version")
    system = env.pop("os")
    source = (HERE / "Program.cs").read_text(encoding="utf-8")
    env.update(runner=args.runner, trials=args.trials, runs=args.runs,
               tiered=os.environ.get("DOTNET_TieredCompilation", "default"),
               benchmark=hashlib.sha256(source.encode()).hexdigest(),
               sdk=subprocess.check_output(["dotnet", "--version"], text=True).strip())
    commit = subprocess.check_output(["git", "rev-parse", "--short=12", "HEAD"], text=True).strip()
    if subprocess.check_output(["git", "status", "--porcelain", "--", "src/Alder.Avalonia", str(HERE)]):
        commit += " (local)"
    entry = dict(utc=datetime.now(timezone.utc).strftime("%Y-%m-%d %H:%M"), commit=commit, os=system,
                 run=os.getenv("GITHUB_RUN_ID"))
    if args.base_dll:
        before, after = measure_pair(args.output, args.base_dll, args.dll, args.runs, args.trials)
        history = dict(environment=env, paired=analyze(args.output, args.runs),
                       runs=[dict(entry, commit=args.base_commit, cases=before),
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
