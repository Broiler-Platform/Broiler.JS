#!/usr/bin/env python3
"""DRAFT (SJL-15.5 stage A-0, 2026-12-03, revised the same day on a verifier's findings; not committed, not a run of any rule). Part C of bundle sjl-15-001's rule:
the classes and the dump-hash comparison, in the form of bundle sjl-14-001's base/part-c/scripts/classify_c.py and
after/part-d/scripts/{make_inputs,cross_check}.py (read at Broiler.JS 783e57592d09ac4410a169de6300fb8b7c9e7400).

    classify_c.py <records root> <manifest> <base c.tsv.gz> <after c.tsv.gz> <base d1.tsv.gz> <after d1.tsv.gz>
                  <out dir> [--codes <codes.tsv>] [--rev-pass-absent <dated rule file> <sha256>]
                  [--acceptance <acceptance.json[.gz]>]

The rule (docs/evidence/sjl-15-001/decision-rule.md:116-127): configuration "bundle sjl-12-001's tool, as part B builds
it, at the base commit and at the after commit, entry points P and K, and the --dump mode"; comparison "per input,
variant and entry point: outcome, exception type and message; per input, the dump hashes"; classes "C1, E, T and M,
each by the rows corrections.md lists"; "every other difference is a regression".

Inputs. <records root> is a tree whose records are the BASE commit's (a clean git archive, or files extracted with git
show at the same relative paths): docs/evidence/sjl-15-001/corrections/{corrections,class-e,class-t}.tsv and
Broiler.ECMAScript/docs/frontend/stages.tsv. <manifest> is the base commit's conformance/parse/corpus.manifest. The
four reports are the sjl-12-001 tool's default mode (P and K) and its --dump --order manifest mode, at each commit.
--codes names a reading aid's output, one line per input variant refused at P or K at the after commit:
"id TAB variant TAB library-outcome TAB code:messageId;..." in the library's order, the first being the one the
refusal carries (the form of sjl-14-001's base/part-c/scripts/bridge-codes/Program.cs, which must, for SJL-15.5,
request the model as the after commit's own parse does; see notes.md). Without --codes no difference is read by row,
and every outcome move is unclassified with that reason (no provisional reading from message texts is drafted).

The classes, read only by the rows of the three tables and the stage table (no row is added here):
  E    entry P: accepted at the base, refused after (FastParseException); K refused at both commits; the library's
       first code is the shared_code of a row of corrections/class-e.tsv (decision-rule.md:41-45)
  T    entry P or K: accepted at the base, refused after with a SyntaxError, where K accepted at the base (the
       engine raised it not at all at the compile); the first code's row is in corrections/class-t.tsv
       (decision-rule.md:46-50)
  C1   entry P or K: accepted or crashed at the base, refused after with a SyntaxError, the first code's row in
       corrections/corrections.tsv (decision-rule.md:51-55)
  Order (a drafting reading, fixed in this hashed text): E is tried first, then T, then C1. E and T exclude each other
       by K's outcome at the base (refused for E, accepted for T). A row that sits in more than one table (at 783e5759
       class-t.tsv's rows are all in class-e.tsv, and EA0007, EE0076, EE0077, EE0104, EE0105, EE0119, EE0120, EE0131,
       EE0139, EE0152 and EE0153 are in all three) is read E or T where that class's conditions hold, else C1; the
       basis names every table the row is in. Each of these classes admits the move; only the listing differs.
  M    entry P or K: refused at both commits with the same exception type, another message; each listed in
       messages.tsv.gz with both texts (decision-rule.md:56-57; the generated message table of PR-155-5)
  rev-pass-absent  (only with --rev-pass-absent; the owner's answer 41c of 2026-12-03, carried by a dated rule file
       written before any run or scratch comparison): an input variant accepted at P at both commits whose pass column
       reads "prepared" with a SHA-256 at the base and "absent" with "-" after, where the base d1 report's header
       "for-loop-pass" reads "found: ..." and the after report's reads "absent: ..." (the dated file's "because the
       after commit declares no ...ForLoopPreparation.Prepare(AstProgram, int)"); listed with its base pass hash in
       pass-absent.tsv.gz. The file is named on the command line with its SHA-256, which is checked, or the script
       stops. With any other pair of headers no row is rev-pass-absent. The parser-tree hash is compared as written:
       any parser-sha256 difference is unclassified.
Anything else is unclassified, with its reason: a type change; a crash whose message differs (decision-rule.md:122
compares the message; bundle sjl-14-001's classify_c.py:433-435 lists it so, although compare_parse_corpus.py:276-282
compares a crash's type only); refused to accepted; any move to crashed; a move by a code whose row is in no table; a
parser-sha256 difference; a pass column other than prepared -> absent (threw -> absent among them); a dump-failed hash
on either side.

Checks before reading (any failure stops the script, exit 2): the four reports complete (their "#% end" equal to the
rows), one manifest digest equal to <manifest>'s SHA-256 in all four, every manifest input and variant at P and K in
the c reports and once (slot 1) in the d1 reports; each commit's d1 "parse" column equal to its c report's P outcome;
every value one the tool writes, as compare_parse_corpus.py's _check_dump_row reads it (:243-264 at 783e5759: a
dump-failed pass hash only with "prepared"; an accepted row's pass "absent" if and only if the report's header
"for-loop-pass" does not read "found"). The header "for-loop-pass" of each d1 report is written to classes.txt.

Outputs (gzip with no name and mtime 0; two runs on the same inputs write the same bytes):
  differences.tsv.gz   every difference: entry (P, K or dump), id, variant, kind, base and after values, class, basis
  messages.tsv.gz      class M's generated table: entry, id, variant, base message, after message
  pass-absent.tsv.gz   rev-pass-absent's listing: id, variant, base pass-sha256
  unclassified.tsv     every unclassified difference with its reason
  classes.txt          counts by entry, kind and class; the for-loop-pass headers; the cross-check
The cross-check (sjl-14-001's cross_check.py, folded in): with --acceptance (scripts/compliance/compare_parse_corpus.py
acceptance's JSON, run with no classification file), its differences must be exactly this script's P and K rows less
its crash-message rows, which that script does not compare (those are counted on their own line); and the input
variants accepted at both whose parser-sha256 or pass column differs, or that carry a dump-failed hash on either side,
must be exactly this script's dump rows. Run with python3 -I.
"""
import collections, gzip, hashlib, json, os, sys

OUTCOMES = ("accepted", "refused", "crashed")
PASS_STATES = ("prepared", "threw", "absent")


def stop(msg):
    sys.stderr.write("classify_c.py: " + msg + "\n")
    sys.exit(2)


args = sys.argv[1:]
codes_path = rev_file = rev_sha = acc_path = None
pos = []
i = 0
while i < len(args):
    if args[i] == "--codes":
        codes_path = args[i + 1]; i += 2
    elif args[i] == "--rev-pass-absent":
        rev_file, rev_sha = args[i + 1], args[i + 2]; i += 3
    elif args[i] == "--acceptance":
        acc_path = args[i + 1]; i += 2
    else:
        pos.append(args[i]); i += 1
if len(pos) != 7:
    stop("usage: <records root> <manifest> <base c> <after c> <base d1> <after d1> <out dir> [options]")
root, manifest_path, bc, ac, bd, ad, out = pos

if rev_file:
    with open(rev_file, "rb") as f:
        got = hashlib.sha256(f.read()).hexdigest()
    if got != rev_sha:
        stop("%s is not the dated rule file named (SHA-256 %s, expected %s)" % (rev_file, got, rev_sha))

op = lambda p: gzip.open(p, "rt", encoding="utf-8", newline="\n") if p.endswith(".gz") else open(p, encoding="utf-8", newline="\n")


def gz_write(path, text):
    with open(path, "wb") as f:
        with gzip.GzipFile(filename="", mode="wb", fileobj=f, compresslevel=9, mtime=0) as g:
            g.write(text.encode("utf-8"))


def table(path):
    cols, rows = None, []
    with op(path) as h:
        for line in h:
            if line.startswith("#"):
                continue
            f = line.rstrip("\n").split("\t")
            if cols is None:
                cols = f
                continue
            rows.append(dict(zip(cols, f)))
    return rows


# The manifest: its digest and every input and variant, in its order.
with open(manifest_path, "rb") as f:
    man_bytes = f.read()
man_sha = hashlib.sha256(man_bytes).hexdigest()
order = {}
cols = None
for line in man_bytes.decode("utf-8").split("\n"):
    if not line or line.startswith("#"):
        continue
    x = line.split("\t")
    if cols is None:
        cols = x
        continue
    for v in x[5].split(","):
        order[(x[0], v)] = len(order)


def report(path, mode):
    head, rows, end = {}, [], None
    with op(path) as h:
        for line in h:
            line = line.rstrip("\n")
            if line.startswith("#% "):
                f = line[3:].split("\t")
                if f[0] == "end":
                    end = int(f[1])
                else:
                    head.setdefault(f[0], f[1:])
                continue
            if line.startswith("id\t"):
                continue
            rows.append(line.split("\t"))
    if head.get("mode", [""])[0] != mode:
        stop("%s: mode %s, expected %s" % (path, head.get("mode"), mode))
    if end is None or end != len(rows):
        stop("%s: incomplete (end %s, rows %d)" % (path, end, len(rows)))
    if head.get("manifest-sha256", [""])[0] != man_sha:
        stop("%s: manifest digest %s, not the manifest's %s" % (path, head.get("manifest-sha256"), man_sha))
    if head.get("selection", ["all"])[0] != "all":
        stop("%s: a selection (--only) run" % path)
    return head, rows


def is_hash(v):
    return len(v) == 64 and all(c in "0123456789abcdef" for c in v)


def c_rows(path):
    head, rows = report(path, "acceptance")
    t = {}
    for x in rows:
        if len(x) != 6 or x[2] not in ("P", "K") or x[3] not in OUTCOMES or (x[0], x[1]) not in order:
            stop("%s: a row the tool does not write: %r" % (path, x[:4]))
        if (x[0], x[1], x[2]) in t:
            stop("%s: a repeated row %r" % (path, x[:3]))
        t[(x[0], x[1], x[2])] = (x[3], x[4], x[5])
    if set(t) != {(i, v, e) for (i, v) in order for e in ("P", "K")}:
        stop("%s: does not report every manifest input and variant at P and K" % path)
    return head, t


def is_failed(v):
    return v.startswith("dump-failed:") and len(v) > len("dump-failed:")


def d_rows(path):
    head, rows = report(path, "dump")
    pass_found = " ".join(head.get("for-loop-pass", [""])).startswith("found")
    t = {}
    for x in rows:
        if len(x) != 7 or x[2] != "1" or (x[0], x[1]) not in order or x[3] not in OUTCOMES:
            stop("%s: a row the tool does not write (or not run 1): %r" % (path, x[:4]))
        if x[3] == "accepted":
            ok = (is_hash(x[4]) or is_failed(x[4])) and x[5] in PASS_STATES and ((x[5] == "absent") != pass_found) and (
                (x[5] == "absent" and x[6] == "-") or (x[5] != "absent" and (is_hash(x[6]) or (x[5] == "prepared" and is_failed(x[6])))))
        else:
            ok = x[4] == x[5] == x[6] == "-"
        if not ok:
            stop("%s: a value the tool does not write: %r" % (path, x))
        t[(x[0], x[1])] = (x[3], x[4], x[5], x[6])
    if set(t) != set(order):
        stop("%s: does not report every manifest input and variant once" % path)
    return head, t


# Mode names as the tool's header writes them; checked against a retained report (see notes.md).
hb, B = c_rows(bc)
ha, A = c_rows(ac)
hbd, BD = d_rows(bd)
had, AD = d_rows(ad)
for name, c, d in (("base", B, BD), ("after", A, AD)):
    bad = [k for k in d if d[k][0] != c[(k[0], k[1], "P")][0]]
    if bad:
        stop("%s: the dump report's parse column differs from the c report's P outcome for %d input variants, e.g. %r" % (name, len(bad), bad[:3]))

# The records, at the base commit.
BUN = os.path.join(root, "docs", "evidence", "sjl-15-001", "corrections")
class_e = {r["id"]: r for r in table(os.path.join(BUN, "class-e.tsv"))}
class_t = {r["id"]: r for r in table(os.path.join(BUN, "class-t.tsv"))}
c1 = {r["row"]: r for r in table(os.path.join(BUN, "corrections.tsv"))}
stages = {r["id"]: r for r in table(os.path.join(root, "Broiler.ECMAScript", "docs", "frontend", "stages.tsv"))}
row_of_code = {}
for r in stages.values():
    if r["shared_code"] in row_of_code:
        stop("the stage table gives code %s to two rows" % r["shared_code"])
    row_of_code[r["shared_code"]] = r["id"]
codes = None
if codes_path:
    codes = {}
    with op(codes_path) as h:
        for line in h:
            f = line.rstrip("\n").split("\t")
            if len(f) < 3:
                continue
            diags = [d.split(":", 1) for d in f[3].split(";")] if len(f) > 3 and f[3] else []
            codes[(f[0], f[1])] = (f[2], diags)

P_REFUSAL = "Broiler.JavaScript.Ast.Misc.FastParseException"
K_REFUSAL = "Broiler.JavaScript.Runtime.JSException:SyntaxError"


def by_row(key, entry, frm, to, other_base):
    """The class of an outcome move to a refusal, by the library's first code; None when it is not one."""
    if codes is None:
        return "unclassified", "no --codes: the library's code is not read, so no row"
    lib, diags = codes.get(key, ("absent", []))
    if not diags:
        return "unclassified", "the reading aid gives the library %s with no diagnostic for this variant" % lib
    code, mid = diags[0]
    row = row_of_code.get(code)
    if row is None:
        return "unclassified", "the library's first code %s (%s) is no row of the stage table" % (code, mid)
    tables = [n for n, t in (("class-e.tsv", class_e), ("class-t.tsv", class_t), ("corrections.tsv", c1)) if row in t]
    also = " (row in %s)" % ", ".join(tables) if tables else " (row in no table)"
    k_base = B[(key[0], key[1], "K")][0]
    k_after = A[(key[0], key[1], "K")][0]
    if entry == "P" and frm == "accepted" and k_base == "refused" and k_after == "refused" and row in class_e:
        return "E", "row %s by the library's code %s (%s), K refusing at both commits%s" % (row, code, mid, also)
    if frm == "accepted" and k_base == "accepted" and row in class_t:
        return "T", "row %s by the library's code %s (%s), K accepting at the base%s" % (row, code, mid, also)
    if frm in ("accepted", "crashed") and row in c1:
        return "C1", "row %s (%s) by the library's code %s (%s)%s" % (row, c1[row]["kind"], code, mid, also)
    return "unclassified", "row %s by the library's code %s (%s) meets no class's conditions here: entry %s, %s -> %s, K at the base %s, after %s%s" % (
        row, code, mid, entry, frm, to, k_base, k_after, also)


diff_lines = ["entry\tid\tvariant\tkind\tbase\tafter\tbase-type\tbase-message\tafter-type\tafter-message\tclass\tbasis\n"]
msg_lines = ["entry\tid\tvariant\ttype\tbase-message\tafter-message\n"]
absent_lines = ["id\tvariant\tbase-pass-sha256\n"]
uncl = ["entry\tid\tvariant\tkind\tbase\tafter\treason\n"]
counts = collections.Counter()
mine_outcome, mine_dump, crash_msg = set(), set(), set()
# rev-pass-absent applies only where the base found the pass and the after commit declares none (the headers).
base_pass_header = " ".join(hbd.get("for-loop-pass", ["-"]))
after_pass_header = " ".join(had.get("for-loop-pass", ["-"]))
rev_applies = bool(rev_file) and base_pass_header.startswith("found") and after_pass_header.startswith("absent")

for (i, v) in sorted(order, key=order.get):
    for e in ("P", "K"):
        x, y = B[(i, v, e)], A[(i, v, e)]
        if x[0] != y[0]:
            kind = "outcome"
            if y[0] == "refused" and y[1] == (P_REFUSAL if e == "P" else K_REFUSAL):
                cls, basis = by_row((i, v), e, x[0], y[0], None)
            elif y[0] == "refused":
                cls, basis = "unclassified", "refused after with %s, not the entry's SyntaxError refusal" % y[1]
            else:
                cls, basis = "unclassified", "%s at the base, %s after: no class admits it" % (x[0], y[0])
        elif x[0] in ("refused", "crashed") and x[1] != y[1]:
            kind, cls, basis = "type", "unclassified", "the exception type differs"
        elif x[0] == "refused" and x[2] != y[2]:
            kind, cls, basis = "message", "M", "same type, another text (messages.tsv.gz)"
            msg_lines.append("\t".join([e, i, v, x[1], x[2], y[2]]) + "\n")
        elif x[0] == "crashed" and x[2] != y[2]:
            kind, cls, basis = "message", "unclassified", "a crash's message differs (no class admits it)"
            crash_msg.add((i, v, e))
        else:
            continue
        mine_outcome.add((i, v, e))
        counts[(e, kind, cls)] += 1
        diff_lines.append("\t".join([e, i, v, kind, x[0], y[0], x[1], x[2], y[1], y[2], cls, basis]) + "\n")
        if cls == "unclassified":
            uncl.append("\t".join([e, i, v, kind, " ".join(x[:2]), " ".join(y[:2]), basis]) + "\n")
    # The dump hashes: only an input variant accepted at P at both commits has a dump at both.
    b, a = BD[(i, v)], AD[(i, v)]
    if b[0] != "accepted" or a[0] != "accepted":
        continue
    found = []
    if b[1] != a[1] or b[1].startswith("dump-failed:") or a[1].startswith("dump-failed:"):
        why = "dump-failed" if "dump-failed:" in b[1] + a[1] else "the parser tree's hash differs (compared as written; no class admits it)"
        found.append(("parser-tree", b[1], a[1], "unclassified", why))
    if (b[2], b[3]) != (a[2], a[3]) or "dump-failed:" in b[3] + a[3]:
        if rev_applies and b[2] == "prepared" and is_hash(b[3]) and a[2] == "absent" and a[3] == "-":
            found.append(("pass", "prepared " + b[3], "absent -", "rev-pass-absent",
                          "prepared at the base, absent after, the after header reading absent (the dated rule file of answer 41c, SHA-256 %s)" % rev_sha))
            absent_lines.append("\t".join([i, v, b[3]]) + "\n")
        else:
            why = "" if rev_applies else (" (no --rev-pass-absent given)" if not rev_file else
                                          " (the for-loop-pass headers are not found at the base and absent after)")
            found.append(("pass", b[2] + " " + b[3], a[2] + " " + a[3], "unclassified",
                          "the pass column moves %s -> %s%s" % (b[2], a[2], why)))
    for kind, bv, av, cls, basis in found:
        mine_dump.add((i, v))
        counts[("dump", kind, cls)] += 1
        diff_lines.append("\t".join(["dump", i, v, kind, bv, av, "-", "-", "-", "-", cls, basis]) + "\n")
        if cls == "unclassified":
            uncl.append("\t".join(["dump", i, v, kind, bv, av, basis]) + "\n")

os.makedirs(out, exist_ok=True)
gz_write(os.path.join(out, "differences.tsv.gz"), "".join(diff_lines))
gz_write(os.path.join(out, "messages.tsv.gz"), "".join(msg_lines))
gz_write(os.path.join(out, "pass-absent.tsv.gz"), "".join(absent_lines))
with open(os.path.join(out, "unclassified.tsv"), "w", encoding="utf-8", newline="\n") as w:
    w.writelines(uncl)

lines = ["# classify_c.py (DRAFT, sjl-15-001 part C): differences by entry, kind and class"]
lines += ["%d\t%s\t%s\t%s" % (n, *k) for k, n in sorted(counts.items())]
lines.append("%d\tunclassified differences (unclassified.tsv)" % (len(uncl) - 1))
lines.append("%d\tinput variants with an unclassified difference" % len({(l.split("\t")[1], l.split("\t")[2]) for l in uncl[1:]}))
lines.append("# manifest-sha256 %s; base for-loop-pass: %s; after for-loop-pass: %s; rev-pass-absent %s" % (
    man_sha, base_pass_header, after_pass_header,
    "applies" if rev_applies else ("not given" if not rev_file else "given, but the headers are not found -> absent")))
# The cross-check.
hd = {k for k in BD if BD[k][0] == AD[k][0] == "accepted" and (
    BD[k][1] != AD[k][1] or (BD[k][2], BD[k][3]) != (AD[k][2], AD[k][3])
    or "dump-failed:" in BD[k][1] + AD[k][1] + BD[k][3] + AD[k][3])}
lines.append("cross-check: %d input variants accepted at both whose parser-sha256 or pass column differs or carries dump-failed; %d dump rows here; the same set: %s" % (
    len(hd), len(mine_dump), hd == mine_dump))
lines.append("%d\tcrash-message rows (P or K), which compare_parse_corpus.py acceptance does not compare (:276-282); all unclassified" % len(crash_msg))
if acc_path:
    acc = json.load(op(acc_path))
    listed = {(d["id"], d["variant"], d["entry"]) for d in acc.get("differences", [])}
    lines.append("cross-check: compare_parse_corpus.py acceptance lists %d differences (manifest %s); %d P/K rows here less %d crash-message rows; the same set: %s" % (
        len(listed), acc.get("manifestSha256"), len(mine_outcome), len(crash_msg), listed == mine_outcome - crash_msg))
    if acc.get("manifestSha256") != man_sha:
        lines.append("cross-check: the acceptance JSON's manifest digest is not <manifest>'s")
with open(os.path.join(out, "classes.txt"), "w", encoding="utf-8", newline="\n") as w:
    w.write("\n".join(lines) + "\n")
print("\n".join(lines))
