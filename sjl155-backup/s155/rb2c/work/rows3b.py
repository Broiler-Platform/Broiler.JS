# RB-2c (SJL-15.5 B-1 redo), paper only, 2026-12-11 [S]: writes snippets-3b/expected.tsv (devcheck-v13.py's form),
# expected-rows.tsv (the full table, design-3b.md 7.3), MANIFEST.sha256 (the .js files in run-step-v13.sh's form) and
# SHA256SUMS (every file of the folder). Checks node v22's answers (node-answers.tsv, run-node.js) against the node
# column below and refuses on any difference. Run: python3 -I rows3b.py <snippets-3b> <node-answers.tsv>
# Revised 2026-12-11 by RB-2c's review fixer [S]: c3b3-01 to -08's 3a basis relabelled (the judge's column is itself an
# inference; cited by the partial file's own lines); 3b-04 unmoved (the base already reads the with object); 3b-09
# renamed (Static parameters); 3b-14 to 3b-17 added. Pre-fix copy: rb2c/work/pre-fix-rb2c/work/rows3b.py.
import hashlib
import os
import sys

D, NODE = sys.argv[1], sys.argv[2]
# name: (kind, predicted 3b, predicted 3a = previous, 3a basis, edition, direction against 3a, mechanism, basis)
R = {
 "c3b3-01-alias-direct-block": ("DECISIVE", "function:2:2", "function:2:2", "RECORDED inference (the B-1c2s judge's commit 2/3a column, b1c2s partial L122, which the judge marks [inference] at partial L118); the 16 e-annexb rows observed passing at ref, c2 and 3a", "function:2:2", "unmoved", "RS3 + B-1c2s fix (a)", "the failing shape; without the fix function:1:2 (c3b2 [inference])"),
 "c3b3-02-alias-indirect-block": ("EXPECT", "function:2:2", "function:2:2", "RECORDED inference (the judge's commit 2/3a column, b1c2s partial L123; [inference] per partial L118)", "function:2:2", "unmoved", "control", "indirect eval: no overlay"),
 "c3b3-03-alias-no-eval-control": ("EXPECT", "function:2:2", "function:2:2", "RECORDED inference (the judge's commit 2/3a column, b1c2s partial L124; [inference] per partial L118)", "function:2:2", "unmoved", "control", "no eval"),
 "c3b3-04-alias-direct-if-switch": ("DECISIVE", "2:2", "2:2", "RECORDED inference (the judge's commit 2/3a column, b1c2s partial L125; [inference] per partial L118)", "2:2", "unmoved", "RS3 + fix (a)", "without the fix 1:1"),
 "c3b3-05-alias-read-in-function": ("DECISIVE", "2:2:function2", "2:2:function2", "RECORDED inference (the judge's commit 2/3a column, b1c2s partial L126; [inference] per partial L118)", "2:2:function2", "unmoved", "RS3 + fix (a); no strictness gate", "without the fix 1:1:function1"),
 "c3b3-06-alias-under-function-eval": ("DECISIVE", "3:1:4:1", "3:1:4:1", "RECORDED inference (the judge's commit 2/3a column, b1c2s partial L127; [inference] per partial L118)", "3:1:4:1", "unmoved", "fix (b) with (a)", "(a) without (b): 1:1:1:1"),
 "c3b3-07-alias-write-after-direct-eval": ("EXPECT", "5:5", "5:5", "RECORDED inference (the judge's commit 2/3a column, b1c2s partial L128; [inference] per partial L118)", "5:5", "unmoved", "control", "write path"),
 "c3b3-08-var-update-control": ("EXPECT", "function:2:2", "function:2:2", "RECORDED inference (the judge's commit 2/3a column, b1c2s partial L129; [inference] per partial L118)", "function:2:2", "unmoved", "control (Static)", "a Script var f: Static"),
 "c3b3-09-alias-read-in-later-eval-diag": ("DIAG", "2:?:?", "2:?:?", "fields 2 and 3 unpredicted (fixer CS3); field 1 RECORDED", "2:2:2", "unmoved (fields 2, 3 equal to 3a's [inference]: eval code answers Inherited, which neither RS3 nor the fix reaches)", "R-3b-12 discriminator", "2:2:2 one cell; 2:2:1 a second registered cell"),
 "c3b3-10-alias-typeof-before-and-after": ("DECISIVE", "undefined:function:2", "undefined:function:2", "RECORDED (verifier check 3: c3b3 and 3a columns)", "undefined:function:2", "unmoved", "RS3 + fix (a)", "GlobalDeclarationInstantiation's undefined before the block"),
 "3b-01-script-alias-no-eval": ("EXPECT", "function:1", "function:1", "RECORDED for the lost 3b-21 ('function:1' at c3b2-dev1 and node); this shape inference, high", "function:1", "unmoved", "RS3 + fix (a)", "the lost 3b-21's role"),
 "3b-02-eval-call-under-with-this": ("DECISIVE", "true:fn", "false:undefined", "code: DirectEvalSupport.Execute's fallback InvokeFunction with the this VisitArguments(null) gives (undefined)", "true:fn", "toward", "RS2 With: eval callee with a With entry", "the lost 3b-02's recorded 'true:fn'; EvaluateCall's WithBaseObject"),
 "3b-03-with-eval-reads-with-object": ("EXPECT", "number:number", "number:number", "inference, high (the run-time with lookup at the base)", "number:number", "unmoved", "RS2 With control", "the lost 3b-04's recorded 'number:number' control role"),
 "3b-04-eval-arguments-under-with": ("EXPECT", "number", "number", "code: VisitIdentifier.cs L374-377 sends eval code's arguments to JSContext.ResolveIdentifier, whose TryResolveWithObject reads the active, uncaptured with object first (JSContext.cs L1598-1622); 3a does not change it", "number", "unmoved", "RS2 With: eval code's Inherited arguments (M3, M7), control", "the base already reads the with object (RB-2c review); d2-18's role is 3b-14's"),
 "3b-05-eval-arguments-under-empty-with": ("EXPECT", "object", "object", "inference, high", "object", "unmoved", "control of 3b-04", "the lost 3b-08's recorded 'object' control role"),
 "3b-06-eval-own-var-nested-reader": ("EXPECT", "e", "e", "inference, high (Static)", "e", "unmoved", "M1 control (restored)", "the lost 3b-15/16's recorded 'e' role"),
 "3b-07-eval-write-own-var-closure": ("EXPECT", "5:5", "5:5", "inference, high", "5:5", "unmoved", "M1 control (restored)", "the lost 3b-17/18's recorded '5:5' role"),
 "3b-08-eval-declares-undefined": ("EXPECT", "number", "undefined", "code: the base's undefined fold (VisitIdentifier, no static binding), which 3a keeps", "number", "toward", "the fold from the model (M5 restored, M6 revised)", "design-3b.md 3.2, 3.3"),
 "3b-09-function-ctor-params-static": ("EXPECT", "1:number", "1:number", "inference, high (Static parameters: JSFunction.CreateDynamicFunction compiles a whole function expression and passes no argsList)", "1:number", "unmoved", "Static-parameter control (not IsHostArgumentName's reach)", "RB-2c review: the Function constructor's parameters answer Static"),
 "3b-10-alias-update-delete-under-function-eval": ("DIAG", "5:number:false:number:number", "5:number:false:number:number", "inference (B-1c2s review CS4: 3a and c3b3)", "6:function:true:function:function", "unmoved (a known wrong answer kept at 3a's lowering, R-3b-8)", "fix (a) on the update and delete paths", "CS4's probe"),
 "3b-11-global-read-in-eval-function": ("EXPECT", "object:2", "object:2", "inference, high", "object:2", "unmoved", "M8 control", "no compile-time outer binding"),
 "3b-12-with-closure-reads-with-object": ("EXPECT", "9010", "9010", "code: Issue921EvalWithOrderingTests.ClosureInWithWithoutEvalIsUnaffected asserts it", "9010", "unmoved", "RS2 With control", "merged step-c test"),
 "3b-14-arrow-eval-arguments-captured-with": ("DECISIVE", "number", "object", "inference, medium (the arrow is made under the with, so its scopes are captured; JSContext.ResolveIdentifier skips a captured with for an active eval-overlay binding, JSContext.cs L1600-1601)", "number", "toward", "RS2 With: eval code's Inherited arguments (M3, M7), the plan's gate", "the lost d2-18 (object -> number), role inferred; review shape s4"),
 "3b-15-outer-with-function-eval-arguments": ("EXPECT", "object:object", "object:object", "code: the captured outer with is skipped for the overlay's arguments binding (JSContext.cs L1600-1601, the #921 logic)", "object:object", "unmoved", "M3/M7 gate control (the with outside the function that owns arguments)", "review shape s8"),
 "3b-16-with-eval-this-unchanged": ("EXPECT", "false:true:number", "false:true:number", "inference, high (DirectEvalSupport.Execute's @this is the caller's this; the with-callee branch excludes eval)", "false:true:number", "unmoved", "3.4 item 2 control: eval code's this", "the predictions lens's ctl.js"),
 "3b-17-bridge-only-alias-global-eval": ("DIAG", "?:?", "function:2", "inference (VisitProgram's binding for the bridge's AnnexBFunctionNames, GlobalValue: the property)", "function:2", "unpredicted (R-3b-13: 3b's Global answer takes the run-time lookup, which reads globalVars first)", "R-3b-13 discriminator (an alias the bridge admits and the model refuses)", "review shape s3"),
 "3b-13-with-eval-property-is-real-eval": ("EXPECT", "-1", "-1", "inference, medium-high (Issue921's BodyWithStillBeatsFunctionLocal shape)", "-1", "unmoved", "RS2 With control", "the with object's eval is %eval%"),
}
node = {}
for line in open(NODE, encoding="utf-8"):
    n, out = line.rstrip("\n").split("\t", 1)
    pre = n + " => "
    assert out.startswith(pre), (n, out)
    node[n] = out[len(pre):]
files = sorted(f for f in os.listdir(D) if f.endswith(".js"))
assert sorted(node) == sorted(R) == [f[:-3] for f in files], (sorted(node), sorted(R))


def outsha(name, value):
    if "?" in value:
        return "-"
    return "sha256:" + hashlib.sha256((name + " => " + value + "\n# exit=0\n").encode()).hexdigest()


exp = ["# SJL-15.5 B-1 redo, commit 3b's snippets (RB-2c, 2026-12-11, paper): devcheck-v13.py's form, the design's",
       "# predicted answer at 3b (DIAG rows recorded, never deciding; c3b3-09's fields 2 and 3 and 3b-17 unpredicted); the full",
       "# table is expected-rows.tsv."]
rows = ["\t".join(["name", "kind", "predicted 3b", "predicted 3a (previous)", "3a basis", "node v22", "edition",
                   "node equals edition", "direction against 3a", "mechanism", "basis",
                   "predicted 3b output sha256 (v13 row)", "predicted 3a output sha256 (v13 row)"])]
for n in sorted(R):
    kind, p3b, p3a, basis3a, ed, direction, mech, basis = R[n]
    if "?" not in p3b:
        if kind != "DIAG" or n.startswith("3b-10"):
            pass
    nd = node[n]
    # the predicted 3b answer equals node's except the DIAG rows (3b-10 a kept wrong answer; c3b3-09 fields 2-3 open)
    if kind != "DIAG":
        assert p3b == nd == ed, (n, p3b, nd, ed)
    exp.append("\t".join([n, kind, p3b, n]))
    rows.append("\t".join([n, kind, p3b, p3a, basis3a, nd, ed, "yes" if nd == ed else "no", direction, mech, basis,
                           outsha(n, p3b), outsha(n, p3a)]))
open(os.path.join(D, "expected.tsv"), "w", encoding="utf-8").write("\n".join(exp) + "\n")
open(os.path.join(D, "expected-rows.tsv"), "w", encoding="utf-8").write("\n".join(rows) + "\n")


def sha(p):
    return hashlib.sha256(open(p, "rb").read()).hexdigest()


open(os.path.join(D, "MANIFEST.sha256"), "w", encoding="utf-8").write(
    "".join("%s  %s\n" % (sha(os.path.join(D, f)), f) for f in files))
allf = files + ["expected.tsv", "expected-rows.tsv", "MANIFEST.sha256"]
open(os.path.join(D, "SHA256SUMS"), "w", encoding="utf-8").write(
    "".join("%s  %s\n" % (sha(os.path.join(D, f)), f) for f in sorted(allf)))
moves = [n for n in R if R[n][5] == "toward" or R[n][5] == "away"]
print("snippets", len(files), "moves against 3a", len(moves), sorted(moves))
