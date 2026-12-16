#!/usr/bin/env python3
"""mk-admit-v13.py --repo <Broiler.JS checkout> --commit <40-hex> --out <admit-v13.tsv>   (run with python3 -I)

Writes the hashed list as check-step-v13.py reads it (spec 2.1): one admission per line,
    <step kind> TAB <key glob> TAB <reference answer pattern> TAB <answer pattern> TAB <source>
from the filed, merged copies of SJL-15.5's predeclared list, its tables and its three addenda, read with `git show
<commit>:<path>` (no checkout is read or written), each first checked against the SHA-256 its dated file or hash log
names (docs/evidence/sjl-15-001/cutover/predeclared/hashes-log/a0-hashes.txt; predeclared/README.md). A file at any other
sum stops the script (rc 1, with the reason) and writes nothing.

Patterns: "*" (any), "exact:<text>", "glob:<fnmatch glob>", and three relations of the two answers: "=M" (same outcome
and type, another message: class M), "=MSG" (a probe refusal's message only, predeclared.md section 6), "=PASSABSENT"
(answer 41c's pass column, predeclared.md section 3.4). Keys carry the step kind first, as rows.tsv does.

What is translated, and how (each line's source column names the file and line):
  part-c-p-moves.tsv     a P|<id>|<variant> accepted -> refused, and b dump|<id>|<variant> accepted -> refused (3.1);
                         and a "partc-row" line naming the line's candidate rows (its first diagnostic must be one)
  predeclared.md 3.2/1   a P|*|<v> and K|*|<v> refused -> =M for v strict, sloppy, module (class M; listed by
                         classify_c.py at step b); no raw or json variant (3.5)
  predeclared.md 3.3     a K|*|<v> accepted -> refused, crashed -> refused for v strict, sloppy, module; the row is
                         checked at step b ("partc-row" K lines: accepted -> refused C1 by EE0021, EE0054, EE0138 or
                         EA0008, or T; crashed -> refused C1 by the nine "another error" rows)
  predeclared.md 3.5     "partc-row" lines *|*|raw and *|*|json: none (every raw and json variant unmoved)
  predeclared.md 3.4     b dump|* =PASSABSENT (41c; classify_c.py --rev-pass-absent reads the same)
  addendum 2026-12-04b   part-c-P rows: a P|<id>|<variant> accepted -> refused with the type and message the row
                         states, and b dump|<id>|<variant> accepted -> refused, and a "partc-row" line naming the row
                         (EE0162, item 2); probe-w1 rows: NOT READ (answer 89a), written as comment lines only
  addendum 2026-12-05    part-c-K rows: a K|<id>|<variant> refused -> accepted; and b unclassified|K|<id>|<variant>
                         (the dated rule file of 2026-12-08, answer 59a, admits the two at part C by row)
  addendum 2026-12-06    part-e-syntax rows: d vec|<id> classified-divergence -> match
  part-e.tsv             d vec|<id> classified-divergence -> match (5)
                         (both written in the form the vector report writes for that move: VEC_NOW below; v13 fix 7)
  probes.tsv             d probe|<id> * -> the specification's answer (6); "THROWS (template) SyntaxError" read as that
                         text, alone or followed by ": <message>"
  fix/probe-msgs.tsv     d probe|<id> THROWS... -> =MSG (6: message only, class M's form)
  125a's dated text      d snippet|<name> exact:<reference answer> -> exact:<answer at commit 3a>: the 29 rows of the
                         block "admit-125a" of $S/rb6a/design-3a-amendment-2026-12-14-125a.md, read from the session's
                         records (not git) at the SHA-256 DATED_125A pins, appended after every other line (v13 fix 8)
  129a's dated text      d snippet|<name> exact:<reference answer> -> exact:<answer at commit 3b>: the 4 rows of the
                         block "admit-129a" of $S/rb9c/design-3b-amendment-2026-12-15-129a.md, read as 125a's are, at
                         the SHA-256 DATED_129A pins, appended after 125a's rows (v13 fix 9)
  140a/141a's text       d snippet|<name> exact:<reference answer> -> exact:<node's answer, commit 3e's predicted>: the 6
                         rows of the block "admit-140a-141a" of $S/v13/docs/admit-3e-140a-141a-2026-12-16.md (key,
                         reference answer, new answer, toward, the answer 140a or 141a), read as 125a's are, at the
                         SHA-256 DATED_140A pins, appended after 129a's rows (v13 fix 12)
Nothing else is admitted: no test262 path (2: "none can be named now"), no step c or closure-suite test (4: every test
passes at both commits), no window-1 key (89a), no K row marked "no row" (7), no snippet but 125a's 29, 129a's 4 and 140a/141a's 6 (94a). Answer
93a's one step-c admission (commit 1 only, a SyntaxError) is a dated list of the redo, not a merged file:
check-step-v13.py reads it (--stepc-admit; spec 2.5 item 6), and it is not translated here.

"partc-row" lines (read by check-step-v13.py at step b against classify_c.py's differences.tsv.gz, never by the
admission matcher):  partc-row TAB <entry>|<id glob>|<variant glob> TAB <base>-><after> TAB <spec> TAB <source>, where
<spec> is "rows:<r>,<r>..." (any class, the first diagnostic's row one of them), "C1:<rows>;T:*" (class C1 by one of the
rows, or class T), or "none" (no move at all).
"""
import hashlib, os, re, subprocess, sys

BASE = "docs/evidence/sjl-15-001/cutover/predeclared/a0/"
FILES = {
    "list/predeclared.md": "0cde59d397a0ff77c2e0d1ab9fa742fce4d6bae82c1cc2595097d6210965740f",
    "list/predeclared-addendum-2026-12-04b.tsv": "d7e5d019030cf42613b16ee75b864fdb07dba94d849f8ed2d43253f05670fb8d",
    "list/predeclared-addendum-2026-12-05.tsv": "b5b5ea498f3a34b6cc12e08158a1abed70b6281dd62185f8c01edc76cc9f4857",
    "list/predeclared-addendum-2026-12-06.tsv": "8a46d0be98d3a9d9b4da22efa27d6c8355619b5638cff03a61553603a712a8eb",
    "list/part-c-p-moves.tsv": "e2aad698a276b6f31fb1a6831128b9d25d78ddd96bab6f7d126e901e8a185cf4",
    "list/part-e.tsv": "3b0e6c7d0acfc221df8b22f90f555abadd6900b7a9958a8e24509fef52c871b0",
    "list/probes.tsv": "012049f37bf43a8fe8810b9182320c1af7e651df1ce4d2a7d6eb69e21d1f408b",
    "fix/probe-msgs.tsv": "e1d3606683a2adbb8de5749208c8e9e4c37c39a64babe595753381175c414fef",
}
VARIANTS_MOVABLE = ("strict", "sloppy", "module")   # the manifest's variants but raw and json (predeclared.md 3.5)
K_ACC_C1 = ("EE0021", "EE0054", "EE0138", "EA0008")                # predeclared.md 3.3: C1T rows checked nowhere
K_CRASH_C1 = ("EE0076", "EE0077", "EE0104", "EE0105", "EE0119", "EE0120", "EE0139", "EE0152", "EE0153")  # "another error"
RULE_1208 = ("docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md",
             "8665f7c331d80bc8d1d51378c60b54af27354f72c342112521b1da68abb3664d")
# v13 fix 7 (answer 111a): a vector move classified-divergence -> match, as the vector report writes it. VectorRun.Report
# (Broiler.ECMAScript/Broiler.ECMAScript.Conformance/VectorRun.cs at 783e5759, unchanged at o1) writes the verdict
# "match" and, when the vector carries a divergence field for the engine (DivergenceNoLongerHolds: every vector the
# reference reads classified-divergence), appends " (divergence no longer holds)"; check-step-v13.py's row answer is
# "<verdict>|<rendered>", matched with fnmatchcase. "glob:match|*" (fix 6 and before) never matched such a row.
VEC_REF = "glob:classified-divergence|*"
VEC_NOW = "glob:match (divergence no longer holds)|*"
# v13 fix 8 (answer 125a): commit 3a's 29 step-d snippet moves, each at its observed output, in the form check-step-v13.py
# writes a d|snippet row ("sha256:" and the SHA-256 of the normalised output), exact on both sides. The dated text lives in
# the session's records ($S/rb6a; $S derived from this script's folder, as confine() derives its roots), not in Broiler.JS,
# so it is held to the SHA-256 pinned here; any other sum, a malformed row, a key outside SNIPPET_KEY (no glob character)
# or a count other than 29 stops the script (rc 1, with the reason) before anything is written.
DATED_125A = ("rb6a/design-3a-amendment-2026-12-14-125a.md", "1b5d3f24b495b3e87b53dbfc65b94c930ee21c0be3d4cd331e7e6fa1724d45ae")
DATED_125A_ROWS = 29
SNIPPET_KEY = re.compile(r"d\|snippet\|[A-Za-z0-9][A-Za-z0-9._-]*")
SHA_ANSWER = re.compile(r"sha256:[0-9a-f]{64}")
# v13 fix 9 (answer 129a): commit 3b's 4 step-d snippet moves, each at its observed output, read from a second dated text
# in the session's records exactly as 125a's are (block "admit-129a", exact on both sides), held to the SHA-256 pinned
# here; any other sum, a malformed row, a count other than 4 or a key also in 125a's text stops the script (rc 1, with
# the reason) before anything is written.
DATED_129A = ("rb9c/design-3b-amendment-2026-12-15-129a.md", "bae9fbbd0b889c9a4f82e96a671f511b14cde4dc200293769d56459cd723ca18")
DATED_129A_ROWS = 4
# v13 fix 12 (answers 140a and 141a): commit 3e's 6 step-d snippet moves, each at node's answer (design-3e 7.3), read from
# a third dated text, this one in v13's own docs folder, exactly as 125a's are (block "admit-140a-141a", exact on both
# sides, a fifth field naming the answer, 140a or 141a, and every row toward), held to the SHA-256 pinned here; any other
# sum, a malformed row, a count other than 6 or a key also in 125a's or 129a's text stops the script (rc 1, with the
# reason) before anything is written.
DATED_140A = ("v13/docs/admit-3e-140a-141a-2026-12-16.md", "7a6378fd4e97b839504ccc636c8de725f0be7b3e4db1f50b28407bbc0fa1564c")
DATED_140A_ROWS = 6


def show(repo, commit, path, want):
    p = subprocess.run(["git", "-C", repo, "show", "%s:%s" % (commit, path)], capture_output=True)
    if p.returncode != 0:
        sys.exit("mk-admit-v13.py: %s at %s cannot be read: %s; nothing written" % (path, commit, p.stderr.decode("utf-8", "replace").strip()))
    data = p.stdout
    got = hashlib.sha256(data).hexdigest()
    if got != want:
        sys.exit("mk-admit-v13.py: %s at %s has sha256 %s, not %s; nothing written" % (path, commit, got, want))
    return data.decode("utf-8")


def table(text):
    """(line number, dict) for each data line after the first non-comment line (the header)."""
    cols = None
    for n, line in enumerate(text.split("\n"), start=1):
        if not line or line.startswith("#"):
            continue
        f = line.split("\t")
        if cols is None:
            cols = f
            continue
        yield n, dict(zip(cols, f)), f


def glob_escape(s):
    return re.sub(r"([*?\[])", r"[\1]", s)


def confine(path, what, exact=()):
    """Spec 1.2 item 10: an output path must resolve strictly under $S/b1, $REF, $REF-verify or $V13/selftest (the four
    roots of config-v13.sh, derived here from this script's own folder, $V13/scripts), with no symbolic link below the
    root, or equal one of `exact`; otherwise one CONFINE-REFUSED line and rc 2, before anything is written."""
    v13 = os.path.dirname(os.path.dirname(os.path.realpath(__file__)))
    s = os.path.dirname(v13)
    roots = [os.path.join(s, "b1"), os.path.join(s, "ref"), os.path.join(s, "ref-verify"), os.path.join(v13, "selftest")]
    if not os.path.isabs(path):
        sys.stderr.write("CONFINE-REFUSED %s '%s': not an absolute path\n" % (what, path))
        sys.exit(2)
    lex, res = os.path.normpath(path), os.path.realpath(path)
    for e in exact:
        if lex == os.path.normpath(e) and res == os.path.realpath(e):
            return path
    for r in roots:
        rl, rr = os.path.normpath(r), os.path.realpath(r)
        if lex.startswith(rl + os.sep) and len(lex) > len(rl) + 1:
            if res == os.path.join(rr, lex[len(rl) + 1:]):
                return path
            sys.stderr.write("CONFINE-REFUSED %s '%s': a symbolic link below %s (resolves to %s)\n" % (what, path, r, res))
            sys.exit(2)
    sys.stderr.write("CONFINE-REFUSED %s '%s': not under %s\n" % (what, path, " ".join(roots)))
    sys.exit(2)


def dated_125a():
    """The rows of answer 125a's dated text (v13 fix 8): [(line, key, reference answer, answer at 3a, direction)]."""
    s = os.path.dirname(os.path.dirname(os.path.dirname(os.path.realpath(__file__))))
    path = os.path.join(s, DATED_125A[0])
    try:
        data = open(path, "rb").read()
    except OSError as e:
        sys.exit("mk-admit-v13.py: %s cannot be read: %s; nothing written" % (path, e))
    got = hashlib.sha256(data).hexdigest()
    if got != DATED_125A[1]:
        sys.exit("mk-admit-v13.py: %s has sha256 %s, not %s; nothing written" % (path, got, DATED_125A[1]))
    rows, opened, seen = [], False, set()
    for n, line in enumerate(data.decode("utf-8").split("\n"), start=1):
        if not opened:
            opened = line == "```admit-125a"
            continue
        if line == "```":
            break
        f = line.split("\t")
        if (len(f) != 4 or not SNIPPET_KEY.fullmatch(f[0]) or not SHA_ANSWER.fullmatch(f[1]) or not SHA_ANSWER.fullmatch(f[2])
                or f[1] == f[2] or f[3] not in ("toward", "away") or f[0] in seen):
            sys.exit("mk-admit-v13.py: %s line %d: not a 125a row (key, sha256 reference answer, another sha256 answer, "
                     "toward|away; each key once); nothing written" % (DATED_125A[0], n))
        seen.add(f[0])
        rows.append((n, f[0], f[1], f[2], f[3]))
    else:
        sys.exit("mk-admit-v13.py: %s: no closed admit-125a block; nothing written" % DATED_125A[0])
    if len(rows) != DATED_125A_ROWS:
        sys.exit("mk-admit-v13.py: %s: %d rows, %d expected; nothing written" % (DATED_125A[0], len(rows), DATED_125A_ROWS))
    return rows


def dated_129a():
    """The rows of answer 129a's dated text (v13 fix 9): [(line, key, reference answer, answer at 3b, direction)]."""
    s = os.path.dirname(os.path.dirname(os.path.dirname(os.path.realpath(__file__))))
    path = os.path.join(s, DATED_129A[0])
    try:
        data = open(path, "rb").read()
    except OSError as e:
        sys.exit("mk-admit-v13.py: %s cannot be read: %s; nothing written" % (path, e))
    got = hashlib.sha256(data).hexdigest()
    if got != DATED_129A[1]:
        sys.exit("mk-admit-v13.py: %s has sha256 %s, not %s; nothing written" % (path, got, DATED_129A[1]))
    rows, opened, seen = [], False, set()
    for n, line in enumerate(data.decode("utf-8").split("\n"), start=1):
        if not opened:
            opened = line == "```admit-129a"
            continue
        if line == "```":
            break
        f = line.split("\t")
        if (len(f) != 4 or not SNIPPET_KEY.fullmatch(f[0]) or not SHA_ANSWER.fullmatch(f[1]) or not SHA_ANSWER.fullmatch(f[2])
                or f[1] == f[2] or f[3] not in ("toward", "away") or f[0] in seen):
            sys.exit("mk-admit-v13.py: %s line %d: not a 129a row (key, sha256 reference answer, another sha256 answer, "
                     "toward|away; each key once); nothing written" % (DATED_129A[0], n))
        seen.add(f[0])
        rows.append((n, f[0], f[1], f[2], f[3]))
    else:
        sys.exit("mk-admit-v13.py: %s: no closed admit-129a block; nothing written" % DATED_129A[0])
    if len(rows) != DATED_129A_ROWS:
        sys.exit("mk-admit-v13.py: %s: %d rows, %d expected; nothing written" % (DATED_129A[0], len(rows), DATED_129A_ROWS))
    return rows


def dated_140a():
    """The rows of answers 140a/141a's dated text (v13 fix 12): [(line, key, reference answer, new answer, direction, answer)]."""
    s = os.path.dirname(os.path.dirname(os.path.dirname(os.path.realpath(__file__))))
    path = os.path.join(s, DATED_140A[0])
    try:
        data = open(path, "rb").read()
    except OSError as e:
        sys.exit("mk-admit-v13.py: %s cannot be read: %s; nothing written" % (path, e))
    got = hashlib.sha256(data).hexdigest()
    if got != DATED_140A[1]:
        sys.exit("mk-admit-v13.py: %s has sha256 %s, not %s; nothing written" % (path, got, DATED_140A[1]))
    rows, opened, seen = [], False, set()
    for n, line in enumerate(data.decode("utf-8").split("\n"), start=1):
        if not opened:
            opened = line == "```admit-140a-141a"
            continue
        if line == "```":
            break
        f = line.split("\t")
        if (len(f) != 5 or not SNIPPET_KEY.fullmatch(f[0]) or not SHA_ANSWER.fullmatch(f[1]) or not SHA_ANSWER.fullmatch(f[2])
                or f[1] == f[2] or f[3] != "toward" or f[4] not in ("140a", "141a") or f[0] in seen):
            sys.exit("mk-admit-v13.py: %s line %d: not a 140a/141a row (key, sha256 reference answer, another sha256 answer, "
                     "toward, 140a|141a; each key once); nothing written" % (DATED_140A[0], n))
        seen.add(f[0])
        rows.append((n, f[0], f[1], f[2], f[3], f[4]))
    else:
        sys.exit("mk-admit-v13.py: %s: no closed admit-140a-141a block; nothing written" % DATED_140A[0])
    if len(rows) != DATED_140A_ROWS:
        sys.exit("mk-admit-v13.py: %s: %d rows, %d expected; nothing written" % (DATED_140A[0], len(rows), DATED_140A_ROWS))
    return rows


def refusal(text):
    """'refused: <type>: <message>[ (note)]' -> (type, message)."""
    t = text[len("refused: "):] if text.startswith("refused: ") else text
    typ, _, msg = t.partition(": ")
    msg = re.sub(r" \((the |commit |K |a |its ).*\)$", "", msg)
    return typ, msg


def main():
    a = dict(zip(sys.argv[1::2], sys.argv[2::2]))
    if set(a) != {"--repo", "--commit", "--out"} or not re.fullmatch(r"[0-9a-f]{40}", a["--commit"]):
        sys.exit(__doc__)
    # the admission table's configured place ($V13/scripts/admit-v13.tsv), or under a root (the self-test's)
    confine(a["--out"], "--out", exact=(os.path.join(os.path.dirname(os.path.realpath(__file__)), "admit-v13.tsv"),))
    repo, commit = a["--repo"], a["--commit"]
    t = {k: show(repo, commit, BASE + k, v) for k, v in FILES.items()}
    show(repo, commit, RULE_1208[0], RULE_1208[1])
    d125a = dated_125a()
    d129a = dated_129a()  # v13 fix 9
    if {r[1] for r in d125a} & {r[1] for r in d129a}:
        sys.exit("mk-admit-v13.py: a key is in both 125a's and 129a's dated texts; nothing written")
    d140a = dated_140a()  # v13 fix 12 (read after the 125a/129a check, which keeps its own refusal)
    if {r[1] for r in d140a} & ({r[1] for r in d125a} | {r[1] for r in d129a}):
        sys.exit("mk-admit-v13.py: a key is in 140a/141a's dated text and in 125a's or 129a's; nothing written")
    out = ["# admit-v13.tsv: written by mk-admit-v13.py from Broiler.JS %s (%s); each source at its logged SHA-256;"
           " and from the session's dated texts %s, %s and %s, each at the SHA-256 pinned in mk-admit-v13.py (v13 fix 8, fix 9,"
           " fix 12)" % (commit, BASE, DATED_125A[0], DATED_129A[0], DATED_140A[0]),
           "# step\tkey glob\treference answer\tanswer\tsource"]

    def add(step, key, rp, np, src):
        out.append("\t".join([step, key, rp, np, src]))

    for n, d, _ in table(t["list/part-c-p-moves.tsv"]):
        cands = [c.split(":", 1)[0] for c in d.get("candidate rows with their classes", "").split(",") if c.strip()]
        if not cands or d["variant"] in ("raw", "json"):
            sys.exit("mk-admit-v13.py: part-c-p-moves.tsv line %d: no candidate rows, or a raw/json variant" % n)
        src = "part-c-p-moves.tsv:%d (predeclared.md 3.1)" % n
        add("a", "a|P|%s|%s" % (d["id"], d["variant"]), "glob:accepted|*", "glob:refused|*", src + "; the row is checked at step b")
        add("b", "b|dump|%s|%s" % (d["id"], d["variant"]), "glob:accepted|*", "glob:refused|*", src)
        add("partc-row", "P|%s|%s" % (glob_escape(d["id"]), d["variant"]), "accepted->refused", "rows:" + ",".join(cands),
            src + ": a first diagnostic outside the line's candidates is a stop")
    for e in ("P", "K"):
        for v in VARIANTS_MOVABLE:
            add("a", "a|%s|*|%s" % (e, v), "glob:refused|*", "=M", "predeclared.md 1, 3.2 and 3.3: class M, same type, another message (classify_c.py's messages.tsv.gz); not raw or json (3.5)")
    for v in VARIANTS_MOVABLE:
        add("a", "a|K|*|%s" % v, "glob:accepted|*", "glob:refused|*", "predeclared.md 3.3: K accepted to refused, C1 or T by row (the row is checked at step b)")
        add("a", "a|K|*|%s" % v, "glob:crashed|*", "glob:refused|*", "predeclared.md 3.3: K crashed to refused, C1 by the another-error rows (the row is checked at step b)")
    add("partc-row", "K|*|*", "accepted->refused", "C1:" + ",".join(K_ACC_C1) + ";T:*", "predeclared.md 3.3: K accepted to refused, C1 by a row checked nowhere, or T")
    add("partc-row", "K|*|*", "crashed->refused", "C1:" + ",".join(K_CRASH_C1), "predeclared.md 3.3: K crashed to refused, C1 by the another-error rows")
    for v in ("raw", "json"):
        add("partc-row", "*|*|%s" % v, "*", "none", "predeclared.md 3.5: every raw and json variant unmoved")
    add("b", "b|dump|*", "glob:accepted|*|prepared|*", "=PASSABSENT", "predeclared.md 3.4: answer 41c, decision-rule-revised-2026-12-03.md (every input variant accepted at P at both commits)")

    for n, d, f in table(t["list/predeclared-addendum-2026-12-04b.tsv"]):
        entry = d.get("entry", "")
        src = "predeclared-addendum-2026-12-04b.tsv:%d (%s)" % (n, d.get("row", "")[:80])
        if entry == "part-c-P":
            typ, msg = refusal(f[5])
            row = d.get("row", "").split(" ", 1)[0]
            if not re.fullmatch(r"[A-Z]{2}\d{4}", row):
                sys.exit("mk-admit-v13.py: 12-04b line %d: no row in %r" % (n, d.get("row", "")[:40]))
            add("a", "a|P|%s|%s" % (d["id-or-file"], d["variant-or-item"]), "glob:accepted|*",
                "glob:refused|%s|*%s*" % (glob_escape(typ), glob_escape(msg)), src)
            add("b", "b|dump|%s|%s" % (d["id-or-file"], d["variant-or-item"]), "glob:accepted|*", "glob:refused|*", src)
            add("partc-row", "P|%s|%s" % (glob_escape(d["id-or-file"]), d["variant-or-item"]), "accepted->refused", "rows:" + row,
                src + " item 2: admitted with row %s only" % row)
        elif entry == "probe-w1":
            out.append("# not read (answer 89a): predeclared-addendum-2026-12-04b.tsv:%d %s %s" % (n, d.get("id-or-file", "")[:60], d.get("variant-or-item", "")[:60]))
        else:
            sys.exit("mk-admit-v13.py: 12-04b line %d: entry %s not translated" % (n, entry))
    for n, d, _ in table(t["list/predeclared-addendum-2026-12-05.tsv"]):
        if d.get("entry") != "part-c-K":
            sys.exit("mk-admit-v13.py: 12-05 line %d: entry %s not translated" % (n, d.get("entry")))
        src = "predeclared-addendum-2026-12-05.tsv:%d (50a); decision-rule-revised-2026-12-08.md (59a)" % n
        add("a", "a|K|%s|%s" % (d["id-or-file"], d["variant-or-item"]), "glob:refused|*", "glob:accepted|*", src)
        add("b", "b|unclassified|K|%s|%s" % (d["id-or-file"], d["variant-or-item"]), "glob:refused*", "glob:accepted*", src)
    for n, d, _ in table(t["list/predeclared-addendum-2026-12-06.tsv"]):
        if d.get("entry") != "part-e-syntax":
            sys.exit("mk-admit-v13.py: 12-06 line %d: entry %s not translated" % (n, d.get("entry")))
        add("d", "d|vec|%s" % d["id-or-file"], VEC_REF, VEC_NOW,
            "predeclared-addendum-2026-12-06.tsv:%d (53a)" % n)
    for n, d, _ in table(t["list/part-e.tsv"]):
        add("d", "d|vec|%s" % d["vector"], VEC_REF, VEC_NOW, "part-e.tsv:%d (predeclared.md 5)" % n)
    for n, d, f in table(t["list/probes.tsv"]):
        spec = f[5]
        if spec.startswith("THROWS"):
            pat = "glob:" + glob_escape(spec) + "*"
        else:
            pat = "exact:" + spec
        add("d", "d|probe|%s" % d["probe"], "*", pat, "probes.tsv:%d (predeclared.md 6: to the specification's answer)" % n)
    n_msgs = 0
    for n, line in enumerate(t["fix/probe-msgs.tsv"].split("\n"), start=1):
        if not line or line.startswith("#"):
            continue
        pid = line.split("\t")[0]
        if not re.fullmatch(r"[TV]\d{3}-\S+", pid):
            continue
        n_msgs += 1
        add("d", "d|probe|%s" % pid, "glob:THROWS*", "=MSG", "probe-msgs.tsv:%d (predeclared.md 6: message only)" % n)
    out.append("# probe-msgs rows: %d (predeclared.md 6 names 39)" % n_msgs)
    for n, key, rp, np, direction in d125a:  # v13 fix 8: after every other line, so no earlier line moves
        add("d", key, "exact:" + rp, "exact:" + np, "%s:%d (125a; %s)" % (os.path.basename(DATED_125A[0]), n, direction))
    for n, key, rp, np, direction in d129a:  # v13 fix 9: after 125a's rows, so no earlier line moves
        add("d", key, "exact:" + rp, "exact:" + np, "%s:%d (129a; %s)" % (os.path.basename(DATED_129A[0]), n, direction))
    for n, key, rp, np, direction, ans in d140a:  # v13 fix 12: after 129a's rows, so no earlier line moves
        add("d", key, "exact:" + rp, "exact:" + np, "%s:%d (%s; %s)" % (os.path.basename(DATED_140A[0]), n, ans, direction))
    with open(a["--out"], "w", encoding="utf-8", newline="\n") as w:
        w.write("\n".join(out) + "\n")
    print("mk-admit-v13.py: %d admissions written to %s" % (sum(1 for l in out if not l.startswith("#")), a["--out"]))


if __name__ == "__main__":
    main()
