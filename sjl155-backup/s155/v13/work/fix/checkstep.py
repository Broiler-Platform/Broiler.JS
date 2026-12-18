EDITS = [
# --- docstring
(r'''  check-step-v13.py check --step <label> --dir <step folder> [--ref <folder>|-] [--prev <folder>|-] [--prev-is-ref]
        [--admit <admit-v13.tsv>] [--allow <allow file>|-] [--prev-rule strict|admitted-predicted|admitted|reference-only]
        [--e-message-rule stop|note] [--norm <TOKEN>=<abs path>]... [--classify-ref <dir>] [--classify-prev <dir>]
        [--rerun-keys-only] [--reference]''',
 r'''  check-step-v13.py check --step <label> --dir <step folder> [--ref <folder>|-] [--prev <folder>|-] [--prev-is-ref]
        [--admit <admit-v13.tsv>] [--allow <allow file>|-] [--prev-rule strict|admitted-predicted|admitted|reference-only]
        [--b1probe-rule strict|manifest] [--norm <TOKEN>=<abs path>]... [--classify-ref <dir>] [--classify-ref-k <dir>]
        [--classify-prev <dir>] [--classify-prev-k <dir>] [--rerun-keys-only [--overlay-base <dir>]
        [--expect-keys <check-stops.tsv>]] [--reference]'''),
(r'''      --reference: reference mode (RB-4, spec 3): rows and counts only, "REFERENCE <step> rows=<n> ..." and rc 0.
      --rerun-keys-only: a 35c rerun folder (c-35c): only the rows present in it are compared.''',
 r'''      --reference: reference mode (RB-4, spec 3): rows and counts, "REFERENCE <step> rows=<n> ..."; rc 0, but rc 10
        when a step-b or step-c test does not pass at the reference (REFSTOP lines; RB-4 stops to the owner, spec 3).
      --rerun-keys-only: a 35c rerun folder of tests (c-35c, or b-35c at the reference): its trx rows are written to
        rerun-rows.tsv; with --overlay-base, rows.tsv is the base folder's rows.tsv with the rerun's rows overlaid (the
        whole population, which a label map's c -> c-35c hands the next commit); only the rerun's keys are compared;
        with --expect-keys, every key of that stops file must be answered by the rerun, else rc 20.
      --b1probe-rule (Q-155-50): strict (default until answered) compares the d|b1probe rows like any row; manifest
        leaves them out of both comparisons and reads probes-b1.txt instead, a DIFF against the manifest being a STOP.
      --classify-ref/-prev take classify_c.py's run with the P codes (entries P and dump are read from it), and
        --classify-ref-k/-prev-k its run with the K codes (entry K is read from it). Against the reference, each
        classified part C move is also held to the list's rows (predeclared.md 3.1, 3.3, 3.5; 12-04b item 2), from the
        "partc-row" lines of the admission table.'''),
(r'''c|<project>|<test>; d|vec|<id>, d|probe|<id>, d|b1probe|<id>; e|<path>|<variant>. Answers: a "outcome|type|message";
b dump "parse|parser-sha256|pass|pass-sha256"; tests the outcome list as Python writes it (['Passed']); d vectors
"verdict|rendered", probes the answer; e the status, with the failure message kept beside it (column 3 of rows.tsv).''',
 r'''c|<project>|<test>; d|vec|<id>, d|probe|<id>, d|b1probe|<id>; e|<path>|<variant>. Answers: a "outcome|type|message";
b dump "parse|parser-sha256|pass|pass-sha256"; tests the outcome list as Python writes it (['Passed']); d vectors
"verdict|rendered", probes the answer; e the status only (spec 2.7): the failure message is kept beside it (column 3 of
rows.tsv) and a message move with the status unchanged is an INFO line, never a NOTE or STOP. An e result marked
"infrastructure" (run_test262.py's _infrastructure_failure_result) is a run failure (rc 20, the 35c path).'''),
# --- e rows: infrastructure
(r'''        key = "e|%s|%s" % (p, v)
        if key in rows:
            raise RunFailure("%s: %s twice" % (path, key))''',
 r'''        key = "e|%s|%s" % (p, v)
        if key in rows:
            raise RunFailure("%s: %s twice" % (path, key))
        if r.get("infrastructure") is True or str(r.get("reason", "")).startswith("infrastructure error"):
            raise RunFailure("%s: %s is an infrastructure failure, not a test verdict (%s)" % (path, key, str(r.get("reason", ""))[:200]))'''),
# --- trx-only extraction for a rerun folder
(r'''def kind_of(step):''',
 r'''def rerun_extract(kind, folder, norm):
    if kind == "c":
        return trx_rows(folder, "c", norm)
    if kind == "b":
        return trx_rows(folder, "b|test", norm)
    raise Usage("--rerun-keys-only reads test folders only (steps b and c), not " + kind)


def kind_of(step):'''),
# --- load_rows raw (the overlay base is this run's own folder, not yet hashed)
(r'''# --- the list (admit-v13.tsv) and the allow file ---''',
 r'''def load_rows_unhashed(folder):
    rows = {}
    for line in open(os.path.join(folder, "rows.tsv"), encoding="utf-8"):
        f = line.rstrip("\n").split("\t")
        rows[f[0]] = (f[1], f[2] if len(f) > 2 else "")
    return rows


def write_rows_escaped(path, rows):
    with open(path, "w", encoding="utf-8", newline="\n") as w:
        for k in sorted(rows):
            w.write("%s\t%s\t%s\n" % (k, rows[k][0], rows[k][1]))


# --- part C's row limits (predeclared.md 3.1, 3.3, 3.5; addendum 12-04b item 2) ----------------------------------
def partc_limits(admit):
    return [(kg, mv, spec, where) for st, kg, mv, spec, src, where in admit if st == "partc-row"]


def partc_spec_ok(spec, cls, row):
    if spec.startswith("rows:"):
        return row in spec[5:].split(",")
    for part in spec.split(";"):
        c, _, rows = part.partition(":")
        if c == cls and (rows == "*" or row in rows.split(",")):
            return True
    return False


def diff_lines(d, entries):
    p = os.path.join(d, "differences.tsv.gz")
    if not os.path.isfile(p):
        raise Usage("%s: no differences.tsv.gz (classify_c.py did not finish)" % d)
    out = []
    for n, line in enumerate(read_text(p).split("\n")):
        f = line.split("\t")
        if n == 0 or len(f) < 12 or f[0] not in entries:
            continue
        out.append(f)
    return out


def partc_rows_check(d, entries, limits, step, lines, stop):
    """Each classified move against the reference held to the list's rows; returns the count checked."""
    n = 0
    for f in diff_lines(d, entries):
        entry, i, v, kind, base, after, cls, basis = f[0], f[1], f[2], f[3], f[4], f[5], f[10], f[11]
        if entry == "dump" or cls == "unclassified":
            continue  # dump rows: 41c's column (3.4) or unclassified; unclassified rows: unclassified.tsv
        n += 1
        ev = "%s|%s|%s" % (entry, i, v)
        key = "b|partc|" + ev
        none = [w for kg, mv, spec, w in limits if spec == "none" and fnmatch.fnmatchcase(ev, kg)]
        if none:
            stop("STOP %s %s ref=%s now=%s (%s %s; predeclared.md 3.5: every raw and json variant unmoved; %s)" % (step, key, esc(base), esc(after), kind, cls, none[0]),
                 key, "partc", base, after)
            continue
        if kind == "message" and cls == "M":
            continue
        m = re.match(r"row (\S+)", basis)
        row = m.group(1) if m else "?"
        rules = [(spec, w) for kg, mv, spec, w in limits if spec != "none" and mv == "%s->%s" % (base, after) and fnmatch.fnmatchcase(ev, kg)]
        if kind != "outcome" or not rules:
            stop("STOP %s %s ref=%s now=%s (%s %s by row %s: no line of the list admits entry %s %s -> %s; predeclared.md 3.1/3.3)" % (
                step, key, esc(base), esc(after), kind, cls, row, entry, base, after), key, "partc", base, after)
        elif not any(partc_spec_ok(spec, cls, row) for spec, _ in rules):
            stop("STOP %s %s ref=%s now=%s (class %s by row %s, outside the rows the list names for it: %s)" % (
                step, key, esc(base), esc(after), cls, row, "; ".join("%s %s" % (w, s[:120]) for s, w in rules)), key, "partc", base, after)
    return n


# --- the list (admit-v13.tsv) and the allow file ---'''),
# --- cmd_check: options, reference mode, rerun mode, e message, b1 probes, part C
(r'''    msg_rule = o.get("--e-message-rule", "stop")
    lines, stops, notes = [], [], 0
    stoprows = []
    try:
        now, info = extract(kind, folder, norm)
    except RunFailure as e:''',
 r'''    b1rule = o.get("--b1probe-rule", "strict")
    if b1rule not in ("strict", "manifest"):
        raise Usage("b1probe rule %s" % b1rule)
    rerun = "--rerun-keys-only" in o
    lines, stops, notes = [], [], 0
    stoprows = []
    try:
        if rerun:
            now, info = rerun_extract(kind, folder, norm), {}
            if o.get("--expect-keys"):
                want = {l.split("\t")[0] for l in open(o["--expect-keys"], encoding="utf-8") if l.strip()}
                missing = sorted(want - set(now))
                if missing:
                    raise RunFailure("the rerun gives no answer for %d stopped key(s): %s" % (len(missing), " ".join(missing[:5])))
        else:
            now, info = extract(kind, folder, norm)
    except RunFailure as e:'''),
(r'''    write_rows(folder, now)
    now_e = {k: (esc(v[0]), esc(v[1])) for k, v in now.items()}
    head = ["# check-step-v13 step=%s dir=%s" % (step, folder),
            "# ref=%s prev=%s%s prev-rule=%s e-message-rule=%s" % (o.get("--ref", "-"), o.get("--prev", "-"),
                                                                   " (the reference)" if "--prev-is-ref" in o else "", prev_rule, msg_rule)]''',
 r'''    now_e = {k: (esc(v[0]), esc(v[1])) for k, v in now.items()}
    only = None
    if rerun:
        only = set(now_e)
        write_rows_escaped(os.path.join(folder, "rerun-rows.tsv"), now_e)
        if o.get("--overlay-base"):
            full = load_rows_unhashed(o["--overlay-base"])
            full.update(now_e)
            now_e = full
        write_rows_escaped(os.path.join(folder, "rows.tsv"), now_e)
    else:
        write_rows(folder, now)
    head = ["# check-step-v13 step=%s dir=%s" % (step, folder),
            "# ref=%s prev=%s%s prev-rule=%s b1probe-rule=%s%s" % (o.get("--ref", "-"), o.get("--prev", "-"),
                                                                   " (the reference)" if "--prev-is-ref" in o else "", prev_rule, b1rule,
                                                                   " rerun-keys=%d overlay=%s" % (len(only), o.get("--overlay-base", "-")) if rerun else "")]'''),
(r'''    if "--reference" in o:
        extra = ""
        if kind == "e":
            files, rows, neg, st = info["counts"]
            extra = " files=%d negative=%d %s" % (files, neg, " ".join("%s=%d" % kv for kv in sorted(st.items())))
        if kind == "b":
            notpassed = [k for k, v in now_e.items() if k.startswith("b|test|") and v[0] != "['Passed']"]
            extra = " tests=%d not-passed=%d for-loop-pass=%s" % (sum(1 for k in now_e if k.startswith("b|test|")), len(notpassed),
                                                                  "/".join(info.get("for-loop-pass", ["?"])))
            for k in sorted(notpassed):
                lines.append("PARTD-REF %s %s now=%s (recorded; part D expects every test to pass)" % (step, k, now_e[k][0]))
        lines.insert(0, "REFERENCE %s rows=%d%s" % (step, len(now_e), extra))
        lines.append("SUMMARY %s stop=0 note=0 rows=%d rc=0" % (step, len(now_e)))
        return finish(folder, head, lines, [], 0)''',
 r'''    if "--reference" in o:
        extra = ""
        if kind == "e" and not rerun:
            files, rows, neg, st = info["counts"]
            extra = " files=%d negative=%d %s" % (files, neg, " ".join("%s=%d" % kv for kv in sorted(st.items())))
        if kind == "b" and not rerun:
            extra = " tests=%d for-loop-pass=%s" % (sum(1 for k in now_e if k.startswith("b|test|")), "/".join(info.get("for-loop-pass", ["?"])))
        refstops = []
        if kind in ("b", "c"):  # a test that does not pass at the reference: 35c, then the owner (spec 3; 88a)
            tp = "b|test|" if kind == "b" else "c|"
            for k in sorted(only if rerun else now_e):
                if k.startswith(tp) and now_e[k][0] != "['Passed']":
                    refstops.append(k)
                    lines.append("REFSTOP %s %s now=%s (does not pass at the reference; part D / step c expect every test to pass)" % (step, k, now_e[k][0]))
            if rerun:
                lines.append("REFERENCE-35C %s rerun keys=%d still not passing=%d" % (step, len(only), len(refstops)))
        rc = 10 if refstops else 0
        lines.insert(0, "REFERENCE %s rows=%d%s" % (step, len(now_e), extra))
        lines.append("SUMMARY %s stop=%d note=0 rows=%d rc=%d" % (step, len(refstops), len(now_e), rc))
        return finish(folder, head, lines, ["\t".join([k, "ref-notpassed", "-", now_e[k][0]]) for k in refstops], rc)'''),
(r'''    if ref is None:
        raise Usage("no --ref outside reference mode")
    only = set(now_e) if "--rerun-keys-only" in o else None
''',
 r'''    if ref is None:
        raise Usage("no --ref outside reference mode")
    skip_b1 = kind == "d" and b1rule == "manifest"
'''),
(r'''    keys = sorted(set(now_e) | set(ref)) if only is None else sorted(only)
    for k in keys:''',
 r'''    keys = sorted(set(now_e) | set(ref)) if only is None else sorted(only)
    if skip_b1:
        keys = [k for k in keys if not k.startswith("d|b1probe|")]
    for k in keys:'''),
(r'''        else:
            ref_ok[k] = True
            if kind == "e" and a[1] != b[1]:
                if msg_rule == "stop":
                    stop("STOP %s %s ref-message=%s now-message=%s (status %s unchanged; the failure message moved)" % (step, k, a[1], b[1], b[0]),
                         k, "ref-message", a[1], b[1])
                    ref_ok[k] = False
                else:
                    lines.append("NOTE %s %s ref-message=%s now-message=%s (status unchanged; E_MESSAGE_RULE=note)" % (step, k, a[1], b[1])); notes += 1
    if kind == "b":''',
 r'''        else:
            ref_ok[k] = True
            if kind == "e" and a[1] != b[1]:  # status only (spec 2.7): recorded, neither NOTE nor STOP
                lines.append("INFO %s %s status %s unchanged, failure message moved: ref-message=%s now-message=%s" % (step, k, b[0], a[1], b[1]))
    if kind == "d":
        pb = os.path.join(folder, "probes-b1.txt")
        if os.path.isfile(pb):
            for line in open(pb, encoding="utf-8"):
                f = line.rstrip("\n").split("\t")
                if len(f) == 4 and f[3] in ("MATCH", "DIFF"):
                    k = "d|b1probe|%s" % f[0]
                    if f[3] == "DIFF" and b1rule == "manifest":
                        stop("STOP %s %s now=%s expected=%s (a B-1 probe DIFF against its manifest; B1PROBE_RULE manifest, Q-155-50)" % (step, k, esc(f[1]), esc(f[2])),
                             k, "manifest", f[2], f[1])
                    else:
                        lines.append("INFO %s %s %s (read %s, manifest %s)" % (step, k, f[3], esc(f[1]), esc(f[2])))
    if kind == "b":'''),
(r'''        for which in ("--classify-ref", "--classify-prev"):
            d = o.get(which)
            if not d:
                continue
            up = os.path.join(d, "unclassified.tsv")
            if not os.path.isfile(up):
                raise Usage("%s: no unclassified.tsv (classify_c.py did not finish)" % d)
            ul = open(up, encoding="utf-8").read().split("\n")
            for line in ul[1:]:
                if not line:
                    continue
                f = line.split("\t")
                key = "b|unclassified|%s|%s|%s" % (f[0], f[1], f[2])
                base_v, after_v = esc(f[4]), esc(f[5])
                basis = f[6] if len(f) > 6 else ""
                if which == "--classify-ref":''',
 r'''        limits = partc_limits(admit)
        for which, entries in (("--classify-ref", ("P", "dump")), ("--classify-ref-k", ("K",)),
                               ("--classify-prev", ("P", "dump")), ("--classify-prev-k", ("K",))):
            d = o.get(which)
            if not d:
                continue
            if which.startswith("--classify-ref"):
                nchk = partc_rows_check(d, entries, limits, step, lines, stop)
                lines.append("# part C rows (%s, entries %s): %d classified moves held to the list's rows" % (which, "/".join(entries), nchk))
            up = os.path.join(d, "unclassified.tsv")
            if not os.path.isfile(up):
                raise Usage("%s: no unclassified.tsv (classify_c.py did not finish)" % d)
            ul = open(up, encoding="utf-8").read().split("\n")
            for line in ul[1:]:
                if not line:
                    continue
                f = line.split("\t")
                if f[0] not in entries:
                    continue  # each entry is read from the run with its own request's codes
                key = "b|unclassified|%s|%s|%s" % (f[0], f[1], f[2])
                base_v, after_v = esc(f[4]), esc(f[5])
                basis = f[6] if len(f) > 6 else ""
                if which.startswith("--classify-ref"):'''),
(r'''        pkeys = sorted(set(now_e) | set(prev)) if only is None else sorted(only)
        for k in pkeys:''',
 r'''        pkeys = sorted(set(now_e) | set(prev)) if only is None else sorted(only)
        if skip_b1:
            pkeys = [k for k in pkeys if not k.startswith("d|b1probe|")]
        for k in pkeys:'''),
(r'''    flags = {"--prev-is-ref", "--rerun-keys-only", "--reference"}''',
 r'''    flags = {"--prev-is-ref", "--rerun-keys-only", "--reference"}
    known = {"--step", "--dir", "--ref", "--prev", "--admit", "--allow", "--prev-rule", "--b1probe-rule", "--classify-ref",
             "--classify-ref-k", "--classify-prev", "--classify-prev-k", "--overlay-base", "--expect-keys", "--stops",
             "--timing-key", "--project", "--fqn"}'''),
(r'''        elif a.startswith("--"):
            o[a] = argv[i + 1]; i += 2''',
 r'''        elif a in known:
            o[a] = argv[i + 1]; i += 2'''),
]
