#!/usr/bin/env python3
"""check-step-v13.py: the comparison every v13 step ends with (spec-v13.md 2.1-2.7, 3). Run with python3 -I.

  check-step-v13.py check --step <label> --dir <step folder> [--ref <folder>|-] [--prev <folder>|-] [--prev-is-ref]
        [--admit <admit-v13.tsv>] [--allow <allow file>|-] [--prev-rule strict|admitted-predicted|admitted|reference-only]
        [--e-message-rule stop|note] [--norm <TOKEN>=<abs path>]... [--classify-ref <dir>] [--classify-prev <dir>]
        [--rerun-keys-only] [--reference]
      Extracts this folder's rows into <dir>/rows.tsv (normalised: each --norm path replaced by its token), compares
      them with the reference folder's and the previous commit's rows.tsv (each first checked against its folder's
      hashes.txt), and writes <dir>/check-step.txt, <dir>/check-stops.tsv and <dir>/check-step.rc.
      rc 0 (no STOP), 10 (one or more STOP), 20 (the step's outputs are incomplete: a run failure, spec 2.1), 2 (usage
      or an unreadable comparison folder).
      --reference: reference mode (RB-4, spec 3): rows and counts only, "REFERENCE <step> rows=<n> ..." and rc 0.
      --rerun-keys-only: a 35c rerun folder (c-35c): only the rows present in it are compared.
  check-step-v13.py stepc-class --stops <check-stops.tsv> --timing-key <key>
      Prints none | timing-only | other (spec 2.5 items 1 and 4).
  check-step-v13.py timing --dir <step folder> --project <name> --fqn <test fqn>
      Writes <dir>/timing.txt: the timing test's outcome, duration and, when it failed, the two times and the ratio
      parsed from its assertion message (DeclarationDenseSourceTests.cs L86-L89).

Row keys (the step label's kind first): a|<entry>|<id>|<variant>; b|dump|<id>|<variant>, b|test|<project>|<test>;
c|<project>|<test>; d|vec|<id>, d|probe|<id>, d|b1probe|<id>; e|<path>|<variant>. Answers: a "outcome|type|message";
b dump "parse|parser-sha256|pass|pass-sha256"; tests the outcome list as Python writes it (['Passed']); d vectors
"verdict|rendered", probes the answer; e the status, with the failure message kept beside it (column 3 of rows.tsv).

Line forms (spec 2.1): STOP <step> <key> ref=<a> now=<b> (not in the list); STOP <step> <key> prev=<a> now=<b> (against
the previous commit, not allowed); NOTE <step> <key> ref=<a> now=<b> (<list file>:<line>); NOTE <step> <key> prev=<a>
now=<b> (against the previous commit, allowed (<allow-file>:<line>)); SUMMARY <step> stop=<n> note=<m> rows=<r> rc=<rc>.
"""
import fnmatch, glob, gzip, hashlib, json, os, re, sys, xml.etree.ElementTree as ET

ACCEPTANCE_COLUMNS = ["id", "variant", "entry", "outcome", "type", "message"]
DUMP_COLUMNS = ["id", "variant", "slot", "parse", "parser-sha256", "pass", "pass-sha256"]
PREV_RULES = ("strict", "admitted-predicted", "admitted", "reference-only")
TRX_NS = "{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}"
ABSENT = "<absent>"


class RunFailure(Exception):
    pass


class Usage(Exception):
    pass


def esc(s):
    return s.replace("\\", "\\\\").replace("\t", "\\t").replace("\n", "\\n").replace("\r", "\\r")


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for b in iter(lambda: f.read(1 << 20), b""):
            h.update(b)
    return h.hexdigest()


def read_text(path):
    with open(path, "rb") as f:
        data = f.read()
    if data[:2] == b"\x1f\x8b":
        data = gzip.decompress(data)
    return data.decode("utf-8")


class Norm:
    def __init__(self, pairs):
        self.pairs = sorted(pairs, key=lambda p: -len(p[1]))

    def __call__(self, s):
        for tok, path in self.pairs:
            if path:
                s = s.replace(path, tok)
        return s


# --- readers --------------------------------------------------------------------------------------------------------
def read_corpus_report(path, columns):
    """bundle sjl-12-001's report: '#% ' header lines, the column line, rows, '#% end\\t<n>' (as compare_parse_corpus.py
    reads it at 18345e2b L111-145); incomplete -> RunFailure."""
    if not os.path.isfile(path):
        raise RunFailure("%s: missing" % path)
    try:
        text = read_text(path)
    except (OSError, EOFError, UnicodeDecodeError, gzip.BadGzipFile) as e:
        raise RunFailure("%s: %s" % (path, e))
    if not text.endswith("\n"):
        raise RunFailure("%s: does not end with a line feed (cut short?)" % path)
    lines = text[:-1].split("\n")
    header = {}
    i = 0
    while i < len(lines) and lines[i].startswith("#% "):
        parts = lines[i][3:].split("\t")
        header.setdefault(parts[0], []).append(parts[1:])
        i += 1
    if i >= len(lines) or not lines[-1].startswith("#% end\t"):
        raise RunFailure("%s: no column line or no end line; the run did not complete" % path)
    cols = lines[i].split("\t")
    if cols != columns:
        raise RunFailure("%s: columns %s, not %s" % (path, cols, columns))
    body = lines[i + 1:-1]
    ended = int(lines[-1].split("\t")[1])
    announced = header.get("rows", [[str(ended)]])[0][0]
    if not (int(announced) == ended == len(body)):
        raise RunFailure("%s: header %s rows, end line %d, body %d" % (path, announced, ended, len(body)))
    rows = []
    for n, line in enumerate(body, start=i + 2):
        f = line.split("\t")
        if len(f) != len(cols):
            raise RunFailure("%s:%d: %d fields" % (path, n, len(f)))
        rows.append(dict(zip(cols, f)))
    return header, rows


def read_trx(path):
    """[(testName, outcome, duration, message)] in document order."""
    try:
        root = ET.parse(path).getroot()
    except (ET.ParseError, OSError) as e:
        raise RunFailure("%s: %s" % (path, e))
    out = []
    for r in root.iter(TRX_NS + "UnitTestResult"):
        msg = ""
        m = r.find("%sOutput/%sErrorInfo/%sMessage" % (TRX_NS, TRX_NS, TRX_NS))
        if m is not None and m.text:
            msg = m.text
        out.append((r.get("testName", ""), r.get("outcome", ""), r.get("duration", ""), msg))
    counters = root.find("%sResultSummary/%sCounters" % (TRX_NS, TRX_NS))
    if counters is not None and counters.get("total") is not None and int(counters.get("total")) != len(out):
        raise RunFailure("%s: counters total %s, %d results" % (path, counters.get("total"), len(out)))
    return out


def trx_rows(folder, prefix, norm):
    files = sorted(glob.glob(os.path.join(folder, "trx", "*.trx")))
    if not files:
        raise RunFailure("%s/trx: no trx file" % folder)
    rows = {}
    for f in files:
        project = os.path.basename(f)[:-4]
        acc = {}
        for name, outcome, _, _ in read_trx(f):
            acc.setdefault(name, []).append(outcome)
        for name, outs in acc.items():
            rows["%s|%s|%s" % (prefix, project, norm(name))] = (repr(outs), "")
    return rows


def answers_rows(path, prefix, norm):
    if not os.path.isfile(path):
        raise RunFailure("%s: missing" % path)
    lines = read_text(path).split("\n")
    if not lines or lines[0] != "id\tanswer":
        raise RunFailure("%s: no 'id<TAB>answer' header" % path)
    rows = {}
    for line in lines[1:]:
        if not line:
            continue
        i, _, a = line.partition("\t")
        rows["%s|%s" % (prefix, i)] = (norm(a), "")
    return rows


def vectors_rows(path, norm):
    if not os.path.isfile(path):
        raise RunFailure("%s: missing" % path)
    lines = read_text(path).split("\n")
    announced = None
    cols = None
    rows = {}
    for line in lines:
        if not line:
            continue
        if line.startswith("#"):
            m = re.match(r"# vectors: (\d+)$", line)
            if m:
                announced = int(m.group(1))
            continue
        f = line.split("\t")
        if cols is None:
            cols = f
            if cols[:1] != ["id"] or "verdict" not in cols or "rendered" not in cols:
                raise RunFailure("%s: unexpected column line %s" % (path, cols))
            continue
        d = dict(zip(cols, f))
        rows["d|vec|%s" % d["id"]] = (norm("%s|%s" % (d["verdict"], d["rendered"])), "")
    if announced is None or announced != len(rows):
        raise RunFailure("%s: header announces %s vectors, %d rows" % (path, announced, len(rows)))
    return rows


def e_message(r):
    if r.get("reason"):
        return str(r["reason"])
    for stream in ("stderr", "stdout"):
        text = str(r.get(stream) or "")
        for line in text.splitlines():
            if re.search(r"(Uncaught|Error|Exception)", line):
                return line.strip()[:300]
    for stream in ("stderr", "stdout"):
        text = str(r.get(stream) or "").strip()
        if text:
            return text.splitlines()[0][:300]
    return ""


def e_rows(folder, norm):
    path = os.path.join(folder, "test262.json")
    if not os.path.isfile(path):
        raise RunFailure("%s: missing (the runner wrote no summary)" % path)
    try:
        summary = json.loads(read_text(path))
    except ValueError as e:
        raise RunFailure("%s: %s" % (path, e))
    results = summary.get("results")
    if not isinstance(results, list) or summary.get("total") != len(results):
        raise RunFailure("%s: total %s and %s results" % (path, summary.get("total"), len(results or [])))
    per = summary.get("expectedVariantCountPerPath")
    by_path = {}
    rows = {}
    for r in results:
        p, v = str(r.get("path")), str(r.get("variant", "original"))
        by_path[p] = by_path.get(p, 0) + 1
        key = "e|%s|%s" % (p, v)
        if key in rows:
            raise RunFailure("%s: %s twice" % (path, key))
        msg = e_message(r) if r.get("status") != "passed" else ""
        rows[key] = (str(r.get("status")), norm(msg))
    if per is not None and any(n != per for n in by_path.values()):
        raise RunFailure("%s: a path without its %s variants" % (path, per))
    return rows, summary


def e_counts(summary):
    results = summary.get("results", [])
    paths = {str(r.get("path")) for r in results}
    st = {}
    for r in results:
        st[r.get("status")] = st.get(r.get("status"), 0) + 1
    neg = sum(1 for r in results if r.get("negative") is True or str(r.get("reason", "")).startswith("negative test expected"))
    return len(paths), len(results), neg, st


def extract(kind, folder, norm):
    """kind: a, b, c, d, e (the step label's kind). Returns ({key: (answer, aux)}, info)."""
    info = {}
    if kind == "a":
        _, rows = read_corpus_report(os.path.join(folder, "parse-corpus-c.tsv.gz"), ACCEPTANCE_COLUMNS)
        out = {}
        for r in rows:
            out["a|%s|%s|%s" % (r["entry"], r["id"], r["variant"])] = (norm("%s|%s|%s" % (r["outcome"], r["type"], r["message"])), "")
        return out, info
    if kind == "b":
        header, rows = read_corpus_report(os.path.join(folder, "parse-corpus-d1.tsv.gz"), DUMP_COLUMNS)
        info["for-loop-pass"] = header.get("for-loop-pass", [["?"]])[0]
        out = {}
        for r in rows:
            if r["slot"] != "1":
                continue
            out["b|dump|%s|%s" % (r["id"], r["variant"])] = ("%s|%s|%s|%s" % (r["parse"], r["parser-sha256"], r["pass"], r["pass-sha256"]), "")
        out.update(trx_rows(folder, "b|test", norm))
        return out, info
    if kind == "c":
        return trx_rows(folder, "c", norm), info
    if kind == "d":
        out = vectors_rows(os.path.join(folder, "engine-vectors.tsv"), norm)
        out.update(answers_rows(os.path.join(folder, "probes-bundle", "answers.tsv"), "d|probe", norm))
        out.update(answers_rows(os.path.join(folder, "probes-b1", "answers.tsv"), "d|b1probe", norm))
        return out, info
    if kind == "e":
        out, summary = e_rows(folder, norm)
        info["counts"] = e_counts(summary)
        return out, info
    raise Usage("unknown step kind " + kind)


def kind_of(step):
    s = step[:-4] if step.endswith("-35c") else step
    if s in ("a", "b", "c", "d"):
        return s
    if s.startswith("e-"):
        return "e"
    raise Usage("unknown step label " + step)


def write_rows(folder, rows):
    with open(os.path.join(folder, "rows.tsv"), "w", encoding="utf-8", newline="\n") as w:
        for k in sorted(rows):
            a, x = rows[k]
            w.write("%s\t%s\t%s\n" % (esc(k), esc(a), esc(x)))


def load_rows(folder):
    """rows.tsv of an earlier folder, first checked against that folder's hashes.txt."""
    rp = os.path.join(folder, "rows.tsv")
    hp = os.path.join(folder, "hashes.txt")
    if not os.path.isfile(rp) or not os.path.isfile(hp):
        raise Usage("%s: no rows.tsv or no hashes.txt" % folder)
    want = None
    for line in open(hp, encoding="utf-8"):
        s, _, p = line.rstrip("\n").partition("  ")
        if p in ("./rows.tsv", "rows.tsv"):
            want = s
    if want is None or want != sha256(rp):
        raise Usage("%s/rows.tsv is not at the sum its hashes.txt lists" % folder)
    rows = {}
    for line in open(rp, encoding="utf-8"):
        f = line.rstrip("\n").split("\t")
        rows[f[0]] = (f[1], f[2] if len(f) > 2 else "")
    return rows


# --- the list (admit-v13.tsv) and the allow file --------------------------------------------------------------------
def load_admit(path):
    out = []
    if not path or path == "-":
        return out
    for n, line in enumerate(open(path, encoding="utf-8"), start=1):
        if not line.strip() or line.startswith("#"):
            continue
        f = line.rstrip("\n").split("\t")
        if len(f) != 5:
            raise Usage("%s:%d: %d fields, 5 expected" % (path, n, len(f)))
        out.append((f[0], f[1], f[2], f[3], f[4], "%s:%d" % (os.path.basename(path), n)))
    return out


def split3(s, n):
    p = s.split("|", n - 1)
    return p + [""] * (n - len(p))


def cell_ok(cell, value):
    if cell == "*":
        return True
    if cell.startswith("exact:"):
        return value == cell[6:]
    if cell.startswith("glob:"):
        return fnmatch.fnmatchcase(value, cell[5:])
    return False


def pair_ok(rp, np, ref, now):
    if not cell_ok(rp, ref) and rp not in ("=M", "=MSG", "=PASSABSENT"):
        return False
    if np == "=M":  # same outcome and type, another message (class M's form)
        a, b = split3(ref, 3), split3(now, 3)
        return a[0] == b[0] and a[1] == b[1] and a[2] != b[2]
    if np == "=MSG":  # a probe refusal's message only: same "THROWS ... <Type>" before ': ', another text
        if not (ref.startswith("THROWS") and now.startswith("THROWS")):
            return False
        return ref.split(": ", 1)[0] == now.split(": ", 1)[0] and ref != now
    if np == "=PASSABSENT":  # answer 41c: prepared at the base, absent after, the parser tree's hash unchanged
        a, b = split3(ref, 4), split3(now, 4)
        return (a[0] == b[0] == "accepted" and a[1] == b[1] and a[2] == "prepared" and re.fullmatch(r"[0-9a-f]{64}", a[3])
                is not None and b[2] == "absent" and b[3] == "-")
    return cell_ok(np, now)


def admitted(admit, kind, key, ref, now):
    for st, kg, rp, np, src, where in admit:
        if st != kind or not fnmatch.fnmatchcase(key, kg):
            continue
        if pair_ok(rp, np, ref, now):
            return "%s: %s" % (where, src)
    return None


def load_allow(path):
    out = {}
    if not path or path == "-":
        return out
    for n, line in enumerate(open(path, encoding="utf-8"), start=1):
        if not line.strip() or line.startswith("#"):
            continue
        f = line.rstrip("\n").split("\t")
        if len(f) != 5:
            raise Usage("%s:%d: %d fields, 5 expected (step, key, prev, now, design reference)" % (path, n, len(f)))
        out[(f[0], f[1], f[2], f[3])] = "%s:%d" % (path, n)
    return out


# --- the comparison -------------------------------------------------------------------------------------------------
def cmd_check(o):
    step, folder = o["--step"], o["--dir"]
    kind = kind_of(step)
    norm = Norm(o["norm"])
    prev_rule = o.get("--prev-rule", "strict")
    if prev_rule not in PREV_RULES:
        raise Usage("prev rule %s" % prev_rule)
    msg_rule = o.get("--e-message-rule", "stop")
    lines, stops, notes = [], [], 0
    stoprows = []
    try:
        now, info = extract(kind, folder, norm)
    except RunFailure as e:
        with open(os.path.join(folder, "check-step.txt"), "w", encoding="utf-8") as w:
            w.write("RUNFAILURE %s %s\nSUMMARY %s stop=0 note=0 rows=0 rc=20\n" % (step, e, step))
        open(os.path.join(folder, "check-step.rc"), "w").write("20\n")
        print("check-step: run failure: %s" % e, file=sys.stderr)
        return 20
    write_rows(folder, now)
    now_e = {k: (esc(v[0]), esc(v[1])) for k, v in now.items()}
    head = ["# check-step-v13 step=%s dir=%s" % (step, folder),
            "# ref=%s prev=%s%s prev-rule=%s e-message-rule=%s" % (o.get("--ref", "-"), o.get("--prev", "-"),
                                                                   " (the reference)" if "--prev-is-ref" in o else "", prev_rule, msg_rule)]
    admit_path = o.get("--admit", "-")
    allow_path = o.get("--allow", "-")
    head.append("# admit=%s %s" % (admit_path, sha256(admit_path) if admit_path != "-" else "-"))
    head.append("# allow=%s %s" % (allow_path, sha256(allow_path) if allow_path != "-" else "-"))

    if "--reference" in o:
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
        return finish(folder, head, lines, [], 0)

    admit = load_admit(admit_path)
    allow = load_allow(allow_path)
    ref = load_rows(o["--ref"]) if o.get("--ref", "-") != "-" else None
    prev = load_rows(o["--prev"]) if o.get("--prev", "-") != "-" and "--prev-is-ref" not in o else None
    if ref is None:
        raise Usage("no --ref outside reference mode")
    only = set(now_e) if "--rerun-keys-only" in o else None

    def stop(line, key, side, a, b):
        stops.append(line)
        stoprows.append("\t".join([key, side, a, b]))
        lines.append(line)

    ref_ok = {}
    keys = sorted(set(now_e) | set(ref)) if only is None else sorted(only)
    for k in keys:
        a = ref.get(k, (ABSENT, ""))
        b = now_e.get(k, (ABSENT, ""))
        k6 = " (K6: conditional Q-155-8)" if "FreeNameScanTests" in k else ""
        if a[0] != b[0]:
            src = admitted(admit, kind, k, a[0], b[0])
            if src:
                lines.append("NOTE %s %s ref=%s now=%s (%s)" % (step, k, a[0], b[0], src)); notes += 1
                ref_ok[k] = True
            else:
                stop("STOP %s %s ref=%s now=%s (not in the list)%s" % (step, k, a[0], b[0], k6), k, "ref", a[0], b[0])
                ref_ok[k] = False
        else:
            ref_ok[k] = True
            if kind == "e" and a[1] != b[1]:
                if msg_rule == "stop":
                    stop("STOP %s %s ref-message=%s now-message=%s (status %s unchanged; the failure message moved)" % (step, k, a[1], b[1], b[0]),
                         k, "ref-message", a[1], b[1])
                    ref_ok[k] = False
                else:
                    lines.append("NOTE %s %s ref-message=%s now-message=%s (status unchanged; E_MESSAGE_RULE=note)" % (step, k, a[1], b[1])); notes += 1
    if kind == "b":
        for k in sorted(now_e):
            if k.startswith("b|test|") and now_e[k][0] != "['Passed']":
                stop("STOP %s %s now=%s (part D: every test passes at both commits)%s" % (step, k, now_e[k][0],
                     " (K6: conditional Q-155-8)" if "FreeNameScanTests" in k else ""), k, "partD", "['Passed']", now_e[k][0])
                ref_ok[k] = False
        for which in ("--classify-ref", "--classify-prev"):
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
                if which == "--classify-ref":
                    src = admitted(admit, kind, key, base_v, after_v)
                    if src:
                        lines.append("NOTE %s %s ref=%s now=%s (%s; classify_c: %s)" % (step, key, base_v, after_v, src, basis)); notes += 1
                        ref_ok[key] = True
                    else:
                        stop("STOP %s %s ref=%s now=%s (unclassified, kind %s; classify_c: %s)" % (step, key, base_v, after_v, f[3], basis),
                             key, "ref", base_v, after_v)
                        ref_ok[key] = False
                else:
                    counter = [0]
                    prev_judge(step, key, base_v, after_v, prev_rule, ref_ok.get(key, True), allow, lines, stop, counter)
                    notes += counter[0]

    if "--prev-is-ref" in o:
        lines.append("# previous commit: the reference (the first commit after it); no second comparison")
    elif prev is not None:
        pkeys = sorted(set(now_e) | set(prev)) if only is None else sorted(only)
        for k in pkeys:
            a = prev.get(k, (ABSENT, ""))
            b = now_e.get(k, (ABSENT, ""))
            if a[0] != b[0]:
                c = [0]
                prev_judge(step, k, a[0], b[0], prev_rule, ref_ok.get(k, a[0] == b[0]), allow, lines, stop, c)
                notes += c[0]
    rc = 10 if stops else 0
    lines.append("SUMMARY %s stop=%d note=%d rows=%d rc=%d" % (step, len(stops), notes, len(now_e), rc))
    return finish(folder, head, lines, stoprows, rc)


def prev_judge(step, key, a, b, rule, ref_ok, allow, lines, stop, counter):
    if rule == "reference-only":
        lines.append("NOTE %s %s prev=%s now=%s (against the previous commit, recorded: PREV_RULE reference-only)" % (step, key, a, b))
        counter[0] += 1
        return
    if rule == "admitted" and ref_ok:
        lines.append("NOTE %s %s prev=%s now=%s (against the previous commit, allowed (admitted against the reference))" % (step, key, a, b))
        counter[0] += 1
        return
    if rule == "admitted-predicted" and ref_ok:
        where = allow.get((step, key, a, b)) or allow.get((step.split("-35c")[0], key, a, b))
        if where:
            lines.append("NOTE %s %s prev=%s now=%s (against the previous commit, allowed (%s))" % (step, key, a, b, where))
            counter[0] += 1
            return
    stop("STOP %s %s prev=%s now=%s (against the previous commit, not allowed; PREV_RULE %s)" % (step, key, a, b, rule), key, "prev", a, b)


def finish(folder, head, lines, stoprows, rc):
    with open(os.path.join(folder, "check-step.txt"), "w", encoding="utf-8", newline="\n") as w:
        w.write("\n".join(head + lines) + "\n")
    with open(os.path.join(folder, "check-stops.tsv"), "w", encoding="utf-8", newline="\n") as w:
        w.write("".join(s + "\n" for s in stoprows))
    with open(os.path.join(folder, "check-step.rc"), "w") as w:
        w.write("%d\n" % rc)
    print(lines[-1] if lines else "")
    return rc


def cmd_stepc_class(o):
    rows = [l.rstrip("\n").split("\t") for l in open(o["--stops"], encoding="utf-8") if l.strip()]
    if not rows:
        print("none")
        return 0
    tk = o["--timing-key"]
    if all(r[0] == tk and r[1] in ("ref", "prev") and r[3] == "['Failed']" for r in rows) and any(r[1] == "ref" for r in rows):
        print("timing-only")
    else:
        print("other")
    return 0


def cmd_timing(o):
    folder, project, fqn = o["--dir"], o["--project"], o["--fqn"]
    path = os.path.join(folder, "trx", project + ".trx")
    found = [r for r in read_trx(path) if r[0] == fqn] if os.path.isfile(path) else []
    with open(os.path.join(folder, "timing.txt"), "w", encoding="utf-8", newline="\n") as w:
        if not found:
            w.write("timing %s: not found in %s\n" % (fqn, path))
            return 0
        for name, outcome, duration, msg in found:
            w.write("timing %s outcome=%s duration=%s\n" % (name, outcome, duration))
            m = re.search(r"(\d+) top-level declarations took (\d+) ms against (\d+) ms for (\d+) \(([0-9.]+)x", msg)
            if m:
                w.write("times wide=%s wideMs=%s baselineMs=%s baseline=%s ratio=%s\n" % m.groups())
            elif outcome != "Passed":
                w.write("times: the message gives no times (%s)\n" % esc(msg[:300]))
            else:
                w.write("times: a pass prints no times or ratio\n")
    return 0


def parse(argv):
    o = {"norm": []}
    i = 0
    flags = {"--prev-is-ref", "--rerun-keys-only", "--reference"}
    while i < len(argv):
        a = argv[i]
        if a in flags:
            o[a] = True; i += 1
        elif a == "--norm":
            tok, _, path = argv[i + 1].partition("=")
            o["norm"].append((tok, path)); i += 2
        elif a.startswith("--"):
            o[a] = argv[i + 1]; i += 2
        else:
            raise Usage("unexpected argument " + a)
    return o


def main():
    if len(sys.argv) < 2:
        print(__doc__, file=sys.stderr)
        return 2
    try:
        o = parse(sys.argv[2:])
        cmd = sys.argv[1]
        if cmd == "check":
            return cmd_check(o)
        if cmd == "stepc-class":
            return cmd_stepc_class(o)
        if cmd == "timing":
            return cmd_timing(o)
        raise Usage("unknown command " + cmd)
    except (Usage, KeyError, IndexError) as e:
        print("check-step-v13.py: %s" % e, file=sys.stderr)
        return 2


if __name__ == "__main__":
    sys.exit(main())
