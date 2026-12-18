# RB-32 review:records: scan this run's subagent transcripts for banned command forms and out-of-bounds writes.
# Args: transcript paths (agent-<id>.jsonl). Prints one line per hit: agent, kind, rule, excerpt.
import json
import re
import sys

RB32 = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/rb32/"
LOG = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/s155/b1/notes/RB-32-actions.log"

RULES = [
    ("status-echo", re.compile(r"(;|&&|\|\|)\s*echo\b")),
    ("status-printf", re.compile(r"&&\s*printf\s+['\"][A-Za-z =:-]*['\"]?")),
    ("echo-sep", re.compile(r"echo\s+['\"]?==")),
    ("rc-print", re.compile(r"echo\s+['\"]?rc=|\$\?|PIPESTATUS")),
    ("true-filler", re.compile(r";\s*true\b|\|\|\s*true\b")),
    ("pipe-cat", re.compile(r"\|\s*cat\s*($|[;&|)])")),
    ("devnull", re.compile(r"/dev/null|/dev/stdout|/dev/stdin|/proc/self/fd")),
    ("procsubst", re.compile(r"[<>]\(")),
    ("sed-i", re.compile(r"\bsed\s+(-[a-zA-Z]*i|--in-place)")),
    ("kill", re.compile(r"\b(pkill|killall)\b")),
    ("ps", re.compile(r"(^|[;&|]\s*)ps\s")),
    ("env-dump", re.compile(r"(^|[;&|]\s*)(env|printenv|export -p|set)\s*($|[|;&])")),
    ("fetch", re.compile(r"\bgit\b[^;&|]*\b(fetch|gc|prune)\b")),
    ("tmpfile", re.compile(r"\.(tmp|new|x)\b")),
    ("devshm", re.compile(r"/dev/shm")),
    ("find-root", re.compile(r"\bfind\s+\S*(sjl-rest2|s155)/?(\s|$)")),
    ("build", re.compile(r"\b(dotnet|run\.sh|run-step|mk-tree)\b")),
    ("bg-loop", re.compile(r"\bwhile\b.*\bsleep\b|\bnohup\b")),
    ("redirect-2to1-in-subst", re.compile(r"\$\([^)]*2>&1")),
]


def cmd_checks(cmd):
    hits = []
    for name, rx in RULES:
        if rx.search(cmd):
            hits.append(name)
    if "2>&1" in cmd and not re.search(r"2>&1\s*\|", cmd):
        hits.append("2to1-not-into-pipe")
    if re.search(r"(^|[;&|]\s*|\n)\s*cd\s", cmd) and re.search(r"&&|;|\|", cmd):
        hits.append("cd-compound")
    if re.search(r"\bgit\b", cmd) and "GIT_OPTIONAL_LOCKS=0" not in cmd:
        hits.append("git-no-optional-locks")
    if re.search(r"\bpython3\b", cmd):
        if not re.search(r"python3\s+-I\s+-B", cmd):
            hits.append("python-no-IB")
        if "B1_LIST_SHA256" not in cmd:
            hits.append("python-no-list-export")
    if re.search(r"\bnode\b\s", cmd) and "rb32/work" not in cmd:
        hits.append("node-outside-work?")
    for m in re.finditer(r"(?<![0-9&])>>?\s*([^\s;&|]+)", cmd):
        target = m.group(1)
        if target.startswith("&"):
            continue
        if not target.startswith("/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/") and not target.startswith("$"):
            hits.append("redirect-outside:" + target[:60])
        elif target.startswith("/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/") and not (
            target.startswith(RB32) or target == LOG
        ):
            hits.append("redirect-not-rb32:" + target[:90])
    return hits


def main():
    for path in sys.argv[1:]:
        agent = path.rsplit("agent-", 1)[-1][:8]
        with open(path, encoding="utf-8") as fh:
            for line in fh:
                try:
                    rec = json.loads(line)
                except ValueError:
                    continue
                msg = rec.get("message") or {}
                if msg.get("role") != "assistant":
                    continue
                content = msg.get("content")
                if not isinstance(content, list):
                    continue
                for part in content:
                    if part.get("type") != "tool_use":
                        continue
                    name = part.get("name")
                    inp = part.get("input") or {}
                    if name == "Bash":
                        cmd = inp.get("command", "")
                        for h in cmd_checks(cmd):
                            print(agent, "Bash", h, "|", cmd.replace("\n", " \\n ")[:230])
                    elif name in ("Write", "Edit", "NotebookEdit"):
                        fp = inp.get("file_path", "")
                        if not (fp.startswith(RB32) or fp == LOG):
                            print(agent, name, "write-outside", "|", fp)
                        body = inp.get("content", "") + inp.get("new_string", "")
                        if re.search(r"claude-<model<model>model>|@[A-Za-z0-9.-]+\.(com|org|net|ai)", body):
                            print(agent, name, "model-id-or-email", "|", fp)
                    elif name == "Read":
                        fp = inp.get("file_path", "")
                        if "tool-results" in fp:
                            print(agent, "Read", "tool-results-copy", "|", fp)
                    elif name not in ("Grep", "Glob", "StructuredOutput", "ToolSearch"):
                        print(agent, name, "other-tool", "|", json.dumps(inp)[:200])


main()
