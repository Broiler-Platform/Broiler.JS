#!/usr/bin/env python3
"""DRAFT (SJL-15.5 A-0, item 9). Not committed; decides nothing. For bundle sjl-15-001's tools/, filed at B-0 before any
part C run, if the session's plan keeps it.

The generated message table of class M (bundle sjl-15-001's rule: "M, message - a refusal with the same exception type
at the same entry point whose message differs, each listed in a generated message table with both texts (decision
D46)"), across the cut-over: from part C's two reports of bundle sjl-12-001's parse-corpus tool, the base commit's and
the after commit's (format: docs/evidence/sjl-12-001/tools/parse-corpus/README.md, "The reports": header lines
`#% <key>\t<value>...`, a column line, rows `id variant entry outcome type message`, and the last line `#% end\t<rows>`),
it writes one row for every input, variant and entry point (P and K) refused at both commits with the same type and
another message, with both texts. Bundle sjl-14-001's `tools/side-by-side/compare.py --messages` wrote its table between
two entry points of one report; this one compares one entry point across two reports, as part C does.

It classifies nothing beyond that definition: whether a row is admitted as M is part C's reading, by the rule. It does
not decode the tool's field escapes: both texts are written as the reports hold them.

Usage:
  python3 -I message_table.py <base report[.gz]> <after report[.gz]> <out.tsv>
Exit 0 with the table written; 2 if a report is incomplete, its header's manifest digest differs, or its rows do not
pair one to one.
"""
import gzip, hashlib, sys

COLUMNS = ['id', 'variant', 'entry', 'outcome', 'type', 'message']


def read(path):
    opener = gzip.open if path.endswith('.gz') else open
    header, rows, end, columns = {}, {}, None, None
    with opener(path, 'rt', encoding='utf-8', newline='\n') as fh:
        for line in fh:
            line = line.rstrip('\n')
            if line.startswith('#% '):
                key, _, value = line[3:].partition('\t')
                if key == 'end':
                    end = int(value)
                else:
                    header[key] = value
                continue
            if columns is None:
                columns = line.split('\t')
                if columns != COLUMNS:
                    raise ValueError('%s: not a part C report (columns %r)' % (path, columns))
                continue
            f = line.split('\t')
            key = (f[0], f[1], f[2])
            if key in rows:
                raise ValueError('%s: row %r twice' % (path, key))
            rows[key] = (f[3], f[4], f[5])
    if end is None or end != len(rows):
        raise ValueError('%s: incomplete (end line %r, rows %d)' % (path, end, len(rows)))
    return header, rows


def manifest(header):
    # The header's `#% manifest-sha256` line (README: "The header names the mode, the manifest's SHA-256 and row count").
    return header.get('manifest-sha256')


def main(argv):
    if len(argv) != 4:
        sys.exit(__doc__)
    try:
        hb, base = read(argv[1])
        ha, after = read(argv[2])
    except ValueError as error:
        print(error)
        return 2
    if manifest(hb) != manifest(ha):
        print('the reports name different manifests: %r, %r' % (manifest(hb), manifest(ha)))
        return 2
    if set(base) != set(after):
        print('the reports do not pair: %d rows only at the base, %d only after'
              % (len(set(base) - set(after)), len(set(after) - set(base))))
        return 2
    out = []
    for key in sorted(base, key=lambda k: (k[0], k[1], k[2])):
        (ob, tb, mb), (oa, ta, ma) = base[key], after[key]
        if ob == 'refused' and oa == 'refused' and tb == ta and mb != ma:
            out.append('\t'.join(list(key) + [tb, mb, ma]))
    with open(argv[3], 'w', encoding='utf-8', newline='\n') as fh:
        fh.write('# The generated message table of class M (bundle sjl-15-001\'s rule, part C; decision D46): every input,\n')
        fh.write('# variant and entry point refused at the base commit and at the after commit with the same exception type\n')
        fh.write('# and another message, with both texts, as the reports hold them.\n')
        fh.write('# base report:  %s (SHA-256 %s)\n' % (argv[1], hashlib.sha256(open(argv[1], 'rb').read()).hexdigest()))
        fh.write('# after report: %s (SHA-256 %s)\n' % (argv[2], hashlib.sha256(open(argv[2], 'rb').read()).hexdigest()))
        fh.write('id\tvariant\tentry\ttype\tmessage-base\tmessage-after\n')
        for line in out:
            fh.write(line + '\n')
    print('%d\trefused/refused message-differs written to %s' % (len(out), argv[3]))
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv))
