"""Lockstep controller for independently warmed DataGrid processes."""
import csv
import math
import subprocess
from collections import defaultdict
from contextlib import ExitStack, contextmanager
from statistics import quantiles


@contextmanager
def worker(dll, trials, path):
    with path.open("w", encoding="utf-8", newline="") as output:
        proc = subprocess.Popen(["dotnet", str(dll), str(trials), "--worker"],
                                stdin=subprocess.PIPE, stdout=subprocess.PIPE,
                                text=True, encoding="utf-8")
        try:
            yield proc, output
            if proc.wait(timeout=30):
                raise subprocess.CalledProcessError(proc.returncode, proc.args)
        finally:
            if proc.poll() is None:
                proc.kill()
                proc.wait()
            proc.stdout.close()
            proc.stdin.close()


def boundary(proc, output):
    """Drain one case's CSV, stopping where the worker waits for permission to start the next."""
    for line in proc.stdout:
        if line.startswith("@"):
            return line.strip()
        output.write(line)
    return None


def interleave(output, before, after, run, trials):
    with ExitStack() as stack:
        workers = [stack.enter_context(worker(dll, trials, output / f"{side}-{run}.csv"))
                   for side, dll in (("before", before), ("after", after))]
        markers = [boundary(*w) for w in workers]
        while markers != [None, None]:
            if markers[0] != markers[1]:
                raise ValueError(f"Unmatched benchmark boundaries: {markers}")
            trial = int(markers[0][1:].split(",")[0])
            first = (run + trial) % 2
            for index in (first, 1 - first):
                proc, stream = workers[index]
                proc.stdin.write("go\n")
                proc.stdin.flush()
                markers[index] = boundary(proc, stream)


def read_samples(path):
    times = {}
    with path.open(encoding="utf-8", newline="") as stream:
        for row in csv.DictReader(stream):
            key = (int(row["trial"]), " ".join(row[k] for k in ("stage", "template", "rows", "auto")))
            if key in times:
                raise ValueError(f"Duplicate paired observation in {path}: {key}")
            times[key] = float(row["ms"])
    return times


def spread(ratios):
    """Quartiles of matched log ratios. Retain all samples, including outliers."""
    logs = [math.log(value) for value in ratios]
    lower, center, upper = quantiles(logs, n=4, method="inclusive")
    return dict(pairs=len(logs), delta=math.expm1(center), q1=math.expm1(lower),
                q3=math.expm1(upper), faster=sum(value < 0 for value in logs))


def analyze(output, runs):
    ratios = defaultdict(list)
    with (output / "pairs.csv").open("w", encoding="utf-8", newline="") as stream:
        writer = csv.writer(stream)
        writer.writerow(["run", "trial", "case", "first", "before_ms", "after_ms", "relative_change"])
        for run in range(1, runs + 1):
            left, right = [read_samples(output / f"{side}-{run}.csv") for side in ("before", "after")]
            if left.keys() != right.keys():
                raise ValueError(f"Unmatched paired observations in run {run}")
            for (trial, case), old in left.items():
                new = right[trial, case]
                ratios[case].append(new / old)
                writer.writerow([run, trial, case, ("before", "after")[(run + trial) % 2], old, new, new / old - 1])
    return {case: spread(values) for case, values in ratios.items()}
