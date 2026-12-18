import json, re, sys, os

# List Bash commands that run node/python/find or touch v13 by glob, and tool results that report a missing path.
d = sys.argv[1]
only = set(sys.argv[2:])
rx_cmd = re.compile(r"\bnode\b|/node22/|\bpython3?\b|\bfind\b|v13/scripts/[^\s'\"]*\*|\bls\b[^\n;|&]*v13|\bmkdir\b|\btouch\b|\bcp\b|\bmv\b|\brm\b|\btee\b|\btar\b")
rx_err = re.compile(r"No such file or directory|cannot access|not found")

for fn in sorted(os.listdir(d)):
    if not (fn.startswith("agent-") and fn.endswith(".jsonl")):
        continue
    aid = fn[6:-6]
    if only and aid not in only:
        continue
    with open(os.path.join(d, fn), encoding="utf-8") as fh:
        for ln, line in enumerate(fh, 1):
            try:
                ev = json.loads(line)
            except Exception:
                continue
            content = (ev.get("message") or {}).get("content")
            if not isinstance(content, list):
                continue
            for part in content:
                if not isinstance(part, dict):
                    continue
                if part.get("type") == "tool_use" and part.get("name") == "Bash":
                    c = (part.get("input") or {}).get("command", "")
                    if rx_cmd.search(c):
                        print(f"{aid}\tL{ln}\tCMD\t{c.replace(chr(10), ' \\n ')[:500]}")
                elif part.get("type") == "tool_result":
                    rc = part.get("content")
                    txt = ""
                    if isinstance(rc, str):
                        txt = rc
                    elif isinstance(rc, list):
                        txt = " ".join(x.get("text", "") for x in rc if isinstance(x, dict))
                    m = rx_err.search(txt)
                    if m:
                        s = max(0, m.start() - 200)
                        print(f"{aid}\tL{ln}\tERR\t{txt[s:m.end()+100].replace(chr(10), ' | ')}")
