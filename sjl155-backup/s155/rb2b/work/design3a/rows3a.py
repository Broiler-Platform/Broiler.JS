#!/usr/bin/env python3
"""rows3a.py (python3 -I), RB-2b, paper only, 2026-12-11. Writes, for commit 3a's snippets:
  snippets-3a/expected.tsv       v13's devcheck form: <id> TAB DECISIVE|EXPECT|DIAG TAB <3a's predicted value> TAB <snippet>
  snippets-3a/expected-rows.tsv  the full table: predicted 3a, node v22 (read from node-answers.tsv), edition, commit 2
                                 [inference unless RECORDED], direction against commit 2, mechanism, basis
  snippets-3a/SHA256SUMS (all of the above) and MANIFEST.sha256 (the .js files only, the form v13's run-step reads)
  allow-prev-3a.draft.tsv        the step-d allow rows against commit 2 (answer 98a; v13 spec 2.2 form), snippet rows with
                                 the sha256 of the output text v13 hashes ("<id> => <value>\\n# exit=0\\n"), the previous
                                 answer to be confirmed from b1/c2/d before 3a's first gated step
Run from rb2b/: python3 -I work/design3a/rows3a.py
Revised by RB-2b's fixer (2026-12-11, after the three-lens review; [S]): rows 18, 24, 26, 32 re-derived and 33-38 added;
residual labels [S]; MANIFEST.sha256 holds the unconditional snippets and MANIFEST-y04-conditional.sha256 the eight
y04 snippets (3a-01 to 3a-08), conditional on Q-155-59 (RB-2b's second question); RB-1b's s12-blockargs gets a
CONDITIONAL allow row (its row ba-arrow-non-simple-after moves at 3a).
Fix round 2 (2026-12-11, [S]): the questions are numbered Q-155-58, Q-155-59 and Q-155-60 (RB-2b's first, second and third);
expected-rows.tsv gains a last column, each snippet's Dynamic answers and per-entry reasons under design-3a.md 3.2's corrected
derivation, read from work/fix2/snippet-reasons.tsv (trace-reasons.js); no predicted answer changes.
Fix round 3 (2026-12-11, after the second review, [S]): rows 3a-39 to 3a-51 added (design-3a.md 5.1 group M); the reasons
column is read from work/fix3/snippet-reasons3.tsv (trace3.js, which adds the entry mixes and holder facts the second review
named); no earlier row's predicted answer changes.
RB-2 close-out (2026-12-11, [S]): answer 102a (Q-155-59) puts the eight y04 snippets (COND) in the step-d set before RB-4:
MANIFEST.sha256 names every .js and MANIFEST-y04-conditional.sha256 is no longer written (its last text is kept in
work/pre-closeout/snippets-3a/). At the close-out this script did not reproduce snippets-3a/expected-rows.tsv byte for
byte (rows 3a-46, 3a-47, 3a-50 carry later citation text here), so it was not rerun; work/closeout/merge-y04.py wrote
the two sum files with this tail's logic.
"""
import hashlib, os

SN = "snippets-3a"
node = {}
for l in open("work/design3a/node-answers.tsv", encoding="utf-8"):
    name, out = l.rstrip("\n").split("\t", 1)
    node[name] = out.split(" => ", 1)[1]

# name, kind, predicted 3a, edition, commit 2, commit-2 basis, direction vs commit 2, mechanism, basis/source
R = [
 ("3a-01-y04", "DECISIVE", "function:function", "function:function", "undefined:function", "RECORDED (76a)", "toward", "M4+M5", "y04's text (TX L1024); 76a; 77a"),
 ("3a-02-y04-indirect", "EXPECT", "function:function", "function:function", "undefined:function", "inference (bridge Annex B rule: an arrow's hoisted var arguments, as y04 at commit 2)", "toward", "M4+M5", "diag-11's description (TX L1024; c3a2: object:function)"),
 ("3a-03-y04-direct-top", "EXPECT", "function:function", "function:function", "undefined:function", "inference (as 02)", "toward", "M4+M5", "diag-18's description (c3a2: function:function)"),
 ("3a-04-y04-args", "EXPECT", "function:function", "function:function", "undefined:function", "inference (as 02)", "toward", "M4+M5", "diag-16's description (c3a2: object2:function)"),
 ("3a-05-y04-outer-reads", "EXPECT", "object|function:function", "object|function:function", "undefined|undefined:function", "inference (as 02)", "toward", "M4+M5", "diag-01/12's description"),
 ("3a-06-y04-h-plain", "EXPECT", "function:function", "function:function", "function:function", "inference", "unmoved", "M4+M5", "diag-02/13's description"),
 ("3a-07-y04-eval-in-h", "EXPECT", "function:function", "function:function", "undefined:function", "inference (as 02)", "toward", "M4", "diag-03/14's description"),
 ("3a-08-y04-g-no-eval", "EXPECT", "function:function", "function:function", "undefined:function", "inference (as 02)", "toward", "M4 (compiled reads only)", "diag-04/15's description"),
 ("3a-09-arrow-keeps-enclosing", "DECISIVE", "function|object", "function|object", "function|object", "inference (the arrow's hoisted var takes the copy-out)", "unmoved", "M4", "B.3.2.1; DynamicReason.BlockFunction"),
 ("3a-10-arrow-at-program", "EXPECT", "function|undefined", "function|undefined", "function|undefined", "inference (as 09)", "unmoved", "M4 (outer binding at program scope)", "B.3.2.1"),
 ("3a-11-arrow-write-before", "EXPECT", "function|number", "function|number", "function|object", "inference (the write reaches the arrow's hoisted var)", "toward", "M4 (forwarding write)", "B.3.2.1; declarative SetMutableBinding"),
 ("3a-12-nonsimple-param-closure", "EXPECT", "object|function", "object|function", "function|function", "inference (the non-arrow copy-out overwrites the one materialised binding)", "toward", "M4 (non-simple holder)", "FDI step 28 (separate varEnv); B.3.2.1"),
 ("3a-13-arrow-before-after", "DECISIVE", "object|function", "object|function", "undefined|function", "inference (the arrow's hoisted var, undefined before the block)", "toward", "M4", "B.3.2.1 ('F is not arguments': no var binding)"),
 ("3a-14-function-copy-out", "DECISIVE", "object|function|function", "object|function|function", "object|function|function", "inference (Issue971Tests at 783e5759 assert the first two parts)", "unmoved", "AB1 under 53b (Static)", "10.2.11; B.3.2.1"),
 ("3a-15-escape-closure", "EXPECT", "object", "function", "function", "inference (the overlay captures the arrow's hoisted var)", "away (residual: RS2 escape, 77a's name; shape re-derived [S])", "M4 (frame registration)", "77a: RS2 escape c3a3-10/11 (its snippets LOST; shape re-derived [S])"),
 ("3a-16-arrow-eval-var-local", "DECISIVE", "2:1", "2:1", "2:2", "inference (V015's recorded 2 at the base: predeclared list section 6)", "toward", "M2+M3 (rule (b))", "FF5; V015; vector scopes/ff5/0004"),
 ("3a-17-arrow-eval-arguments", "EXPECT", "number:object", "number:object", "number:number", "inference (the eval's var lands on the enclosing arguments binding, as V015's)", "toward", "M2+M3", "74a (arrow arguments under its own sloppy direct eval)"),
 ("3a-18-arrow-eval-closure", "EXPECT", "ReferenceError:undefined", "3:undefined", "3:number", "inference, medium (the base runs an arrow body's eval without an activation, so the var y nobody declares takes the global path: VisitCallExpression.cs L116, L148-151; DirectEvalSupport.cs L180; E/JSContext.cs L1124-1129, L1397-1406; review 2026-12-11)", "away (residual [S] R-3a-1 of this design)", "M3 (rule (b)); M2 makes no shadow for an undeclared name (VisitIdentifier.cs L95-96)", "FF5; review 2026-12-11"),
 ("3a-19-function-eval-var", "EXPECT", "inner|outer", "inner|outer", "inner|outer", "inference (V012)", "unmoved", "M2", "V012's row"),
 ("3a-20-strict-arrow-eval", "EXPECT", "undefined", "undefined", "undefined", "inference (V017's kind)", "unmoved", "-", "strict eval code"),
 ("3a-21-arrow-param-eval", "EXPECT", "param|undefined", "param|undefined", "param|undefined", "inference (test262 eval-code/direct/arrow-fn-* pass at the reference)", "unmoved", "M2+M3", "FF5"),
 ("3a-22-with-eval", "EXPECT", "o", "o", "o", "inference (V018's kind)", "unmoved", "-", "RS2 (With: 3b's)"),
 ("3a-23-eval-shadow-param", "EXPECT", "param|param|outer", "param|param|outer", "param|param|outer", "inference (the existing eval-shadow lowering)", "unmoved", "M2", "FDI step 20 note"),
 ("3a-24-tail-depth", "DIAG", "RangeError", "implementation-defined (sloppy code has no proper tail calls; function given stack)", "function", "inference (script-host tail calls through the trampoline)", "away (residual [S] R-3a-2 of this design, M5's holder clause; X3-K tail form's own shape LOST)", "M5 (holder clause)", "this design's R-3a-2 [S]; that 77a's X3-K tail form c3a3-07 is of this kind is an inference"),
 ("3a-25-program-walk", "EXPECT", "function", "undefined", "undefined", "inference (no frame binding at commit 2)", "away (residual: program-scope walk, 77a's name c3a3-13; shape re-derived [S])", "M4 (frame registration)", "77a: program-scope walk c3a3-13 (its snippet LOST; shape re-derived [S])"),
 ("3a-26-program-walk-base", "DIAG", "number", "undefined", "number", "inference (the function's eval var is on its frame at the base; the indirect eval is not in tail position, so the frame is live)", "unmoved (a base residual)", "-", "the walk at the base (control)"),
 ("3a-27-program-walk-tail", "EXPECT", "function", "undefined", "undefined", "inference (as 25)", "away (residual: program-scope walk, 77a's name c3a3-12; shape re-derived [S])", "M5", "77a: c3a3-12, made by patch 03 (its snippet LOST; shape re-derived [S])"),
 ("3a-28-walk-forms", "EXPECT", "2,1,3,5,,6,7,8,1,x1,true,TypeError,fin,true,function", "2,1,3,5,,6,7,8,1,x1,true,TypeError,fin,true,function", "2,1,3,5,,6,7,8,1,x1,true,TypeError,fin,true,function", "inference", "unmoved", "M1", "74a (typed walk)"),
 ("3a-29-for-let-eval", "EXPECT", "0,1,2", "0,1,2", "0,1,2", "inference", "unmoved", "M1 (H-1)", "74a (offset map)"),
 ("3a-30-async-arrow-eval", "EXPECT", "4:number", "4:number", "4:number", "inference", "unmoved", "M3 (async arrow)", "F-3a-7"),
 ("3a-31-async-arrow-holder", "EXPECT", "function|undefined", "function|undefined", "function|undefined", "inference (the async arrow's hoisted var)", "unmoved", "M4 (heap frame)", "F-3a-7"),
 ("3a-32-arrow-eval-shadowed", "EXPECT", "2:1", "2:1", "2:2", "inference, medium (the base runs an arrow body's eval without an activation, so its var reaches f's x through the overlay and g's still-uninitialised shadow forwards to it: VisitCallExpression.cs L116, L148-151; DirectEvalSupport.cs L180; E/JSContext.cs L723-729; review 2026-12-11)", "toward", "M2+M3 (rule (b))", "FF5; V015's kind"),
 ("3a-33-holder-own-eval", "EXPECT", "object|function", "object|function", "undefined|function", "inference (the arrow's hoisted var arguments; the base shadows no arguments)", "toward", "M2+M4 (one binding: the eval shadow is the created cell)", "B.3.2.1; review 2026-12-11"),
 ("3a-34-arrow-param-closure", "EXPECT", "object|function", "object|function", "object|undefined", "inference, medium (the base binds the declaration block-locally and skips the copy-out in a non-simple arrow, FastCompiler.cs L684-690, L769-774, so the body's hoisted var stays undefined; the parameter closure, compiled before the body, reads the enclosing binding)", "toward", "M4 (the cell made after the parameters, in the body scope)", "K1 (an arrow with non-simple parameters); K14; B.3.2.1; FDI step 28"),
 ("3a-35-param-arrow-body-eval", "EXPECT", "1:undefined", "1:undefined", "1:undefined", "inference (the base gives an arrow in a parameter initialiser its activation, VisitCallExpression.cs L148)", "unmoved", "M3 (the arrow's own facts, not parameterInitializerDepth)", "FF5; review 2026-12-11"),
 ("3a-36-tail-frame-eval-var", "EXPECT", "2", "2", "2", "inference, medium (the base's arrow-body eval var takes the global path, which h's eval reads)", "unmoved", "M5 (rule-(b) clause)", "review 2026-12-11"),
 ("3a-37-arrow-tail-depth", "DIAG", "RangeError", "implementation-defined (sloppy code has no proper tail calls; function given stack)", "0", "inference (script-host tail calls through the trampoline)", "away (residual [S] R-3a-2 of this design, M5's rule-(b) clause)", "M5 (rule-(b) clause)", "this design's R-3a-2 [S]; review 2026-12-11"),
 ("3a-38-param-named-arguments", "EXPECT", "number", "number", "number", "inference (the parameter is the binding; no copy-out where a parameter is named arguments)", "unmoved", "M4 (no holder: the model gives no alias, B.3.2.1)", "B.3.2.1; review 2026-12-11"),

 ("3a-39-arrow-var-arguments", "EXPECT", "undefined|function", "undefined|function", "undefined|function", "inference (the arrow's own var arguments takes the copy-out, as the bridge's hoisted var does)", "unmoved", "M4 (no holder: alias kind Var, not BlockFunctionAlias)", "B.3.2.1 (an existing var: SetMutableBinding on it); second review (MS-1 A)"),
 ("3a-40-arrow-top-function-arguments", "EXPECT", "function|function", "function|function", "function|function", "inference (the top-level function initialises the binding at entry; the copy-out overwrites it)", "unmoved", "M4 (no holder: alias kind Function)", "FDI step 36; B.3.2.1; second review (MS-1 B)"),
 ("3a-41-nonsimple-var-arguments", "EXPECT", "object|function", "object|function", "object|function", "inference, medium (VisitBlock.cs L69-90 gives the body var arguments the arguments object; the copy-out's outer-binding search finds it, FastCompiler.cs L868-896)", "unmoved", "M4 (no holder: alias kind Var)", "FDI step 28.f.i.4; B.3.2.1; second review (MS-1 C)"),
 ("3a-42-holder-under-arrow-eval", "EXPECT", "number|function", "number|function", "undefined|function", "inference (the holder arrow's hoisted var arguments, undefined until its block, as 3a-13)", "toward", "M4 (the cell's outer is the outer arrow's eval shadow of arguments, by the model's next entry) + M3", "B.3.2.1; EDI (rule (b)); second review (MS-2 N1)"),
 ("3a-43-arrow-eval-reads-past-holder", "EXPECT", "number|number", "number|number", "undefined|number", "inference, medium (h's hoisted var; the outer arrow's eval var reaches f's eagerly materialised arguments through the overlay, which the outer arrow's own read takes, as 3a-17 at commit 2)", "toward", "M4 + M2 + M3", "B.3.2.1; EDI; second review (MS-2 N2)"),
 ("3a-44-holder-param-eval", "EXPECT", "number|function", "number|function", "undefined|function", "inference, medium (the parameter eval runs with the arrow's activation, VisitCallExpression.cs L148; the body's hoisted var arguments is undefined until the block)", "toward", "M4 (the cell, registered after the parameter initialisers, forwards to the arrow's parameter-level eval shadow) + M2", "FDI step 19 (calleeEnv); B.3.2.1; second review (MS-2 P5)"),
 ("3a-45-arrow-eval-arguments-with", "EXPECT", "number|object", "number|object", "number|number", "inference, medium (the eval var lands on f's eagerly materialised arguments through the overlay, CreateFunction.cs L400-403; the with fallback, VisitIdentifier.cs L415-429, and f's own read take it)", "toward", "M2 + M3 (the with fallback is the arrow's eval shadow of arguments)", "EDI (rule (b)); 9.1.1.2 (object record); second review (MS-3 W1)"),
 ("3a-46-holder-with-read", "EXPECT", "function", "function", "object", "inference, medium (under with the static lookup refuses the arrow's hoisted var outside the with boundary, VisitIdentifier.cs L263-288, and the with fallback is f's materialised arguments, L415-429)", "toward", "M4 (the with fallback is the holder's cell)", "B.3.2.1; second review (MS-3 W2)"),
 ("3a-47-arrow-eval-var-with", "EXPECT", "1|0", "1|0", "1|1", "inference, medium (the eval var reaches f's x through the overlay, V015's kind; the with read's run-time lookup finds it, E/JSContext.cs L1598-1631)", "toward", "M3 (rule (b): the run-time lookup finds the arrow frame's binding before the overlay, E/JSContext.cs L1633-1636)", "EDI (rule (b)); second review (MS-3 W3)"),
 ("3a-48-arrow-param-expr-own-param", "EXPECT", "2:2", "2:1", "2:2", "inference, medium (the arrow body's eval runs without an activation; its var a assigns the visible parameter through the overlay)", "unmoved (a base answer 3a keeps; FF4's separate VariableEnvironment is not 3a's)", "M2 (the binding function's own entry keeps the base lowering) + M3 (the eval's var a reuses the parameter, GetImmediateVarEnvNames)", "FDI step 28; second review (MS-4 P4)"),
 ("3a-49-function-param-expr-own-param", "DIAG", "2:2", "2:1", "2:2", "inference, medium (the function's eval var a reuses the parameter binding, FastFunctionScope.cs L789-815)", "unmoved (a base answer)", "- (a non-arrow function: the base's lowering)", "FDI step 28; second review (MS-4 P2, control)"),
 ("3a-50-eval-code-holder", "EXPECT", "undefined|function", "object|function", "undefined|function", "inference, medium (an arrow at eval code's top level has the eval program as its RootScope, so TryGetBlockScopedArguments, VisitIdentifier.cs L355, finds the arrow's hoisted var before the direct-eval check, L374-377)", "unmoved (R-3a-3 [S], eval code's top level: the cell has no outer binding)", "M4 (eval code's top level: fallback Inherited, no compile-time binding)", "B.3.2.1; EDI; second review (MS-5)"),
 ("3a-51-eval-arrow-in-holder", "EXPECT", "object|function", "object|function", "undefined|function", "inference (g's arguments reads h's hoisted var statically, VisitIdentifier.cs L395-396)", "toward", "M2 (g's eval shadow of arguments forwards to h's cell; the consistency check compares SloppyDirectEval entries only) + M4", "B.3.2.1; second review (P-2)"),
]
REASONS = dict(l.rstrip("\n").split("\t", 1) for l in open("work/fix3/snippet-reasons3.tsv", encoding="utf-8"))
names = sorted(n[:-3] for n in os.listdir(SN) if n.endswith(".js"))
assert sorted(REASONS) == names
assert names == [r[0] for r in R], (names, [r[0] for r in R])


def out_sha(name, value):
    return "sha256:" + hashlib.sha256(("%s => %s\n# exit=0\n" % (name, value)).encode("utf-8")).hexdigest()


with open(os.path.join(SN, "expected.tsv"), "w", encoding="utf-8") as w:
    w.write("# SJL-15.5 B-1 redo, commit 3a's snippets (RB-2b, 2026-12-11, paper): devcheck-v13.py's form, the design's\n"
            "# predicted answer at 3a; the full table is expected-rows.tsv.\n")
    for r in R:
        w.write("%s\t%s\t%s\t%s\n" % (r[0], r[1], r[2], r[0]))
with open(os.path.join(SN, "expected-rows.tsv"), "w", encoding="utf-8") as w:
    w.write("name\tkind\tpredicted 3a\tnode v22\tedition\tcommit 2\tcommit 2 basis\tdirection against commit 2\t"
            "node equals edition\tmechanism\tbasis\tpredicted 3a output sha256 (v13 row)\tcommit 2 output sha256 (v13 row, inference)\t"
            "model answers and derived reasons (design-3a.md 3.2, trace-reasons.js [simulation])\n")
    for r in R:
        n = node[r[0]]
        w.write("\t".join([r[0], r[1], r[2], n, r[3], r[4], r[5], r[6], "yes" if n == r[3] else "no (V8)" if not r[3].startswith("implementation") else "n/a",
                           r[7], r[8], out_sha(r[0], r[2]), out_sha(r[0], r[4]), REASONS[r[0]]]) + "\n")
moved = [r for r in R if r[6] != "unmoved" and not r[6].startswith("unmoved")]
with open("allow-prev-3a.draft.tsv", "w", encoding="utf-8") as w:
    w.write("# DRAFT [S], RB-2b 2026-12-11: commit 3a's allow file against commit 2 (answer 98a; v13 spec 2.2): step, key, previous\n"
            "# answer, new answer, design reference. Not a filed allow file. Rows marked by the comment line before them as\n"
            "# CONDITIONAL are admissible only if the owner admits their new answers against the reference before 3a's first\n"
            "# gated step (Q-155-58: the toward rows under its option 2 or 3, the away rows under option 3 only; under the\n"
            "# records' present rule, 94a, its recommended option 1, a designed snippet move stops step d as Q-155-7 and no\n"
            "# such row is filed); rows marked Q-155-59 also need that question's option 1 to keep\n"
            "# the y04 snippets at step d. Residual labels [S]: shapes re-derived by this design, not the lost\n"
            "# snippets. The previous answers are this design's inference and are\n"
            "# replaced by commit 2's observed row values (b1/c2/d) before the file is frozen; a difference goes back to review.\n")
    w.write("# admitted against the reference by the hashed list (C1 FF5: predeclared list sections 5 and 6)\n")
    w.write("d\td|probe|V015-FF5\t2\t1\tdesign-3a.md 7.4 (FF5, V015 2 -> 1)\n")
    w.write("d\td|vec|semantics/scopes/ff5/0004\t<commit 2's row: classified divergence, value 2>\t<the row of a matching vector, value 1>\tdesign-3a.md 7.4 (FF5, part E)\n")
    for r in moved:
        w.write("# CONDITIONAL (Q-155-58%s): %s, %s -> %s (%s)\n" % (" and Q-155-59" if r[0] in ("3a-01-y04", "3a-02-y04-indirect", "3a-03-y04-direct-top", "3a-04-y04-args", "3a-05-y04-outer-reads", "3a-07-y04-eval-in-h", "3a-08-y04-g-no-eval") else "", r[0], r[4], r[2], r[6]))
        w.write("d\td|snippet|%s\t%s\t%s\tdesign-3a.md 7.4 (%s)\n" % (r[0], out_sha(r[0], r[4]), out_sha(r[0], r[2]), r[0]))
# RB-1b's s12-blockargs (s155/b1probes/snippets-1-2/, read only): its row ba-arrow-non-simple-after moves at 3a (design-3a.md
# 7.4). Its output text as v13 records it ("<rows>\n# exit=0\n"), every other row at RB-1b's expected answer.
S12 = [("ba-function", "object|function"), ("ba-function-non-simple", "object|function"), ("ba-function-call-after", "copied"),
       ("ba-arrow-non-simple-after", None), ("ba-arrow-simple-after", "function|fn"), ("ba-parameter-named-arguments", "number"),
       ("ba-default-parameter-named-arguments", "number"), ("ba-let-blocks-copy-out", "number"), ("ba-method", "object|function"),
       ("ba-generator", "object|function")]


def s12_sha(moved):
    t = "".join("%s => %s\n" % (i, v if v is not None else moved) for i, v in S12) + "# exit=0\n"
    return "sha256:" + hashlib.sha256(t.encode("utf-8")).hexdigest()


with open("allow-prev-3a.draft.tsv", "a", encoding="utf-8") as w:
    w.write("# CONDITIONAL (Q-155-58): RB-1b's s12-blockargs (s155/b1probes/snippets-1-2/), row ba-arrow-non-simple-after, THROWS TypeError -> function|fn\n"
            "# (toward; K1's non-simple arrow and K14; design-3a.md 6, 7.4); previous answer inferred from code (high), every other row at\n"
            "# RB-1b's expected answer; both sums replaced by observed rows before the file is frozen\n")
    w.write("d\td|snippet|s12-blockargs\t%s\t%s\tdesign-3a.md 7.4 (s12-blockargs)\n" % (s12_sha("THROWS TypeError"), s12_sha("function|fn")))
COND = ["3a-01-y04", "3a-02-y04-indirect", "3a-03-y04-direct-top", "3a-04-y04-args", "3a-05-y04-outer-reads",
        "3a-06-y04-h-plain", "3a-07-y04-eval-in-h", "3a-08-y04-g-no-eval"]
lines = []
for f in sorted(os.listdir(SN)):
    if f.endswith(".js") or f in ("expected.tsv", "expected-rows.tsv"):
        lines.append("%s  %s" % (hashlib.sha256(open(os.path.join(SN, f), "rb").read()).hexdigest(), f))
# SHA256SUMS: this package's sums (the snippets and both expected files). MANIFEST.sha256: the snippet set as v13's
# run-step reads it (the .js files only), so that a reviewed revision of a predicted answer changes no hashed snippet.
open(os.path.join(SN, "SHA256SUMS"), "w", encoding="utf-8").write("\n".join(lines) + "\n")
# RB-2 close-out (answer 102a): COND is in the step-d set; MANIFEST.sha256 names every .js.
open(os.path.join(SN, "MANIFEST.sha256"), "w", encoding="utf-8").write(
    "\n".join(l for l in lines if l.endswith(".js")) + "\n")
print("rows", len(R), "moved", len(moved), "toward", sum(1 for r in moved if r[6] == "toward"), "away", sum(1 for r in moved if r[6].startswith("away")))
