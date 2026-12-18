import json, re, sys, os

# usage: python3 -I -B scan_tx.py <transcript dir> <agent id>...
# prints, per agent, each Bash command (index, first 600 chars) that matches a hygiene pattern, and each
# Write/Edit/NotebookEdit path, so the records reviewer can read them.
PATS = [
    ("procsub", re.compile(r"<\(|>\(")),
    ("devnull", re.compile(r"/dev/null|/dev/stdout|/dev/stdin|/proc/self/fd|/dev/shm")),
    ("echo_filler", re.compile(r";\s*echo\b|&&\s*echo\b")),
    ("true_filler", re.compile(r";\s*true\b|\|\|\s*true\b")),
    ("cat_filler", re.compile(r"\|\s*cat\b(?!\s+-)")),
    ("head0", re.compile(r"head\s+-0|head\s+-n\s*0\b")),
    ("2>&1", re.compile(r"2>&1")),
    ("sed_i", re.compile(r"sed\s+(-[a-zA-Z]*i|--in-place)")),
    ("pkill", re.compile(r"\bpkill\b|\bkillall\b")),
    ("fetch", re.compile(r"git\s+(fetch|pull|push|clone)\b|\bcurl\b|\bwget\b")),
    ("env_dump", re.compile(r"(^|[;&|]\s*)(env|printenv|set)\s*($|[|;&])|\bexport\s+-p\b|declare\s+-p")),
    ("secretname", re.compile(r"\$\{?[A-Z_]*(TOKEN|SECRET|KEY|PASSWORD|EMAIL|CREDENTIAL|AUTH)[A-Z_]*")),
    ("dotnet_build", re.compile(r"\bdotnet\b|run\.sh|launch-v13|run-step-v13|commit-candidate-v13|mk-tree-v13")),
    ("config_read", re.compile(r"config-v13\.sh")),
    ("glob_v13scripts", re.compile(r"v13/scripts/\*|v13/scripts\s*$|ls[^|;&]*v13/scripts\b|ls[^|;&]*/v13\b")),
    ("git_nolock", re.compile(r"\bgit\b")),
    ("tmpfile", re.compile(r"\.(tmp|new|x)\b")),
    ("dotfile_write", re.compile(r">\s*\S*/\.[A-Za-z0-9_]")),
    ("bg", re.compile(r"\bnohup\b|&\s*$|while\s+true|sleep\s+\d")),
    ("redirect", re.compile(r"(?<![0-9&<])>{1,2}\s*([^\s|;&)]+)")),
    ("mkdir_p", re.compile(r"mkdir\s+-p")),
    ("python_noI", re.compile(r"\bpython3?\b(?![^|;&]*-I)")),
    ("cd_outside", re.compile(r"\bcd\s+(?!/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2)(\S+)")),
]
OK_REDIR_PREFIX = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/"

def cmds(path):
    with open(path, encoding="utf-8") as fh:
        for ln in fh:
            try:
                o = json.loads(ln)
            except Exception:
                continue
            msg = o.get("message") or {}
            c = msg.get("content")
            if not isinstance(c, list):
                continue
            for part in c:
                if isinstance(part, dict) and part.get("type") == "tool_use":
                    yield o.get("timestamp", ""), part.get("name"), part.get("input") or {}

def main():
    d = sys.argv[1]
    for aid in sys.argv[2:]:
        p = os.path.join(d, aid + ".jsonl")
        print("=== " + aid)
        n = 0
        for ts, name, inp in cmds(p):
            n += 1
            if name in ("Write", "Edit", "NotebookEdit"):
                print("  #%d %s %s %s" % (n, ts, name, inp.get("file_path") or inp.get("notebook_path")))
                continue
            if name != "Bash":
                continue
            c = inp.get("command", "")
            hits = []
            for tag, rx in PATS:
                if tag == "git_nolock":
                    if rx.search(c) and re.search(r"\bgit\s+(status|rev-parse|show|grep|diff|log|ls-tree|cat-file|ls-files|branch|ls-remote|for-each-ref|-C)", c) and "GIT_OPTIONAL_LOCKS=0" not in c:
                        hits.append(tag)
                    continue
                if tag == "redirect":
                    for m in rx.finditer(c):
                        tgt = m.group(1)
                        if tgt.startswith("&"):
                            continue
                        if not tgt.startswith(OK_REDIR_PREFIX) and not tgt.startswith('"' + OK_REDIR_PREFIX):
                            hits.append("redirect:" + tgt[:80])
                    continue
                if rx.search(c):
                    hits.append(tag)
            if hits:
                print("  #%d %s [%s] %s" % (n, ts, ",".join(hits), c[:700].replace("\n", " \\n ")))
        print("  total tool uses %d" % n)

main()
