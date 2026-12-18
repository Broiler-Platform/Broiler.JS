"""Builds facts-3a.md (RB-2b, paper only). Every quote is cut mechanically from its source and checked here; no quoted
byte is retyped. Read-only `git show` only. Run: python3 -I gen_facts3a.py <out>"""
import subprocess, sys, hashlib, re

OUT = sys.argv[1]
JS = "/home/user/broiler.js"; JSC = "18345e2b"; BASE = "783e5759"
SP = "/tmp/claude-0/s/800530948112/scratchpad"
TR = SP + "/rebuild/src/transcript-extract.txt"
SEED = SP + "/rebuild/src/session-context-seed.md"
REC = SP + "/rebuild/out/recovered/b1c2r-run-report.md"
RECON = SP + "/sjl-rest2/common-rules-1118-reconstructed.md"
REPLAN = SP + "/sjl-rest2/b1-replan-draft.md"
RB2A = SP + "/sjl-rest2/s155/rb2a/"
Y04 = SP + "/sjl-rest2/s155/rb2b/work/facts3a/y04.js"

_c = {}
def git_lines(commit, path):
    k = (commit, path)
    if k not in _c:
        b = subprocess.run(["git", "-C", JS, "show", f"{commit}:{path}"], check=True, capture_output=True).stdout
        _c[k] = b.decode("utf-8").split("\n")
    return _c[k]
def file_lines(p):
    if p not in _c:
        _c[p] = open(p, encoding="utf-8").read().split("\n")
    return _c[p]
def sha_file(p): return hashlib.sha256(open(p, "rb").read()).hexdigest()

FENCE = "~~~~~"
out = []
def w(s=""): out.append(s)
def _block(tag, text):
    assert FENCE not in text, tag
    w(tag); w(""); w(FENCE + "text"); w(text); w(FENCE); w("")
def _rng(a, b): return f"L{a}" if a == b else f"L{a}-L{b}"

# transcript: whole line, excerpt, range
def T(n, sub=None, note=""):
    L = file_lines(TR)
    if sub is None:
        _block(f"[VERBATIM transcript L{n}]" + (f" ({note})" if note else ""), L[n-1]); return
    assert sub in L[n-1], (n, sub[:80])
    _block(f"[VERBATIM transcript L{n}, excerpt]" + (f" ({note})" if note else ""), sub)
def TR2(a, b, note=""):
    L = file_lines(TR)
    _block(f"[VERBATIM transcript L{a}-L{b}]" + (f" ({note})" if note else ""), "\n".join(L[a-1:b]))
# transcript Read-tool output: strip the "<n>\t" prefix of each line
def TP(a, b, note=""):
    L = file_lines(TR); got = []
    for x in L[a-1:b]:
        m = re.match(r"^(\d+)\t", x); assert m, (a, b, x[:40]); got.append(x[m.end():])
    _block(f"[VERBATIM transcript {_rng(a, b)}] (Read output; the Read tool's line-number prefixes removed" +
           (f"; {note}" if note else "") + ")", "\n".join(got))
# transcript grep -n output of the records file: strip "<rules line>:"
def G(n, rl, note=""):
    L = file_lines(TR); p = f"{rl}:"
    assert L[n-1].startswith(p), (n, rl)
    _block(f"[VERBATIM transcript L{n}] (rules line {rl} as `grep -n` printed it; grep's `{p}` prefix removed" +
           (f"; {note}" if note else "") + ")", L[n-1][len(p):])
# recovered whole B-1c2r report
def RR(a, b=None, note=""):
    L = file_lines(REC); b = b or a
    _block(f"[RECOVERED b1c2r-run-report.md {_rng(a, b)}]" + (f" ({note})" if note else ""), "\n".join(L[a-1:b]))
def RRX(n, sub, note=""):
    L = file_lines(REC); assert sub in L[n-1], (n, sub[:80])
    _block(f"[RECOVERED b1c2r-run-report.md L{n}, excerpt]" + (f" ({note})" if note else ""), sub)
def M(path, a, b=None, note=""):
    L = git_lines(JSC, path); b = b or a
    _block(f"[MERGED {path}@{JSC} {_rng(a, b)}]" + (f" ({note})" if note else ""), "\n".join(L[a-1:b]))
def MX(path, n, sub, note=""):
    L = git_lines(JSC, path); assert sub in L[n-1], (path, n, sub[:60])
    _block(f"[MERGED {path}@{JSC} L{n}, excerpt]" + (f" ({note})" if note else ""), sub)
def CODE(path, a, b=None, note=""):
    L = git_lines(BASE, path); b = b or a
    _block(f"[CODE {path}@{BASE} {_rng(a, b)}] [checked 2026-12-11]" + (f" ({note})" if note else ""), "\n".join(L[a-1:b]))
def S(a, b=None, note=""):
    L = file_lines(SEED); b = b or a
    _block(f"[SUMMARY session seed {_rng(a, b)}]" + (f" ({note})" if note else "") +
           " (quoted byte-exact from the seed; its content is the session's paraphrase, not a lost text)", "\n".join(L[a-1:b]))
def RL(a, b=None, note=""):
    L = file_lines(RECON); b = b or a
    _block(f"[RECORDS-AFTER-LOSS common-rules-1118-reconstructed.md {_rng(a, b)}]" + (f" ({note})" if note else ""), "\n".join(L[a-1:b]))
def RPX(n, sub, note=""):
    L = file_lines(REPLAN); assert sub in L[n-1], (n, sub[:60])
    _block(f"[DRAFT b1-replan-draft.md L{n}, excerpt] (the rebuild's re-plan draft; decides nothing" + (f"; {note}" if note else "") + ")", sub)
def RAX(f, n, sub, note=""):
    L = file_lines(RB2A + f); assert sub in L[n-1], (f, n, sub[:60])
    _block(f"[DRAFT rb2a/{f} L{n}, excerpt] (a draft of this redo, not a record; decides nothing" + (f"; {note}" if note else "") + ")", sub)
def RA(f, a, b, note=""):
    L = file_lines(RB2A + f)
    _block(f"[DRAFT rb2a/{f} {_rng(a, b)}] (a draft of this redo, not a record; decides nothing" + (f"; {note}" if note else "") + ")", "\n".join(L[a-1:b]))

E = "docs/evidence/sjl-15-001/"
CORR = E + "cutover/predeclared/a0/corr/correspondence.tsv"
PRED = E + "cutover/predeclared/a0/list/predeclared.md"
D06 = E + "decision-rule-revised-2026-12-06.md"
README = E + "README.md"

# ---- checks made before writing ----
assert sha_file(TR) == "5a3b4c3a1708ac60f6f928a6948f46099cfa8d51c76dfac25d018f5993dbe32d"
assert sha_file(SEED) == "1749c4fb2c97dcde659cda5f386010d2ba372d7a44973a5f410b24c8342ba650"
assert sha_file(REC) == "b4dd1ef92ca7c2ba6dd61eddca170e39031f5fa35b9e3f90cd18f21da5f9680b"
assert "b4dd1ef92ca7c2ba6dd61eddca170e39031f5fa35b9e3f90cd18f21da5f9680b  b1c2r-run-report.md" == file_lines(TR)[224]
nondocs = subprocess.run(["git", "-C", JS, "diff", "--name-only", BASE, JSC, "--", ".", ":!docs"], check=True,
                         capture_output=True).stdout.decode()
assert nondocs == "", nondocs
y04 = open(Y04, encoding="utf-8").read()
assert y04.rstrip("\n") in file_lines(TR)[1023]
Y04SHA = sha_file(Y04)
node = subprocess.run(["node", SP + "/sjl-rest2/s155/rb2b/work/facts3a/oracle.js", Y04], check=True, capture_output=True).stdout.decode()
nodever = subprocess.run(["node", "--version"], check=True, capture_output=True).stdout.decode().strip()
assert node == "undefined:function\nundefined:function\n", node
assert nodever.startswith("v22."), nodever
PL = file_lines(TR)[1499]; PROBE = PL[PL.index("Probe `"):PL.index(" No population reaches this")]
PROBESHA = sha_file(SP + "/sjl-rest2/s155/rb2b/work/facts3a/cs4-probe.js")
assert open(SP + "/sjl-rest2/s155/rb2b/work/facts3a/cs4-probe.js", encoding="utf-8").read().rstrip("\n") in PROBE
np = subprocess.run(["node", SP + "/sjl-rest2/s155/rb2b/work/facts3a/oracle-print.js", SP + "/sjl-rest2/s155/rb2b/work/facts3a/cs4-probe.js"], check=True, capture_output=True).stdout.decode()
assert np == "6:function:true:function:function\n", np
RECON_SHA = sha_file(RECON); REPLAN_SHA = sha_file(REPLAN)

# ====================================================================================================================
w("# SJL-15.5, commit 3a (c3a2, c3a3, c3a4, committed as `efc1ecee`): every surviving fact (RB-2b records reading)")
w("")
w("**What this file is** [S]. Written on 2026-12-11 (stage RB-2b of the SJL-15.5 B-1 redo, paper only), **after the lost")
w("B-1 runs were seen** (B-1r to B-1c2s; the container loss of 2026-12-10/11), under the owner's answers 87a to 99a. It")
w("collects, from the surviving records, what can be known about commit 3a: its route, its candidates and retakes")
w("(c3a2, c3a3, c3a4), its patches, residuals and snippets, its step answers, and the readings and carry-forwards that")
w("touch it, so that the redo's fresh paper design of 3a (87a) can re-derive it. **It is not the lost design-3a-74a.md,")
w("fix plan, patch, brief, report or record, and must never be presented as one.** Where it says what a fact means for")
w("the redo, that is this reading's [inference] and decides nothing. Owner-reserved points are drafted in section 15 as")
w("questions; the one drafted there is now numbered `Q-155-58` (renumbered 2026-12-11 at RB-2b's fix round 2: NEXT_Q")
w("Q-155-57 is RB-1b's question; this draft is superseded by `design-3a.md` section 10's Q-155-58). Nothing here is asked, admitted or decided.")
w("")
w("**Tags.** `[VERBATIM transcript Lx]`: byte-exact from the partial transcript extract")
w(f"(`rebuild/src/transcript-extract.txt`, sha256 `{sha_file(TR)}`), a whole line, a range or an excerpt")
w("of one; a JSON-escaped line is quoted raw, so `\\n` and `\\\"` may appear; the note says what mechanical step was applied (a")
w("grep or Read prefix removed) and nothing else was changed (in tables, a bare `Lx` is a transcript line and `RR Lx` a")
w("line of the recovered B-1c2r report). `[RECOVERED b1c2r-run-report.md Lx]`: byte-exact from")
w(f"`rebuild/out/recovered/b1c2r-run-report.md`, the whole B-1c2r report (sha256 `{sha_file(REC)}`, the sum the")
w("transcript attests at L225 for `s155/b1c2r-run-report.md`); its line numbers are the report's. `[MERGED <path>@18345e2b")
w("Lx]`: byte-exact from Broiler.JS `main` by `git show`. `[CODE <path>@783e5759 Lx]`: byte-exact from the redo's base by")
w("`git show` (783e5759 equals 18345e2b outside `docs/` [checked 2026-12-11]); code, not a record. `[SUMMARY session seed")
w(f"Lx]`: the seed's paraphrase (sha256 `{sha_file(SEED)}`), never a lost text.")
w("`[RECORDS-AFTER-LOSS ...]`: the original records written after the loss (the reconstruction's last section, sha256 of")
w(f"the file now `{RECON_SHA}`). `[DRAFT ...]`: a draft of this redo or of the rebuild (re-plan sha256")
w(f"`{REPLAN_SHA}`), not a record. `[LOST]`: known to have existed, text in no surviving source. `[inference]`:")
w("this reading's, deciding nothing. `[checked 2026-12-11]`: established here with read-only `git`, `python3 -I` or node")
w("v22. Every quote sits in a `~~~~~` fence and was cut by `rb2b/work/facts3a/gen_facts3a.py` from its source and asserted")
w("against it.")
w("")
w("**Naming trap** [inference, from the cited paths]: the lost scratch folder `s155/b1c2/` held 3a's fix plan (`fix-plan.md`,")
w("`src-after-patches.sha256`, engine copies), and `s155/b1c3/` the y04 trace; neither is the 3b launches B-1c2/B-1c2r/B-1c2s.")
w("The launches of 3a are B-1c1 (as [inference]), B-1c1-2 (c3a2), B-1c1-3 (c3a3) and, by [inference], B-1c1b (c3a4).")
w("")

# ---- 0
w("## 0. Sources read, and the checks made")
w("")
w("- The reconstruction `sjl-rest2/common-rules-1118-reconstructed.md` (whole), the re-plan draft's 3a rows, the loss")
w("  inventory, the transcript extract (every line naming 3a, c3a*, y04, the patches or the residuals), the seed, the")
w("  recovered B-1c2r report (whole) and B-1c2s response draft and partial report, Broiler.JS 18345e2b's merged records")
w("  (`correspondence.tsv`, `predeclared.md`, the 12-06 dated file, the README's 59b), the rb2a drafts (`design-1-1c.md`,")
w("  `design-2.md`, the 89a dated-text draft) and code at 783e5759.")
w("- **Checks [checked 2026-12-11]:** the transcript, seed and recovered report hash to the sums above, and the recovered")
w("  report's sum equals the one the transcript prints at L225; `git diff --name-only 783e5759 18345e2b -- . ':!docs'` is")
w(f"  empty; y04's program text, cut from transcript L1024 into `rb2b/work/facts3a/y04.js` (sha256 `{Y04SHA}`), was run")
w(f"  by node {nodever} as a Script (`rb2b/work/facts3a/oracle.js`: `vm.runInContext` in a fresh context, then")
w("  `vm.Script.runInThisContext`); both printed `undefined:function` (section 5.3). Nothing was built or run otherwise.")
w("")

# ---- 1
w("## 1. The objects and attempts of 3a, in order")
w("")
w("| Step | Object / id | What happened | Sources |")
w("|---|---|---|---|")
w("| B-1r | 3a's first draft (id [LOST]) | stopped on the 3a route; B-1r drafted Q-155-28; answered 74a | seed L24-25; L816 (section 3) |")
w("| B-1c1 [inference: 3a's first gated launch after 74a] | candidate from `s155/b1/c3a/src` [inference] (id [LOST]) | step c failed at 8.1x, its 35c rerun passed; 75a then governed 3a's retakes | L2035, L1554, L954 (sections 4, 9.1) |")
w("| B-1c1-2 (c3a2) | dev object `0f22f5c0` over R1 `4aeeedae`; source `s155/b1/c3a/src` = src-after-patches `c1da3e4e` (patches 01, 02) | three development checks; stopped on y04 (object:function); answered 76a | L1023-L1024, L820 (section 5) |")
w("| y04 trace | workflow `sjl155-3a-y04-trace` (run `wf_369dd45d-a0c`), output folder `s155/b1c3/` | patch 03 `2faa974b`; answered 77a | L889, L1008-L1065, L821 (sections 5, 6) |")
w("| B-1c1-3 (c3a3) | candidate id [LOST]; report `s155/b1c1-3-report.md` `bec44d5a` | step c passed at the first taking; step-d stop, Q-155-7 at 3a; answered 78 (78a/78b [LOST]) | L822, L823, L2035 (section 7) |")
w("| c3a4 (launch named B-1c1b by [inference]) | committed as 3a `efc1ecee4e0bfb3d48abdaf84cc904cc2d382c0e`; candidate id, tree and message [LOST] | step c passed at the first taking; steps a-e kept as `b1/c3a4/{a, b, c, d, e-*}`, A3_PREV of 3b | seed L26-27; RR L17, L39 (section 9) |")
w("| R2 | `b5869e9bade3bf06c8afba5da6a25b8626c2492e`, parent `efc1ecee` | records commit over 3a, five docs paths | RR L17-L19 |")
w("")
S(14, 17, "the lost commits; R2's parent is 3a")
S(24, 27, "3a's history as the session summarised it")
RR(16, 24, "B-1c2r re-entry at R2: R2's parent is 3a's full id; R2 changed only docs; the freeze diffs at 3a")
RRX(51, "- **Item 4 grep:** no path any step reads was changed by B-0, R1, 3a or R2.")
T(1023, "= the 16 compiler files of dangling dev object 0f22f5c0 over 4aeeedae in /home/user/js-sjl155; engine and runtime are as at 4aeeedae",
  "the y04-trace workflow's context: 3a's development object sat over R1")
w("[inference] 3a sat over R1 `4aeeedae` (the dev object above), and R2 over 3a; the commit's own parent line is [LOST].")
w("")

# ---- 2
w("## 2. The rows 3a takes")
w("")
w("### 2.1 What the merged records give commit 3, and the split into 3a, 3b, ...")
w("")
M(D06, 53, note="reading (s): commit 3's rows and the consecutive commits 3a, 3b, ...; readings (t) and (u)")
M(D06, 51, note="answer 53b, which 74a's route follows ('read the model's answer, not the compiler's own test')")
M(README, 1383, 1387, "the README's lead-in to answers 59a-59c: 59b is to be recorded in 3a's cut-over record")
M(README, 1391, 1393, "answer 59b (Q-155-27, commit 3a): the AB1 alias walk, 'Keep the walk, recorded'")
w("[inference] 59b's record is to be made in 3a's cut-over record \"when that commit is made\"; that cut-over record, if")
w("R1/R2 or 3a carried it, is [LOST].")
w("")
w("### 2.2 Which rows were 3a's, in the records' words")
w("")
T(816, "3a route, row RS2", "74a's header names the row")
T(1023, "RS2 'arguments' bindings for block functions named arguments, arrow eval shadows, rule (b) eval registration, with lowering",
  "the y04-trace workflow's description of 3a's content")
RRX(52, "- **Item 5:** R2's README gives the rest of RS2, RS1 and RS3 to commit 3b, and names F5 and X4.")
RRX(108, "- **Rows:** RS1's `GetVariable` half, the rest of RS2, and RS3, under design-3b.md as design-3b-rev.md revises it.", "3b's rows")
w("[inference] So 3a took part of RS2 (the `arguments` bindings of block functions named `arguments`, arrow eval shadows,")
w("rule (b) eval registration), and by 59b the AB1 alias walk; whether 3a also took RS1's other half (not `GetVariable`) or any")
w("other row of reading (s) is not said by any surviving line [LOST]. R2's README text is [LOST].")
w("")
w("### 2.3 The correspondence rows 3a's records touch (merged, field 5 = the commit that moves the row)")
w("")
M(CORR, 6, note="the header row")
for n in (12, 15, 17, 19, 20, 21, 22):
    M(CORR, n)
w("### 2.4 The flagged differences 3a's records touch (predeclared list, section 7)")
w("")
M(PRED, 177, note="K1, AB1")
M(PRED, 181, note="K5, FF5")
M(PRED, 190, note="K14: y04 is in its window-1 list")
M(PRED, 54, note="K1, K13, K14 at part A")
M(PRED, 171, note="window 1's probe families: 'no move' but under K14")
RRX(118, "The K14 family was at 3a's answers.", "at c3b2-dev1, window 1")
T(47, "d2-18 object-&gt;number; K5/K14 unmoved?", "the B-1c2r design lens, as launched; HTML-escaped in the extract")

# ---- 3
w("## 3. Answer 74a (rules line 394) and the session readings at rules lines 399, 402 and 410")
w("")
w("The question (Q-155-28, drafted at B-1r) and its header: [LOST]. 74a carries \"as its surviving words read\" (88a,")
w("section 12).")
w("")
G(816, 394)
G(817, 399, "a session reading under 74a/76a; its enclosing block header [LOST]")
G(818, 402)
G(819, 410)
w("[inference] Lines 399-410 come between 74a (394) and 76a (414), so they were recorded while 3a ran under 74a (B-1c1 and")
w("B-1c1-2). F9-R (402) is \"retired\" by 76a's header (section 5); R-3 (e), X3-K and X3-N (410) stay residuals through")
w("77a and 78 (sections 6-8).")
w("")

# ---- 4
w("## 4. Answer 75a [LOST] and 3a's step c")
w("")
w("75a's text is [LOST]; the seed and one quotation remain:")
w("")
T(954, "75a: 'If the timing test fails at c3a2's step c and again at its 35c rerun, that is a stop'",
  "the session quoting 75a in the paper-retake workflow wc1kv9qkx; not provably byte-equal to the lost line")
S(70, 71, "75a in the seed's list of answers known only by reference")
T(1885, "\"75a is not extended to later commits\", 80a", "the B-1c2s response draft, never accepted")
w("[inference] 75a was given before c3a2 ran (it names c3a2's step c) and after a step-c event at 3a; the only 3a step-c")
w("failure on record is B-1c1's (section 9.1). Under 88a a lost text is not applied, and 90a now governs step c of the")
w("redo's 3a (section 12).")
w("")

# ---- 5
w("## 5. c3a2, the y04 stop and answer 76a (rules line 414)")
w("")
w("### 5.1 Answer 76a")
w("")
G(820, 414)
w("The question as asked (its number [LOST]; [inference] the y04-trace verifier's \"owner decision beyond Q-155-33\",")
w("L1063, suggests Q-155-33 was the question of that time, which no line confirms): [LOST].")
w("")
w("### 5.2 c3a2's state and y04 as the y04-trace workflow recorded them")
w("")
w("The workflow `sjl155-3a-y04-trace` (script `sjl155-3a-y04-trace-wf_369dd45d-a0c.js`, listed at L889; its first 60")
w("lines printed with `cut -c1-1500`, so L1023-L1024 and L1046 end where the cut fell). Its other 3a workflows are named")
w("only:")
w("")
TR2(889, 891, "the session's list of earlier workflow scripts: the 3a ones")
TR2(1008, 1010, "the workflow's name and description")
T(1021, note="its output folder")
T(1022, note="PAPER ONLY rule of that workflow")
T(1023, note="the context: 3a's content, design, fix plan, window-1 table, candidate source")
T(1024, note="c3a2's stop, y04's program text, the diagnostics; cut at 1500 characters by the printing command")
TR2(1036, 1039, "the two tracer angles")
T(1046, "If an in-CMP fix exists: ${OUT}/patches/03-*.diff (unified, -p1, against the layout of ${S}/s155/b1/c3a/src, applied AFTER the current state, which already contains patches 01 and 02)",
  "the writer's task: patch 03 applies after 01 and 02")
T(1046, "Write ${OUT}/fix-plan-03.md: the change, design addendum A4 (and the A2' wording nit: \"a non-simple parameter list\" where A2' says \"a separate VariableEnvironment\")",
  "fix plan 03, addendum A4, the A2' nit")
T(1046, "Write the new snippets to ${OUT}/snippets-c3a3/ with ${OUT}/snippets-c3a3.sha256 and ${OUT}/snippets-c3a3.expected-rows.tsv (name, predicted, note with commit 2 [inference] and edition and direction).")
T(1046, "Also draft ${OUT}/brief-c3a3-delta.md: numbered edits against ${S}/s155/brief-b1c1-2.md (sha256 bc4ba01689f152e25165c6f9ffc4a2f36f655e95f7cce10b5e3f8a7a2179badd)")
TR2(1052, 1056, "the three review lenses")
T(1063, "Check: (1) the stated root cause from source, re-deriving y04 and every diag output yourself; (2) if a patch exists: it applies after 01 and 02 on a fresh copy with no fuzz and matches src-after-patch03.sha256; changes stay in CMP;",
  "the verifier's first checks")
w("The workflow's results (`y04-cause.md`, the traces, the judge, `patches/03-*.diff`, `src-after-patch03.sha256`,")
w("`fix-plan-03.md` with addendum A4, `snippets-c3a3/`, `brief-c3a3-delta.md`, the reviews, fixer and verifier): [LOST]; only")
w("77a's header (section 6) says what they found.")
w("")
w("### 5.3 y04 and the diagnostics, collected")
w("")
w("| Item | Answer | Source |")
w("|---|---|---|")
w("| y04 at c3a2 (dev object `0f22f5c0`) | `object:function` in all three checks | L820, L1024 |")
w("| y04 at commit 2 | `undefined:function` | L820, L1024 |")
w("| y04: design, fix-plan prediction, edition | `function:function` | L820 (\"design and edition\"), L1024 |")
w("| direction at c3a2 | \"neither, outside the recorded residuals\" | L820 |")
w("| diag-11 (indirect eval of y04), diag-19 (plain Script) | `object:function` | L1024 |")
w("| diag-18 (y04 as direct eval at a Script's top level) | `function:function` | L1024 |")
w("| diag-16 (`f(7,8)`) | `object2:function` (\"the first read reaches f's own arguments object\") | L1024 |")
w("| diag-01/12, -02/13, -03/14, -04/15 | passing variants (answers not given) | L1024 |")
w("| diag sources, `expected-rows.tsv`, outputs | [LOST] (`s155/b1/c3a2/diag-dev2/`, `diag-dev3/`, `b1/dev/c3a2-dev2/`, `c3a2-dev3/`) | L1024 |")
w(f"| y04 under node {nodever} [checked 2026-12-11] | `undefined:function` (both runs) | `rb2b/work/facts3a/y04.js` |")
w("")
w("**The oracle differs from the recorded edition answer** [checked 2026-12-11; reading: inference]. node v22 gives")
w("`undefined:function`, commit 2's answer, not the `function:function` the records give for the design and the edition.")
w("The y04-trace workflow said \"node is the edition oracle; note V8's known deviations\" (L1022). The model at the base")
w("documents the reading under which the first read sees the outer arrow's `arguments` binding that its block function's")
w("evaluation created (an arrow's var environment holds no `arguments`, so the block function's SetMutableBinding creates")
w("it), which gives `function:function`:")
w("")
CODE("Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticModel.cs", 1160, 1167, "DynamicReason.BlockFunction")
w("[inference] node's `undefined` first read fits a var binding of `arguments` made at FunctionDeclarationInstantiation in")
w("the inner arrow (no exception for the name `arguments`), that is, a V8 deviation on this shape; this reading does not")
w("settle which answer the edition gives, and the redo's 3a design must cite the clause for each K14-shaped expected answer")
w("rather than take node's (section 15).")
w("")

# ---- 6
w("## 6. Answer 77a (rules line 417): y04's cause and patch 03")
w("")
G(821, 417)
w("### 6.1 Patches 01, 02 and 03: every surviving statement of their effect")
w("")
w("| Patch | Id / sum | Effect, in the records' words | Sources |")
w("|---|---|---|---|")
w("| 01 | [LOST] | contains a \"skip\" (\"an in-CMP option exists that reverses part of patch 01's skip\"); [inference] the alias skip 53b names (\"skips an Annex B alias for a block function named `arguments` in a non-arrow function\"), as read under 53b; not confirmed by any line | L821; 12-06 L51 |")
w("| 02 | [LOST]; a revision workflow `sjl155-3a-patch02-rev-wf_8c5a2673-1c0.js` existed | [LOST] | L890 |")
w("| 01 + 02 | src-after-patches `c1da3e4e` (16 CMP files; `s155/b1c2/src-after-patches.sha256`) | c3a2's source = `s155/b1/c3a/src`; fix plan `s155/b1c2/fix-plan.md` (`464e071a`) section 9 (A1, A2', A3) amends design-3a-74a.md (`915e2baa`) | L1023, L1046 |")
w("| 03 | `2faa974b`, one CMP file | \"resolves the tail call inside the frame-pop try for holders with a direct eval or with within\"; makes c3a3-12 (program-scope walk) and c3a3-07 (X3-K tail form) | L821 |")
w("")
w("The patches' texts, the 16 files' sums and design-3a-74a.md, fix-plan.md (A1, A2', A3), fix-plan-03.md (A4) and")
w("`r5-rev2-table.md` (the design's window-1 table; y04 at its line 260) are [LOST] (loss inventory, 3a's row).")
w("")

# ---- 7
w("## 7. c3a3, its step-d stop and Answer 78 (rules lines 424-428)")
w("")
G(822, 424)
w("78a and 78b: [LOST] (between rules lines 424 and 428). One sub-bullet survives:")
w("")
G(823, 428)
T(525, "Q-155-7 keeps its number, as at 3a (answer 78 was 'Q-155-7 at 3a').", "a B-1c2r lens")
w("Also [LOST]: `s155/b1c1-3-report.md` (`bec44d5a`), its three reviews, fixer and verifier, the fixer's corrected Q-155-7")
w("text (per-file names, o01-o04, \"the three-answer residual table\", the engine options) and the 2026-12-09 dated row (w15)")
w("that 78b admitted [inference from the seed's \"w15 row of 2026-12-09 under 78b\" and 79a's \"superseding its 2026-12-09 row")
w("under 78b\"]. Under 88a, 78a/78b are not applied from a summary (section 12).")
w("")

# ---- 8
w("## 8. Residuals, with every surviving snippet answer")
w("")
w("| Residual | What the records say | Snippets | Snippet answers | Status at the loss |")
w("|---|---|---|---|---|")
w("| F9-R | \"accepted as an R-3 residual for 3b (a latent away move, no window-1 probe)\" (rules line 402) | [LOST] | [LOST] | \"F9-R retired\" (76a, rules line 414) |")
w("| R-3 (d) | listed \"with their answers\" at 76a | [LOST] | [LOST] | listed at 76a; absent from 78's list (rules line 428) [inference: settled or folded, not said] |")
w("| R-3 (e) | \"accepted for 3b as recorded latent away moves\" (rules line 410) | within c3a2-16 to c3a2-18 [which one: LOST] | [LOST] | \"stay residuals for 3b or later engine work under 77a\" (rules line 428) |")
w("| X3-K | as R-3 (e) (rules line 410); \"X3-K tail form c3a3-07 (made by patch 03)\" (77a) | within c3a2-16 to -18; c3a3-07 | [LOST] | \"X3-K both forms\" stay residuals (rules line 428) |")
w("| X3-N | as R-3 (e) (rules line 410) | within c3a2-16 to -18 | [LOST] | stays a residual (rules line 428) |")
w("| F5 | listed at 76a; R2's README names it; the 3b message names it (carry-forward 42's grep hits \"lines 54, 58, 74 and 81 (F5 and X4)\"); 79a's not-taken option \"Keep F5 out of 3b (F5 to a later commit, reopening 78b)\" | [LOST] | [LOST] | given to 3b [inference from 79a's not-taken option and R2's README] |")
w("| X4 | listed at 76a; \"X4 stay residuals for 3b or later engine work under 77a\" (rules line 428); R2's README and the 3b message name it | [LOST] | [LOST] | a residual for 3b or later engine work |")
w("| RS2 escape | \"predates patch 03; an in-CMP option exists that reverses part of patch 01's skip\" (77a); not taken at 77a (\"Add escape fix, then retake\") | c3a3-10, c3a3-11 | [LOST] | a known wrong answer to Q-155-7 at step d (77a); a residual (rules line 428) |")
w("| program-scope walk | c3a3-13 \"predates\" patch 03; c3a3-12 \"made by patch 03; engine fix only\" (77a) | c3a3-12, c3a3-13 | [LOST] | as RS2 escape |")
w("")
w("Every residual is \"away\" or \"latent away\" and lies outside window 1, the corpus and the tests (rules lines 402, 410,")
w("417, 428). The one surviving observation of a 3a residual snippet is c3a2-16 used as a control at 3b:")
w("")
RRX(122, "- M1's controls first: 3b-12 to 3b-18, c3a2-16, and window-1 v09, w04 and w18 were all EQUAL.",
    "c3b2-dev1 against c3b-dev1; c3a2-16's answer itself is not given")
w("Snippet texts and answers of c3a2-01..18, c3a3-01..13 and the D2 set (\"D2 snippet answers\", rules line 402): [LOST]. Of")
w("D2 only d2-18's answer survives (section 9.3).")
w("")

# ---- 9
w("## 9. Step answers")
w("")
w("### 9.1 Step c at 3a")
w("")
T(2035, "History: commit 2 failed both takings (8.9x, then 9.5x) and passed its third after the 72a measurement. B-1c1 (8.1x) and B-1c2 (9.5x) failed and then passed their reruns. c3a3, c3a4 and c3b2 passed at the first taking.",
  "Q-155-43 as asked, 2026-12-10T20:40:19Z")
T(1554, "\\\"History: step c failed then passed at its rerun at B-1c1 (8.1x) and B-1c2 (9.5x), and passed at the first taking at c3a3, c3a4 and c3b2.\\\"",
  "a B-1c2s lens quoting the drafted question")
w("[inference] B-1c1 is read as 3a's first gated launch (8.1x, then a passing rerun); the launch's candidate, its other steps")
w("and how it ended are [LOST]. c3a2 took no gated step (76a's not-taken option \"c3a2's seven gated steps taken on the")
w("current code\").")
w("")
w("### 9.2 c3a3")
w("")
w("Step c passed at the first taking (9.1). Its step d stopped at Q-155-7 (section 7). Its other step answers, its")
w("candidate and its folder are [LOST].")
w("")
w("### 9.3 c3a4 = 3a: steps a to d, as the 3b baseline")
w("")
RR(36, 40, "the baselines B-1c2r checked")
RR(145, 149, "3b's steps against c3a4: A3_PREV and steps a-c")
T(477, "A3_PREV=b1/c3a4 throughout. A3_PREV_LABEL follows 3a's map (a, b, c, d, e-eval-neg, e-annexb-neg); A3_A_LABEL=a; B1_LABEL unset.",
  "the B-1c2r gate lens; 3a's label map as far as 3b used it")
RR(150, 155, "step d at c3b2 against c3a4/d (the implementer's text; corrected by C below)")
RR(410, 415, "the fixer's correction C: c3a4/d had 265 NOTE lines, its lines 134-265 the 132 previous-commit NOTEs against commit 2")
T(429, "lines 134-265 of c3a4/d (132 'against the previous commit, allowed' NOTEs, 3a's moves against commit 2) replaced by 4 new NOTEs against 3a. The NOTE count goes from 265 to 141.",
  "the B-1c2r design lens, report line 253")
T(743, "141 NOTE lines (3a had 265)", "the B-1c2r verifier, report line 557")
G(824, 447, "79a: gives 3a's answers for its four rows and d2-18")
T(433, "window 1 differs from c3a4/d on exactly four rows: y03 x2 and w06 (number:number to number:function), and w15 (false:false to true:fn). engine-vectors, probes-b1 and the bundle probes are cmp-equal to c3a4/d's. That leaves the K14 family (window-1 rows) and K5 (vectors and bundle) unmoved.",
  "the B-1c2r design lens notes")
RRX(382, "Also o01-o04, toward the edition but outside the list check, as at 3a.", "fixer redraft A")
w("Collected for c3a4/d [the answers are the sources'; the reading of what each NOTE meant is inference where marked]:")
w("")
w("| Item at c3a4/d | Answer | Source |")
w("|---|---|---|")
w("| NOTE lines | 265 | RR L415, L743 |")
w("| previous-commit NOTEs (\"against the previous commit, allowed\", 3a's moves against commit 2) | 132, at lines 134-265 (not 133) | RR L413, L429 |")
w("| STOP lines | [LOST] at c3a4/d; [inference] 0 (3a was committed) | - |")
w("| w15 reference-side NOTE | `(78b)` | RR L412 |")
w("| w06 (`s06/wprobes`) | `number:number` | rules line 447; L433 |")
w("| y03 (`s04/fix/probes`, `s05/probes`) | `number:number` | rules line 447; L433 |")
w("| w15 (`s06/wprobes`) | `false:false` | rules line 447; L433 |")
w("| d2-18 | `object` | rules line 447; L433 (\"d2-18 moved from object to number\", at c3b2) |")
w("| window-1 toward files | 59 (\"3a's 59 toward files\") | RR L155 |")
w("| K14 family (window 1) | \"3a's answers\" (values [LOST]) | RR L118 |")
w("| o01-o04 (b1 probes) | toward, outside the list check (carry-forward 25) | RR L382 |")
w("| b1 probes | [inference] 12 MATCH: c3b2/d's `probes-b1` answers, 12 MATCH, are cmp-equal to c3a4/d's | RR L155 |")
w("| engine vectors, bundle probes | cmp-equal to c3b2/d's; values [LOST] | RR L155, L433 |")
w("")
w("Under 89a, every window-1 row above (w06, y03, w15, the K14 family, the 59 toward files) is not taken at the redo's step d.")
w("")
w("### 9.4 c3a4 = 3a: the e steps")
w("")
RR(389, 392, "fixer redraft A: the populations, e-class 'at 3a'")
RR(405, 408, "fixer correction B: e-eval equal to 3a; e-class at 3a")
T(1698, "Populations are taken from b1/c3a4 test262.json: e-eval 347 files/694 rows, e-annexb 1051/2102, e-class 2962/5924.",
  "the B-1c2s verifier")
T(1698, "Negative counts: 6/18/706.\\n\\nRule check: reach files take 3a's status; other files keep c3b2's (3a's for e-class). This gives 660/34, 1999/99/4 and 5144/747/33. These equal 3a and the reference (ref == c2 == c3a4 at all three steps)",
  "the B-1c2s verifier")
T(1520, "the predicted column of work/scan/predicted-e-steps-c3b3.tsv equals c3a4's status on all 8720 rows (2102/694/5924; I checked it against each test262.json, 0 mismatches).",
  "a B-1c2s lens")
T(1300, "- Over those 112 files (224 rows): c3b2 has 16 failed, 168 passed and 40 skipped; 3a and the reference have 184 passed and 40 skipped.",
  "the B-1c2s judge, report line 78")
T(1520, "Exact reach: 8 direct eval-code failing files + 8 indirect twins + 48 global-code files = 64 files, 128 rows, all passed at 3a and the reference.",
  "a B-1c2s lens")
RR(157, 160, "the 16 e-annexb rows: passed at the reference, commit 2 and 3a")
T(1586, "Predicted e-step counts match c3a4's and ref's test262.json: 694 (660/34), 2102 (1999/99/4) and 5924 (5144/747/33). c3b2's e-annexb is 1983/99/20.",
  "the B-1c2s brief lens")
w("| e step at c3a4 | Rows (files) | passed / skipped / failed | negative | Equal to |")
w("|---|---|---|---|---|")
w("| e-eval-neg | 694 (347) | 660 / 34 / 0 | 6 | the reference and commit 2 |")
w("| e-annexb-neg | 2102 (1051) | 1999 / 99 / 4 | 18 | the reference and commit 2 |")
w("| e-class-neg | 5924 (2962; 205 named for eval) | 5144 / 747 / 33 | 706 | the reference and commit 2 |")
w("")
w("[inference] the order passed/skipped/failed follows c3b2's e-annexb \"1983/99/20\" (L1586), 16 more failed than 3a's")
w("\"1999/99/4\", and RR L408's \"33 rows failed at 3a\". Reading (viii) (records line, reconstruction section 9) refuted the")
w("premise that the e steps are parse-side negative tests, with these populations.")
w("")
w("### 9.5 What 3a's steps a, b and c gave")
w("")
T(737, "a, b, c and e-eval-neg each have rc 0 and are equal to c3a4's; a and b are also equal to c3b's.",
  "the B-1c2r verifier, report line 551; c3a4's check-step texts themselves are [LOST]")
w("")

# ---- 10
w("## 10. 3a's code as later stages read it (paper reads of R2 = 3a's code; inference in their sources where marked)")
w("")
w("R2 changed only docs over 3a (section 1), so the B-1c2s reads \"at R2\" are reads of 3a's compiler.")
w("")
T(1504, "- **R2/3a lowering:** TryGetStaticIdentifierVariable was a GetVariable walk. It finds the program-scope alias that VisitProgram built with `Property` (GlobalValue), whose getter reads the property and writes it back into the cell.",
  "a B-1c2s lens, cause soundness")
T(1504, "3a's read goes through JSContext's overridden indexer, which checks the same frame binding first.")
T(1504, "  - (a) and (b) reproduce 3a's GetVariable result for alias names. R2's TryResolveEvalShadow forwarded to any walked binding, with `outerIsGlobal` computed the same way.")
T(1545, "- The fix's Global case calls the same `scope.Top.GetVariable(name, true)` that 3a's TryGetStaticIdentifierVariable called. The same holds for writes, updates, delete, typeof and the eval callee, since all go through TryGetStaticIdentifierVariable or TryResolveEvalShadow.",
  "a B-1c2s lens, collateral")
T(1545, "- Under `with`, both 3a and c3b3 use the run-time lookup.")
T(1683, "- 3a's (R2's) compiler walk finds VisitProgram's alias binding, whose Expression is JSVariableBuilder.Property, i.e. JSVariable.GlobalValue. Its getter calls ctx[key], and JSContext's indexer getter reads TryResolveDirectEvalBinding and then base[name].",
  "the B-1c2s verifier")
TP(1329, 1330, "the B-1c2s judge, report lines 107-108")
TP(1334, 1334, "the B-1c2s judge, report line 112")
T(1605, "On the reviewer's probe, node gives `6:function:true:function:function`; by inference c3b3 and 3a give `5:number:false:number:number`. This is recorded as a latent shape kept at 3a's lowering",
  "the B-1c2s fixer, CS4")
T(1500, PROBE, "the CS4 lens's probe, report line 268")
w(f"[checked 2026-12-11] The probe text above, cut into `rb2b/work/facts3a/cs4-probe.js` (sha256 `{PROBESHA}`) and run by node {nodever} with")
w("`print` bound to collect its argument (`rb2b/work/facts3a/oracle-print.js`), printed `6:function:true:function:function`, as the lens")
w("says; 3a's `5:number:false:number:number` is the lens's [inference], never observed.")
w("")
TP(1368, 1377, "the B-1c2s judge's snippet table, report lines 146-155; the 'commit 2 / 3a' column is [inference] in its source")
w("The snippet texts (`s155/b1c2s/snippets-c3b3/`, sums in the transcript L1642-L1649) are [LOST].")
w("")

# ---- 11
w("## 11. Carry-forwards that touch 3a")
w("")
RR(442, 444, "correction E: 3 discharged at B-1c1b")
RRX(448, "  - **43, discharged at this stop:** 80a governed 3b's retake only, 75a is not extended, and 37 stands.")
RRX(449, "- **Kept, and applied this launch:** 4, 15, 16, 17, 20, 21, 22, 23, 25, 42.", "25 = o01-o04 toward outside the list check, by the review at L513")
RRX(452, "  - 30 (named in F); 31 (O-4, O-6, O-7, for n+2b).")
RRX(458, "  - 41 (not reached: no 3b commit and no label map).", "41: A3_PREV for 3c")
RR(469, 474, "correction F: B-1c1b's departures (carry-forward 30), carried and not repaired")
T(1920, "46 (`A3_PREV` for 3c is `b1/c3b3`;", "the B-1c2s draft's new 46, never accepted")
w("Also carried by the answers themselves: 77a \"Write the engine fixes down for 3b or later engine work\" and rules line 428")
w("(the away residuals and X4 \"for 3b or later engine work\"); 79a \"latent moves carried to B-2\". Their written-down texts")
w("are [LOST]. Every carry-forward's own wording, where the list gives none, is [LOST] (reconstruction section 14).")
w("")

# ---- 12
w("## 12. The answers after the loss that bear on the redo's 3a")
w("")
RL(924, 927, "87a-90a")
RL(936, 937, "94a, 95a")
RL(939, 941, "97a, 98a, 99a")
w("[inference, deciding nothing] For the redo's 3a: 74a, 76a and 77a bind by their words (88a); 75a and 78a/78b are")
w("[LOST] and not applied (88a), so a step-d stop at 3a comes to the owner as Q-155-7 and step c follows 90a; window 1 (y04,")
w("w06, y03, w15, the K14 family, the 59 toward files) is not taken at step d (89a); 3a's D1/D2 snippets run at each step d")
w("and a snippet the design moves stops that step (94a); a move against commit 2 needs an allow row admitted against the")
w("reference and predicted by the reviewed design before the first gated step (98a) (the lost 3a carried 132 such")
w("NOTEs against commit 2 at step d); the K14-shaped B-1 probes carry node v22's answers and are expected not to move")
w("(95a, 99a; see section 15).")
w("")
RPX(43, "| 3a (c3a2 → c3a3 → c3a4) | efc1ecee | RB-6 | 74a (route), 76a (revise and retake), 77a (patch 03, residuals), 78's line 428, y04's text; the readings at rules lines 399, 402, 410 |")
RPX(62, "| 3a | 74a's route in words; 76a/77a in words; patch 03's effect in words; residual names (R-3 (d)/(e), X3-K, X3-N, F5, X4; F9-R retired); design-3a-74a.md and fix-plan A1, A2', A3 by name only |")

# ---- 13
w("## 13. The base the redo's 3a builds on (rb2a drafts; not facts of the lost 3a)")
w("")
RA("design-2.md", 169, 170, "commit 2's per-function facts map")
RAX("design-1-1c.md", 302, "**A second entry at one offset throws** (as 74a requires of 3a's offset map;", "commit 1's direct-eval map")
RAX("design-2.md", 150, "(`HasSimpleParameterList`, K14's arrow `arguments`/`eval` block function and Annex B copy-out guard), `:792`",
    "K14's sites in the base's lowering")
RAX("dated-2026-12-11-window1-lost.md", 188, "text is not taken at step d, as a window-1 probe or as a new B-1 probe. This reading is of step d only: it decides",
    "the 89a dated-text draft; y04")
RAX("dated-2026-12-11-window1-lost.md", 189, "nothing about the development checks' snippets (the redo's D1/D2 checks), which belong to the 3a design. The new")
w("### 13.1 Code anchors the 3a records name, at the base 783e5759 [checked 2026-12-11]")
w("")
anchors = [
    ("Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticModel.cs", "public Resolution Resolve(Identifier reference)", "74a's `SemanticModel.Resolve(Identifier)`"),
    ("Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticModel.cs", "    SloppyDirectEval = 1,", "74a's Dynamic/SloppyDirectEval"),
    ("Broiler.ECMAScript/Broiler.ECMAScript.Frontend/SemanticModel.cs", "    BlockFunction = 2,", "74a's Dynamic/BlockFunction"),
    ("Broiler.ECMAScript/Broiler.ECMAScript.Frontend/DeclarationsWalk.cs", "    private Scope? AnnexBVarScope(Scope scope, Declaration function)", "59b's internal walk"),
    ("Broiler.JS/Broiler.JavaScript.Compiler/Expressions/FastCompiler.VisitIdentifier.cs", "    private bool TryResolveEvalShadow(in StringSpan name, out FastFunctionScope.VariableScope shadow)", "the eval-shadow lowering (present at the base)"),
    ("Broiler.JS/Broiler.JavaScript.Engine/JSContext.cs", "    internal bool TryResolveDirectEvalBinding(in KeyString name, out JSVariable variable, bool includeUninitializedShadows = false)", "the engine frame walk suspected at c3a2 (L1024)"),
    ("Broiler.JS/Broiler.JavaScript.Engine/JSContext.cs", "    private sealed class DirectEvalScope : IDisposable", "the y04 trace's engine angle (L1038)"),
    ("Broiler.JS/Broiler.JavaScript.Compiler/FastCompiler.cs", "    private FastFunctionScope.VariableScope GetAnnexBOuterBinding(in StringSpan name, FastFunctionScope.VariableScope currentBinding)", "the Annex B copy-out (B-1c2s)"),
]
w("| Path | Line | Text at that line | Named by |")
w("|---|---|---|---|")
for p, txt, why in anchors:
    L = git_lines(BASE, p); hits = [i + 1 for i, x in enumerate(L) if x.strip() == txt.strip()]
    assert len(hits) == 1, (p, txt, hits)
    w(f"| `{p}` | L{hits[0]} | `{txt.strip()}` | {why} |")
cf = [x for x in git_lines(BASE, "Broiler.JS/Broiler.JavaScript.Engine/CallFrames.cs")]
assert len(cf) > 1
w("")
w("`Broiler.JS/Broiler.JavaScript.Engine/CallFrames.cs` exists at the base (the frame-pop path 77a's patch 03 concerns is in")
w("the compiler's lowering of a script-host tail call; which code that was is [LOST]).")
w("`Syntax/FastCompiler.ModelFacts.cs` does not exist at the base; [inference] commit 1 or 2 of the lost branch made it.")
w("")

# ---- 14
w("## 14. What of 3a is LOST")
w("")
w("- **Code and objects:** 3a's tree, diff and commit message (efc1ecee); the candidates of B-1c1, c3a3 and c3a4; dev")
w("  object `0f22f5c0`'s contents; `s155/b1/c3a/src` and its sums (`c1da3e4e`); patches 01, 02 and 03 (`2faa974b`).")
w("- **Designs:** design-3a-74a.md (`915e2baa`), fix-plan.md (`464e071a`; section 9 A1, A2', A3), fix-plan-03.md (A4),")
w("  r5-rev2-table.md, y04-cause.md, the brief `brief-b1c1-2.md` (`bc4ba016...`) and the c3a3 and c3a4 briefs.")
w("- **Records:** Q-155-28 as asked; the questions answered by 75a, 76a, 77a and 78 as asked; 75a, 78a, 78b; the")
w("  2026-12-09 dated row (w15); the headers of the blocks holding rules lines 399, 402, 410; 59b's cut-over record if made.")
w("- **Outputs:** every 3a step folder (`b1/c3a4/*` and the c3a3 folder), the dev checks `b1/dev/c3a2-dev1..3`, the diag")
w("  sources and outputs, the reports of B-1c1, B-1c1-2, B-1c1-3 (`bec44d5a`) and B-1c1b, 3a's label map file.")
w("- **Snippets:** c3a2-01..18 (with c3a2-16..18 for R-3 (e), X3-K, X3-N), c3a3-01..13 (c3a3-07, -10..13 named), the D2")
w("  set except d2-18's answer, and every residual's snippet answers (\"the three-answer residual table\").")
w("")

# ---- 15
w("## 15. Points for the session, and one owner point drafted (nothing asked)")
w("")
w("1. **Session [S], for the 3a design:** the y04 edition answer in the records (`function:function`) is not node v22's")
w("   (`undefined:function`, section 5.3). The design should give each K14-shaped expected answer from the cited clause and")
w("   the model's documented reading, record node's answer beside it as a known V8 deviation where they differ, and not")
w("   take y04's text as a D1/D2 snippet without saying so (89a's draft leaves D1/D2 to the 3a design). *Not taken:*")
w("   node's answer as the expected edition answer for these shapes.")
w("2. **Session [S]:** the lost run's 3a moved 132 answers against commit 2 (\"allowed\") and had 59 window-1 \"toward\"")
w("   files (RR L155; toward against what is not said); under 98a every such move in the redo needs an allow row admitted against the reference and predicted by the")
w("   reviewed design, written before 3a's first gated step. Which admissions exist for them in the merged records is not")
w("   established here [inference: 78a/78b and the 2026-12-09 list, which admitted some of them, are lost].")
w("3. **Owner point, drafted:**")
w("")
w("   `Q-155-58` (renumbered at fix round 2; superseded by `design-3a.md` section 10). \"SJL-15.5 (Q-155-58, commit 3a): the surviving words of 74a, 76a and 77a")
w("   design 3a to move the block-function `arguments` family (K14) toward the edition: y04 was undefined:function at commit 2")
w("   and its design and edition answer is function:function; the lost 3a also carried 132 allowed moves against commit 2 at")
w("   step d. In the redo, 94a stops step d on any snippet 3a is designed to move (Q-155-7), 98a allows a move against commit")
w("   2 only when admitted against the reference and predicted, in an allow file written before 3a's first gated step, and")
w("   95a's K14-shaped B-1 probes hold node v22's answers, expected not to move; node v22 gives y04 undefined:function, commit")
w("   2's answer, so such a probe would DIFF at 3a (99a). The admissions 3a ran under (78a/78b, the 2026-12-09 list) are lost.")
w("   How should 3a's designed toward moves be read in the redo?\"")
w("   Options: (1) **\"Admit by row before 3a (Recommended)\"**: once 3a's reviewed design names its predicted moves (rows,")
w("   snippets and probes, each at its edition answer with the clause, node's answer beside it where V8 deviates), a dated")
w("   text and allow file written before 3a's first gated step admit exactly those, as 79a did for 3b; they read as NOTEs;")
w("   any other move, or one of them at another answer, stops at Q-155-7. (2) \"Ask at the stop\": 3a runs; its designed")
w("   moves stop step d and come to you as Q-155-7 with the real answers (the session reading R-4 at rules line 399);")
w("   then a dated text and a retake. (3) \"Keep designed moves off step d\": step d's snippets and B-1 probes pin only")
w("   shapes 3a leaves unmoved; its designed moves are checked in the development checks only.")
w("   *Seen before writing:* 74a, 76a, 77a, 79a, 94a, 95a, 98a, 99a; transcript L1024 (y04's text and answers); the")
w("   recovered B-1c2r report's correction C (the 132 NOTEs); node v22's answer for y04 (`undefined:function`); the base's")
w("   `DynamicReason.BlockFunction` text. *Blocks:* 3a's gated stage (RB-6), not its paper design. It is asked only")
w("   after the 3a design's predictions are reviewed, since option 1 names them [inference: whether RB-1b's B-1 probe set")
w("   holds a shape 3a moves is not known here].")
w("")

open(OUT, "w", encoding="utf-8").write("\n".join(out) + "\n")
print("written", OUT, len(out), "lines")
