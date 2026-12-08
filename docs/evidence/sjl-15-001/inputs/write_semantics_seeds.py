#!/usr/bin/env python3
"""DRAFT (SJL-15.5 A-0, item 9; reading PR-155-14). Not committed; decides nothing.

Write bundle sjl-15-001's part H second seed list, inputs/semantics-seeds.txt, and its seed files,
inputs/seeds/semantics/*.js: "the semantics vectors' scripts as seeds of their own, with the same count and bound"
(decision-rule.md, part H's population), read by bundle sjl-14-001's part J session as corrected at 53afd382, unchanged,
run as a second --seeds session:

  dotnet run --project docs/evidence/sjl-14-001/tools/fuzz -c Release -- \
      --seeds docs/evidence/sjl-15-001/inputs/semantics-seeds.txt --test262 <suite> --out <a new folder>

Usage, from the repository root (or --root <dir> for a scratch copy):
  python3 -I docs/evidence/sjl-15-001/inputs/write_semantics_seeds.py write [--root <dir>]
  python3 -I docs/evidence/sjl-15-001/inputs/write_semantics_seeds.py check [--root <dir>]

The list is in sjl-14-001's seed-list format (its inputs/README.md and write_inputs.py), which the session reads:
  - '#% format', '#% corpus' (copied from sjl-14-001's list: the session checks the parse-corpus manifest against it
    before any seed runs, Program.cs's VerifyManifest), '#% time-bound-per-compile-ms' and '#% mutants-per-line' from
    sjl-14-001's list ("the same count and bound"); '#% semantics-vectors' names the vectors' folder, the corpus
    revision and the SHA-256 of the concatenated .vectors files read (the session ignores a header key it does not know,
    Program.cs's SeedHeader.Read);
  - one line per vector, in id order: seed = seeds/semantics/<id's segments after 'semantics/', joined by '-'>.js (a
    path from the list's folder, as Program.cs's Load resolves it), goal = script (no semantics vector reaches the Module
    goal, correspondence-broiler-js.md row MR1), source = the seed file's SHA-256, mutants = the list's count, selection
    = 'vector:' + the vector's id.
A seed file holds the vector's `script` line's text, byte for byte, without a line feed (SCHEMA.md: "One line of
JavaScript source, evaluated as a Script"). `check` rebuilds the list and every seed file in memory and compares them
byte for byte, and reports a seed file on disk that the list does not name. No clock, locale, hash order or
file-system order reaches the output (vectors files and seeds are sorted).
"""
import hashlib, os, sys

REVISION = 45   # the corpus revision read: the one the base commit is expected to hold (reading PR-155-14)


def paths(root):
    here = os.path.join(root, 'docs', 'evidence', 'sjl-15-001', 'inputs')
    return {
        'vectors': os.path.join(root, 'conformance', 'vectors', 'semantics'),
        'first': os.path.join(root, 'docs', 'evidence', 'sjl-14-001', 'inputs', 'fuzz-seeds.txt'),
        'here': here,
        'out': os.path.join(here, 'semantics-seeds.txt'),
        'seeds': os.path.join(here, 'seeds', 'semantics'),
    }


def header_of(first):
    keep = {}
    for line in open(first, encoding='utf-8').read().split('\n'):
        if line.startswith('#% '):
            key = line[3:].split('\t', 1)[0]
            keep[key] = line
    for key in ('format', 'corpus', 'time-bound-per-compile-ms', 'mutants-per-line'):
        assert key in keep, 'sjl-14-001 seed list lacks #% ' + key
    mutants = int(keep['mutants-per-line'].split('\t')[1])
    return keep, mutants


def vectors(folder):
    names = sorted(n for n in os.listdir(folder) if n.endswith('.vectors'))
    digest = hashlib.sha256()
    found = []
    for name in names:
        data = open(os.path.join(folder, name), 'rb').read()
        digest.update(data)
        rec = {}
        for line in data.decode('utf-8').split('\n') + ['']:
            if line == '':
                if 'id' in rec:
                    assert rec.get('area') == 'semantics', rec['id']
                    assert 'script' in rec, rec['id'] + ' has no script line'
                    found.append((rec['id'], rec['script']))
                rec = {}
                continue
            if line.startswith('#') or ': ' not in line:
                continue
            key, value = line.split(': ', 1)
            rec[key] = value
    found.sort()
    ids = [i for i, _ in found]
    assert len(ids) == len(set(ids)), 'duplicate vector id'
    return found, digest.hexdigest()


def seed_name(vid):
    parts = vid.split('/')
    assert parts[0] == 'semantics' and all(parts), vid
    return '-'.join(parts[1:]) + '.js'


def build(root):
    p = paths(root)
    keep, mutants = header_of(p['first'])
    found, vdigest = vectors(p['vectors'])
    first_sha = hashlib.sha256(open(p['first'], 'rb').read()).hexdigest()
    lines = [
        '# Bundle sjl-15-001 (Broiler.JS), rule part H: the semantics vectors\' scripts as seeds of their own, with the',
        '# same count and bound as bundle sjl-14-001\'s seed list (reading PR-155-14). Written by inputs/write_semantics_seeds.py;',
        '# never edited by hand. Read by bundle sjl-14-001\'s part J session, unchanged, as a second --seeds session.',
        keep['format'],
        keep['corpus'],
        '#% first-seeds\tdocs/evidence/sjl-14-001/inputs/fuzz-seeds.txt\t' + first_sha,
        '#%% semantics-vectors\tconformance/vectors/semantics\trevision %d\t%s' % (REVISION, vdigest),
        keep['time-bound-per-compile-ms'],
        keep['mutants-per-line'],
        'seed\tgoal\tsource\tmutants\tselection',
    ]
    files = {}
    for vid, script in found:
        name = seed_name(vid)
        data = script.encode('utf-8')
        assert name not in files, name
        files[name] = data
        lines.append('\t'.join(['seeds/semantics/' + name, 'script', hashlib.sha256(data).hexdigest(), str(mutants),
                                'vector:' + vid]))
    return ''.join(l + '\n' for l in lines), files, p


def main():
    args = sys.argv[1:]
    root = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..', '..', '..'))
    if '--root' in args:
        i = args.index('--root')
        root = os.path.abspath(args[i + 1])
        del args[i:i + 2]
    if len(args) != 1 or args[0] not in ('write', 'check'):
        sys.exit(__doc__)
    text, files, p = build(root)
    if args[0] == 'write':
        os.makedirs(p['seeds'], exist_ok=True)
        for name, data in sorted(files.items()):
            with open(os.path.join(p['seeds'], name), 'wb') as fh:
                fh.write(data)
        with open(p['out'], 'w', encoding='utf-8', newline='\n') as fh:
            fh.write(text)
        print('wrote inputs/semantics-seeds.txt and %d seed files' % len(files))
        return
    bad = []
    try:
        if open(p['out'], encoding='utf-8', newline='').read() != text:
            bad.append('inputs/semantics-seeds.txt')
    except FileNotFoundError:
        bad.append('inputs/semantics-seeds.txt (missing)')
    for name, data in sorted(files.items()):
        try:
            if open(os.path.join(p['seeds'], name), 'rb').read() != data:
                bad.append(name)
        except FileNotFoundError:
            bad.append(name + ' (missing)')
    if os.path.isdir(p['seeds']):
        for name in sorted(os.listdir(p['seeds'])):
            if name not in files:
                bad.append(name + ' (not in the list)')
    for b in bad:
        print('DIFFERENT ' + b)
    print('same' if not bad else 'DIFFERENT: %d' % len(bad))
    sys.exit(0 if not bad else 1)


if __name__ == '__main__':
    main()
