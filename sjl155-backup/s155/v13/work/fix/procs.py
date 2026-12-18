EDITS = [
(r'''  procs-v13.py measure --out <file> -- <argv...>''',
 r'''  procs-v13.py tree    --root-pid <pid> [--proc <root>]
      The watchdog's kill list: every descendant of <root-pid> (by ppid), one "<pid> <pgid> <pgid's leader is a
      descendant or the root: yes|no>" line each. A step's own grandchildren can sit in other process groups (GNU
      timeout puts itself in its own), so the watchdog signals each such group whose leader is in this tree, and each
      pid, never by name.
  procs-v13.py measure --out <file> -- <argv...>'''),
(r'''        fields = stat[rp + 2:].split()
        try:
            ppid = int(fields[1])
        except (IndexError, ValueError):
            continue
        argv = [a.decode("utf-8", "replace") for a in raw.split(b"\0") if a]
        procs[int(n)] = (ppid, argv)
    return procs''',
 r'''        fields = stat[rp + 2:].split()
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
    return sorted(out)'''),
(r'''    exact = {os.path.join(scripts, "launch-v13.sh"): "launch-v13.sh", os.path.join(scripts, "run-v13.sh"): "run-v13.sh"}''',
 r'''    exact = {os.path.join(scripts, n): n for n in ("launch-v13.sh", "run-v13.sh", "wrap-v13.sh", "run-step-v13.sh")}'''),
(r'''    if "--root-pid" not in opts or "--scripts" not in opts:
        sys.exit("usage: %s --root-pid <pid> --scripts <dir> [--proc <root>]" % cmd)''',
 r'''    if cmd == "tree":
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
        sys.exit("usage: %s --root-pid <pid> --scripts <dir> [--proc <root>]" % cmd)'''),
]
EDITS.append((r'''    except OSError as e:
        sys.exit("procs-v13.py: cannot list %s: %s" % (root, e))''',
 r'''    except OSError as e:
        sys.stderr.write("procs-v13.py: cannot list %s: %s\n" % (root, e))
        sys.exit(3)  # a scanner error: neither "none" (0) nor "found" (1)'''))
