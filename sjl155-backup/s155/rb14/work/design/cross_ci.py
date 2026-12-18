# RB-14 (SJL-15.5 B-1 redo), designer, paper only: for (lxxiii)(7), the inputs that hold a CI-11..CI-14 shape (approximate
# classes CI11, CI12, CI13A, CI13, CI14 of scan3c-design.js) and also a class on which 3c's change is not the identity
# (FPEV, FPEVF, APEV, MOV; the readers' PDIR/PDIRS/NSXA are 0 on every gated input, scan3c.js). Decides nothing.
# Run: python3 -I -B cross_ci.py <hits.tsv>...
import collections
import sys

ACTIVE = {'FPEV', 'FPEVF', 'APEV', 'APEVR', 'MOV', 'MOVN', 'MOVO'}
CI = {'CI11', 'CI12', 'CI13A', 'CI13', 'CI14'}
for path in sys.argv[1:]:
    by = collections.defaultdict(set)
    for line in open(path, encoding='utf-8'):
        if line.startswith('input\t') or '\t' not in line:
            continue
        name, cls = line.rstrip('\n').split('\t', 1)
        by[name].add(cls.replace('eval:', ''))
    ci_inputs = {n for n, c in by.items() if c & CI}
    both = sorted(n for n in ci_inputs if by[n] & ACTIVE)
    counts = collections.Counter(c for n in ci_inputs for c in by[n] & CI)
    print(path, 'ci-inputs', len(ci_inputs), dict(sorted(counts.items())), 'with-3c-active', len(both))
    for n in both:
        print('  BOTH', n, sorted(by[n]))
