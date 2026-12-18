# RB-14 (SJL-15.5 B-1 redo), designer, paper only: writes rb14/allow-prev-3c.draft.tsv, commit 3c's allow file against 3b
# (answer 98a; v13 spec 2.2's five fields: step, key, previous answer, new answer, design reference), from the previous
# answers in b1/c3b-r/d/rows.tsv (rows a768671a) and the admitted rows of v13/scripts/admit-v13.tsv (fec84c53), which it
# checks are present as quoted. A draft, not a filed file: RB-15/RB-16 file it as b1/c3c/allow-prev.txt after the (xlv)
# key-form check against the candidate. Decides nothing. Revision 2 (RB-14 fixer, after review): the design reference
# reads 'design-3c.md 3.2, 9 (step d) and 10' (was '3.2 and 9.4'; design-3c.md has no section 9.4).
# Run: python3 -I -B gen_allow3c.py <s155-dir> <out.tsv>
import hashlib
import sys

s155, out = sys.argv[1], sys.argv[2]
rows_path = s155 + '/b1/c3b-r/d/rows.tsv'
admit_path = s155 + '/v13/scripts/admit-v13.tsv'
prev = {}
with open(rows_path, encoding='utf-8') as h:
    for i, line in enumerate(h, 1):
        parts = line.rstrip('\n').split('\t')
        if parts[0] in ('d|probe|V010-FF4', 'd|vec|semantics/scopes/ff4/0002'):
            prev[parts[0]] = (i, parts[1])
admit = {}
with open(admit_path, encoding='utf-8') as h:
    for i, line in enumerate(h, 1):
        parts = line.rstrip('\n').split('\t')
        if len(parts) > 1 and parts[1] in ('d|probe|V010-FF4', 'd|vec|semantics/scopes/ff4/0002'):
            admit[parts[1]] = (i, line.rstrip('\n'))
assert prev['d|probe|V010-FF4'][1] == '"2,2"', prev
assert prev['d|vec|semantics/scopes/ff4/0002'][1] == 'classified-divergence|value: str:"2,2"', prev
assert admit['d|probe|V010-FF4'][0] == 2258 and admit['d|vec|semantics/scopes/ff4/0002'][0] == 2148, admit
rows_sha = hashlib.sha256(open(rows_path, 'rb').read()).hexdigest()[:8]
admit_sha = hashlib.sha256(open(admit_path, 'rb').read()).hexdigest()[:8]
lines = [
    '# DRAFT [S], RB-14 2026-12-15: commit 3c\'s allow file against commit 3b (answer 98a; v13 spec 2.2): step, key, previous',
    '# answer, new answer, design reference. Not a filed allow file. Both rows are FF4\'s listed moves, admitted against the',
    '# reference (admit-v13.tsv ' + admit_sha + ' L2148, L2258: corr FF4 field 7 "C1 FF4 (C1T:20): V010 \\"2,2\\" -> \\"2,1\\""), and',
    '# predicted by design-3c.md 3.2, 9 (step d) and 10 under Q-155-99\'s recommended option 1; previous answers read from',
    '# b1/c3b-r/d/rows.tsv (' + rows_sha + '). The vector\'s new answer is inferred from 3a\'s ff5/0004 row form',
    '# (b1/c3a-r/allow-prev.txt row 2) and is confirmed by the gated stage\'s (xlv) key-form check against the candidate.',
    '# Under Q-155-99 options 2 or 3 (FF4\'s functions not at 3c) the file has NO row. Steps a, b, c and e: no row.',
    '# No draft snippet of rb14/snippets-3c has a row: they are no step input (Q-155-100).',
    '\t'.join(['d', 'd|probe|V010-FF4', '"2,2"', '"2,1"',
               'design-3c.md 3.2, 9 (step d) and 10 (FF4 + reading (t), V010 "2,2" -> "2,1"); previous b1/c3b-r/d/rows.tsv L'
               + str(prev['d|probe|V010-FF4'][0]) + '; admit-v13.tsv:' + str(admit['d|probe|V010-FF4'][0])]),
    '\t'.join(['d', 'd|vec|semantics/scopes/ff4/0002', 'classified-divergence|value: str:"2,2"',
               'match (divergence no longer holds)|value: str:"2,1"',
               'design-3c.md 3.2, 9 (step d) and 10 (FF4, part E); previous b1/c3b-r/d/rows.tsv L'
               + str(prev['d|vec|semantics/scopes/ff4/0002'][0]) + '; admit-v13.tsv:' + str(admit['d|vec|semantics/scopes/ff4/0002'][0])]),
]
with open(out, 'w', encoding='utf-8') as h:
    h.write('\n'.join(lines) + '\n')
print('rows', 2, 'prev', prev, 'admit lines', {k: v[0] for k, v in admit.items()})
