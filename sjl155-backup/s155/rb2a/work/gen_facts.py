"""Builds facts-1-2.md (RB-2a, paper only). Every quote is cut mechanically from its source and checked; no quoted
byte is retyped. Sources are read with read-only `git show` or from the files named below. Run with python3 -I."""
import subprocess, sys, hashlib

OUT = sys.argv[1]
JS = "/home/user/broiler.js"; JSC = "18345e2b"
VM = "/home/user/Broiler.VM"; VMC = "731c0afc"
TR = "/tmp/claude-0/s/800530948112/scratchpad/rebuild/src/transcript-extract.txt"
SEED = "/tmp/claude-0/s/800530948112/scratchpad/rebuild/src/session-context-seed.md"
RECON = "/tmp/claude-0/s/800530948112/scratchpad/sjl-rest2/common-rules-1118-reconstructed.md"

_cache = {}
def lines_git(repo, commit, path):
    k = (repo, commit, path)
    if k not in _cache:
        b = subprocess.run(["git", "-C", repo, "show", f"{commit}:{path}"], check=True, capture_output=True).stdout
        _cache[k] = b.decode("utf-8").split("\n")
    return _cache[k]
def lines_file(path):
    if path not in _cache:
        _cache[path] = open(path, encoding="utf-8").read().split("\n")
    return _cache[path]

E = "docs/evidence/sjl-15-001/"
P = E + "cutover/predeclared/"
FENCE = "~~~~~"
out = []
def w(s=""):
    out.append(s)

def _block(tag, text):
    assert FENCE not in text
    w(tag); w(""); w(FENCE + "text"); w(text); w(FENCE); w("")

def M(path, a, b=None, note=""):
    L = lines_git(JS, JSC, path); b = b or a
    text = "\n".join(L[a-1:b])
    if "\r" in text:
        text = text.replace("\r", ""); note = (note + "; " if note else "") + "the file's CRLF line ends written as LF"
    rng = f"L{a}" if a == b else f"L{a}-{b}"
    _block(f"[MERGED {path}@{JSC} {rng}]" + (f" ({note})" if note else ""), text)
def MX(path, n, sub, note=""):
    L = lines_git(JS, JSC, path)
    assert L[n-1].count(sub) >= 1, (path, n, sub[:60])
    _block(f"[MERGED {path}@{JSC} L{n}, excerpt]" + (f" ({note})" if note else ""), sub)
def MF(path, n, field, note=""):
    L = lines_git(JS, JSC, path); f = L[n-1].split("\t")
    _block(f"[MERGED {path}@{JSC} L{n}, field {field} of the tab-separated line]" + (f" ({note})" if note else ""), f[field-1])
def V(path, a, b=None, note=""):
    L = lines_git(VM, VMC, path); b = b or a
    text = "\n".join(L[a-1:b]); rng = f"L{a}" if a == b else f"L{a}-{b}"
    _block(f"[MERGED Broiler.VM:{path}@{VMC} {rng}]" + (f" ({note})" if note else ""), text)
def VX(path, n, sub, note=""):
    L = lines_git(VM, VMC, path)
    assert sub in L[n-1], (path, n, sub[:60])
    _block(f"[MERGED Broiler.VM:{path}@{VMC} L{n}, excerpt]" + (f" ({note})" if note else ""), sub)
def T(n, sub=None, note=""):
    L = lines_file(TR)
    if sub is None:
        text = L[n-1]; tag = f"[VERBATIM transcript L{n}]"
    else:
        assert sub in L[n-1], (n, sub[:60]); text = sub; tag = f"[VERBATIM transcript L{n}, excerpt]"
    _block(tag + (f" ({note})" if note else ""), text)
def TR2(a, b, note=""):
    L = lines_file(TR); _block(f"[VERBATIM transcript L{a}-L{b}]" + (f" ({note})" if note else ""), "\n".join(L[a-1:b]))
def S(a, b=None, note=""):
    L = lines_file(SEED); b = b or a
    _block(f"[SUMMARY session seed L{a}-{b}]" + (f" ({note})" if note else "") +
           " (quoted byte-exact from the seed; its content is the session's paraphrase, not a lost text)", "\n".join(L[a-1:b]))
def R(a, b=None, note=""):
    L = lines_file(RECON); b = b or a
    rng = f"L{a}" if a == b else f"L{a}-{b}"
    _block(f"[RECORDS-AFTER-LOSS common-rules-1118-reconstructed.md {rng}]" + (f" ({note})" if note else ""), "\n".join(L[a-1:b]))

def sha(b): return hashlib.sha256(b).hexdigest()

D04b = E + "decision-rule-revised-2026-12-04b.md"
D05 = E + "decision-rule-revised-2026-12-05.md"
D06 = E + "decision-rule-revised-2026-12-06.md"
D08 = E + "decision-rule-revised-2026-12-08.md"
D04 = E + "decision-rule-revised-2026-12-04.md"
RD = E + "README.md"
CORR = P + "a0/corr/correspondence.tsv"
PRE = P + "a0/list/predeclared.md"
A04b = P + "a0/list/predeclared-addendum-2026-12-04b.tsv"
A05 = P + "a0/list/predeclared-addendum-2026-12-05.tsv"
A06 = P + "a0/list/predeclared-addendum-2026-12-06.tsv"
HL = P + "hashes-log/a0-hashes.txt"
DISP = E + "dispositions.md"
COL = E + "correspondence-broiler-js.md"
SL = "docs/roadmap/SharedLibraries.md"
TST = "Broiler.JS/Broiler.JavaScript.Compiler.Tests/DeclarationDenseSourceTests.cs"
VLOG = "docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/session-in-lock-2026-12-07.txt"
VSYM = "docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/symlink-targets-w27.txt"
VRD = "docs/evidence/sjl-15-001/README.md"

# ---- checks recorded in section 0 ----
checks = []
logged = {D04b: "4fa6af5b06cd9ffd64691f34a94ef3c66957ca99049f4dd2cf5756299e67e0f5",
          D05: "3c376afe502e60a4a95c8e213db432616f5eb54fe27ba1c7fc71837ae1b709ab",
          D06: "11db640903dc2f6238d81275c3053487c960c592d26c637524c4420ab3fb96dd",
          D08: "8665f7c331d80bc8d1d51378c60b54af27354f72c342112521b1da68abb3664d",
          D04: "e1ef476967e4ce9913b2ac128a1fcbb8b2aa307996ae62441655631e68e31215",
          A04b: "d7e5d019030cf42613b16ee75b864fdb07dba94d849f8ed2d43253f05670fb8d",
          A05: "b5b5ea498f3a34b6cc12e08158a1abed70b6281dd62185f8c01edc76cc9f4857",
          A06: "8a46d0be98d3a9d9b4da22efa27d6c8355619b5638cff03a61553603a712a8eb",
          PRE: "0cde59d397a0ff77c2e0d1ab9fa742fce4d6bae82c1cc2595097d6210965740f",
          CORR: "e989ee0841c8ea1151297584729254eec9d3a0c39948309d4a60de19e1a1db4c"}
for p, h in logged.items():
    b = subprocess.run(["git", "-C", JS, "show", f"{JSC}:{p}"], check=True, capture_output=True).stdout
    got = sha(b); assert got == h, (p, got); checks.append(f"`{p}` = `{h[:8]}`")
trsha = sha(open(TR, "rb").read()); assert trsha.startswith("5a3b4c3a1708ac60")
seedsha = sha(open(SEED, "rb").read()); assert seedsha.startswith("1749c4fb2c97dcde")
vmhead = subprocess.run(["git", "-C", VM, "rev-parse", "HEAD"], check=True, capture_output=True, text=True).stdout.strip()
assert vmhead.startswith(VMC)

# =====================================================================================================================
w("# SJL-15.5, commits 1, 1a, 1b, 1c and 2, their merge and R1: every surviving fact (RB-2a records reading)")
w("")
w("**What this file is.** Written on 2026-12-11 (stage RB-2a of the SJL-15.5 B-1 redo, paper only), **after the lost B-1")
w("runs were seen** (B-1r to B-1c2s; the container loss of 2026-12-10/11), under answers 87a to 90a. It collects, from the")
w("surviving records, what can be known about A-3's commits 1 (`9b31b903`), 1a (`a7c25740`), 1b (`503df57a`), 1c")
w("(`38c38f8f`), commit 2 (candidates `e44f57f7`, `358fec68`, `27d7db41`; committed `3a4ab10f`), its merge (`0c54e7f2`) and")
w("R1 (`4aeeedae`), so that the redo's fresh paper designs can re-derive them. **It is not any lost design, brief, report")
w("or record, and must never be presented as one;** where it says what a fact means for the redo, that is this reading's")
w("[inference], which decides nothing. Owner-reserved points are drafted as questions in section 13, numbered from")
w("NEXT_Q = Q-155-48 (the session gives the final numbers when it asks); nothing here is asked, admitted or decided.")
w("")
w("**Tags.** `[MERGED <path>@18345e2b Lx]`: byte-exact from Broiler.JS `main` 18345e2b (= 783e5759 plus docs only) by")
w("`git show`; `[MERGED Broiler.VM:<path>@731c0afc Lx]`: the same from Broiler.VM; `[VERBATIM transcript Lx]`: byte-exact")
w(f"from the partial transcript extract (`rebuild/src/transcript-extract.txt`, sha256 `{trsha}`), a raw line or an")
w("excerpt of one (JSON-escaped lines are quoted raw, so `\\n` may appear); `[SUMMARY session seed Lx]`: the session's own")
w(f"paraphrase (seed sha256 `{seedsha}`), never a lost text; `[RECORDS-AFTER-LOSS ...]`: the records written at the")
w("time after the loss (the reconstruction's last section, original records, not reconstructed); `[LOST]`: known to have")
w("existed, text in no surviving source; `[inference]`: this reading's, deciding nothing; `[checked 2026-12-11]`: established")
w("here by read-only `git` or `python3 -I`. Every quote sits in a `~~~~~` fence and was cut by")
w("`rb2a/work/gen_facts.py` from its source and checked against it (an excerpt is asserted to occur in the cited line).")
w("")

# ---------------------------------------------------------------------------------------------------------------------
w("## 0. Sources read, and the checks made")
w("")
w("- Broiler.JS 18345e2b: `decision-rule.md` and the dated files of 2026-11-17 to 2026-12-08 (the commit facts are in")
w("  12-04b, 12-05, 12-06, 12-08; 12-04 for 44a/44b before A-3's first commit), `README.md` (its section \"SJL-15.5's")
w("  records before its base\", L1297-1457), `correspondence-broiler-js.md`, `corrections.md`, `dispositions.md`,")
w("  `cutover/predeclared/` (the predeclared list, its three addenda, the correspondence table, the hash logs),")
w("  `docs/roadmap/SharedLibraries.md` (PR-155-1 to PR-155-27 and their 2026-12-08 note), the step-c timing test.")
w("- Broiler.VM 731c0afc (HEAD of `claude/busy-lamport-m3yprr`): JSD-0088 and the bundle README (answers 45a-45d, 47a-47d,")
w("  49a, 51a-51c and 52a and readings (q), (r) are window 2's, as Broiler.VM's README says, quoted in section 3.2; readings")
w("  (j)-(m) are window 2's too, Broiler.VM's JSD-0088 L2405); and")
w("  two window-2 stage records that happen to carry SJL-15.5 traces: the A-5 drafting log of 2026-12-07 (commands only,")
w("  with their heredocs) and the stage's symlink-target list.")
w("- The transcript extract and the seed (both from the rebuild), the reconstruction, the re-plan draft and the loss")
w("  inventory in `sjl-rest2/`.")
w("- **Checks [checked 2026-12-11]:** each of these merged files' SHA-256 equals the value its dated file, README table or")
w("  hash log names: " + "; ".join(checks) + ". Broiler.VM's HEAD is `" + vmhead + "`. Nothing was built or run.")
w("")

# ---------------------------------------------------------------------------------------------------------------------
w("## 1. The objects, in order")
w("")
w("| Object | Id | Made / taken | Over | Status | Sources (section) |")
w("|---|---|---|---|---|---|")
w("| commit 1 | `9b31b903ebc6780e36079212faf81d31252eb4d7` | made 2026-12-04T13:49:06Z; steps a-e 13:56:29Z-17:01:11Z | `783e5759` [inference: the branch's one commit then, read at 783e5759] | committed, lost [LOST] | 3 |")
w("| commit 1a | `a7c25740ec2eff784eda6bd42e40d2991e9c86f8` | candidate `7aad16d4` gated 2026-12-04T23:23:04Z-2026-12-05T00:31:48Z; made 00:32:56Z | commit 1 | committed, lost | 4 |")
w("| commit 2, candidate 1 | `e44f57f71435e11a904d6f9a258c41a26a0ee2e9` | step a 2026-12-05T00:33:21Z-00:38:00Z, stopped (50a) | commit 1a | dangling, never committed, lost | 7.2 |")
w("| commit 1b | `503df57ac9b000f05b5d4d1610b8326c08f8204a` | candidate `4ebb3055` gated 00:55Z-02:03Z; made 02:03:29Z; verifier 02:06Z-03:12Z | commit 1a [inference] | committed, lost | 5 |")
w("| commit 1c | `38c38f8fee33a84e76ee78c9001bf3e930a7c916` | steps 2026-12-05T10:43:00Z-17:21:44Z; made 17:23:13Z; verifier 2026-12-06 16:04Z-21:15Z | commit 1b [inference] | committed; branch head at B-0; lost | 6 |")
w("| commit 2, candidate 2 | `358fec683665fa7e0dfe730a26f51d070e83d5f7` | step a 2026-12-05T17:46:42Z-17:51:30Z; b-d 2026-12-06T14:24:42Z-15:41:59Z, d stopped (53a) | commit 1c | dangling, lost | 7.3 |")
w("| commit 2, candidate 3 (rebuilt) | `27d7db41c4a4d4a03ec7379e6a3b4631d7af6069` | A-3 part 4: a-d and e's first subset 2026-12-06T21:35:55Z-2026-12-07T00:14:48Z; B-1r: all steps retaken (`b1/c2`) | commit 1c | gated at B-1r, then committed as `3a4ab10f` [inference: same tree; not recorded] | 7.4, 7.5 |")
w("| commit 2 | `3a4ab10f` (8 hex only) | B-1r | commit 1c [inference] | committed, lost | 7.5 |")
w("| merge | `0c54e7f2` (8 hex only) | B-1r | parents [LOST]; [inference] it brought `main` 18345e2b into `sjl-15-5` | lost | 8 |")
w("| R1 | `4aeeedae` (8 hex only) | B-1r | [inference] the merge | records commit, lost | 8 |")
w("")
w("Rebuild note: the loss inventory and re-plan read commits 1 to 1c as lost under commit 2 [inference there, kept here];")
w("none of the objects above is in either local object store or on either remote (loss inventory 2.1). The candidate ids")
w("`7aad16d4` and `4ebb3055` differ from the commit ids of 1a and 1b; what object each candidate was (a tree, a dangling")
w("commit) is not said by any surviving text [LOST].")
w("")
M(D04b, 3, 9, "the branch at commit 1")
M(D05, 3, 14, "the branch at 1b; 1a's and 1b's candidates and the first commit-2 candidate")
M(D06, 3, 14, "the branch at 1c; the second commit-2 candidate")
M(D08, 3, 12, "B-0: head 1c; the three commit-2 candidates")
VX(VLOG, 85, "for f in commit2-candidate-27d7db41-over-38c38f8f.diff commit3a-draft-dev8-8e9c4b4f-over-27d7db41.diff;",
   "A-5 drafting, 2026-12-07T12:33:24Z: the file name places 27d7db41 over commit 1c; command text only, its output is not recorded")
T(2122, "the unpushed sjl-15-5 branch (commit 2 3a4ab10f, merge 0c54e7f2, R1 4aeeedae, 3a efc1ecee, R2 b5869e9b)",
  "the question of 2026-12-11 that answer 85a answers")
S(24, 25, "B-1r")

# ---------------------------------------------------------------------------------------------------------------------
w("## 2. The steps a to e and \"against the reference\"")
w("")
w("Each A-3 commit and candidate was gated in steps a to e, each step compared with A-2's reference run at `783e5759` and")
w("with the commit before it:")
w("")
M(D04b, 9, 16, "the five steps as first defined, at commit 1")
M(D05, 12, 19, "the same steps, compared with the reference and with the commit before")
w("The reference's step folders (A-2's run, under the lost scratch root) as window 2's stage listed them:")
w("")
V(VSYM, 4, 15, "symlink targets recorded by W2-6/W2-7 on 2026-12-07")
w("A-3's own folder names that survive: `a3/c1/{a,b,d}` (commit 1), `a3/c1b/{a,b}` (1b), `a3/c1c/d` (1c), `a3/c2/a`")
w("(`e44f57f7`), `a3/c2b/{a,b,c,d}` (`358fec68`; `c2b/c` from Broiler.VM's A-5 log, section 7.3); 1a's and A-3 part 4's")
w("(`27d7db41`) folder names are [LOST]. B-1r's: `b1/c2/{a, b, c, c-r2, c-3, d, e-*}` (section 7.5).")
w("")
MX(A04b, 3, "Written 2026-12-04 by s155/a3/text-b/make_addendum.py from commit 1's kept")
MX(A04b, 4, "outputs (a3/c1/a, a3/c1/b, a3/c1/d at 9b31b903) against A-2's reference (ref/a, ref/d2-r2)")
MX(A05, 5, "(a3/c2/a, e44f57f7 over commit 1a), commit 1b (a3/c1b/a, a3/c1b/b) and A-2's reference (ref/a)")
MX(A06, 5, "2026-12-06 by s155/a3/text-d/make_addendum.py from the kept outputs of commit 2's candidate (a3/c2b/d, 358fec68 over commit")
MX(A06, 6, "1c), commit 1c (a3/c1c/d) and A-2's reference (ref/d1)")
w("The reference's e-step results, as B-1c2s's verifier recomputed them from the retained outputs (all lost now):")
w("")
T(1698, "Populations are taken from b1/c3a4 test262.json: e-eval 347 files/694 rows, e-annexb 1051/2102, e-class 2962/5924.")
T(1698, "This gives 660/34, 1999/99/4 and 5144/747/33. These equal 3a and the reference (ref == c2 == c3a4 at all three steps)")
w("Under 89a, step d no longer takes window 1's probe sets in the redo:")
w("")
R(926, note="answer 89a")
w("[inference] So the recorded window-1 answers below (48b's items at commit 1, y04 at commit 2) are kept as facts but")
w("are not predictions the redo can re-earn; the vectors, the bundle's probes (`probes/run_probes.sh`) and new B-1 probes")
w("remain.")
w("")

# ---------------------------------------------------------------------------------------------------------------------
w("## 3. Commit 1 (`9b31b903`): the compiler parses with the shared library, with the model on")
w("")
w("### 3.1 What it changed")
w("")
w("The plan's numbering of the commits, and the rows the correspondence table gives commit 1 (field 5; written at A-0,")
w("2026-12-03, before any SJL-15.5 commit):")
w("")
MX(CORR, 3, "# commit = the A-3 commit of plan.md section 3 (1 parse with the model on; 2 early errors deleted; 3 facts from the model;")
for n, row in ((11, "DE3"), (18, "FF6"), (23, "LB1"), (24, "PN1"), (25, "MR1"), (29, "EE1"), (30, "EE2")):
    MF(CORR, n, 5, f"row {row}: the commit that moves it")
w("The rows' expected classes (field 7), the predictions the list held for any move of these rows at commits 1 and 2:")
w("")
for n, row in ((11, "DE3"), (23, "LB1"), (24, "PN1"), (25, "MR1"), (29, "EE1"), (30, "EE2")):
    MF(CORR, n, 7, f"row {row}: expected class and row, or no move")
w("How the dated files describe commit 1, and what it left unchanged:")
w("")
MX(D04b, 107, "2. SJL-15.5's commit 1 (the compiler parses with the shared library itself, with the model on) was compared in scratch")
M(D04b, 143, 145, "FastCompiler.CreateClass.cs unchanged at commit 1")
M(D04b, 217, 224, "plan row 1's expectation and PR-155-4, answer 48c")
w("The session's decisions before the base that describe the parse commit 1 introduced (rows as written on 2026-12-03;")
w("which of them commit 1 itself carried is not recorded but for PR-155-4 [LOST; inference that PR-155-4, -5, -6, -10")
w("and -12 shaped it]):")
w("")
for n in (5047, 5048, 5049, 5053, 5055):
    M(SL, n)
w("What commit 1 kept of the parse (reading (i), section 3.4) and the defect its comparison found (reading (h)): the")
w("names `FastCompiler.RequestFor`, `DirectEvalSupport.ValidateIndirectEval`, `JSGlobal.cs:144-147` and")
w("`MapDirectEvalCalls` come from these readings only.")
w("")
w("**Model API used** (named by the records; the code is [LOST]): `SyntaxParser.Parse` with the model requested")
w("(PR-155-4); `InheritedContext.CallerScopes` and `PrivateEnvironmentOf` for eval requests (rows DE3, PN1 field 5);")
w("\"the callee-offset -> encoded caller records map MapDirectEvalCalls reads from the model\" (reading (i)); the library's")
w("first refusal by place (row EE2); `ParseSwitches.For`'s `AnnexB = true` kept for Broiler.JS's request (row DE3 field")
w("7); `SharedSyntaxBridge.CheckDynamicFunction` keeps the model off (48c). The Frontend is frozen at 0.1.0-preview.13; the")
w("B-1c2r re-entry found \"PR-155-3 is empty\" and the freeze diffs from the library commit `159fd811` to R1 returning rc 0")
w("(section 8).")
w("")
w("### 3.2 Why")
w("")
w("The list in force when A-3 began, and the owner's answers given after A-2's reference run and before commit 1:")
w("")
M(PRE, 14, 15, "answers in force when the list was hashed")
M(D04, 40, 55, "44a and 44b, before A-3's first commit")
M(D04b, 44, note="46a, after A-2 and A-3 step 0, before commit 1's runs were seen")
w("Broiler.VM's bundle on whose answers are SJL-15.5's (45a-45d, 47a-47d, 49a, 51a-51c and 52a are window 2's):")
w("")
VX(VRD, 2745, "Those ranges take in answers that are not this bundle's: 42a to 42c, 44a and 44b, 48a to 48d,")
VX(VRD, 2746, "50a to 50c and 53a and 53b, SJL-15.5's, and 59a to 60d, SJL-15.5's and the v05 to v07 change's, which this bundle")
VX(VRD, 2747, "does not record; and readings (s) to (u), SJL-15.5's.")
w("### 3.3 Its recorded step answers against the reference")
w("")
w("**Steps a and b (parse corpus at P and K, `--dump`, codes aid, part C, the closure suites).** Four variants moved")
w("outside their seed candidates; the K message moves with them (class M). No other step-a/b move outside the list is")
w("recorded; the in-list moves and their counts are [LOST].")
w("")
M(D04b, 155, 166)
M(D04b, 180, 182, "the aid's base run")
w("**Step c (compiler, parser, integration test projects).** One test failed. No step-c timing figure for commit 1 is in")
w("any surviving text [LOST].")
w("")
M(D04b, 226, 235)
w("**Step d (vectors, the bundle's probes, window 1's probe sets).** Seven items and one message of window 1's set")
w("`s07/rv-corr/probes` moved toward the specification; nothing else of window 1 moved; and the bundle probe V046 did not")
w("move as the list allows (the defect of reading (h)). The vector and bundle-probe answers beyond these are [LOST].")
w("")
M(D04b, 186, 202)
M(D04b, 213, 215)
M(D04b, 237, 240, "reading (h) restated: V046-EA0006 did not move")
w("**Step e (test262 eval code, class elements, annexB, both variants).** No step-e move is named among the stops; the")
w("12-04b text lists three kinds of move outside the list, none at step e [inference: step e showed no move outside the")
w("list]; its counts are [LOST].")
w("")
M(D04b, 107, 116, "the three kinds of move outside the list")
w("**Verifier.** \"a verifier took each step again from 17:38Z to 19:02Z and found the same answers\" (12-04b L14).")
w("")
w("### 3.4 The stops and how they were answered")
w("")
M(D04b, 46, note="48a, step b")
M(D04b, 48, note="48b, step d")
M(D04b, 50, note="48c, plan row 1")
M(D04b, 52, note="48d, step c")
M(D04b, 54, note="readings (h) and (i), the session's")
M(D04b, 26, 31, "when the text of 12-04b was fixed: before commit 1a")
MX(HL, 40, "written after A-2's reference run, A-3 step 0's text and A-3 part 1's commit 1 (9b31b903) and its gated steps a-e were seen, fixed before commit 1a and before any run of part I")
w("Answer 46a's literals were later narrowed by 50c to one file (section 5).")
w("")
w("### 3.5 Admissions by row (the first companion list, 2026-12-04b)")
w("")
M(A04b, 1, 21, "the whole list; rows 14-21 are window 1's and are not read in the redo under 89a")
M(D04b, 204, 212, "the rows are the session's reading of the library's source")
M(D05, 149, 157, "50b: the companion list's per-item rows stand")
M(RD, 1332, 1336, "README disclosures: \"eight\" is seven items and one message; 46a narrowed by 50c")

# ---------------------------------------------------------------------------------------------------------------------
w("## 4. Commit 1a (`a7c25740`): V046's caller records, 48d's test revision, the parse kept smaller")
w("")
w("**What and why.** Reading (h) put the V046 fix and answer 48d's revision into a new commit after commit 1 (\"never")
w("amend\"); reading (i) reduced what each compiler keeps of the parse, if 1a's comparison showed no move from it. That")
w("(i) was carried out at 1a is stated by the part J protocol note:")
w("")
M(RD, 1446, 1452)
w("[inference] Commit 1a also introduced the empty list of caller records for an indirect eval, held through evaluation;")
w("reading (n) at 1b names \"1a's extent, held through evaluation\" as the alternative it narrowed (section 5).")
w("")
w("**Steps.** Candidate `7aad16d4`, steps a-e 2026-12-04T23:23:04Z to 2026-12-05T00:31:48Z (12-05 L9); no stop at 1a is")
w("recorded, and 1a was committed at 00:32:56Z. Its step answers are not stated in any surviving text [LOST]; the text of")
w("2026-12-05 was written after them and admits nothing from them. [inference] V046 moved at 1a toward the specification")
w("(C1 EA0007: `undefined` -> SyntaxError) and the revised test passed, since those were 1a's purpose and no stop followed;")
w("no record says so. The reviews of 1a found two loose places in the text of 12-04b:")
w("")
M(D05, 101, 104)
M(D05, 48, note="50b")
M(D05, 50, note="50c")

# ---------------------------------------------------------------------------------------------------------------------
w("## 5. Commit 1b (`503df57a`): the indirect eval's empty caller list narrowed")
w("")
M(D05, 52, note="readings (n), (o) and (p), the session's")
w("**What.** (n): an indirect eval's empty list of caller records is held around its own compile only. (o): 1b brought")
w("four new CS0419 warnings (ambiguous `<see cref=\"Eval\"/>` at `JSContext.cs:2290, :2785, :2786, :2789`) [inference: 1b")
w("added or changed a member named `Eval` that made those crefs ambiguous; not recorded]. (p): the")
w("`DirectEvalSupport.Execute(..., string[] callerScopes, ...)` overload owes a `docs/public-api.md` row, to go in A-3's")
w("records commit; which commit added the overload [LOST], and whether R1 carried the row [LOST].")
w("")
w("**Steps.** Candidate `4ebb3055`, 00:55Z to 02:03Z; a verifier's steps a-e at 1b 02:06Z to 03:12Z, same answers (12-05")
w("L11-12). No stop at 1b is recorded; its step answers are [LOST] but for: the strict duplicate-parameter variants' codes")
w("at 1b, and the CreateClass literals unchanged:")
w("")
M(D05, 133, 135)
M(D05, 176, 177)
w("The build-warning stop rule that (o) adds applies from here on to every A-3 step (\"from here every A-3 step also fails")
w("on any new build warning against the reference\").")
w("")

# ---------------------------------------------------------------------------------------------------------------------
w("## 6. Commit 1c (`38c38f8f`): the crefs qualified")
w("")
w("**What.** Reading (o): \"fixed by a new commit 1c qualifying the crefs, gated a-e, before commit 2\" (12-05 L52). Its")
w("code is [LOST]. **Steps.** 2026-12-05T10:43:00Z to 17:21:44Z; verifier a-e 2026-12-06 16:04Z to 21:15Z, same answers")
w("(12-06 L7-8, L13-14). No stop at 1c is recorded. Its step-d answer for the three syntax vectors (still SyntaxError):")
w("")
M(D06, 119, 121)
w("Commit 1c is the branch head B-0 records (12-08 L5-6), and the base of `358fec68` and `27d7db41`.")
w("")

# ---------------------------------------------------------------------------------------------------------------------
w("## 7. Commit 2: the compiler's own early-error checks deleted")
w("")
w("### 7.1 What it changed")
w("")
MF(CORR, 14, 5, "row FF2: the commit that moves it")
w("Rows DE3, LB1, PN1 and EE1 name commit 2 too (their field 5, quoted in section 3.1: commit 2 deletes the compiler's")
w("checks, \"no outcome moves against 1\"; DE3: \"no further move\").")
w("")
M(DISP, 23, 26, "the deletion list's members commit 2 takes [inference: those rows' field 5 names them for commit 2]")
MX(D05, 95, "SJL-15.5's commit 2 (the compiler's own early-error checks deleted, the library reporting them at the parse with the")
M(D05, 122, 126, "the deleted duplicate-parameter check")
M(D05, 136, 143, "the two tests revised in commit 2 (50a)")
w("What the A-5 review of 2026-12-07 read in the candidate `27d7db41`'s diff (Broiler.VM's log keeps the edit commands of")
w("`s155/a5/review-commit2-commit3a.md`, whose items quote them; the review file itself, its items 2-1 to 2-3, and the")
w("diff are [LOST]):")
w("")
VX(VLOG, 393, "(\"| 2-4 | `MapFunctionFacts` keys functions by the offset of the node and **silently keeps the first** of two at the same offset (`!functionFactsByOffset.ContainsKey(...)`). A collision would make one function read another's facts, while a missing function throws. | Count collisions in a debug assertion or throw; B-2 reads that none occurs over the corpus. | [S] |\"",
   "item 2-4 as first drafted")
VX(VLOG, 393, "\"| 2-5 | *Withdrawn as first drafted* (it said `ParameterNamesContain` was added and never called; it is called). Restated: commit 2 replaces the static helper it deletes with `FastCompiler.EarlyErrors.cs` (diff `:452`) by an instance method of the same name in `FastCompiler.ModelFacts.cs` (`:753`) that reads `FunctionFactsOf(function).ParameterNames`; the existing call in `FastCompiler.cs` (base `:796`, `if (ParameterNamesContain(currentFunction, name))`) is unchanged by commit 2's hunks and by 3a's draft. | Keep it. Check that the call keeps its behaviour: the model's `ParameterNames` must list what the old walk over the parameter list collected (destructured names, defaults, rest), and not `arguments` unless a parameter is spelled so (the method's own comment); read at the gated step d, with a probe of a destructured and a rest parameter shadowing a body name. | [S] |\"",
   "item 2-5 as revised at 13:28Z")
VX(VLOG, 86, "awk '/^diff --git/{skip=($0 ~ /SyntaxValidation.cs|EarlyErrors.cs|DirectEvalSupport.cs/)} !skip' $W/commit2-candidate-27d7db41-over-38c38f8f.diff",
   "a command that reads the diff without those three files; [inference] the diff touched them")
VX(VLOG, 230, "for m in MapFunctionFacts functionFactsByOffset ParameterNamesContain MapAnnexBAliases TryResolveArrowArgumentsEvalShadow \"has no module environment cell\" NamedEvaluationName EnvironmentOf DynamicReason AnnexBVarScope ArgumentsNeeded DirectEvalInParameters DirectEvalInBody DirectEvalOrWithWithin ForLoopPreparation SeparateVariableParameterNames; do echo \"$m: c2=$(grep -c \"$m\" $D2) c3=$(grep -c \"$m\" $D3)\"; done",
   "names the critique searched for in commit 2's and 3a's diffs; the counts it printed are [LOST]")
w("**Model API used** by commit 2 (as far as recorded): the library's early errors at the parse in place of the deleted")
w("checks (rows EE1, LB1, PN1, DE3); `FunctionFactsOf(function).ParameterNames` through a per-function facts map keyed by")
w("the node's offset (`MapFunctionFacts`, `functionFactsByOffset`), which the part J note calls \"a map of the per-function")
w("facts it reads from the model\" kept by \"a later commit\" (section 4) [inference: that later commit is commit 2]. Whether")
w("3a4ab10f made the map throw on a collision, as review item 2-4 proposed and 74a later required of 3a's offset map, is")
w("[LOST]. What else 27d7db41 changed beyond 358fec68 (\"rebuilt\") is [LOST].")
w("")
w("### 7.2 Candidate `e44f57f7` (over 1a): step a stopped, answer 50a")
w("")
M(D05, 46, note="50a")
M(D05, 114, 121)
M(D05, 127, 135)
M(A05, 9, 11, "the second companion list's rows")
M(D08, 36, 38, "59a: the same two admitted at part C (asked after A-3's scratch steps, before any judged run)")
M(D08, 100, 103)
M(D08, 131, 133, "part A rows of the same kind go to the owner by row after B-2")
w("### 7.3 Candidate `358fec68` (over 1c): steps a to d, step d stopped, answer 53a")
w("")
M(D06, 49, note="53a")
M(D06, 119, 128)
M(D06, 142, 148)
M(A06, 12, 15, "the third companion list's rows")
VX(VLOG, 396, "`a3/standdowns.log` (2026-12-06T16:01:37Z entry: window 2's `s0-manifest`, `s0-mcheck`, `s0-post2` behind SJL-15.5's ⏎ `c2b/c`, `dev6`, `c2b/d`)",
   "358fec68's step c and step d ran during window 2's rehearsal; the A-5 note's source line")
w("### 7.4 Candidate `27d7db41` (rebuilt over 1c): A-3 part 4, and the departure of answer 59c")
w("")
M(RD, 1337, 1339, "README disclosure on the rebuilt candidate's tree")
M(D08, 8, 10)
M(RD, 1394, 1396, "59c")
M(SL, 5077, 5084, "the note under PR-155-20")
VX(VLOG, 393, "no result of commit 2 depends on\\n  it once every step is retaken (2-1)", "review item 2-1, as cited by the A-5 revision")
w("[inference] \"step e's first subset\" at A-3 part 4 is the e-eval-neg step of 59c; no result of A-3 part 4 for")
w("27d7db41 is used, and none survives [LOST].")
w("")
w("### 7.5 B-1r: commit 2 retaken as `b1/c2`, committed `3a4ab10f`")
w("")
w("**Step c.** Failed at both takings, then passed at a third after answers 72a and 73a (both texts [LOST]; section 10).")
w("")
T(1615, "10. **PB1 (should-fix): holds, fixed.** Commit 2 (`27d7db41`) failed at both takings at B-1: 8.9x in `b1/c2/c`, then 9.5x in `b1/c2/c-r2`. After the 72a measurement and 73a it passed at its third taking, `b1/c2/c-3`.",
  "the B-1c2s fixer, report line 383")
T(1554, "b1/c2/c/check-step.txt and b1/c2/c-r2/check-step.txt both have rc=10, each with a STOP for DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount ['Passed'] -> ['Failed'].",
  "a B-1c2s lens, report line 322")
w("**Steps a, b, d.** Their answers are [LOST]; the retained folders existed at B-1c2r:")
w("")
T(730, "sha256sum -c hashes.txt in ref/{a,b,c,d1,d2-r2,e-*}, b1/c2/{a,b,c-3,d,e-*}, b1/c3a4/*, b1/dev/c3b-dev1 and every b1/c3b2 step folder",
  "a B-1c2r verifier check")
w("Two recorded traces of commit 2's step d (both window-1 probes, not read in the redo under 89a): y04 at commit 2, and the")
w("132 NOTE lines that 3a's step d carried against commit 2:")
w("")
T(820, "y04-eval-read-nested-gated.js at c3a2 dev object 0f22f5c0: object:function in all three checks; commit 2 undefined:function; design and edition function:function",
  "answer 76a, rules line 414")
T(599, "c3a4/d's lines 134-265, 3a's 132 previous-commit NOTEs against commit 2 (not 133)", "B-1c2r fixer correction C")
w("**Step e.** Equal to the reference at all three subsets (section 2, L1698), and the 16 e-annexb rows that later moved")
w("at 3b passed at commit 2:")
w("")
T(749, "Exactly 16 rows go passed to failed against each of the reference, commit 2 and 3a, and there are no other differences.",
  "B-1c2r verifier, at c3b2")
w("**Committed** as `3a4ab10f` (section 1). Its message, its tree, and whether its tree equals `27d7db41`'s are [LOST].")
w("")

# ---------------------------------------------------------------------------------------------------------------------
w("## 8. The merge `0c54e7f2` and R1 `4aeeedae`")
w("")
w("Only the ids survive, with three facts about the branch they sat on:")
w("")
T(43, "The chain is as filled. No upstream. Merge-base is `18345e2b`.", "B-1c2r re-entry, at R2")
T(43, "Freeze diffs `159fd811..{18345e2b, 4aeeedae, efc1ecee, b5869e9b}` all returned rc 0.")
T(43, "PR-155-3 is empty.")
T(1023, "= the 16 compiler files of dangling dev object 0f22f5c0 over 4aeeedae in /home/user/js-sjl155; engine and runtime are as at 4aeeedae",
  "3a's development object sat over R1")
w("[inference] The branch began at `783e5759` and its merge-base with `main` was `18345e2b` at R2, so the merge")
w("`0c54e7f2` is the one that brought `main` (B-0's records, Broiler.JS#1157) into `sjl-15-5`; R1 then was the records")
w("commit over it (the seed: \"R1 4aeeedae (records commit)\"), and the commits after it (3a, R2) sat over R1. R1's")
w("paths and text, the merge's parents and message, and whether R1 carried reading (p)'s `docs/public-api.md` row or 59b's")
w("cut-over record are [LOST]. The re-plan redoes R1 as a records commit from the reconstruction (re-plan section 7).")
w("")

# ---------------------------------------------------------------------------------------------------------------------
w("## 9. All admissions by row for commits 1 to 2, in one place")
w("")
w("| Admitted | Row | Commit where seen | Answer, dated text, list | In the redo [inference] |")
w("|---|---|---|---|---|")
w("| J000916 strict/sloppy, J001961 strict/sloppy: P accepted -> refused, JSE1603; K message moves (M) | EE0162 | 1 (step b) | 48a; 12-04b item 2; addendum 12-04b rows 10-13 | stands; predicted again at commit 1 |")
w("| k04-dynfn 8, 22; k06-early 26, 45, 46, 60, 61; k09-gate-forms message | EE0075, EE0076, EE0138, EE0130, EE0121, EE0015, EA0009 | 1 (step d, window 1) | 48b, 50b; 12-04b item 3, 12-05 item 2; addendum rows 14-21 | recorded as not read (89a) |")
w("| plan row 1 \"dynamic functions unmoved\" read as `CheckDynamicFunction` | - | 1 | 48c; 12-04b item 4 | stands |")
w("| PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype revised to a method in 1a | (EE0075, session's reading) | 1 (step c) | 48d; 12-04b item 5 | stands; see Q-155-48 |")
w("| CreateClass.cs's two literals, one file | - | (part I) | 44a, 46a, 50c | stands |")
w("| J000072 sloppy, J001979 sloppy: K refused -> accepted; strict variants stay refused | (no row; the deleted check) | 2 (`e44f57f7`, step a) | 50a; 12-05 item 1; addendum 12-05; at part C 59a, 12-08 | stands; predicted again at commit 2 |")
w("| CompilerTests.Duplicate_Params_Rejected_In_Generators / _In_Async_Functions under \"use strict\" in commit 2 | - | 2 (step c) | 50a | stands |")
w("| vectors ee0097, ee0111, ee0147: SyntaxError -> expected value | D42 (corpus) | 2 (`358fec68`, step d) | 53a; 12-06 item 1; addendum 12-06 | stands; predicted again at commit 2 |")
w("")
w("The list's rule for anything else (unchanged by every addendum):")
w("")
M(PRE, 17, 21)
M(PRE, 97, 101, "section 3.3: no K move to acceptance but under K4")
M(PRE, 192, 193)

# ---------------------------------------------------------------------------------------------------------------------
w("## 10. Step c and its timing (72a's context)")
w("")
w("The test that failed at commit 2, at 783e5759 = 18345e2b (unchanged since 2026-11-10):")
w("")
M(TST, 43, 54)
M(TST, 64, 90)
w("**What is recorded, by commit.** For commits 1 to 1c and for every A-3 candidate of commit 2, no step-c timing figure")
w("survives: the dated texts of 12-04b to 12-08 never mention the test, a ratio or a timing [checked 2026-12-11: no")
w("\"timing\", \"ManyTopLevel\", \"DeclarationDense\" or \"8.0\" before each file's quoted rule]. A-3's step-c answers are")
w("otherwise [LOST] but for 48d's test (commit 1) and 50a's two tests (commit 2). At B-1r, commit 2 (27d7db41) failed")
w("8.9x then 9.5x and passed at its third taking after 72a's measurement and 73a (section 7.5). The later history, as the")
w("owner was told it in Q-155-43:")
w("")
T(2035, "History: commit 2 failed both takings (8.9x, then 9.5x) and passed its third after the 72a measurement. B-1c1 (8.1x) and B-1c2 (9.5x) failed and then passed their reruns. c3a3, c3a4 and c3b2 passed at the first taking.")
w("The drafted (fuller) form of that history, never asked in these words:")
w("")
T(1961, "History: commit 2 (27d7db41) failed at both takings at B-1 (8.9x, then 9.5x at its rerun), was read as host timing after a locked measurement (72a, 73a) and passed at its third taking;")
w("What 72a's measurement was, only as a later draft describes \"a 72a-form\" one (a drafted option, never asked):")
w("")
T(1992, "a 72a-form locked measurement of 3a `efc1ecee` against the candidate, this test only, nothing else on")
T(1993, "the machine, its rule fixed before")
S(70, 71, "72a and 73a")
w("72a's and 73a's texts, the measurement's output, its rule and its figures are [LOST]. B-1c2's 3b candidate's figures")
w("(3525 ms vs 371 ms, 9.5x) and c3b2's pass (18.115 s) are 3b's, recorded in the reconstruction; no millisecond figure")
w("for commit 2's takings survives [LOST].")
w("")
w("**What governs step c in the redo** (records after the loss):")
w("")
R(925, note="88a")
R(927, note="90a")
w("[inference] For the redo's commits 1 to 2: a fail-then-pass taking continues (90a); both takings failing stops to the")
w("owner (90a), which is what commit 2 did at B-1 (72a then measured; 72a's text is lost and is not applied, 88a).")
w("")

# ---------------------------------------------------------------------------------------------------------------------
w("## 11. The predictions the redo must re-earn, as the records give them [inference: a table drawn from sections 3-10]")
w("")
w("\"As the reference\" means no move outside the hashed list with its three addenda and the 12-08 file. Every cell is a")
w("recorded answer or is marked [LOST]; window-1 answers are omitted under 89a.")
w("")
w("| Commit | a/b (parse corpus, dumps, part C, closure suites) | c (test projects) | d (vectors, bundle probes) | e (test262 subsets) |")
w("|---|---|---|---|---|")
w("| 1 | the four EE0162 variants P accepted -> refused, K message moved (M); nothing else outside the list | PropertyStoreCacheTests.ASuper... fails (48d); timing [LOST] | V046 does not move (the defect, (h)); vectors [LOST] | no move outside the list [inference]; counts [LOST] |")
w("| 1a | as 1 [inference] | the revised test passes [inference] | V046 moves to SyntaxError (C1 EA0007) [inference] | as 1 [inference] |")
w("| 1b | strict J000072 JSE1580, J001979 JSE1530 (aid); rest [LOST] | [LOST]; then 4 new CS0419 build warnings (o) | [LOST] | [LOST] |")
w("| 1c | [LOST]; no new build warning against the reference (o) | [LOST] | ee0097, ee0111, ee0147 still SyntaxError | [LOST] |")
w("| 2 | J000072, J001979 sloppy K refused -> accepted (50a, 59a); strict stay refused | the two duplicate-parameter tests revised under \"use strict\"; recorded at B-1r: timing failed 8.9x, 9.5x, passed at the third taking after 72a | ee0097, ee0111, ee0147 SyntaxError -> expected value (53a) | equal to the reference in the steps with negative tests: e-eval 694 660/34, e-annexb 2102 1999/99/4, e-class 5924 5144/747/33; the steps without negative tests [LOST] |")
w("")

# ---------------------------------------------------------------------------------------------------------------------
w("## 12. What is lost (for commits 1 to 2, the merge and R1)")
w("")
w("- Every line of code of commits 1 to 1c and 2, every commit message, every tree, the merge's parents, R1's text.")
w("- The A-3 briefs, the stop records of commit 1 and of each commit-2 candidate and their addenda, the reviews of 1a")
w("  and 1c and of `358fec68`, the fixer's addendum D (reading (i)'s source), `model-composition-2026-12-06.txt`,")
w("  `a3/departures.log`, `a3/standdowns.log`, `a3/pending-records.txt`, the A-5 review `review-commit2-commit3a.md` (but")
w("  the quoted edits) and the diffs `commit2-candidate-27d7db41-over-38c38f8f.diff` and its message file.")
w("- Every step output: A-2's `ref/`, `a3/c1*`, `a3/c2*`, `b1/c2/*`; the codes aid's outputs; every count and figure not")
w("  quoted above, among them every step-c time and ratio at A-3, and commit 2's B-1r times in ms.")
w("- Answers 72a and 73a (texts); whatever records line described commit 2's B-1r commit, the merge and R1.")
w("- Window 1's probe sets (89a): 48b's items and y04's commit-2 answer can no longer be read.")
w("")

# ---------------------------------------------------------------------------------------------------------------------
w("## 13. Owner-reserved points these facts raise (drafted, not asked; numbering from NEXT_Q = Q-155-48)")
w("")
w("Why they are the owner's: readings (h), (i), (n), (o) and (p) are the session's under the 2026-10-18 direction, and \"A")
w("reading changed after an SJL-15.5 run or scratch comparison is seen is the owner's\" (SharedLibraries.md L5040);")
w("48d's words (\"In commit 1's follow-up\") are the owner's own. A-3 committed each commit before its gated steps")
w("(commit 1 made 13:49:06Z, its steps from 13:56:29Z), while the redo gates each candidate before it is committed")
w("(reading (s); re-plan section 7) [inference], so commit 1's recorded step-c failure would now stop the candidate. 87a")
w("names the redo's stages as \"commits 1 to 1c\". Q-155-48 is moot if Q-155-49's third option is taken.")
w("")
MX(D06, 53, "it may be made as consecutive commits 3a, 3b, ... (one row family each, each candidate gated a-e and compared before commit)", "reading (s), for commit 3")
R(924, note="87a")
MX(SL, 5040, "A reading changed after an SJL-15.5 run or scratch comparison is seen is the owner's.")
w("**Q-155-48 (draft): commit 1's step c in the redo.** \"SJL-15.5 (Q-155-48): at A-3, commit 1 was made first and gated")
w("after; its step c failed one compiler test, PropertyStoreCacheTests.ASuperAssignmentStillTargetsTheHomeObjectsPrototype")
w("(`super.x` in a plain function-valued property, which the library now refuses), and your answer 48d revised it 'in")
w("commit 1's follow-up' (1a). The redo gates each candidate before committing it, so the redone commit 1 would stop at")
w("step c on the same test. How should it be read?\"")
w("- **\"Admit it at commit 1, revise at 1a (Recommended)\":** a dated text, written before the redo's reference run with")
w("  89a's, admits at the redone commit 1's step c exactly that one test failing with that SyntaxError; 1a revises it as")
w("  48d says; any other step-c failure still stops. Keeps 48d's words.")
w("- \"Revise it in commit 1\": the revision moves into commit 1 (departs from 48d's \"follow-up\").")
w("- \"Stop and ask at the run\": the candidate stops at step c as recorded and the case comes to you then.")
w("")
w("**Q-155-49 (draft): the recorded defects of commits 1 to 1c.** \"SJL-15.5 (Q-155-49): commits 1a to 1c each fixed what")
w("the commit before it got wrong or left: V046's missing caller records for an indirect eval (reading (h), at 1a), 1a's")
w("wider extent of the empty caller list (reading (n), at 1b), and 1b's four CS0419 warnings (reading (o), at 1c). The")
w("redo re-derives these commits on paper. Should it write the known defects again so that each commit re-earns its")
w("recorded answers?\"")
w("- **\"Recorded order, defects not re-made (Recommended)\":** the redone commits keep the recorded order and purposes")
w("  (1: the parse with the model on; 1a: 48d's revision and reading (i)'s map; 1b: the narrowing of (n); 1c: the crefs of")
w("  (o)), but none writes a defect or a wider form that a later commit is known to fix: each fix lands where its defect")
w("  would have been made; predictions are re-derived accordingly (V046 moves at commit 1, as the list allows, C1 EA0007);")
w("  a commit left with nothing to change (likely 1b and 1c) is recorded as not made, with its reason, never made empty.")
w("  Departs from 87a's \"commits 1 to 1c\" where a commit is left empty.")
w("- \"Re-create each as recorded\": commit 1 without V046's caller records, 1a with the wider extent, 1b with the")
w("  ambiguous crefs; every recorded step answer is re-earned as filed.")
w("- \"One commit 1, then 2\": 1a to 1c folded into commit 1 (departs from 87a's \"commits 1 to 1c\").")
w("")
w("Not owner items [S, the session's]: where reading (p)'s `docs/public-api.md` row lands in the redo (\"A-3's records")
w("commit\"; whether that was R1 or a later records commit is [LOST]); whether redone commit 2's offset map throws on a")
w("collision (review item 2-4; a design choice inside the compiler folder, reviewed before the run).")
w("")

open(OUT, "w", encoding="utf-8").write("\n".join(out) + "\n")
print("written", OUT, len(out), "lines")
