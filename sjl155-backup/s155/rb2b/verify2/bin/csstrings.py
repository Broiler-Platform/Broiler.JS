# Extract C# string literals (regular, verbatim, raw) holding eval/arguments from test files at 783e5759 (git show).
import subprocess, sys, os, re, hashlib
out = sys.argv[1]; files = open(sys.argv[2]).read().split()
n = 0; idx = []
for f in files:
    src = subprocess.run(['git', '-C', '/home/user/broiler.js', 'show', '783e5759:' + f], capture_output=True, text=True).stdout
    i = 0; L = len(src)
    while i < L:
        c = src[i]
        if src.startswith('//', i):
            j = src.find('\n', i); i = L if j < 0 else j; continue
        if src.startswith('/*', i):
            j = src.find('*/', i + 2); i = L if j < 0 else j + 2; continue
        if c == "'":
            m = re.match(r"'(\\.|[^'\\])*'", src[i:]); i += m.end() if m else 1; continue
        raw = None
        m = re.match(r'\$*("{3,})', src[i:])
        if m and (i == 0 or src[i-1] != '@'):
            q = m.group(1); start = i + m.end(); end = src.find(q, start)
            if end < 0: break
            s = src[start:end]; i = end + len(q)
            lines = s.split('\n')
            if len(lines) > 1:
                ind = re.match(r'[ \t]*', lines[-1]).group(0)
                body = lines[1:-1]
                s = '\n'.join(l[len(ind):] if l.startswith(ind) else l for l in body)
            raw = s
        elif src.startswith('@"', i) or src.startswith('$@"', i) or src.startswith('@$"', i):
            start = src.index('"', i) + 1; j = start; buf = []
            while j < L:
                if src[j] == '"':
                    if j + 1 < L and src[j+1] == '"': buf.append('"'); j += 2; continue
                    break
                buf.append(src[j]); j += 1
            raw = ''.join(buf); i = j + 1
        elif c == '"':
            j = i + 1; buf = []
            esc = {'n': '\n', 't': '\t', 'r': '\r', '"': '"', '\\': '\\', "'": "'", '0': '\0'}
            while j < L and src[j] != '"':
                if src[j] == '\\' and j + 1 < L:
                    d = src[j+1]
                    if d == 'u': buf.append(chr(int(src[j+2:j+6], 16))); j += 6; continue
                    buf.append(esc.get(d, d)); j += 2; continue
                if src[j] == '\n': break
                buf.append(src[j]); j += 1
            raw = ''.join(buf); i = j + 1
        else:
            i += 1; continue
        if raw and re.search(r'\beval\b|\barguments\b', raw) and len(raw) > 8:
            n += 1
            name = '%05d.js' % n
            open(os.path.join(out, name), 'w').write(raw)
            idx.append(name + '\t' + f)
open(os.path.join(out, 'index.tsv'), 'w').write('\n'.join(idx) + '\n')
print(n)
