#!/usr/bin/env python3
"""check-step-v13.py: the comparison every v13 step ends with (spec-v13.md 2.1-2.7, 3). Run with python3 -I.

  check-step-v13.py check --step <label> --dir <step folder> [--ref <folder>|-] [--prev <folder>|-] [--prev-is-ref]
        [--admit <admit-v13.tsv>] [--allow <allow file>|-] [--prev-rule admitted-and-predicted|strict|admitted|reference-only]
        [--b1probe-rule manifest|strict] [--snippets-rule dev-and-d|dev-only] [--norm <TOKEN>=<abs path>]... [--classify-ref <dir>] [--classify-ref-k <dir>]
        [--classify-prev <dir>] [--classify-prev-k <dir>] [--rerun-keys-only [--overlay-base <dir>]
        [--expect-keys <check-stops.tsv>]] [--reference]
        [--stepc-admit <list> --stepc-admit-key <key> --stepc-admit-commit <id> --stepc-admit-msg <glob:pattern> --commit-id <id>]
        [--b1ref-list <list> --b1ref-order '<ids>' --b1ref-probes '<ids>' --commit-id <id>]
      Extracts this folder's rows into <dir>/rows.tsv (normalised: each --norm path replaced by its token), compares
      them with the reference folder's and the previous commit's rows.tsv (each first checked against its folder's
      hashes.txt), and writes <dir>/check-step.txt, <dir>/check-stops.tsv and <dir>/check-step.rc.
      rc 0 (no STOP), 10 (one or more STOP), 20 (the step's outputs are incomplete: a run failure, spec 2.1), 2 (usage
      or an unreadable comparison folder).
      --reference: reference mode (RB-4, spec 3): rows and counts, "REFERENCE <step> rows=<n> ..."; rc 0, but rc 10
        when a step-b or step-c test does not pass at the reference (REFSTOP lines; RB-4 stops to the owner, spec 3).
        At step d it also reads probes-b1.txt (spec 2.6 item 3, the session's reading of 99a at the reference): each
        B-1 probe MATCH an INFO line, each DIFF (or a probe row with no reading) a REFDIFF line, then one
        "REFERENCE-B1PROBES d match=<m> diff=<n> noread=<k>" line, and a "FLAG ..." line when any DIFF or unread row is
        found (brought to the session before RB-5; recorded, not a STOP: the reference is the basis of comparison).
      --rerun-keys-only: a 35c rerun folder of tests (c-35c, or b-35c at the reference): its trx rows are written to
        rerun-rows.tsv; with --overlay-base, rows.tsv is the base folder's rows.tsv with the rerun's rows overlaid (the
        whole population, which a label map's c -> c-35c hands the next commit); only the rerun's keys are compared;
        with --expect-keys, every key of that stops file must be answered by the rerun, else rc 20.
      --snippets-rule (89a's "snippets", answer 94a: dev-and-d, the value run-step passes) reads the step-d snippet
        outputs snippets/<name>.out.txt as rows d|snippet|<name> (answer: the SHA-256 of the normalised text) compared
        like any row; dev-only leaves every d|snippet row out of both comparisons.
      --prev-rule (answer 98a: admitted-and-predicted, the value run-step passes): a move against the previous commit is
        a NOTE only when the new answer is admitted against the reference (equal to it, or a NOTE) and the allow file
        names the row with both answers (<step> TAB <key> TAB <prev answer> TAB <now answer> TAB <design reference>,
        answers as rows.tsv writes them); anything else a STOP. strict: every such move a STOP; admitted: allowed
        whenever admitted against the reference; reference-only: recorded, never a STOP. The CLI default is strict.
      --b1probe-rule (answer 99a: manifest, the value run-step passes) leaves the d|b1probe rows out of both comparisons
        and reads probes-b1.txt instead: a DIFF against the manifest is a STOP, a probe row with no MATCH/DIFF reading is
        a STOP, and a move against the reference or the previous commit is an INFO line (recorded, not judged by the
        list). strict (the CLI default) compares the d|b1probe rows like any row.
      --b1ref-list (answer 105a, v13 fix 5; spec 2.6 item 3, N-33), step d under --b1probe-rule manifest, with
        --commit-id in --b1ref-order (config B1REF_COMMIT_ORDER) and --b1ref-probes (config B1REF_PROBES): the dated
        text's companion list, header "probe TAB from-commit TAB to-commit TAB read-against", read-against reference or
        manifest, to-commit "*" the order's last id, a reference row only for a probe --b1ref-probes names, no two rows of
        one probe overlapping. A listed probe at a commit inside one of its reference rows is compared with the reference
        folder's answer (its rows.tsv, at its hashes.txt): equal, an INFO line "read against the reference (105a)"; a
        move, a STOP that names the row (whatever the manifest reads). Outside every reference row 99a's manifest rule
        applies (a manifest row is named in the line). In reference mode the list is not read (a head line says so) and
        the B-1 probes are recorded as above (REFDIFF, FLAG).
      --stepc-admit (answer 93a): the dated one-row list (header "commit TAB step TAB key TAB reference answer TAB
        answer TAB message TAB source", one data row: commit <--stepc-admit-commit>, step c, key <--stepc-admit-key>,
        exact:['Passed'], exact:['Failed'], the message pattern <--stepc-admit-msg> exactly (config STEPC_ADMIT_MSG: a
        glob: pattern of the SyntaxError's own text, spec 2.5 item 6), a source). At --commit-id equal to the row's
        commit, that one test moving ['Passed'] -> ['Failed'] against the reference with its failure message matching
        the pattern is a NOTE; at any other commit, or with any other answer or message, its move is a STOP that names
        the list.
      --classify-ref/-prev take classify_c.py's run with the P codes (entries P and dump are read from it), and
        --classify-ref-k/-prev-k its run with the K codes (entry K is read from it). Against the reference, each
        classified part C move is also held to the list's rows (predeclared.md 3.1, 3.3, 3.5; 12-04b item 2), from the
        "partc-row" lines of the admission table.
  check-step-v13.py stepc-class --stops <check-stops.tsv> --timing-key <key>
      Prints none | timing-only | other (spec 2.5 items 1 and 4).
  check-step-v13.py stepc-admit-check --stepc-admit <list> --stepc-admit-key <key> --stepc-admit-commit <id>
        --stepc-admit-msg <glob:pattern>
      Checks the dated one-row step-c list's form (answer 93a); STEPC-ADMIT OK, rc 0, or STEPC-ADMIT-REFUSED, rc 2.
  check-step-v13.py b1ref-check --b1ref-list <list> --b1ref-order '<ids>' --b1ref-probes '<ids>'
      Checks answer 105a's companion list's form (v13 fix 5); B1REF OK, rc 0, or B1REF-REFUSED, rc 2.
  check-step-v13.py allow-check --allow <allow file>
      Checks an allow file's form (answer 98a; spec 2.2): five fields, a step label, a key of that step's kind, two
      different answers, a design reference, each (step, key, previous answer) once. ALLOW OK, rc 0, or ALLOW-REFUSED, rc 2.
  check-step-v13.py warnings --step <label> --dir <step folder> --ref <reference step folder>
      Reading (o)'s warning stop, from commit 1 (answer 92a; spec 1.2 item 4): compares <dir>/build-warnings.txt with
      the reference folder's (first checked against that folder's hashes.txt), each line keyed with its "(line,col)"
      positions removed. A warning the reference does not have is a WARNSTOP line; one the reference has and this step
      lacks an INFO line. Writes <dir>/warnings-check.txt; with a WARNSTOP it also appends the WARNSTOP lines and a new
      last line "SUMMARY <step> stop=<n> note=0 rows=0 rc=10" to <dir>/check-step.txt and writes 10 to check-step.rc.
      rc 0 (no new warning), 10 (a new warning), 2 (a file missing or the reference's not at its hashes).
  check-step-v13.py timing --dir <step folder> --project <name> --fqn <test fqn>
      Writes <dir>/timing.txt: the timing test's outcome, duration and, when it failed, the two times and the ratio
      parsed from its assertion message (DeclarationDenseSourceTests.cs L86-L89).

Row keys (the step label's kind first): a|<entry>|<id>|<variant>; b|dump|<id>|<variant>, b|test|<project>|<test>;
c|<project>|<test>; d|vec|<id>, d|probe|<id>, d|b1probe|<id>, d|snippet|<name>; e|<path>|<variant>. Answers: a "outcome|type|message";
b dump "parse|parser-sha256|pass|pass-sha256"; tests the outcomes of every trx result with that name, as a sorted list
as Python writes it (['Passed']; ['Passed', 'Passed'] for two xunit theory cases whose display names, cut with '···',
are one key: v13 fix 4), so two takings are compared as outcome multisets (a result added, removed or changing its
outcome moves the row) and a test passes when its list is not empty and every outcome is 'Passed'; the first
non-passing result's message (normalised, at most 300 characters) beside it in column 3, never compared; d vectors
"verdict|rendered", probes the answer; e the status only (spec 2.7): the failure message is kept beside it (column 3 of
rows.tsv) and a message move with the status unchanged is an INFO line, never a NOTE or STOP. An e result marked
"infrastructure" (run_test262.py's _infrastructure_failure_result) is a run failure (rc 20, the 35c path).
Keys and answers are compared in the form rows.tsv writes them (esc(): backslash, tab, CR and LF escaped), for this
taking as for every earlier folder's rows.tsv read back (v13 fix 4: a taking's own keys were compared raw, so a key with
a backslash, as xunit writes an escaped quote in a theory's display name, never met its earlier twin).

Line forms (spec 2.1): STOP <step> <key> ref=<a> now=<b> (not in the list); STOP <step> <key> prev=<a> now=<b> (against
the previous commit, not allowed); NOTE <step> <key> ref=<a> now=<b> (<list file>:<line>); NOTE <step> <key> prev=<a>
now=<b> (against the previous commit, allowed (<allow-file>:<line>)); SUMMARY <step> stop=<n> note=<m> rows=<r> rc=<rc>.
"""
import fnmatch, glob, gzip, hashlib, json, os, re, sys, xml.etree.ElementTree as ET

ACCEPTANCE_COLUMNS = ["id", "variant", "entry", "outcome", "type", "message"]
DUMP_COLUMNS = ["id", "variant", "slot", "parse", "parser-sha256", "pass", "pass-sha256"]
PREV_RULES = ("strict", "admitted-and-predicted", "admitted", "reference-only")
STEP_LABELS = ("a", "b", "c", "d", "e-eval-neg", "e-annexb-neg", "e-class-neg")
STEPC_HEADER = ["commit", "step", "key", "reference answer", "answer", "message", "source"]
B1REF_HEADER = ["probe", "from-commit", "to-commit", "read-against"]
TRX_NS = "{http://microsoft.com/schemas/VisualStudio/TeamTest/2010}"
ABSENT = "<absent>"


class RunFailure(Exception):
    pass


class Usage(Exception):
    pass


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


def esc(s):
    return s.replace("\\", "\\\\").replace("\t", "\\t").replace("\n", "\\n").replace("\r", "\\r")


# v13 fix 4 (RB-4's ref-c: 45 REFSTOP keys whose every result passed). A test row's answer is the multiset of the
# outcomes of every trx result with that name, written as a sorted list; a test passes when that list is not empty and
# every outcome is 'Passed' (spec 2.5 "Rows"; 2.4 part D; 3).
OUTCOME_LIST = re.compile(r"\[(?:'[A-Za-z]+'(?:, '[A-Za-z]+')*)?\]")
ALL_PASSED = re.compile(r"\['Passed'(?:, 'Passed')*\]")


def is_test_key(k):
    return k.startswith("c|") or k.startswith("b|test|")


def outcomes_canon(k, a):
    """An earlier folder's test answer read back as the sorted outcome list (a folder written before v13 fix 4 kept
    document order); any other row's answer unchanged."""
    if is_test_key(k) and OUTCOME_LIST.fullmatch(a):
        return repr(sorted(re.findall(r"'([A-Za-z]+)'", a)))
    return a


def all_passed(a):
    return ALL_PASSED.fullmatch(a) is not None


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
        acc, msgs = {}, {}
        for name, outcome, _, msg in read_trx(f):
            acc.setdefault(name, []).append(outcome)
            if outcome != "Passed" and name not in msgs:
                msgs[name] = norm(msg).replace("\r", " ").replace("\n", " ")[:300]
        for name, outs in acc.items():  # the outcome multiset, sorted (v13 fix 4)
            rows["%s|%s|%s" % (prefix, project, norm(name))] = (repr(sorted(outs)), msgs.get(name, ""))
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
        if r.get("infrastructure") is True or str(r.get("reason", "")).startswith("infrastructure error"):
            raise RunFailure("%s: %s is an infrastructure failure, not a test verdict (%s)" % (path, key, str(r.get("reason", ""))[:200]))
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
        for sp in sorted(glob.glob(os.path.join(folder, "snippets", "*.out.txt"))):
            name = os.path.basename(sp)[:-len(".out.txt")]
            out["d|snippet|%s" % name] = ("sha256:" + hashlib.sha256(norm(open(sp, "rb").read().decode("utf-8", "replace")).encode("utf-8")).hexdigest(), "")
        return out, info
    if kind == "e":
        out, summary = e_rows(folder, norm)
        info["counts"] = e_counts(summary)
        return out, info
    raise Usage("unknown step kind " + kind)


def rerun_extract(kind, folder, norm):
    if kind == "c":
        return trx_rows(folder, "c", norm)
    if kind == "b":
        return trx_rows(folder, "b|test", norm)
    raise Usage("--rerun-keys-only reads test folders only (steps b and c), not " + kind)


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
        rows[f[0]] = (outcomes_canon(f[0], f[1]), f[2] if len(f) > 2 else "")
    return rows


def load_rows_unhashed(folder):
    rows = {}
    for line in open(os.path.join(folder, "rows.tsv"), encoding="utf-8"):
        f = line.rstrip("\n").split("\t")
        rows[f[0]] = (outcomes_canon(f[0], f[1]), f[2] if len(f) > 2 else "")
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
    """The commit's allow file (answer 98a; spec 2.2), its form checked: <step label> TAB <key of that step's kind> TAB
    <previous answer> TAB <now answer> TAB <design reference>, the answers as rows.tsv writes them and different, each
    (step, key, previous answer) once. Any other form is refused (Usage, rc 2): a file the check cannot read exactly
    must not admit anything."""
    out = {}
    if not path or path == "-":
        return out
    seen = {}
    for n, line in enumerate(open(path, encoding="utf-8"), start=1):
        if not line.strip() or line.startswith("#"):
            continue
        f = line.rstrip("\n").split("\t")
        if len(f) != 5:
            raise Usage("%s:%d: %d fields, 5 expected (step, key, prev, now, design reference)" % (path, n, len(f)))
        st, key, pa, na, ref = f
        if st not in STEP_LABELS:
            raise Usage("%s:%d: step %r is not one of %s" % (path, n, st, " ".join(STEP_LABELS)))
        if not key.startswith(kind_of(st) + "|"):
            raise Usage("%s:%d: key %r is not a step-%s key" % (path, n, key[:80], kind_of(st)))
        if pa == na:
            raise Usage("%s:%d: the previous and the new answer are equal" % (path, n))
        if not ref.strip():
            raise Usage("%s:%d: no design reference" % (path, n))
        if (st, key, pa) in seen:
            raise Usage("%s:%d: step %s key %s from %s is already at line %d" % (path, n, st, key[:80], pa[:40], seen[(st, key, pa)]))
        seen[(st, key, pa)] = n
        out[(st, key, pa, na)] = "%s:%d" % (path, n)
    return out


def read_stepc_list(path, key, commit, msg):
    """Answer 93a's dated one-row list (spec 2.5 item 6), its form checked exactly; any other form is refused (Usage)."""
    rows, header = [], None
    for n, line in enumerate(open(path, encoding="utf-8"), start=1):
        line = line.rstrip("\n")
        if not line.strip() or line.startswith("#"):
            continue
        f = line.split("\t")
        if header is None:
            if f != STEPC_HEADER:
                raise Usage("%s:%d: the header is not %s" % (path, n, "<TAB>".join(STEPC_HEADER)))
            header = f
            continue
        rows.append((n, f))
    if header is None or len(rows) != 1:
        raise Usage("%s: %d data rows; answer 93a's list has exactly one" % (path, len(rows)))
    n, f = rows[0]
    if len(f) != 7:
        raise Usage("%s:%d: %d fields, 7 expected" % (path, n, len(f)))
    c, st, k, rp, np_, mp, src = f
    bad = []
    if c != commit:
        bad.append("commit %r is not %r" % (c, commit))
    if st != "c":
        bad.append("step %r is not c" % st)
    if k != key:
        bad.append("key %r is not the configured %r" % (k, key))
    if rp != "exact:['Passed']":
        bad.append("reference answer %r is not exact:['Passed']" % rp)
    if np_ != "exact:['Failed']":
        bad.append("answer %r is not exact:['Failed']" % np_)
    if not (msg.startswith("glob:") and msg[5:].strip("*?") != ""):
        bad.append("the configured message pattern %r is not a glob: pattern with text" % msg)
    elif mp != msg:
        bad.append("message %r is not the configured %r (STEPC_ADMIT_MSG: the SyntaxError's own text, spec 2.5 item 6)" % (mp, msg))
    if not src.strip():
        bad.append("no source")
    if bad:
        raise Usage("%s:%d: %s" % (path, n, "; ".join(bad)))
    return {"commit": c, "key": k, "msg": mp[5:], "where": "%s:%d" % (os.path.basename(path), n), "source": src}


def read_b1ref_list(path, order, probes):
    """Answer 105a's companion list (spec 2.6 item 3, N-33), its form checked exactly; any other form is refused (Usage).
    Returns {probe: [(from index, to index, read-against, where), ...]} over the commit order <order>."""
    ids = order.split()
    if not ids or len(set(ids)) != len(ids) or "*" in ids:
        raise Usage("the commit order %r is empty, repeats an id or holds '*'" % order)
    allowed = set(probes.split())
    if not allowed:
        raise Usage("no probe may take a reference row (--b1ref-probes is empty)")
    rows, header, out = [], None, {}
    for n, line in enumerate(open(path, encoding="utf-8"), start=1):
        line = line.rstrip("\n")
        if not line.strip() or line.startswith("#"):
            continue
        f = line.split("\t")
        if header is None:
            if f != B1REF_HEADER:
                raise Usage("%s:%d: the header is not %s" % (path, n, "<TAB>".join(B1REF_HEADER)))
            header = f
            continue
        rows.append((n, f))
    if header is None or not rows:
        raise Usage("%s: no header or no data row (answer 105a's list names its two probes)" % path)
    nref = 0
    for n, f in rows:
        where = "%s:%d" % (os.path.basename(path), n)
        if len(f) != 4:
            raise Usage("%s: %d fields, 4 expected" % (where, len(f)))
        p, fr, to, rd = f
        bad = []
        if not re.match(r"^[A-Za-z0-9][A-Za-z0-9._-]*$", p):
            bad.append("probe %r is not a probe id" % p)
        if fr not in ids:
            bad.append("from-commit %r is not in the commit order (%s)" % (fr, order))
        if to != "*" and to not in ids:
            bad.append("to-commit %r is neither '*' nor in the commit order (%s)" % (to, order))
        if rd not in ("reference", "manifest"):
            bad.append("read-against %r is not reference or manifest" % rd)
        if rd == "reference" and p not in allowed:
            bad.append("probe %r may not be read against the reference (answer 105a names %s only)" % (p, " and ".join(sorted(allowed))))
        if not bad:
            a, b = ids.index(fr), (len(ids) - 1 if to == "*" else ids.index(to))
            if a > b:
                bad.append("from-commit %s comes after to-commit %s" % (fr, to))
            for a0, b0, _, w0 in out.get(p, []):
                if a <= b0 and a0 <= b:
                    bad.append("its range %s..%s overlaps the row at %s" % (fr, to, w0))
        if bad:
            raise Usage("%s: %s" % (where, "; ".join(bad)))
        out.setdefault(p, []).append((a, b, rd, where))
        nref += rd == "reference"
    if not nref:
        raise Usage("%s: no row reads a probe against the reference (answer 105a's list has at least one)" % path)
    return out


def b1ref_row(b1ref, ids, probe, cid):
    """The list row whose range holds commit <cid> for <probe>, or None."""
    i = ids.index(cid)
    for a, b, rd, where in b1ref.get(probe, []):
        if a <= i <= b:
            return rd, where
    return None


def stepc_reading(sc, cid, ref, now):
    """None when answer 93a admits the move, else the reason it does not."""
    if cid != sc["commit"]:
        return "answer 93a's step-c admission (%s) is commit %s's alone; at commit %s this test's failure stops" % (sc["where"], sc["commit"], cid)
    if ref[0] != "['Passed']" or now[0] != "['Failed']":
        return "answer 93a (%s) admits only ['Passed'] -> ['Failed']" % sc["where"]
    if not fnmatch.fnmatchcase(now[1], sc["msg"]):
        return "answer 93a (%s) admits only a failure whose message matches %s; message=%s" % (sc["where"], sc["msg"], now[1][:200])
    return None


# --- the comparison -------------------------------------------------------------------------------------------------
def cmd_check(o):
    step, folder = o["--step"], o["--dir"]
    kind = kind_of(step)
    norm = Norm(o["norm"])
    prev_rule = o.get("--prev-rule", "strict")
    stepc, cid = None, o.get("--commit-id", "-")
    if o.get("--stepc-admit"):
        if kind != "c":
            raise Usage("--stepc-admit is read at step c only")
        stepc = read_stepc_list(o["--stepc-admit"], o["--stepc-admit-key"], o["--stepc-admit-commit"], o["--stepc-admit-msg"])
    if prev_rule not in PREV_RULES:
        raise Usage("prev rule %s" % prev_rule)
    b1rule = o.get("--b1probe-rule", "strict")
    if b1rule not in ("strict", "manifest"):
        raise Usage("b1probe rule %s" % b1rule)
    snrule = o.get("--snippets-rule", "dev-and-d")
    if snrule not in ("dev-and-d", "dev-only"):
        raise Usage("snippets rule %s" % snrule)
    b1ref, b1ids = None, []
    if o.get("--b1ref-list"):  # answer 105a (v13 fix 5; spec 2.6 item 3, N-33)
        if kind != "d":
            raise Usage("--b1ref-list is read at step d only")
        b1ref = read_b1ref_list(o["--b1ref-list"], o.get("--b1ref-order", ""), o.get("--b1ref-probes", ""))
        b1ids = o["--b1ref-order"].split()
        if "--reference" not in o:
            if b1rule != "manifest":
                raise Usage("--b1ref-list departs from 99a's manifest reading and needs --b1probe-rule manifest")
            if cid not in b1ids:
                raise Usage("--b1ref-list needs --commit-id in the commit order (%s); got %r: the list cannot place it" % (o["--b1ref-order"], cid))
    rerun = "--rerun-keys-only" in o
    lines, stops, notes = [], [], 0
    stoprows = []
    try:
        if rerun:
            now, info = rerun_extract(kind, folder, norm), {}
            if o.get("--expect-keys"):
                want = {l.split("\t")[0] for l in open(o["--expect-keys"], encoding="utf-8") if l.strip()}
                missing = sorted(want - {esc(k) for k in now})  # the stops file holds keys as rows.tsv writes them
                if missing:
                    raise RunFailure("the rerun gives no answer for %d stopped key(s): %s" % (len(missing), " ".join(missing[:5])))
        else:
            now, info = extract(kind, folder, norm)
    except RunFailure as e:
        with open(os.path.join(folder, "check-step.txt"), "w", encoding="utf-8") as w:
            w.write("RUNFAILURE %s %s\nSUMMARY %s stop=0 note=0 rows=0 rc=20\n" % (step, e, step))
        open(os.path.join(folder, "check-step.rc"), "w").write("20\n")
        print("check-step: run failure: %s" % e, file=sys.stderr)
        return 20
    # keys escaped as rows.tsv writes them and as every earlier folder's rows.tsv is read back (v13 fix 4)
    now_e = {esc(k): (esc(v[0]), esc(v[1])) for k, v in now.items()}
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
            "# ref=%s prev=%s%s prev-rule=%s b1probe-rule=%s snippets-rule=%s%s" % (o.get("--ref", "-"), o.get("--prev", "-"),
                                                                   " (the reference)" if "--prev-is-ref" in o else "", prev_rule, b1rule, snrule,
                                                                   " rerun-keys=%d overlay=%s" % (len(only), o.get("--overlay-base", "-")) if rerun else "")]
    admit_path = o.get("--admit", "-")
    allow_path = o.get("--allow", "-")
    head.append("# admit=%s %s" % (admit_path, sha256(admit_path) if admit_path != "-" else "-"))
    head.append("# allow=%s %s" % (allow_path, sha256(allow_path) if allow_path != "-" else "-"))
    if stepc:
        head.append("# stepc-admit=%s %s commit=%s; this commit %s" % (o["--stepc-admit"], sha256(o["--stepc-admit"]), stepc["commit"], cid))
    if b1ref is not None:
        head.append("# b1ref-list=%s %s probes=%s; %s" % (o["--b1ref-list"], sha256(o["--b1ref-list"]), ",".join(sorted(b1ref)),
                    "not read at the reference (answer 105a reads the commits' step d; the reference records as 2.6 item 3 says)"
                    if "--reference" in o else "this commit %s (answer 105a)" % cid))

    if "--reference" in o:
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
                if k.startswith(tp) and not all_passed(now_e[k][0]):  # every result of the key passed (v13 fix 4)
                    refstops.append(k)
                    lines.append("REFSTOP %s %s now=%s (does not pass at the reference: a result of the key is not 'Passed'; part D / step c expect every test to pass)" % (step, k, now_e[k][0]))
            if rerun:
                lines.append("REFERENCE-35C %s rerun keys=%d still not passing=%d" % (step, len(only), len(refstops)))
        if kind == "d" and not rerun:  # spec 2.6 item 3: the B-1 probes read at the reference, recorded (99a, session's reading)
            pb = os.path.join(folder, "probes-b1.txt")
            readings, nm, nd = {}, 0, 0
            if os.path.isfile(pb):
                for line in open(pb, encoding="utf-8"):
                    f = line.rstrip("\n").split("\t")
                    if len(f) == 4 and f[3] in ("MATCH", "DIFF"):
                        readings[f[0]] = f[3]
                        if f[3] == "MATCH":
                            nm += 1
                            lines.append("INFO %s d|b1probe|%s MATCH (read %s, manifest %s)" % (step, f[0], esc(f[1]), esc(f[2])))
                        else:
                            nd += 1
                            lines.append("REFDIFF %s d|b1probe|%s now=%s expected=%s (a B-1 probe DIFF at the reference: recorded, not a STOP; spec 2.6 item 3)" % (
                                step, f[0], esc(f[1]), esc(f[2])))
            unread = sorted(k for k in now_e if k.startswith("d|b1probe|") and k[len("d|b1probe|"):] not in readings)
            for k in unread:
                lines.append("REFDIFF %s %s now=%s (a B-1 probe row with no MATCH/DIFF reading at the reference: recorded, not a STOP)" % (step, k, now_e[k][0]))
            lines.append("REFERENCE-B1PROBES %s match=%d diff=%d noread=%d" % (step, nm, nd, len(unread)))
            if nd or unread:
                lines.append("FLAG %s B-1 probes: %d DIFF and %d unread at the reference; brought to the session before RB-5 "
                             "(each would stop a commit's step d under 99a unless that commit moves it to its manifest answer)" % (step, nd, len(unread)))
        rc = 10 if refstops else 0
        lines.insert(0, "REFERENCE %s rows=%d%s" % (step, len(now_e), extra))
        lines.append("SUMMARY %s stop=%d note=0 rows=%d rc=%d" % (step, len(refstops), len(now_e), rc))
        return finish(folder, head, lines, ["\t".join([k, "ref-notpassed", "-", now_e[k][0]]) for k in refstops], rc)

    admit = load_admit(admit_path)
    allow = load_allow(allow_path)
    allow_used = set()
    ref = load_rows(o["--ref"]) if o.get("--ref", "-") != "-" else None
    prev = load_rows(o["--prev"]) if o.get("--prev", "-") != "-" and "--prev-is-ref" not in o else None
    if ref is None:
        raise Usage("no --ref outside reference mode")
    skip_b1 = kind == "d" and b1rule == "manifest"
    skip_sn = kind == "d" and snrule == "dev-only"

    def stop(line, key, side, a, b):
        stops.append(line)
        stoprows.append("\t".join([key, side, a, b]))
        lines.append(line)

    ref_ok = {}
    keys = sorted(set(now_e) | set(ref)) if only is None else sorted(only)
    if skip_b1:
        keys = [k for k in keys if not k.startswith("d|b1probe|")]
    if skip_sn:
        keys = [k for k in keys if not k.startswith("d|snippet|")]
    for k in keys:
        a = ref.get(k, (ABSENT, ""))
        b = now_e.get(k, (ABSENT, ""))
        k6 = " (K6: conditional Q-155-8)" if "FreeNameScanTests" in k else ""
        if a[0] != b[0]:
            src = admitted(admit, kind, k, a[0], b[0])
            why = stepc_reading(stepc, cid, a, b) if (stepc and not src and k == stepc["key"]) else "-"
            if src:
                lines.append("NOTE %s %s ref=%s now=%s (%s)" % (step, k, a[0], b[0], src)); notes += 1
                ref_ok[k] = True
            elif why is None:
                lines.append("NOTE %s %s ref=%s now=%s (%s: %s; answer 93a: commit %s's step c only; message=%s)" % (
                    step, k, a[0], b[0], stepc["where"], stepc["source"], stepc["commit"], b[1][:200])); notes += 1
                ref_ok[k] = True
            else:
                stop("STOP %s %s ref=%s now=%s (not in the list%s)%s" % (step, k, a[0], b[0], "" if why == "-" else "; " + why, k6), k, "ref", a[0], b[0])
                ref_ok[k] = False
        else:
            ref_ok[k] = True
            if kind == "e" and a[1] != b[1]:  # status only (spec 2.7): recorded, neither NOTE nor STOP
                lines.append("INFO %s %s status %s unchanged, failure message moved: ref-message=%s now-message=%s" % (step, k, b[0], a[1], b[1]))
    if kind == "d":
        pb = os.path.join(folder, "probes-b1.txt")
        readings = {}
        if os.path.isfile(pb):
            for line in open(pb, encoding="utf-8"):
                f = line.rstrip("\n").split("\t")
                if len(f) == 4 and f[3] in ("MATCH", "DIFF"):
                    k = "d|b1probe|%s" % f[0]
                    readings[f[0]] = f[3]
                    row = b1ref_row(b1ref, b1ids, f[0], cid) if (b1ref is not None and b1rule == "manifest") else None
                    if row and row[0] == "reference":
                        # answer 105a: read against the reference's answer at this run's reference folder; a move stops
                        x0, y0 = ref.get(k, (ABSENT, ""))[0], now_e.get(k, (ABSENT, ""))[0]
                        if x0 == ABSENT:
                            stop("STOP %s %s now=%s (answer 105a reads it against the reference (%s), but the reference folder has no answer for it)" % (
                                 step, k, y0, row[1]), k, "reference-105a", x0, y0)
                        elif x0 == y0:
                            lines.append("INFO %s %s read against the reference (105a) ref=%s now=%s manifest %s reads %s (%s; commit %s)" % (
                                step, k, x0, y0, esc(f[2]), f[3], row[1], cid))
                        else:
                            stop("STOP %s %s ref=%s now=%s (a move from the reference: answer 105a reads it against the reference at commit %s (%s); manifest %s reads %s)" % (
                                 step, k, x0, y0, cid, row[1], esc(f[2]), f[3]), k, "reference-105a", x0, y0)
                        continue
                    via = "; answer 105a's list reads it against the manifest at commit %s (%s)" % (cid, row[1]) if row else ""
                    if f[3] == "DIFF" and b1rule == "manifest":
                        stop("STOP %s %s now=%s expected=%s (a B-1 probe DIFF against its manifest; B1PROBE_RULE manifest%s)" % (step, k, esc(f[1]), esc(f[2]), via),
                             k, "manifest", f[2], f[1])
                    else:
                        lines.append("INFO %s %s %s (read %s, manifest %s%s)" % (step, k, f[3], esc(f[1]), esc(f[2]), via))
        if b1ref is not None and b1rule == "manifest":  # a probe 105a reads against the reference with no reading at all
            for p in sorted(b1ref):
                row = b1ref_row(b1ref, b1ids, p, cid)
                k = "d|b1probe|%s" % p
                if row and row[0] == "reference" and p not in readings and k not in now_e:  # (a row without a reading stops below)
                    stop("STOP %s %s (answer 105a reads it against the reference (%s), but probes-b1.txt gives it no MATCH/DIFF reading)" % (step, k, row[1]),
                         k, "reference-105a", ref.get(k, (ABSENT, ""))[0], now_e.get(k, (ABSENT, ""))[0])
        if b1rule == "manifest":  # answer 99a: every B-1 probe read against its manifest; a move that matches is recorded
            for k in sorted(x for x in now_e if x.startswith("d|b1probe|")):
                if k[len("d|b1probe|"):] not in readings:
                    stop("STOP %s %s now=%s (a B-1 probe with no MATCH/DIFF reading in probes-b1.txt; B1PROBE_RULE manifest)" % (step, k, now_e[k][0]),
                         k, "manifest", "-", now_e[k][0])
            for side, other in (("ref", ref), ("prev", prev)):
                if other is None:
                    continue
                for k in sorted(x for x in set(now_e) | set(other) if x.startswith("d|b1probe|")):
                    x0, y0 = other.get(k, (ABSENT, ""))[0], now_e.get(k, (ABSENT, ""))[0]
                    if x0 != y0:
                        lines.append("INFO %s %s %s=%s now=%s (a B-1 probe move, manifest reading %s: recorded, not judged by the list; answer 99a, carry-forward 25)" % (
                            step, k, side, x0, y0, readings.get(k[len("d|b1probe|"):], "none")))
    if kind == "b":
        for k in sorted(now_e):
            if k.startswith("b|test|") and not all_passed(now_e[k][0]):  # every result of the key passed (v13 fix 4)
                stop("STOP %s %s now=%s (part D: every test passes at both commits)%s" % (step, k, now_e[k][0],
                     " (K6: conditional Q-155-8)" if "FreeNameScanTests" in k else ""), k, "partD", "['Passed']", now_e[k][0])
                ref_ok[k] = False
        limits = partc_limits(admit)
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
                if which.startswith("--classify-ref"):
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
                    prev_judge(step, key, base_v, after_v, prev_rule, ref_ok.get(key, True), allow, lines, stop, counter, allow_used)
                    notes += counter[0]

    if "--prev-is-ref" in o:
        lines.append("# previous commit: the reference (the first commit after it); no second comparison")
    elif prev is not None:
        pkeys = sorted(set(now_e) | set(prev)) if only is None else sorted(only)
        if skip_b1:
            pkeys = [k for k in pkeys if not k.startswith("d|b1probe|")]
        if skip_sn:
            pkeys = [k for k in pkeys if not k.startswith("d|snippet|")]
        for k in pkeys:
            a = prev.get(k, (ABSENT, ""))
            b = now_e.get(k, (ABSENT, ""))
            if a[0] != b[0]:
                c = [0]
                prev_judge(step, k, a[0], b[0], prev_rule, ref_ok.get(k, a[0] == b[0]), allow, lines, stop, c, allow_used)
                notes += c[0]
    if not rerun:  # an allow row of this step that no move used (recorded only)
        for (st, key, pa, na), where in sorted(allow.items(), key=lambda kv: kv[1]):
            if st == step.split("-35c")[0] and where not in allow_used:
                lines.append("INFO %s allow row %s not used at this step (%s %s -> %s)" % (step, where, key, pa, na))
    rc = 10 if stops else 0
    lines.append("SUMMARY %s stop=%d note=%d rows=%d rc=%d" % (step, len(stops), notes, len(now_e), rc))
    return finish(folder, head, lines, stoprows, rc)


def prev_judge(step, key, a, b, rule, ref_ok, allow, lines, stop, counter, used=None):
    if rule == "reference-only":
        lines.append("NOTE %s %s prev=%s now=%s (against the previous commit, recorded: PREV_RULE reference-only)" % (step, key, a, b))
        counter[0] += 1
        return
    if rule == "admitted" and ref_ok:
        lines.append("NOTE %s %s prev=%s now=%s (against the previous commit, allowed (admitted against the reference))" % (step, key, a, b))
        counter[0] += 1
        return
    if rule == "admitted-and-predicted" and ref_ok:
        where = allow.get((step, key, a, b)) or allow.get((step.split("-35c")[0], key, a, b))
        if where:
            if used is not None:
                used.add(where)
            lines.append("NOTE %s %s prev=%s now=%s (against the previous commit, allowed (%s))" % (step, key, a, b, where))
            counter[0] += 1
            return
    why = "" if rule != "admitted-and-predicted" else ("; the new answer is not admitted against the reference" if not ref_ok else "; no allow-file row names it with both answers")
    stop("STOP %s %s prev=%s now=%s (against the previous commit, not allowed; PREV_RULE %s%s)" % (step, key, a, b, rule, why), key, "prev", a, b)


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


def cmd_stepc_admit_check(o):
    try:
        sc = read_stepc_list(o["--stepc-admit"], o["--stepc-admit-key"], o["--stepc-admit-commit"], o["--stepc-admit-msg"])
    except (Usage, OSError, KeyError) as e:
        print("STEPC-ADMIT-REFUSED %s" % e)
        return 2
    print("STEPC-ADMIT OK %s %s commit=%s key=%s message=%s" % (o["--stepc-admit"], sha256(o["--stepc-admit"]), sc["commit"], sc["key"], sc["msg"]))
    return 0


def cmd_b1ref_check(o):
    try:
        b = read_b1ref_list(o["--b1ref-list"], o.get("--b1ref-order", ""), o.get("--b1ref-probes", ""))
    except (Usage, OSError, KeyError) as e:
        print("B1REF-REFUSED %s" % e)
        return 2
    rows = sorted((w, p, rd) for p, v in b.items() for _, _, rd, w in v)
    print("B1REF OK %s %s rows=%d %s" % (o["--b1ref-list"], sha256(o["--b1ref-list"]), len(rows), " ".join("%s:%s" % (p, rd) for w, p, rd in rows)))
    return 0


def cmd_allow_check(o):
    try:
        rows = load_allow(o["--allow"])
    except (Usage, OSError) as e:
        print("ALLOW-REFUSED %s" % e)
        return 2
    print("ALLOW OK %s rows=%d sha256=%s" % (o["--allow"], len(rows), sha256(o["--allow"])))
    return 0


WARN_POS = re.compile(r"\(\d+(?:,\d+){1,3}\)")


def warning_keys(path):
    """build-warnings.txt's lines, each keyed with its (line,col) positions removed (a moved line is the same warning)."""
    keys = {}
    for line in open(path, encoding="utf-8", errors="replace"):
        line = line.rstrip("\n").strip()
        if line:
            keys.setdefault(WARN_POS.sub("", line), line)
    return keys


def cmd_warnings(o):
    step, folder, ref = o["--step"], o["--dir"], o["--ref"]
    now_p, ref_p = os.path.join(folder, "build-warnings.txt"), os.path.join(ref, "build-warnings.txt")
    hp = os.path.join(ref, "hashes.txt")
    if not os.path.isfile(now_p) or not os.path.isfile(ref_p) or not os.path.isfile(hp):
        raise Usage("warnings: %s or %s (with its hashes.txt) missing" % (now_p, ref_p))
    want = None
    for line in open(hp, encoding="utf-8"):
        s, _, p = line.rstrip("\n").partition("  ")
        if p in ("./build-warnings.txt", "build-warnings.txt"):
            want = s
    if want is None or want != sha256(ref_p):
        raise Usage("%s is not at the sum its hashes.txt lists" % ref_p)
    now, base = warning_keys(now_p), warning_keys(ref_p)
    new = sorted(k for k in now if k not in base)
    gone = sorted(k for k in base if k not in now)
    out = ["# warnings %s: %s against %s (%s); answer 92a: reading (o)'s warning stop from commit 1" % (step, now_p, ref_p, want)]
    out += ["WARNSTOP %s %s (a build warning the reference does not have; reading (o), answer 92a)" % (step, now[k]) for k in new]
    out += ["INFO %s warning at the reference, not here: %s" % (step, base[k]) for k in gone]
    out.append("WARNINGS %s now=%d ref=%d new=%d gone=%d rc=%d" % (step, len(now), len(base), len(new), len(gone), 10 if new else 0))
    with open(os.path.join(folder, "warnings-check.txt"), "w", encoding="utf-8", newline="\n") as w:
        w.write("\n".join(out) + "\n")
    if new:
        with open(os.path.join(folder, "check-step.txt"), "a", encoding="utf-8", newline="\n") as w:
            w.write("".join(l + "\n" for l in out if l.startswith("WARNSTOP ")))
            w.write("SUMMARY %s stop=%d note=0 rows=0 rc=10\n" % (step, len(new)))
        with open(os.path.join(folder, "check-step.rc"), "w") as w:
            w.write("10\n")
    print(out[-1])
    return 10 if new else 0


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
    known = {"--step", "--dir", "--ref", "--prev", "--admit", "--allow", "--prev-rule", "--b1probe-rule", "--snippets-rule", "--classify-ref",
             "--classify-ref-k", "--classify-prev", "--classify-prev-k", "--overlay-base", "--expect-keys", "--stops",
             "--timing-key", "--project", "--fqn", "--stepc-admit", "--stepc-admit-key", "--stepc-admit-commit", "--stepc-admit-msg", "--commit-id",
             "--b1ref-list", "--b1ref-order", "--b1ref-probes"}
    while i < len(argv):
        a = argv[i]
        if a in flags:
            o[a] = True; i += 1
        elif a == "--norm":
            tok, _, path = argv[i + 1].partition("=")
            o["norm"].append((tok, path)); i += 2
        elif a in known:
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
        if cmd in ("check", "timing", "warnings"):  # each writes into --dir
            confine(o["--dir"], "--dir")
        if cmd == "check":
            return cmd_check(o)
        if cmd == "stepc-class":
            return cmd_stepc_class(o)
        if cmd == "stepc-admit-check":
            return cmd_stepc_admit_check(o)
        if cmd == "allow-check":
            return cmd_allow_check(o)
        if cmd == "b1ref-check":
            return cmd_b1ref_check(o)
        if cmd == "timing":
            return cmd_timing(o)
        if cmd == "warnings":
            return cmd_warnings(o)
        raise Usage("unknown command " + cmd)
    except (Usage, KeyError, IndexError) as e:
        print("check-step-v13.py: %s" % e, file=sys.stderr)
        return 2


if __name__ == "__main__":
    sys.exit(main())
