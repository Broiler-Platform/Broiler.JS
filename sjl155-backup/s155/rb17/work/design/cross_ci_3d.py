# RB-17 (SJL-15.5 B-1 redo), designer, paper only: for ruling (lxxiii)(7) ("every 3x paper check rescans all four"),
# per population, the inputs holding an approximate CI-11..CI-14 shape (classes CI11, CI12, CI13A, CI13, CI14 of
# scan3c-design.js revision 3) crossed with (a) 3d's reach under Q-155-102 option 2 (ASV: R-3c-1's correction; under
# option 1 3d's reach is empty by construction, design-3d 3 and 5.4) and (b) the classes where the model's
# Scope.Declarations differ from the bridge's list before the projection (the RB-17 tests reader's scan3d.js classes
# VDUP, VFN, FDUP, MIMP, MEXD, PSV, PEV, STBV, and the scope-kind classes BFN, IFFN, SWFN, FORL, FORIO, FORLC, CATP,
# CATD), where the projection does work and a review should look. Decides nothing.
# Run: python3 -I -B cross_ci_3d.py <label>=<ci-hits.tsv>[,<class-hits.tsv>] ...
import collections
import sys

CI = {'CI11', 'CI12', 'CI13A', 'CI13', 'CI14'}
REACH2 = {'ASV'}
PROJ = {'VDUP', 'VFN', 'FDUP', 'MIMP', 'MEXD', 'PSV', 'PEV', 'STBV', 'BFN', 'IFFN', 'SWFN', 'FORL', 'FORIO', 'FORLC', 'CATP',
        'CATD'}


def read(path, by):
    for line in open(path, encoding='utf-8'):
        if line.startswith('input\t') or '\t' not in line:
            continue
        parts = line.rstrip('\n').split('\t')
        by[parts[0]].add(parts[1].replace('eval:', ''))


for arg in sys.argv[1:]:
    label, files = arg.split('=', 1)
    by = collections.defaultdict(set)
    for path in files.split(','):
        read(path, by)
    ci_inputs = sorted(n for n, c in by.items() if c & CI)
    counts = collections.Counter(c for n in ci_inputs for c in by[n] & CI)
    reach2 = sorted(n for n, c in by.items() if c & REACH2)
    both2 = [n for n in ci_inputs if by[n] & REACH2]
    proj = [n for n in ci_inputs if by[n] & PROJ]
    print(label, 'ci-inputs', len(ci_inputs), dict(sorted(counts.items())), 'asv-inputs', len(reach2),
          'ci-and-asv', len(both2), 'ci-and-projection-class', len(proj))
    for n in both2:
        print('  CI+ASV', n, sorted(by[n]))
    for n in proj:
        print('  CI+PROJ', n, sorted(by[n] & (CI | PROJ)))
