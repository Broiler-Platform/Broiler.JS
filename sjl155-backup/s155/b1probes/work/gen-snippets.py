#!/usr/bin/env python3
"""gen-snippets.py (python3 -I): the snippet set for commits 1 and 2 of the SJL-15.5 B-1 redo (answer 94a).

Copies work/snippets-src/*.js into snippets-1-2/, runs each under node v22 (work/oracle-b1.js, one process per snippet,
as run-step-v13.sh's run_snippets runs one shell process per snippet), and writes snippets-1-2/expected.tsv in
devcheck-v13.py's form: "<id> TAB <DECISIVE|EXPECT|DIAG> TAB <expected value> TAB <snippet name>". The kinds are set
below by row: DECISIVE for the rows a key fault of the two offset maps would break first, DIAG for the rows whose
answer at A-2's base no surviving record shows and that a design does not depend on, EXPECT for the rest. Every row is
predicted unchanged from the reference through commit 2 (no commit is designed to move a snippet: answer 94a). RB-1b's
fixer dropped the row fk-closure-in-default (FF4's shape, V010: Broiler.JS answers otherwise until commit 3 corrects it,
so it would fail the development checks and its snippet would move at step d of 3a or 3b).
Writes snippets-1-2/MANIFEST.sha256 (the .js files and expected.tsv) and work/snippet-node-outputs/.
"""
import hashlib, os, re, shutil, subprocess

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
SRC = os.path.join(HERE, "snippets-src")
DST = os.path.join(ROOT, "snippets-1-2")
OUTS = os.path.join(HERE, "snippet-node-outputs")

DECISIVE = {"key-plain", "key-paren", "key-paren-twice", "key-in-eval-code", "key-in-eval-code-paren",
            "key-template-source", "fk-declaration-simple", "fk-declaration-non-simple", "fk-object-method-simple",
            "fk-object-method-rest", "fk-class-method", "fk-arrow-non-simple", "ba-function", "ba-parameter-named-arguments"}
DIAG = {"key-optional-is-indirect", "key-in-heritage", "key-in-static-block", "fk-object-async-method",
        "fk-async-declaration", "fk-async-arrow", "fk-default-constructor-with-field"}


def main():
    os.makedirs(DST, exist_ok=True)
    os.makedirs(OUTS, exist_ok=True)
    rows, seen, names = [], set(), []
    for f in sorted(os.listdir(SRC)):
        if not f.endswith(".js"):
            continue
        name = f[:-3]
        assert re.match(r"^s12-[a-z0-9-]+$", name), name
        shutil.copyfile(os.path.join(SRC, f), os.path.join(DST, f))
        names.append(f)
        pr = subprocess.run(["node", os.path.join(HERE, "oracle-b1.js"), os.path.join(DST, f)], capture_output=True,
                            text=True, timeout=60, env={"PATH": os.environ.get("PATH", "/usr/bin:/bin"), "TZ": "UTC"})
        assert pr.returncode == 0, (f, pr.stdout, pr.stderr)
        with open(os.path.join(OUTS, name + ".out.txt"), "w", encoding="utf-8") as w:
            w.write(pr.stdout)
        for line in pr.stdout.split("\n"):
            m = re.match(r"(\S+) => (.*)$", line)
            if not m:
                assert line == "", (f, line)
                continue
            i, v = m.group(1), m.group(2)
            assert i not in seen, i
            seen.add(i)
            kind = "DECISIVE" if i in DECISIVE else "DIAG" if i in DIAG else "EXPECT"
            rows.append("\t".join([i, kind, v, name]))
    assert DECISIVE <= seen and DIAG <= seen
    with open(os.path.join(DST, "expected.tsv"), "w", encoding="utf-8") as w:
        w.write("# SJL-15.5 B-1 redo: expected rows of the snippets for commits 1 and 2 (answer 94a), written 2026-12-11 at\n"
                "# stage RB-1b before any run; values are node 22's (work/oracle-b1.js). Form: id, kind, expected value, snippet.\n"
                "# RB-1b's fixer dropped fk-closure-in-default (FF4's shape: Broiler.JS answers otherwise until commit 3).\n"
                + "\n".join(rows) + "\n")
    with open(os.path.join(DST, "MANIFEST.sha256"), "w", encoding="utf-8") as w:
        for f in sorted(names + ["expected.tsv"]):
            w.write("%s  %s\n" % (hashlib.sha256(open(os.path.join(DST, f), "rb").read()).hexdigest(), f))
    print("snippets: %d files, %d rows (%d DECISIVE, %d DIAG)" % (len(names), len(rows), len(DECISIVE), len(DIAG)))


if __name__ == "__main__":
    main()
