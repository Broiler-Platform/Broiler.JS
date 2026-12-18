import json, sys, re, os
d = sys.argv[1]
agents = sys.argv[2:]
pats = [('procsub', re.compile(r'<\(|>\(')), ('devnull', re.compile(r'/dev/null')), ('2>&1', re.compile(r'2>&1')),
        ('devstd', re.compile(r'/dev/std|/proc/self/fd')), ('sed-i', re.compile(r'sed\s+(-[a-zA-Z]*i|--in-place)')),
        ('devshm', re.compile(r'/dev/shm')), ('kill', re.compile(r'\bpkill\b|\bkillall\b')),
        ('fetch', re.compile(r'git\s+(-C\s+\S+\s+)?fetch|\bcurl\b|\bwget\b')), ('envdump', re.compile(r'(^|[;&|]\s*)(printenv|env)\s*($|[|;&])|\bset\s*$|declare -p')),
        ('tmpnew', re.compile(r'\.(tmp|new)\b')), ('dotnet', re.compile(r'\bdotnet\b|run\.sh')),
        ('gitwrite', re.compile(r'git\s+(-C\s+\S+\s+)?(commit|checkout|switch|reset|merge|rebase|push|branch\s+-[fdDm]|update-ref|tag|stash|add|rm|apply|worktree)')),
        ('bg', re.compile(r'&\s*$|nohup|while true')), ('modelid', re.compile(r'claude-[a-z]+-\d<model<model>model>, re.I)),
        ('secretenv', re.compile(r'\$\{?[A-Z_]*(TOKEN|SECRET|KEY|PASSWORD|EMAIL|CREDENTIAL|AUTH)[A-Z_]*', re.I))]
for a in agents:
    p = os.path.join(d, 'agent-' + a + '.jsonl')
    n = 0
    for line in open(p, encoding='utf-8'):
        try: o = json.loads(line)
        except Exception: continue
        m = o.get('message') or {}
        c = m.get('content')
        if not isinstance(c, list): continue
        for b in c:
            if b.get('type') != 'tool_use': continue
            inp = b.get('input', {})
            name = b.get('name')
            if name == 'Bash':
                cmd = inp.get('command', ''); n += 1
                hits = [k for k, r in pats if r.search(cmd)]
                redir = re.findall(r'(?<![0-9&<])>{1,2}\s*([^\s|;&)]+)', cmd)
                bad = [x for x in redir if not x.startswith('/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2') and not x.startswith('"/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2') and not x.startswith('$') and not x.startswith('"$')]
                if bad: hits.append('redir:' + ','.join(bad[:5]))
                if hits:
                    print(a, o.get('timestamp', ''), hits, '::', cmd[:600].replace('\n', ' \\n '))
            elif name in ('Write', 'Edit', 'NotebookEdit'):
                fp = inp.get('file_path', '')
                if '/sjl-rest2/s155/rb14/' not in fp and 'RB-14-actions.log' not in fp:
                    print(a, o.get('timestamp', ''), 'WRITE-OUTSIDE', name, fp)
                else:
                    print(a, o.get('timestamp', ''), 'write', name, fp)
    print('#', a, 'bash calls', n)
