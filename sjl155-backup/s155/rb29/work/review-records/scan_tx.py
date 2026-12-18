import json, re, sys, os

# Scan workflow subagent transcripts (jsonl) for Bash commands that break the stage's hygiene rules.
# Usage: python3 -I -B scan_tx.py <dir> [agent-id ...]

d = sys.argv[1]
only = set(sys.argv[2:])

checks = [
    ("procsub", re.compile(r"[<>]\(")),
    ("devnull", re.compile(r"/dev/(null|stdout|stdin|stderr)|/proc/self/fd")),
    ("filler-echo", re.compile(r"(;|&&|\|\|)\s*echo\b")),
    ("echo-sep", re.compile(r"echo\s+['\"]?==")),
    ("status", re.compile(r"\$\?|PIPESTATUS")),
    ("true", re.compile(r";\s*true\b|\|\|\s*true\b")),
    ("pipe-cat", re.compile(r"\|\s*cat\b")),
    ("head0", re.compile(r"head\s+-0|head\s+-n\s*0\b")),
    ("sed-i", re.compile(r"\bsed\s+(-[a-zA-Z]*i|--in-place)")),
    ("kill", re.compile(r"\b(pkill|killall)\b")),
    ("ps", re.compile(r"(^|[;&|]\s*)ps\s")),
    ("envdump", re.compile(r"(^|[;&|]\s*)(env|printenv|set|export -p|declare -p)\s*($|[;&|])")),
    ("fetch", re.compile(r"\bgit\b[^\n]*\b(fetch|pull|push)\b|\bcurl\b|\bwget\b")),
    ("tmpext", re.compile(r"\.(tmp|new|x)\b")),
    ("revparse-signal", re.compile(r"&&\s*git[^\n]*rev-parse")),
]

def cmd_findings(c):
    out = []
    for name, rx in checks:
        if rx.search(c):
            out.append(name)
    # 2>&1 outside a real pipe, or inside $(...)
    for m in re.finditer(r"2>&1", c):
        rest = c[m.end():]
        before = c[:m.start()]
        if before.count("$(") > before.count(")") - before.count("$(") * 0 and "$(" in before:
            # crude: inside a command substitution if an unclosed $( precedes
            depth = 0
            i = 0
            while i < len(before):
                if before[i:i+2] == "$(":
                    depth += 1; i += 2; continue
                if before[i] == ")" and depth > 0:
                    depth -= 1
                i += 1
            if depth > 0:
                out.append("2>&1-in-subst"); continue
        if not re.match(r"\s*\|", rest):
            out.append("2>&1-no-pipe")
    # cd inside a compound command
    if re.search(r"(^|[;&|(]\s*)cd\s", c):
        stripped = c.strip()
        if re.search(r"&&|;|\|\||\|", stripped) or "\n" in stripped:
            out.append("cd-compound")
    # git without GIT_OPTIONAL_LOCKS=0 (per git invocation)
    for m in re.finditer(r"(^|[;&|(`\s])git\s+(-C\s+\S+\s+)?(show|grep|diff|log|status|rev-parse|ls-files|ls-tree|cat-file|rev-list|branch|ls-remote|for-each-ref|config|worktree|blame|merge-base|describe|name-rev|bundle|tag|reflog)", c):
        prefix = c[:m.start()+1]
        line_start = prefix.rfind("\n") + 1
        seg = c[line_start:m.end()]
        if "GIT_OPTIONAL_LOCKS=0" not in c[:m.end()]:
            out.append("git-no-gol")
            break
    # python without -I -B
    for m in re.finditer(r"\bpython3?\b([^\n|;&]*)", c):
        args = m.group(1)
        if "-I" not in args or "-B" not in args:
            out.append("python-flags")
            break
    if re.search(r"\bpython3?\b", c) and "env -C" not in c:
        out.append("python-no-envC")
    # redirects: targets outside sjl-rest2
    for m in re.finditer(r"(?<![0-9&<])>>?\s*([^\s;&|)]+)", c):
        t = m.group(1).strip("'\"")
        if t.startswith("&"):
            continue
        if t.startswith("/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/"):
            base = os.path.basename(t)
            if base.startswith("."):
                out.append("redir-dotfile:" + t)
            continue
        out.append("redir-outside:" + t[:120])
    # typed times in a write (a literal 2026-.. stamp echoed or printf'd into a file)
    if re.search(r"(echo|printf)[^\n]*20\d\d-\d\d-\d\dT\d\d:\d\d:\d\dZ[^\n]*>>?", c) and "date -u" not in c:
        out.append("typed-time")
    return out

def iter_bash(path):
    with open(path, encoding="utf-8") as fh:
        for ln, line in enumerate(fh, 1):
            try:
                ev = json.loads(line)
            except Exception:
                continue
            msg = ev.get("message") or {}
            content = msg.get("content")
            if not isinstance(content, list):
                continue
            for part in content:
                if isinstance(part, dict) and part.get("type") == "tool_use":
                    name = part.get("name")
                    inp = part.get("input") or {}
                    if name == "Bash":
                        yield ln, "Bash", inp.get("command", "")
                    elif name in ("Write", "Edit"):
                        yield ln, name, "FILE:" + str(inp.get("file_path", ""))

for fn in sorted(os.listdir(d)):
    if not fn.endswith(".jsonl") or not fn.startswith("agent-"):
        continue
    aid = fn[len("agent-"):-len(".jsonl")]
    if only and aid not in only:
        continue
    n = 0
    for ln, kind, c in iter_bash(os.path.join(d, fn)):
        n += 1
        if kind != "Bash":
            p = c[5:]
            ok = p.startswith("/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb29") or p.startswith("/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-29")
            print(f"{aid}\tL{ln}\t{kind}\t{'ok' if ok else 'WRITE-OUTSIDE'}\t{p}")
            continue
        f = cmd_findings(c)
        if f:
            short = c.replace("\n", " \\n ")[:400]
            print(f"{aid}\tL{ln}\t{','.join(f)}\t{short}")
    print(f"{aid}\tTOTAL tool calls scanned {n}")
