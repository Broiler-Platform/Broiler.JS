import subprocess, sys
R = "/tmp/claude-0/s/800530948112/scratchpad/rebuild/"
T = R + "src/transcript-extract.txt"
REP = R + "out/recovered/b1c2r-run-report.md"
C2S = R + "out/recovered/SESSION-RESPONSE-c2s-draft.md"
PD = "docs/evidence/sjl-15-001/cutover/predeclared/a0/list/predeclared.md"
SL = "docs/roadmap/SharedLibraries.md"
DR = "docs/evidence/sjl-15-001/decision-rule-revised-"

def lines_file(p):
    return open(p, encoding="utf-8").read().split("\n")

def lines_git(repo, rev, path):
    return subprocess.run(["git", "-C", repo, "show", "%s:%s" % (rev, path)], capture_output=True, check=True).stdout.decode("utf-8").split("\n")

JS = lambda p: lines_git("/home/user/broiler.js", "18345e2b", p)
VM = lambda p: lines_git("/home/user/Broiler.VM", "731c0afc", p)

checks = [
 ("T L47 B1_LIST_SHA256", lambda: lines_file(T), 47, 47, "B1_LIST_SHA256"),
 ("T L47 label map c -> c-35c", lambda: lines_file(T), 47, 47, "label map c -> c-35c"),
 ("T L47 one 35c same-binary rerun", lambda: lines_file(T), 47, 47, "takes its one 35c same-binary rerun"),
 ("REP L291 All 7 runs", lambda: lines_file(REP), 291, 291, "All 7 runs went through run-step-v12.sh with B1_LIST_SHA256=86daa821"),
 ("REP L291 A3_PREV_LABEL follows 3a's map", lambda: lines_file(REP), 291, 291, "A3_PREV_LABEL follows 3a's map"),
 ("REP L291 A3_ALLOW given in full", lambda: lines_file(REP), 291, 291, "A3_ALLOW given in full as an absolute path"),
 ("JS 12-04b L8-9 clean git archive", lambda: JS(DR + "2026-12-04b.md"), 8, 9, "clean `git archive`"),
 ("T L1541 suite.log expects", lambda: lines_file(T), 1541, 1541, "the sum the steps' suite.log expects"),
 ("REP L92 disk.log watchdog.txt", lambda: lines_file(REP), 92, 92, "logs/disk.log and logs/watchdog.txt"),
 ("REP L157 check-step.rc is 10", lambda: lines_file(REP), 157, 157, "check-step.rc"),
 ("JS predeclared L17-21 difference outside", lambda: JS(PD), 17, 21, "A difference outside it stops the step and is reported"),
 ("T L1554 STOP quote", lambda: lines_file(T), 1554, 1554, "ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount ['Passed'] -> ['Failed']"),
 ("REP L563 32 STOP lines", lambda: lines_file(REP), 563, 563, "32 STOP lines plus the summary line"),
 ("JS 12-04b L11-12 step a", lambda: JS(DR + "2026-12-04b.md"), 11, 12, "parse-corpus tool of bundle `sjl-12-001`"),
 ("JS predeclared L69-70 698 lines", lambda: JS(PD), 69, 70, "or a first diagnostic outside the line's candidates, is a stop"),
 ("JS DeclDense L86-89 message", lambda: JS("Broiler.JS/Broiler.JavaScript.Compiler.Tests/DeclarationDenseSourceTests.cs"), 86, 89, "top-level declarations took"),
 ("REP L149 a pass prints no times", lambda: lines_file(REP), 149, 149, "a pass prints no times or ratio"),
 ("C2S L210 c-35c check-step", lambda: lines_file(C2S), 210, 210, "b1/c3b/c-35c/check-step.txt"),
 ("JS run_probes L7 PROGRAM", lambda: JS("docs/evidence/sjl-15-001/probes/run_probes.sh"), 7, 7, "PROGRAM names the probe program"),
 ("REP L119 b1 probes 12 MATCH", lambda: lines_file(REP), 119, 119, "12 MATCH"),
 ("REP L232 includeNegative", lambda: lines_file(REP), 232, 232, "includeNegative=True"),
 ("JS run_test262 L2481-2497 infra", lambda: JS("scripts/compliance/run_test262.py"), 2481, 2497, "_infrastructure_failure_result"),
 ("JS predeclared L159 6fda6ca4", lambda: JS(PD), 159, 159, "6fda6ca4"),
 ("JS 12-04 L13-14 verifier took each step", lambda: JS(DR + "2026-12-04.md"), 13, 14, "found the same answers"),
 ("JS SL L5061 PR-155-18", lambda: JS(SL), 5061, 5061, "An independent verifier retakes each locked run"),
 ("REP L47 pin-check rc 0", lambda: lines_file(REP), 47, 47, "--pin-check` returned rc 0"),
 ("REP L273 gate passed lines", lambda: lines_file(REP), 273, 273, "gate passed"),
 ("VM go-w26 L2-3 lock held", lambda: VM("docs/evidence/sjl-15-001/w2/stages/w2-6-w2-7/scripts/go-w26.sh"), 2, 3, "held from before the gate until it"),
 ("JS SL L5070 PR-155-27", lambda: JS(SL), 5070, 5070, "with a recovery order needing no owner"),
 ("VM README L2089 compressed next", lambda: VM("docs/evidence/sjl-15-001/README.md"), 2089, 2089, "completed scratch folders are compressed next"),
 ("REP L587 cleanup-v12 --plan --kept", lambda: lines_file(REP), 587, 587, "removed with cleanup-v12.sh --plan, then --kept"),
 ("REP L140 15 OK before mk-tree", lambda: lines_file(REP), 140, 140, "15 OK just before each mk-tree-v12.py call"),
 ("JS SL L5046 PR-155-3 Frontend", lambda: JS(SL), 5046, 5046, "PR-155-3"),
 ("REP L575 370 lines", lambda: lines_file(REP), 575, 575, "Its first 370 lines hash to the launch value"),
 ("REP L287 never afterwards", lambda: lines_file(REP), 287, 287, "at the time, never afterwards"),
 ("T L183 v13 notes", lambda: lines_file(T), 183, 183, "the e-step 35c warnings reference"),
 ("JS SL L5063 PR-155-20 one lock", lambda: JS(SL), 5063, 5063, "the machine's one lock"),
 ("JS SL L5065 PR-155-22", lambda: JS(SL), 5065, 5065, "PR-155-22"),
 ("JS SL L5068 PR-155-25", lambda: JS(SL), 5068, 5068, "PR-155-25"),
 ("JS SL L5058 PR-155-15", lambda: JS(SL), 5058, 5058, "DirectEvalStrictnessAndHeritageTests"),
 ("VM README L1350-1355 35c", lambda: VM("docs/evidence/sjl-15-001/README.md"), 1350, 1355, "35c"),
 ("T L70 machine rule", lambda: lines_file(T), 70, 70, "nothing else runs on the machine"),
 ("REP L102 No exit 87", lambda: lines_file(REP), 102, 102, "No exit 87, 88, 90 or 91 occurred"),
 ("T L1698 counts 5924", lambda: lines_file(T), 1698, 1698, "5924"),
 ("REP L96 1229", lambda: lines_file(REP), 96, 96, "1229"),
 ("JS predeclared L46-55 none can be named now", lambda: JS(PD), 46, 55, "none can be named now"),
 ("JS predeclared L192-193 no row", lambda: JS(PD), 192, 193, "no row"),
 ("JS predeclared L114-115 manifest digest", lambda: JS(PD), 114, 115, "manifest digest"),
 ("JS classify_c L98 usage", lambda: JS("docs/evidence/sjl-15-001/tools/part-c/classify_c.py"), 98, 98, "<base d1>"),
 ("REP L466 mk-tree HASHCHECK", lambda: lines_file(REP), 466, 466, "mk-tree-v12.py"),
 ("REP L463 departure seconds", lambda: lines_file(REP), 463, 463, "DEPARTURE"),
 ("T L171 nothing by hand inside a lock", lambda: lines_file(T), 171, 171, "nothing by hand inside a lock"),
 ("T L165 no pkill/killall", lambda: lines_file(T), 165, 165, "pkill"),
]
ok = bad = 0
for name, src, a, b, needle in checks:
    try:
        L = src()
        seg = "\n".join(L[a - 1:b])
        flat = " ".join(seg.split())
        hit = needle in seg or " ".join(needle.split()) in flat
    except Exception as e:
        hit = False; seg = "ERR %s" % e
    if hit:
        ok += 1; print("OK   ", name)
    else:
        bad += 1; print("MISS ", name, "|", seg[:300].replace("\n", " / "))
print("ok=%d miss=%d" % (ok, bad))
