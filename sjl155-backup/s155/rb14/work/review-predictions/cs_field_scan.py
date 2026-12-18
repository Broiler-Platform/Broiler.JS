# RB-14 reviewer (lens predictions), paper only: find, in the C# sources of step b's and step c's test projects at R3
# (git show, read-only), JavaScript class bodies that hold an instance field whose initialiser is a function or an arrow,
# a class element computed key holding a function, or a static field holding one. Approximate: the C# text is scanned as
# is, string quotes and concatenations included; every hit is read by hand.
# Run: python3 -I -B cs_field_scan.py <worktree> <out.tsv>
import re, subprocess, sys

wt, out = sys.argv[1], sys.argv[2]
projects = ['Broiler.JS/Broiler.JavaScript.Compiler.Tests', 'Broiler.JS/Broiler.JavaScript.Parser.Tests',
            'Broiler.JS/Broiler.JavaScript.Integration.Tests', 'Broiler.JS/Broiler.JavaScript.Modules.Tests',
            'Broiler.JS/Broiler.JavaScript.Portable.Tests']
files = subprocess.run(['git', '-C', wt, 'ls-tree', '-r', '--name-only', 'HEAD', '--'] + projects, capture_output=True, text=True,
                       check=True).stdout.split()
fieldfn = re.compile(r'''(?<![\w.$])(static\s+)?(#?[A-Za-z_$][\w$]*)\s*=\s*(async\s+)?(function\b|\([^()]*\)\s*=>|[A-Za-z_$][\w$]*\s*=>)''')
classre = re.compile(r'\bclass\b(\s+[A-Za-z_$][\w$]*)?(\s+extends\s+[^{]{1,80})?\s*\{')
rows = []
for f in files:
    if not f.endswith('.cs'):
        continue
    text = subprocess.run(['git', '-C', wt, 'show', 'HEAD:' + f], capture_output=True, text=True, check=True).stdout
    for m in classre.finditer(text):
        # the class body: up to the matching brace, counting braces in the raw text (approximate), at most 1500 chars
        i, depth = m.end(), 1
        while i < len(text) and depth and i - m.end() < 1500:
            if text[i] == '{': depth += 1
            elif text[i] == '}': depth -= 1
            i += 1
        body = text[m.end():i - 1]
        hasctor = re.search(r'\bconstructor\s*\(', body) is not None
        # element-level text only: blank nested braces' contents
        flat, d = [], 0
        for ch in body:
            if ch == '{': d += 1; flat.append(' '); continue
            if ch == '}': d -= 1; flat.append(' '); continue
            flat.append(ch if d == 0 else ' ')
        flat = ''.join(flat)
        for g in fieldfn.finditer(flat):
            kind = 'static' if g.group(1) else ('instance-ctor' if hasctor else 'instance-noctor')
            line = text.count('\n', 0, m.start()) + 1
            rows.append((f, str(line), kind, re.sub(r'\s+', ' ', text[m.start():min(i, m.start() + 240)])))
        for g in re.finditer(r'\[[^\]]*(function\b|=>)[^\]]*\]', flat):
            line = text.count('\n', 0, m.start()) + 1
            rows.append((f, str(line), 'computed-key', re.sub(r'\s+', ' ', text[m.start():min(i, m.start() + 240)])))
with open(out, 'w', encoding='utf-8') as h:
    for r in rows:
        h.write('\t'.join(r) + '\n')
from collections import Counter
print(Counter(r[2] for r in rows), 'files scanned', sum(1 for f in files if f.endswith('.cs')))
