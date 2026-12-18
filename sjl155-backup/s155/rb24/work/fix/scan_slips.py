import json, re, sys

# scan_slips.py <transcript dir> <agent id>...: for each agent, each Bash call (index, timestamp, is_error) that holds a
# form the RB-24 brief bans or the records lens named; prints the class list and the first 260 characters of the call.
# Read only; stdout only.
PATS = [
    ("procsub", re.compile(r"<\(|>\(")),
    ("devnull", re.compile(r"/dev/null|/dev/stdout|/dev/stdin|/proc/self/fd|/dev/shm")),
    ("echo_sep", re.compile(r"(;|&&)\s*echo\b")),
    ("echo_bare", re.compile(r"(;|&&)\s*echo\s*(;|&&|$)")),
    ("true_filler", re.compile(r";\s*true\b")),
    ("cat_pipe", re.compile(r"\|\s*cat\b")),
    ("head0", re.compile(r"head\s+-0|head\s+-n\s*0\b")),
    ("2>&1_in_subst", re.compile(r"\$\([^)]*2>&1")),
    ("2>&1_after_file", re.compile(r">\s*[^\s|&;]+\s+2>&1")),
    ("sed_i", re.compile(r"sed\s+(-[a-zA-Z]*i\b|--in-place)")),
    ("ls_v13", re.compile(r"\bls\b[^|;&]*(/v13/scripts|/v13)(\s|$|;|\|)")),
    ("mkdir_p", re.compile(r"mkdir\s+-p")),
    ("tar_stdout", re.compile(r"tar\s+-[a-zA-Z]*O")),
    ("git_other", re.compile(r"\bgit\s+(?:-C\s+\S+\s+)?(diff|ls-tree|cat-file|ls-files|log)\b")),
    ("config_read", re.compile(r"config-v13\.sh")),
    ("dotfile", re.compile(r">\s*\S*/\.[A-Za-z0-9_]")),
]

def main():
    d = sys.argv[1]
    for agent in sys.argv[2:]:
        print("=== %s" % agent)
        n = 0
        uses = {}
        errs = {}
        for line in open("%s/agent-%s.jsonl" % (d, agent), encoding="utf-8"):
            try:
                o = json.loads(line)
            except Exception:
                continue
            m = o.get("message") or {}
            c = m.get("content")
            if not isinstance(c, list):
                continue
            for part in c:
                if not isinstance(part, dict):
                    continue
                if part.get("type") == "tool_use" and part.get("name") == "Bash":
                    n += 1
                    uses[part.get("id")] = (n, o.get("timestamp", ""), (part.get("input") or {}).get("command", ""))
                if part.get("type") == "tool_result":
                    errs[part.get("tool_use_id")] = bool(part.get("is_error"))
        for tid, (i, ts, cmd) in sorted(uses.items(), key=lambda kv: kv[1][0]):
            hits = [name for name, rx in PATS if rx.search(cmd)]
            if not hits:
                continue
            print("  #%d %s err=%s [%s] %s" % (i, ts[:19] + "Z", errs.get(tid), ",".join(hits),
                                              cmd.replace("\n", " \\n ")[:260]))

main()
