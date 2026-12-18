import json, re, sys, os
# scan_slips.py <workflow dir> <agent id>...: per agent, the Bash calls holding a banned or noted form
PATS = [
    ("devnull", re.compile(r"/dev/null")),
    ("procsubst", re.compile(r"<\(")),
    ("2>&1", re.compile(r"2>&1")),
    ("2>&1-in-$()", re.compile(r"\$\([^()]*2>&1[^()]*\)")),
    ("echo", re.compile(r"(^|[;&|]\s*)echo\b")),
    ("|cat", re.compile(r"\|\s*cat(\s*$|\s*[;&|)])")),
    ("head-0", re.compile(r"head -0")),
    ("procfd", re.compile(r"/proc/self/fd|/dev/stdout|/dev/stdin")),
    ("sed-i", re.compile(r"sed -i")),
    ("config-v13", re.compile(r"config-v13\.sh")),
    ("node", re.compile(r"(^|[\s;&|(])(/opt/node22/bin/)?node\b")),
    ("python3", re.compile(r"python3\b")),
    ("worktree-direct", re.compile(r"/home/user/js-sjl155/[A-Za-z]")),
]
wf = sys.argv[1]
for aid in sys.argv[2:]:
    path = os.path.join(wf, "agent-%s.jsonl" % aid)
    n = 0
    hits = {}
    for line in open(path, encoding="utf-8"):
        try:
            o = json.loads(line)
        except Exception:
            continue
        c = (o.get("message") or {}).get("content")
        if not isinstance(c, list):
            continue
        for part in c:
            if isinstance(part, dict) and part.get("type") == "tool_use" and part.get("name") == "Bash":
                n += 1
                cmd = (part.get("input") or {}).get("command", "")
                ts = o.get("timestamp", "")[:19]
                for name, rx in PATS:
                    if rx.search(cmd):
                        hits.setdefault(name, []).append("#%d@%s" % (n, ts[11:19]))
    print("agent %s bash_calls %d" % (aid, n))
    for name, _ in PATS:
        if name in hits:
            print("  %-16s %3d %s" % (name, len(hits[name]), " ".join(hits[name][:30])))
