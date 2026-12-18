EDITS = [
(r'''What is translated, and how (each line's source column names the file and line):
  part-c-p-moves.tsv     a P|<id>|<variant> accepted -> refused, and b dump|<id>|<variant> accepted -> refused (3.1)
  predeclared.md 3.2/1   a <any entry> refused -> =M (class M at P and K; listed by classify_c.py at step b)
  predeclared.md 3.3     a K|* accepted -> refused, crashed -> refused (C1 or T by row: the class is read at step b,
                         where classify_c.py's unclassified rows stop)''',
 r'''What is translated, and how (each line's source column names the file and line):
  part-c-p-moves.tsv     a P|<id>|<variant> accepted -> refused, and b dump|<id>|<variant> accepted -> refused (3.1);
                         and a "partc-row" line naming the line's candidate rows (its first diagnostic must be one)
  predeclared.md 3.2/1   a P|*|<v> and K|*|<v> refused -> =M for v strict, sloppy, module (class M; listed by
                         classify_c.py at step b); no raw or json variant (3.5)
  predeclared.md 3.3     a K|*|<v> accepted -> refused, crashed -> refused for v strict, sloppy, module; the row is
                         checked at step b ("partc-row" K lines: accepted -> refused C1 by EE0021, EE0054, EE0138 or
                         EA0008, or T; crashed -> refused C1 by the nine "another error" rows)
  predeclared.md 3.5     "partc-row" lines *|*|raw and *|*|json: none (every raw and json variant unmoved)'''),
(r'''  addendum 2026-12-04b   part-c-P rows: a P|<id>|<variant> accepted -> refused with the type and message the row
                         states, and b dump|<id>|<variant> accepted -> refused; probe-w1 rows: NOT READ (answer 89a),
                         written as comment lines only''',
 r'''  addendum 2026-12-04b   part-c-P rows: a P|<id>|<variant> accepted -> refused with the type and message the row
                         states, and b dump|<id>|<variant> accepted -> refused, and a "partc-row" line naming the row
                         (EE0162, item 2); probe-w1 rows: NOT READ (answer 89a), written as comment lines only'''),
(r'''Nothing else is admitted: no test262 path (2: "none can be named now"), no step c or closure-suite test (4: every test
passes at both commits), no window-1 key (89a), no K row marked "no row" (7).
"""''',
 r'''Nothing else is admitted: no test262 path (2: "none can be named now"), no step c or closure-suite test (4: every test
passes at both commits), no window-1 key (89a), no K row marked "no row" (7).

"partc-row" lines (read by check-step-v13.py at step b against classify_c.py's differences.tsv.gz, never by the
admission matcher):  partc-row TAB <entry>|<id glob>|<variant glob> TAB <base>-><after> TAB <spec> TAB <source>, where
<spec> is "rows:<r>,<r>..." (any class, the first diagnostic's row one of them), "C1:<rows>;T:*" (class C1 by one of the
rows, or class T), or "none" (no move at all).
"""'''),
(r'''    for n, d, _ in table(t["list/part-c-p-moves.tsv"]):
        src = "part-c-p-moves.tsv:%d (predeclared.md 3.1; candidates %s)" % (n, d.get("candidate rows with their classes", "")[:120])
        add("a", "a|P|%s|%s" % (d["id"], d["variant"]), "glob:accepted|*", "glob:refused|*", src)
        add("b", "b|dump|%s|%s" % (d["id"], d["variant"]), "glob:accepted|*", "glob:refused|*", src)
    add("a", "a|*", "glob:refused|*", "=M", "predeclared.md 1 and 3.2: class M, same type, another message (listed in classify_c.py's messages.tsv.gz)")
    add("a", "a|K|*", "glob:accepted|*", "glob:refused|*", "predeclared.md 3.3: K accepted to refused, C1 or T by row (class read at step b)")
    add("a", "a|K|*", "glob:crashed|*", "glob:refused|*", "predeclared.md 3.3: K crashed to refused, C1 by the another-error rows (class read at step b)")
    add("b", "b|dump|*", "glob:accepted|*|prepared|*", "=PASSABSENT", "predeclared.md 3.4: answer 41c, decision-rule-revised-2026-12-03.md")''',
 r'''    for n, d, _ in table(t["list/part-c-p-moves.tsv"]):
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
    add("b", "b|dump|*", "glob:accepted|*|prepared|*", "=PASSABSENT", "predeclared.md 3.4: answer 41c, decision-rule-revised-2026-12-03.md (every input variant accepted at P at both commits)")'''),
(r'''        if entry == "part-c-P":
            typ, msg = refusal(f[5])
            add("a", "a|P|%s|%s" % (d["id-or-file"], d["variant-or-item"]), "glob:accepted|*",
                "glob:refused|%s|*%s*" % (glob_escape(typ), glob_escape(msg)), src)
            add("b", "b|dump|%s|%s" % (d["id-or-file"], d["variant-or-item"]), "glob:accepted|*", "glob:refused|*", src)''',
 r'''        if entry == "part-c-P":
            typ, msg = refusal(f[5])
            row = d.get("row", "").split(" ", 1)[0]
            if not re.fullmatch(r"[A-Z]{2}\d{4}", row):
                sys.exit("mk-admit-v13.py: 12-04b line %d: no row in %r" % (n, d.get("row", "")[:40]))
            add("a", "a|P|%s|%s" % (d["id-or-file"], d["variant-or-item"]), "glob:accepted|*",
                "glob:refused|%s|*%s*" % (glob_escape(typ), glob_escape(msg)), src)
            add("b", "b|dump|%s|%s" % (d["id-or-file"], d["variant-or-item"]), "glob:accepted|*", "glob:refused|*", src)
            add("partc-row", "P|%s|%s" % (glob_escape(d["id-or-file"]), d["variant-or-item"]), "accepted->refused", "rows:" + row,
                src + " item 2: admitted with row %s only" % row)'''),
(r'''RULE_1208 = ("docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md",''',
 r'''VARIANTS_MOVABLE = ("strict", "sloppy", "module")   # the manifest's variants but raw and json (predeclared.md 3.5)
K_ACC_C1 = ("EE0021", "EE0054", "EE0138", "EA0008")                # predeclared.md 3.3: C1T rows checked nowhere
K_CRASH_C1 = ("EE0076", "EE0077", "EE0104", "EE0105", "EE0119", "EE0120", "EE0139", "EE0152", "EE0153")  # "another error"
RULE_1208 = ("docs/evidence/sjl-15-001/decision-rule-revised-2026-12-08.md",'''),
]
