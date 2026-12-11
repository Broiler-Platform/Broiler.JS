#!/usr/bin/env python3
"""procs-v13.py: process scans and the measured command of the v13 scripts (spec 4.2, 4.4; reading (ix)). Run with -I.

  procs-v13.py live    --root-pid <pid> --scripts <dir> [--proc <root>]
      Prestart's live(): processes outside the caller's own process tree (the ancestors and the descendants of
      <root-pid>, read from <proc>/<pid>/stat) whose argv names a v13 launcher or run-v13.sh by its exact script path,
      or run_test262.py, or whose program is dotnet. Prints "<pid> <what> <argv>" per hit; rc 0 if none, 1 if any.
  procs-v13.py gate    --root-pid <pid> --scripts <dir> [--proc <root>]
      The gate's heavy-process list: dotnet, MSBuild, VBCSCompiler, node, run_test262, any launch-v13.sh or
      run-v13.sh outside <root-pid>'s tree. Prints the names comma-separated, or "none"; rc 0 if none, 1 if any.
  procs-v13.py tree    --root-pid <pid> [--proc <root>]
      The watchdog's kill list: every descendant of <root-pid> (by ppid), one "<pid> <pgid> <pgid's leader is a
      descendant or the root: yes|no>" line each. A step's own grandchildren can sit in other process groups (GNU
      timeout puts itself in its own), so the watchdog signals each such group whose leader is in this tree, and each
      pid, never by name.
  procs-v13.py measure --out <file> -- <argv...>
      Runs argv (fds above 2 closed, so the lock's fd is not passed on), waits, writes "rc=<n> wall=<s>s
      maxrss=<MB>MB" to <file>, and exits with argv's exit status.

Matching is on whole argv elements (an element equal to the script's absolute path, or whose basename is the program
name), never on a substring of the joined command line, so the scanner never matches itself by its own arguments.
"""
import os, resource, subprocess, sys, time

HEAVY_PROGRAMS = ("dotnet", "MSBuild", "MSBuild.dll", "VBCSCompiler", "VBCSCompiler.dll", "node")
HEAVY_SCRIPTS = ("run_test262.py",)


def read_procs(root):
    procs = {}
    try:
        names = os.listdir(root)
    except OSError as e:
        sys.stderr.write("procs-v13.py: cannot list %s: %s\n" % (root, e))
        sys.exit(3)  # a scanner error: neither "none" (0) nor "found" (1)
    for n in names:
        if not n.isdigit():
            continue
        base = os.path.join(root, n)
        try:
            with open(os.path.join(base, "stat"), "rb") as f:
                stat = f.read().decode("utf-8", "replace")
            with open(os.path.join(base, "cmdline"), "rb") as f:
                raw = f.read()
        except OSError:
            continue  # gone, or a kernel thread we cannot read
        rp = stat.rfind(")")
        if rp < 0:
            continue
        fields = stat[rp + 2:].split()
        try:
            ppid = int(fields[1])
            pgrp = int(fields[2]) if len(fields) > 2 else 0
        except (IndexError, ValueError):
            continue
        argv = [a.decode("utf-8", "replace") for a in raw.split(b"\0") if a]
        procs[int(n)] = (ppid, argv)
        PGRP[int(n)] = pgrp
    return procs


PGRP = {}


def descendants(procs, root_pid):
    children = {}
    for pid, (ppid, _) in procs.items():
        children.setdefault(ppid, []).append(pid)
    out, stack = [], [root_pid]
    while stack:
        q = stack.pop()
        for c in children.get(q, []):
            if c not in out and c != root_pid:
                out.append(c)
                stack.append(c)
    return sorted(out)


def own_tree(procs, root_pid):
    """The ancestors and the descendants of root_pid, root_pid included."""
    keep = {root_pid}
    p = root_pid
    seen = set()
    while p in procs and p not in seen and p > 1:
        seen.add(p)
        p = procs[p][0]
        keep.add(p)
    children = {}
    for pid, (ppid, _) in procs.items():
        children.setdefault(ppid, []).append(pid)
    stack = [root_pid]
    while stack:
        q = stack.pop()
        for c in children.get(q, []):
            if c not in keep:
                keep.add(c)
                stack.append(c)
    return keep


def classify(argv, scripts, kind):
    if not argv:
        return None
    exact = {os.path.join(scripts, n): n for n in ("launch-v13.sh", "run-v13.sh", "wrap-v13.sh", "run-step-v13.sh")}
    for a in argv:
        if a in exact:
            return exact[a]
    prog = os.path.basename(argv[0])
    for a in argv:
        b = os.path.basename(a)
        if b in HEAVY_SCRIPTS:
            return "run_test262"
    if prog == "dotnet":
        if kind == "gate":
            for a in argv[1:]:
                b = os.path.basename(a)
                if b in ("MSBuild.dll", "VBCSCompiler.dll"):
                    return b[:-4]
        return "dotnet"
    if kind == "gate" and prog in HEAVY_PROGRAMS:
        return prog[:-4] if prog.endswith(".dll") else prog
    return None


def scan(kind, root_pid, scripts, proc_root):
    procs = read_procs(proc_root)
    mine = own_tree(procs, root_pid)
    hits = []
    for pid in sorted(procs):
        if pid in mine:
            continue
        what = classify(procs[pid][1], scripts, kind)
        if what:
            hits.append((pid, what, " ".join(procs[pid][1])[:300]))
    return hits


def main():
    a = sys.argv[1:]
    if not a:
        sys.exit(__doc__)
    cmd = a.pop(0)
    if cmd == "measure":
        if "--" not in a or a[0] != "--out":
            sys.exit("usage: measure --out <file> -- <argv...>")
        out = a[1]
        argv = a[a.index("--") + 1:]
        t0 = time.monotonic()
        p = subprocess.Popen(argv, close_fds=True)
        rc = p.wait()
        wall = time.monotonic() - t0
        maxrss_kb = resource.getrusage(resource.RUSAGE_CHILDREN).ru_maxrss
        with open(out, "w", encoding="utf-8") as f:
            f.write("rc=%d wall=%.1fs maxrss=%dMB\n" % (rc, wall, maxrss_kb // 1024))
        sys.exit(rc if rc >= 0 else 128 - rc)
    opts = {"--proc": "/proc"}
    i = 0
    while i < len(a):
        opts[a[i]] = a[i + 1]
        i += 2
    if cmd == "tree":
        if "--root-pid" not in opts:
            sys.exit("usage: tree --root-pid <pid> [--proc <root>]")
        root = int(opts["--root-pid"])
        procs = read_procs(opts["--proc"])
        mine = set(descendants(procs, root)) | {root}
        for pid in descendants(procs, root):
            g = PGRP.get(pid, 0)
            print("%d %d %s" % (pid, g, "yes" if g in mine else "no"))
        sys.exit(0)
    if "--root-pid" not in opts or "--scripts" not in opts:
        sys.exit("usage: %s --root-pid <pid> --scripts <dir> [--proc <root>]" % cmd)
    hits = scan(cmd, int(opts["--root-pid"]), opts["--scripts"], opts["--proc"])
    if cmd == "live":
        for pid, what, line in hits:
            print("%d %s %s" % (pid, what, line))
        sys.exit(1 if hits else 0)
    if cmd == "gate":
        names = sorted({w for _, w, _ in hits})
        print(",".join(names) if names else "none")
        sys.exit(1 if names else 0)
    sys.exit("unknown command " + cmd)


if __name__ == "__main__":
    main()
