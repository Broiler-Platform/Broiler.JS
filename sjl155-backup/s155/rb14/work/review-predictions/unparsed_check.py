# RB-14 reviewer (lens predictions), paper only: for the records acorn refused (review_scan.js's UNPARSED ids), read each
# test262 file's front matter (negative phase) and grep every record's source for a parenthesised "use strict" string.
# Run: python3 -I -B unparsed_check.py <records.jsonl> <rs2-summary-ids.txt>
import json, re, sys
from collections import Counter

recs, ids_path = sys.argv[1], sys.argv[2]
unparsed = set(l.rstrip('\n') for l in open(ids_path, encoding='utf-8'))
paren = re.compile(r"""\(\s*(['"])use strict\1\s*\)""")
neg = Counter(); other = []
pd = Counter(); pdhits = []
for line in open(recs, encoding='utf-8'):
    r = json.loads(line)
    if paren.search(r['src']):
        pd[r['pop']] += 1
        pdhits.append((r['pop'], r['id'][:120]))
    key = r['pop'] + '\t' + r['id']
    if key in unparsed and r['pop'].startswith('e-'):
        m = re.search(r'negative:\s*\n\s*phase:\s*(\w+)', r['src'])
        if m:
            neg[(r['pop'], m.group(1))] += 1
        else:
            other.append((r['pop'], r['id']))
print('paren-use-strict by pop', dict(pd))
for h in pdhits[:20]:
    print('  ', h)
print('unparsed e files, negative by phase', dict(neg))
print('unparsed e files, not negative', len(other))
for o in other:
    print('  ', o)
