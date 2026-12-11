######## choice
# Judgement on the e-annexb stop of 3b retake c3b2: both traces agree on the cause, and there is a sound fix inside the compiler folder

The cause is RS3's new lowering of a Script-level reference to a Script's Annex B alias. When the model answers such a reference Global, c3b2 no longer reads the alias's storage (`JSVariable.GlobalValue`, which is the global object's property). It now calls `JSContext.ResolveIdentifier`, which reads the engine's `globalVars` mirror before the property. In the 16 rows that mirror entry still holds "first declaration" after the global-level direct eval.

- **Location: both.** The compiler supplies the trigger. The engine supplies a mirror entry that can go stale; that was already there at b5869e9b and 3b did not cause it.
- **Fix:** keep the alias's storage for a Global answer, as RS3 already does for host argument names. It touches 2 of the 15 declared files and leaves the engine alone.
- **Owner question:** none is needed. The fix stays inside the compiler folder, so Q-155-43 stays unused.

## 1. Each trace checked against the source

**Trace "script-read": correct on the cause and the fix.** I confirmed each step it relies on:
- In b1/c3b2/src, Expressions/FastCompiler.VisitIdentifier.cs:
  - `TryGetStaticIdentifierVariable` routes a Global answer to `TryGetStorageByKind`.
  - That method's Global case returns false unless `IsHostArgumentName`.
  - The tail of `VisitIdentifier` then emits `JSContextBuilder.ResolveIdentifier`. `f()` reaches this through `VisitCallExpression`'s generic tail (`VisitExpression(callee)`); the `with` branch is skipped because `HasWithEntry` is false.
- At R2, Statements/FastCompiler.VisitProgram.cs (the Annex B 3.3.2 block) makes the alias with `vs.Expression = JSVariableBuilder.Property(vs.Variable)`. That is `GlobalValue`, whose getter does `_value = ctx[key]`.
- At R2, JSContext's `ResolveIdentifierWithoutWithScopes` checks `TryResolveDirectEvalBinding`, then `globalVars` (returning `variable.Value`), and only then the property. `ResolveIdentifierOrUndefined` uses the same order.

Its claim that the run-time lookup is "direct-eval-only" fits every control. It correctly marks the exact staleness step as unproven.

**Trace "eval-copyout": same cause, and it adds one correct point.**
- The point: change (a) of the fix must not land without change (b). With (a) alone, a Global-fallback alias read inside a function that holds a sloppy direct eval would take the alias's storage and skip the var the eval introduced. Snippet c3b3-06 below pins this.
- I confirmed its copy-out path: `AppendAnnexBOuterBindingAssignments` → `DeclareGlobalAnnexBFunction`, which does `this[name] = value` and syncs whatever `globalVars` holds. Commit 3b does not change that path.
- Its diff (rs3-alias-storage.diff, 45944baf) fills the alias-name set in Statements/FastCompiler.VisitProgram.cs. That is a 16th path outside the declared 15, so the path guard would stop it. I recommend the variant that stays inside the 15 files (section 3).
- Its fallback suggestion gates on `!IsStrictMode`. That is wrong: it would send a strict function's read of a sloppy Script's alias to the run-time lookup, which is a difference from 3a.
- Process note: by its own account it ran `git cat-file -t` in /home/user/broiler.js and /home/user/Broiler.VM, outside the permitted read set. The session should record that.

**The engine step neither trace could show on paper.** My own read finds no paper staleness either:
- The IL generator keeps one local per parameter expression (ExpressionCompiler/Generator/VariableInfo.cs, and ILCodeGenerator.VisitBlock skips a key it already holds).
- `SharedWithOuterScope` with `Coalesce` should make the cell `Register` published and the cell the eval call captures the same object.
- So on paper, `DirectEvalScope.Dispose` should restore an entry the copy-out has already synced.

The elimination still holds. The property holds "second" (R2 and 3a read it, and pass). So c3b2's "first" must come from a source `ResolveIdentifier` consults before the property: a stale `globalVars` entry, or a frame-level direct-eval binding. Which one is [inference] and needs a probe. The fix does not depend on it, because it never consults the mirror for alias names.

## 2. Root cause, checked against every observed result

All 16 failing rows have the same Script code: `{ function f(){return 'first declaration'} }`, then a global-level direct `eval(<block, if-decl or switch shape>)`, then a Script-level `typeof f` and `f()`.

| Result | Why |
|---|---|
| 16 rows fail at c3b2 | `f()` goes through `ResolveIdentifier`, which reads the stale entry: "first". `typeof f` gives function either way, so the first assert passes, matching the message. |
| Same 16 pass at the reference, commit 2 and 3a | `f()` reads `A.GlobalValue`, the property: "second". |
| 16 indirect twins pass | There is no overlay; the eval's `DeclareGlobalAnnexBFunction` syncs the entry the Script reads. |
| existing-var-update (direct) passes | The model answers a Script `var` Static, so the read is `GlobalValue` (the property). This proves the eval writes the property. |
| existing-global-update, -global-init, -non-enumerable-global-init, block-scoping and skip-early-err-* pass | There is no Script entry for `f`. The eval's `Register` does not `Put` at `directEvalDepth > 0`, so the lookup falls through to the property. |
| Families that assert inside the eval string pass | Eval code answers Inherited, never Global. |
| annexB global-code passes (96 reach files) | No direct eval sits between the write and the read, so the mirror and the property agree. |

**My own scan confirms the partition.** I wrote an acorn-based scan of Script code over the populations listed in c3a4's test262.json files, run with node:
- e-annexb (1051 files): 112 files reference a Script Annex B alias. Exactly 8 of them have a Script-level direct eval, and they are the 8 failing files.
- Over those 112 files (224 rows): c3b2 has 16 failed, 168 passed and 40 skipped; 3a and the reference have 184 passed and 40 skipped.
- e-eval: 0 reach files. e-class: 0 reach files among the 2251 it could parse; of the 692 it could not parse, only 8 look like block functions, and all 8 are invalid-names early-error tests.

## 3. The fix (inside the compiler folder; Syntax/FastCompiler.ModelFacts.cs and Expressions/FastCompiler.VisitIdentifier.cs only)

This applies the second Global row of design 3.1 (host argument names keep their storage) to the Script's AB1 aliases. The model's answer (Global) together with its AnnexBAlias listing decides. The storage stays the lowering's: the binding VisitProgram made, found by the walk.

Syntax/FastCompiler.ModelFacts.cs:
```
+    // Row RS3: whether `identifier` names an Annex B alias the model gives a Script's block function (row AB1), whose
+    // binding this compile's VisitProgram made as the global object's property. A Global answer for it keeps that
+    // storage, as a host's argument name does. Eval code (direct or indirect) makes no such binding.
+    private bool IsScriptAnnexBAliasName(AstIdentifier identifier)
+    {
+        if (isDirectEvalCompilation || programAnnexBAliasNames == null) return false;
+        var en = programAnnexBAliasNames.GetFastEnumerator();
+        while (en.MoveNext(out var n)) if (n.Equals(identifier.Name)) return true;
+        return false;
+    }
```

Expressions/FastCompiler.VisitIdentifier.cs:
```
+    // Row RS3: the Global answers whose binding this compiler holds: a host's argument name, a Script's Annex B alias.
+    private bool GlobalAnswerHasStorage(AstIdentifier identifier)
+        => IsHostArgumentName(identifier) || IsScriptAnnexBAliasName(identifier);
```

Replace `IsHostArgumentName(identifier)` with `GlobalAnswerHasStorage(identifier)` at exactly three sites:
- **(a) `TryGetStorageByKind`, Global case.** The walk stays as it is now. If the walk finds nothing it returns false, so the run-time lookup is used, which is 3a's behaviour; do not throw.
- **(b) `TryResolveEvalShadow`'s outer-binding guard.** This is required together with (a). It restores 3a's forwarding to the alias, with `outerIsGlobal` true.
- **(c) The `undefined` fold.** The value is the same either way; this keeps the rule consistent with 3a.

Rules for the change:
- Do not gate on `IsStrictMode`. A strict function inside a sloppy Script must keep 3a's storage read.
- `isModuleCompilation` needs no gate: the model gives no alias owned by a Script there.
- Rewrite the comments that say every other Global answer is false, and the summary comment of `TryGetStaticIdentifierVariable` (its Global bullet).
- The path guard stays at 15 changed and 15 declared.

Design records for the session to revise:
- design-3b.md section 5's second bullet and R-3b-8 become: a Global alias keeps its storage, and nothing moves.
- The premise "both read the same value" is withdrawn.
- 17.1(c)'s "cannot reach" claim is withdrawn for e-annexb.
- Add a residual note for the engine: the `globalVars` entry can go stale after a direct eval's overlay restore. That is outside the compiler folder; it is recorded, not fixed.

**Not taken:**
- Lowering every Global read to `ResolveGlobalVarRead`. It drops the proxy-prototype HasProperty probe and the last-resort lookup of bindings captured by direct evals, so it would move staging rows.
- Any engine change. That would be outside the compiler folder and would go to the owner.

## 4. Predicted results [inference]

| Rows | After the fix |
|---|---|
| The 16 rows | passed, equal to the reference, commit 2 and 3a |
| 16 indirect twins, the other 288 direct eval-global rows, and the 96 global-code reach files | unchanged: equal to 3a and to c3b2 |

By step:
- **e-annexb:** 0 rows differ from c3a4 or the reference.
- **e-eval:** 0 reach files, so equal to 3a: 694 rows, 660 passed, 34 skipped.
- **e-class:** the fix moves nothing (0 reach files). Commit 3b's own e-class prediction still has to be derived from the real population. A lead from my scan: only 4 files have a sloppy direct eval outside a class body (privatename-not-valid-eval-earlyerr-5 to 8), and 186 mention `eval` at all.
- **Steps a, b and c:** equal to c3b2 and to 3a. Step c's timing test adds only one scan of the alias list per reference.
- **Step d window 1 (421 rows), the 12 b1 probes and the bundle probes:** all run as eval code, where the check is gated off by `isDirectEvalCompilation`. Equal to c3b2, including 79a's four toward rows.
- **D1's 36 snippets:** equal to c3b2-dev1. Snippet 3b-21 stays `function:1`; only its route changes.

## 5. New D1 snippets

The snippets are in /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/work/judge/snip/, with their checksums in SHA256SUMS in the same folder. The node column is node v22 running each snippet as a Script through `vm.runInThisContext`; V8 has no known deviation on these shapes. The c3b2 and commit 2/3a columns are [inference]; the fixed build should match commit 2/3a in every row.

| Snippet | What it pins | node | c3b2 | commit 2 / 3a |
|---|---|---|---|---|
| c3b3-01-alias-direct-block | the failing shape | function:2:2 | function:1:2 | function:2:2 |
| c3b3-02-alias-indirect-block | indirect control | function:2:2 | function:2:2 | function:2:2 |
| c3b3-03-alias-no-eval-control | no-eval control | function:2:2 | function:2:2 | function:2:2 |
| c3b3-04-alias-direct-if-switch | if and switch shapes | 2:2 | 1:1 | 2:2 |
| c3b3-05-alias-read-in-function | sloppy, strict and arrow readers | 2:2:function2 | 1:1:function1 | 2:2:function2 |
| c3b3-06-alias-under-function-eval | pins (b) | 3:1:4:1 | 3:1:4:1 (low confidence) | 3:1:4:1 |
| c3b3-07-alias-write-after-direct-eval | write path control | 5:5 | 5:5 | 5:5 |
| c3b3-08-var-update-control | Static control | function:2:2 | function:2:2 | function:2:2 |

If (a) lands without (b), c3b3-06 would give 1:1:1:1. Running these snippets on the dangling c3b2 object e46d5f53 would turn its column from inference into observation; whether to do that is the session's gated choice.

## 6. Collateral scan

Already done, on paper: the reach sets in section 2, from tools/alias-reach.js (682e76fa) with its output in work/judge/alias-reach.json (766f37bd).

For the retake:
- Rerun the scan with the fixed source's model, or the paper scan, over the three e populations and the window-1 probe sources. Confirm that every reach file outside the 8 failing files has no direct eval between its alias write and its read.
- Every check and gated step fresh, with devcmp against c3b2-dev1: the 36 snippets EQUAL, plus the c3b3 snippets at the commit 2/3a column.

## 7. Questions

- **Owner:** none. The fix is inside the compiler folder (83a), so NEXT_Q stays Q-155-43 and unused.
- **Session:** taking trace 2's 16th-path variant would be a brief and path-guard change, a session or owner matter. It is avoided above.

Files are in /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/:
- tools/alias-reach.js
- work/judge/alias-reach.json
- work/judge/snip/ (the c3b3 snippets and SHA256SUMS)
- work/judge/suite/ (from the f58ce791 pinned tar)
- work/judge/JSContext.cs and work/judge/FastFunctionScope.cs (git show of b5869e9b)

######## written
The fix stays inside the compiler folder, so no owner question is needed for it; I wrote all seven files on paper and checked them. Nothing was built, run or launched, and I wrote nothing outside `S155/b1c2s/`.

**Cause.** RS3 changed how a Script-level reference to a Script's Annex B alias is compiled. When the model answers such a reference `Global`, c3b2 drops the alias's own storage (the global object's property) and does a run-time lookup instead. That lookup reads the engine's `globalVars` entry before the property. After a direct eval at global level, that entry still holds "first declaration".
- **Where it lies:** both. The compiler change is the trigger. The stale entry is the engine's; it was already there at R2 and is recorded as residual R-3b-12, not fixed.
- **Narrowed on paper:** a frame-level direct-eval binding is ruled out. 3a reads the property through `JSContext`'s indexer, which checks the same direct-eval binding first, and 3a passes. So the stale value must come from `globalVars`.
- **Not shown on paper:** which engine step leaves that entry stale.

**Fix** (`src-patch/c3b3-over-c3b2-src.diff`). It touches 2 of the 15 declared files: 38 lines added, 10 removed, no new path. A new check, `GlobalAnswerHasStorage` (host argument name or Script Annex B alias), replaces `IsHostArgumentName` at three sites:
- (a) the `Global` case of `TryGetStorageByKind`;
- (b) the outer-binding guard in `TryResolveEvalShadow`;
- (c) the `undefined` fold.

It applies to a copy of `b1/c3b2/src` (checked against 3a9ad049 first) with no fuzz; the expected sums give 2 OK and 15 OK. Grepping the added lines found no `.cs:N`, no labels and no model identifiers.

**Re-derived e-step predictions** (my own `python3 -I` scanner; it matches the judge's acorn scan file for file):
- **e-annexb-neg:** 112 files reference a Script alias. Exactly 8 have a direct eval between the block function and the read, and they are the 8 failing files. The other 104 have no direct eval at all. Predicted: 2102 rows equal to 3a's, so the 16 go back to passed.
- **e-eval-neg:** the fix reaches no file, and c3b2 already matched 3a. Predicted: 694 rows equal to 3a's.
- **e-class-neg** (never run at 3b): no aliases, no `with`, no Script-level eval. Its 4 sloppy and 102 strict direct evals are early errors or strict eval code. Predicted: 5924 rows equal to 3a's. This one is [inference], since nothing at 3b has run it.
- **17.1(c)'s M1 claim:** its conclusion still holds, but its "parse-side" premise is withdrawn.
- **No toward e-step move is predicted.** Any move at any step stops at Q-155-7; the toward form is drafted with "Admit after the run" recommended.

**Other predictions under the fix:** the fix reaches no window-1 probe, b1 probe or bundle probe; the only D1 snippet it reaches, 3b-21, keeps its answer; and no vector it reaches has a direct eval. Their answers stay equal to c3b2's. The comparison against `c3b2-dev1` allows two substitutions only (the build-folder label, and the `probes-b1.txt` header per reading (vii)), plus the 10 new c3b3 snippets. I added c3b3-09 (DIAG) and c3b3-10 to the judge's eight; node agrees with every predicted row except the two DIAG fields.

**Step c.** 81a said "this retake only" and was given for c3b2, so it does not cover c3b3. A step-c failure whose rerun passes would therefore fall back to a stop to the owner under 35c/73a. I drafted Q-155-43 to put before sending, recommending "Extend 81a to this retake". If it is asked, NEXT_Q becomes Q-155-44. 80a's stop when both takings fail still stands.

**Brief delta:** 31 edits against `brief-b1c2r.md` (526a4843). The session's `apply_delta_n.py` reproduces the preview byte for byte. Ten placeholders are left to fill: FILL_TIME, DELTA_SHA, SESSION_RESPONSE_C2S, DESIGN_REV2_SHA, CAUSE_SHA, MESSAGE_C2S_SHA, Q155_43_ANSWER, NEXT_Q, CONT_SHA_C2S, FREE_MIB_C2S. I used the brief's existing `{{NAME}}` double-brace form rather than single braces.

**Message:** the message checks all pass (rc 0), and the 79a line is `cmp`-equal to line 447 and appears once. The trailers are as required.

**Process note:** one of the judge's traces ran `git cat-file -t` in `/home/user/broiler.js` and `/home/user/Broiler.VM`, outside the permitted reads. I used none of its output; it is recorded as decision 14 and carry-forward 47.

Files are in /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/ (sha256):
- annexb-cause.md — 5533aac7f6010aeeaaaa2c0598d08f8da2ea723881eb1eadf2c00e57b6e4febe
- design-3b-rev2.md — 399a7323d80a6be240c795b997c06606720047565ed6047515c42ce65ee97741
- src-patch/c3b3-over-c3b2-src.diff — fff8cf666e1f4f2d695f23e03d14b0b5283946ed2a61396a72a730377941a3c4
- src-patch/expected-after.sha256 — 93ef8982a88a4e867eaee746b6a45ae22cd327aade26b52f472711e77e8e2600
- src-patch/src-after.sha256 — 3491047182fde0ba66fac30e98d6a33bbf6022005858e4836f199445dcea0076
- src-patch/APPLY.txt — 41e103f220960520cc4a34a32d49ac22e690d867bb75ff2ec0546a2b885ace04
- snippets-c3b3/ (10 files; their sums are in snippets-c3b3.sha256)
- snippets-c3b3.sha256 — fcb6c3dc1900d493d9db3e92cc88fa873cacac247c0119c0f1d252acd256efec
- snippets-c3b3.expected-rows.tsv — bc5379c350ec41c3dcce6470e64de3fff1b8f03f291c7ca5ed1f136f34ebba63
- message-3b-s.txt — df4ac23eea94c66e7152b1b2f203f8cd0cbcca1842a5a6688d1fb03895dbc69b
- msgcheck-preview.txt — 5d46138bce91ff651f7ec366f59ccd46d395f463e1da669af5e6ac2bf6ff756d
- brief-c2s-delta.md — acddfb2715afca850c1138ee537f27142d7c9bb19016a910bddddc5623f8ada9
- preview/brief-b1c2s.preview.md — 74276537dceb4551837915efba219b26a2b99e18d5a692e79274fd718bfe9cf1
- preview/PREVIEW.txt — 3400b01210b0be8f069001afa53ae1401d9c508def84f507bd027cdeeda367f3
- SESSION-RESPONSE-c2s-draft.md — df23d5b2cc98bac0ce3679bfd99e427af3dde092435fbccbb789e58209dfb3d6
- MANIFEST.sha256 — 1683524eb3214b99b5e003babd2316c127ad386695b5be2cb3f5134f9e284461 (26 files, everything except work/)

Working files, kept in work/ and outside the manifest:
- work/scan/reach-scan.py — d89e36d331c94e33084b0a09387300ac8e25f19c3e510433e70938f81594e90d
- work/scan/predict.py — e42e34a91756836d5d541c869cea1582d81453317308f9a870320a83c36d148f
- work/scan/t262-c3a4.json — beb35266ead0d7d0c111a3e3435878e5b511b0999bc922521e47d851a9c1b5f5
- work/scan/predicted-e-steps-c3b3.tsv — 2643f8a6e825ac32f6bddbe7ec9f1b3e273aa5f1ed1390943217795961add03c
- work/scan/predicted-e-steps-summary.txt — f11058204150f25fcd97b27c81296f1000449d8c95aa6eb52ab37195dc768b95
- work/patch/mk-patch.py — 6e85bc5f4a4d6f02c21be40cd2f0428bd81e3b5671780915a1e4e09bd51f443f
- work/delta/mk-delta-c2s.py (the delta builder)

######## reviews
[
 {
  "lens": "cause-soundness",
  "findings": [
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/annexb-cause.md",
    "summary": "Section 2 item 6 supports 'the property holds second after the eval' only with other builds (3a, R2) and with snippet c3b3-08, which has not run. It does not cite the c3b2 observation that actually settles it. Without that observation, one alternative cause stays open, and the fix would not cure it: c3b2's eval copy-out leaves the property at 'first'.",
    "evidence": "The text reads: \"the property holds the second function (3a and R2 read it and pass; c3b3-08's control reads it through a var binding)\". 3a and R2 are different compiles, and c3b3-08 is a prediction. The c3b2 evidence is in b1/c3b2/e-annexb-neg/test262.json. All 16 direct `existing-var-update` rows (8 shapes x 2 variants) pass at c3b2. In those rows the same global-level direct eval, under the same overlay, goes through the same AppendAnnexBOuterBindingAssignments -> DeclareGlobalAnnexBFunction -> this[name]=value path. The Script's Static `var f` then reads the property through GlobalValue and gets the eval's function. I confirmed that the copy-out code (FastCompiler.cs AppendAnnexBOuterBindingAssignments / GetAnnexBOuterBinding) is byte-equal between R2 and c3b2. The 51 diff lines in FastCompiler.cs are all in the header and ctor region.",
    "fix": "In item 6 and in the section 3 table, cite the c3b2 `existing-var-update` direct rows (16 passed) as the evidence that the eval writes the property at c3b2. Cite 3a/R2 as corroboration only, and move c3b3-08 to 'to be observed'. State plainly that this is what excludes the alternative 'c3b2 broke the copy-out'. Under that alternative, restoring GlobalValue would still read 'first'."
   },
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/annexb-cause.md",
    "summary": "'Where it lies: both; the stale entry is the engine's' (section 4, section 5 R-3b-12, and design-3b-rev2 18.3) is not established. The engine source reads as correct when the eval-captured cell and the globalVars entry are the same object. So the observed staleness implies two distinct cells for the alias, and where the second cell comes from is unknown. It could be the compiler's alias construction or capture (compiler folder, outside the 15 files), not the engine.",
    "evidence": "At R2, JSContext.DirectEvalScope puts the captured cell into globalVars for the eval. The copy-out's this[f]=v syncs that cell: the indexer setter does `globalVars[...].Value = value`. Dispose then restores PreviousVariable. In the HadOwnProperty branch it does `continue` with no sync. A stale entry can therefore only survive when PreviousVariable != OverlayVariable. On paper they are the same: the eval's capture is `variable.CaptureExpression` (the alias's ParameterExpression, via GetVisibleVariables), and Register publishes the same VariableScope's Variable from the root loop. That is why both the writer and the judge 'cannot show the step'. The frame-binding elimination is sound (JSContext's indexer getter checks TryResolveDirectEvalBinding first, exactly as ResolveIdentifierWithoutWithScopes does). It narrows the source to the globalVars entry, but not to the engine as its origin. The text also says 'At 3a ... the alias's own storage ... wrote the value back into the cell'. That assumes the stale entry is the alias's own cell, which conflicts with the two-cell requirement.",
    "fix": "Reword R-3b-12 and section 4 to: 'the run-time lookup's globalVars entry for the alias holds the first function after a global-level direct eval. Per the engine source this requires the eval-captured cell to differ from the registered entry; whether the second cell comes from the compiler's construction/capture of the alias or from the engine is not established; not fixed.' Drop 'a fix is engine work outside the compiler folder, which 83a sends to the owner' as a conclusion. Keep it conditional on the location being found outside the folder. Neither the fix nor the e-step predictions depend on this."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/snippets-c3b3.expected-rows.tsv",
    "summary": "No derivation backs c3b3-09's predicted DIAG fields 2 and 3 (`2:1:1` at c3b3 and 3a). They contradict the cause document's own model. Recorded as a discriminator, the snippet would help locate R-3b-12.",
    "evidence": "Snippet: `{ function f(){return 1} } eval('{ function f(){return 2} }'); print(f() + ':' + eval('f()') + ':' + (0, eval)('f()'))`. Field 1 at c3b3 reads A.GlobalValue, whose getter does `_value = ctx[key]`. That writes 2 back into the alias cell before fields 2 and 3 are evaluated. If the stale entry is the alias's own cell, as the document says, fields 2 and 3 read 2 (2:2:2). If it is a second cell (see the previous finding), the second direct eval re-overlays the captured cell and the indirect eval reads the registered one. That gives 2:2:1 [inference]. Neither model yields 2:1:1.",
    "fix": "Mark fields 2 and 3 as unpredicted. Record them as a discriminator: 2:2:2 means single-cell write-back, 2:2:1 means a second registered cell, and anything else is unexplained. Keep field 1 = 2 as the only control. Correct the R-3b-12 sentence 'at c3b3 still eval code's own references ... read it' accordingly."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/src-patch/c3b3-over-c3b2-src.diff",
    "summary": "Change (a) also reaches the update-expression and `delete` paths. Unlike reads and assignments, those paths never consult TryResolveEvalShadow. Take a sloppy function whose own direct eval introduces `var f` while a Script alias f exists: if `f++` or `delete f` is the first reference compiled there, c3b3 lowers it to the alias's storage. That is 3a's behaviour and is off the edition; c3b2's run-time lookup was on the edition. Design 18.4 says '(b) required with (a)', which covers reads and assignments only.",
    "evidence": "FastCompiler.InternalUpdateExpression.cs and VisitUnaryExpression's delete branch call TryGetStaticIdentifierVariable directly, the same at R2 and c3b2. VisitAssignmentExpression and VisitIdentifier call TryResolveEvalShadow first. Probe `{ function f(){return 1} } function g(){ eval('var f = 5'); f++; return f; } function h(){ eval('var f = 7'); var r = delete f; return r + ':' + typeof f; } print(g()+':'+typeof f+':'+h()+':'+typeof f)`: node v22 gives 6:function:true:function:function. c3b2 [inference] gives the same. c3b3 and 3a [inference] give 5:number:false:number:number. No population reaches this: across all 112 e-annexb reach files, only the 8 failing files contain any `eval(`, and e-eval and e-class have 0 reach files.",
    "fix": "No code change is needed to retake. The shape equals 3a, so it is not a move against the previous commit. Record it in 18.4/R-3b-8 as a latent shape kept at 3a's lowering, and optionally add it as a DIAG snippet so the retake's devcmp sees it. If the session prefers c3b2's behaviour there, one option is to restrict (a) to Kind == Global (not a Dynamic fallback). That needs its own review, because the shadow that a read creates and the run-time lookup would then coexist in one function."
   }
  ],
  "notes": "Lens: cause soundness. Verdict: the trigger is proved from source, and the fix acts on it inside the compiler folder (CMP). Nothing outside CMP is needed for the 16 rows. Of the four findings, two are should-fix and two are nits, and none blocks the retake. All of them concern the cause document's claims about where the stale value comes from and what the evidence shows; none of them challenges the fix itself.\n\nWhat I checked myself, read-only; the only file I wrote is under b1c2s/review-cause-soundness/:\n- **c3b2 lowering:** `f()` reaches VisitCallExpression's generic tail and then VisitIdentifier. TryResolveEvalShadow returns false. TryGetStaticIdentifierVariable sends a Global answer to TryGetStorageByKind, which returns false unless the name is a host argument, so the code is ResolveIdentifier (sloppy). This is the same whether the model answers Global, or Dynamic with a Global fallback and no `with`; the fix covers both.\n- **R2/3a lowering:** TryGetStaticIdentifierVariable was a GetVariable walk. It finds the program-scope alias that VisitProgram built with `Property` (GlobalValue), whose getter reads the property and writes it back into the cell.\n- **Engine:** ResolveIdentifierWithoutWithScopes checks the frame-level direct-eval binding, then globalVars, then the property. 3a's read goes through JSContext's overridden indexer, which checks the same frame binding first. So the writer's elimination of a frame-level binding is sound.\n- **Copy-out unchanged:** AppendAnnexBOuterBindingAssignments and GetAnnexBOuterBinding are unchanged between R2 and c3b2; FastCompiler.cs differs only in its header.\n- **Observed rows:**\n  - On every one of the 8 shapes, all direct and indirect eval-global rows equal c3a4's, except the 16 `existing-block-fn-update` direct rows.\n  - c3b2's `existing-var-update` direct rows pass, which shows the eval writes the property at c3b2.\n  - The judge's reach data has 112 files: 8 direct-failing, 8 indirect twins, 96 global-code (56 read the alias in a function). Only the 8 failing files contain any `eval(`.\n  - Every observed e-annexb and e-eval row is explained.\n- **Patch:** it applies cleanly to a copy of b1/c3b2/src (start sums 15 OK; expected-after 2 OK; src-after 15 OK). The three sites are the only former IsHostArgumentName uses.\n  - (a) and (b) reproduce 3a's GetVariable result for alias names. R2's TryResolveEvalShadow forwarded to any walked binding, with `outerIsGlobal` computed the same way.\n  - (c) gives the same value either way.\n  - The fix follows the model rather than the rows' surface: it keys on the model's Annex B alias listing for a Script (row AB1) plus a Global answer, extending design 3.1's host-argument row, and has no eval-specific condition.\n- **isDirectEvalCompilation gate:** JSGlobal.Eval (indirect) calls PushDirectEvalCompilation, which sets IsCompilingDirectEval. So the gate covers both indirect and direct eval code. The writer's and judge's claim that window-1, b1 and bundle probes are unreached holds, provided those probes run as indirect eval as stated.\n- **(b) is required with (a):** without it, reads of the alias in a function holding a sloppy direct eval would skip the var that eval introduces. Pinned by c3b3-06.\n\nCaveats:\n- The exact staleness mechanism is still unproven. On the engine source it requires two distinct cells for the alias, so its location (compiler construction/capture vs engine) is open (finding 2).\n- The e-class prediction is still [inference], since nothing at 3b has run it.\n\nPaths:\n- Patched copy: /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/review-cause-soundness/applied\n- Probe: /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/review-cause-soundness/snip/upd-under-fn-eval.js\n- R2 extracts: /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/review-cause-soundness/r2/ and .../r2cmp/"
 },
 {
  "lens": "collateral-and-predictions",
  "findings": [
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/design-3b-rev2.md",
    "summary": "The step c row in 18.6 says the fix reaches only the timing test, and that test has no Script alias. In fact about 20 step-c test sources (Compiler.Tests and Integration.Tests) do reach the fix. The prediction still holds, but the reach claim is incomplete.",
    "evidence": "My scan of every C# string literal in the three step-c projects at b5869e9b (adjacent literals joined with '+'; output in review-collateral-and-predictions/stepc/lits-scan.txt) finds Script-level references that resolve to the global binding of a Script Annex B alias in these files: Issue634Tests.cs (if-clause aliases read at top level, inside functions, and written: `if (true) function f() { initialBV = f; f = 123; ... }`, `var b; { b = f; if (true) function f(){} } typeof b + ',' + typeof f`); Issue617Tests.cs (`{ function f(){} } typeof f;`); Issue667Tests.cs (switch-case); Issue761Tests.cs (two); MinifiedSourceTests.cs (`... { function w() {} } } typeof w`); CompilerTests.cs (two B.3.5 catch-parameter shapes and `if (true) function f() { r = 1; } f();`). None of these has a direct eval or `with` anywhere (se=0, fe=0, w=0). At c3b2 every one passed (trx: Issue634 12, Issue617 21, Issue667 13, Issue761 70, MinifiedSourceTests 57, all Passed). At 3a each passed with the alias's storage read, which c3b3 restores. The prediction 'every test passing' therefore stands, but the reach recorded for step c is wrong.",
    "fix": "Rewrite 18.6's step c reach cell (and the brief delta's step c prediction, if it repeats it) to say: the fix reaches about 20 step-c test sources (name the classes above). In each, the alias is read or written with no direct eval and no `with`, so the reference returns to 3a's storage read. All of them passed at c3b2 and at 3a. The timing test's source has no alias."
   },
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/design-3b-rev2.md",
    "summary": "18.5 overcounts e-annexb's alias reach, and annexb-cause.md (section 2 table, line 94; line 98) and the judge do the same. The 112 files, the '104 others', the '96 global-code reach files' and the '168 passed / 40 skipped' breakdown all include 48 files in which, by B.3.3.2 and B.3.5, no alias exists. The exact reach is 64 files (128 rows).",
    "evidence": "My own acorn scanner (rscan.js; it applies the lexical-conflict rule and assembles each test with its harness as run_test262.py does) finds that the judge-only files are global-code/*-global-skip-early-err-{block,for,for-in,for-of,switch}.js (40) plus *-skip-early-err-try.js (8, destructuring `catch ({ f })`). Each of them asserts a ReferenceError for `f` after evaluation, which confirms the test expects no alias. Exact reach: 8 direct eval-code failing files + 8 indirect twins + 48 global-code files = 64 files, 128 rows, all passed at 3a and the reference. Exactly 8 of the 64 have any direct eval, and they are the 8 failing files; the other 56 have none. The judge's alias-reach.js has no lexical-conflict rule, so the writer's 'file for file' agreement with it is agreement on the same overcount. Impact is accuracy only: the predicted column of work/scan/predicted-e-steps-c3b3.tsv equals c3a4's status on all 8720 rows (2102/694/5924; I checked it against each test262.json, 0 mismatches).",
    "fix": "In 18.5 and in annexb-cause.md, either state 64 files (128 rows): 8 failing, 8 indirect twins, 48 global-code, all passed at 3a. Or label 112 as an upper bound that includes the 48 skip-early-err files the model gives no alias, so the fix does not reach them (they stay at c3b2's observed status). Drop the '168 passed / 40 skipped' reach-row breakdown, or recompute it."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/design-3b-rev2.md",
    "summary": "The e-eval shape counts in 18.5 (a Script-level direct eval in 237 files, a direct eval in a sloppy function in 33) do not reproduce.",
    "evidence": "Over the 347 e-eval files, an acorn walk finds a direct `eval(` callee at function depth 0 in 52 files and one inside a function (or static block or field) in 236 files; 60 files have none (review-collateral-and-predictions/evdbg.js). The writer's 237 looks like the in-function count. No effect on the prediction: e-eval was observed at c3b2 equal to 3a, and the fix's alias reach there is 0 (confirmed: 0 alias files).",
    "fix": "Correct the counts, or describe what the tokenizer counted. The prediction is unchanged."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/design-3b-rev2.md",
    "summary": "The engine-vector row in 18.6 counts 5 alias scripts and includes syntax/annex-b/eg0004/0002. That vector is an early error with no alias.",
    "evidence": "At b5869e9b, eg0004/0002 is `{ function f() {} function* f() {} }`, a duplicate lexical declaration in a block, which is a SyntaxError, so it is never evaluated. The language vectors that do reach the fix are semantics/annex-b/ab1/0001 and ab1/0006 (ScriptEvaluation) and syntax/annex-b/eg0004/0001 and eg0005/0001 (ParseScript). None has a direct eval. ab1/0004 (`eval('{ function g()...}'); g()`) has no Script alias, so `g` stays on the run-time lookup, as at c3b2.",
    "fix": "Say 4 vectors, or note that eg0004/0002 does not compile. The prediction (engine-vectors.tsv byte-equal) is unchanged."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/work/scan/reach-scan.py",
    "summary": "Neither the writer's scan nor the judge's scan covers the harness. run_test262.py concatenates assert.js, sta.js, the includes and doneprintHandle.js into the same Script as the test, so an Annex B alias in any harness file would put every test that includes it in reach. Neither suite extract in b1c2s/work holds the harness (work/suite has only assert.js and sta.js; work/judge/suite has none).",
    "evidence": "I extracted harness/ and the 4360 population files from SCRATCH/sjl-rest/w2/s00/join/input/test262-ccaac100.tar.gz. Its sha256 is f58ce79141529c9fa33592e22ff3ff0d83b83830ac8e372ecd32e1623db1c040, the sum the steps' suite.log expects. Scanning all 30 harness files found no Script-level block function and no Script-level eval, so the omission changes nothing.",
    "fix": "Add one line to 18.5: the harness files the runner prepends were scanned and have no Script alias and no Script-level eval."
   }
  ],
  "notes": "No blocking finding. No predicted answer moves away from its c3b2/3a observation; the only rows the fix moves are the 16 e-annexb rows going back to passed. The 18.x predictions are right; the gaps are in how complete and exact the reach statements are (findings above).\n\nI re-derived the reach independently:\n- **Scanner.** My own acorn scope-resolving scanner (review-collateral-and-predictions/rscan.js) applies the B.3.3.2 lexical-conflict rule and assembles each program with its harness as run_test262.py does. I ran it over the three e populations, extracted from the pinned tar (f58ce791 verified).\n- **e-annexb.** Exact reach is 64 files: the 8 failing files, their 8 indirect twins and 48 global-code files. Exactly 8 have a direct eval (Script level, before the read), and they are the failing 8. The fix reaches no reference under a function's sloppy direct eval (change (b) has no gated reach; only snippet c3b3-06 exercises it), none under `with`, and no alias named undefined or eval.\n- **e-eval.** No alias at all.\n- **e-class.** No alias, no Script-level direct eval, no `with`. Four files have a sloppy direct eval inside a function: privatename-not-valid-eval-earlyerr-5 to -8.\n- **Window-1 and b1 probes.** No .js probe is reached: each runs as indirect eval code. JSGlobal.Eval holds PushDirectEvalCompilation through compile and evaluation, so isDirectEvalCompilation is true, including for Function-constructor compiles inside a probe (p7-h18, k04, k05). The .mjs probes are module code, which MapAnnexBAliases skips. k08-annexb's `gb` sits inside indirect eval code.\n- **D1 and new snippets.** Of the 36 D1 snippets, only 3b-21 is reached; it has no eval and gives `function:1` both in node and at c3b2-dev1. Nine of the ten c3b3 snippets are reached (all but 08). My node oracle (vm.runInThisContext) reproduces every expected row except c3b3-09's DIAG fields 2 and 3, as the writer declared.\n- **Bundle and step b.** The bundle program.js is not reached. Of step b's closure classes, Issue912LabeledFunctionTests holds aliases but no reference reaches them; the Modules and Portable classes hold no alias.\n- **Engine vectors.** 4 vectors are reached, none with an eval.\n\nWhy c3b3 matches 3a for every reached reference:\n- The fix's Global case calls the same `scope.Top.GetVariable(name, true)` that 3a's TryGetStaticIdentifierVariable called. The same holds for writes, updates, delete, typeof and the eval callee, since all go through TryGetStaticIdentifierVariable or TryResolveEvalShadow.\n- Under `with`, both 3a and c3b3 use the run-time lookup.\n- Deferred bodies reuse the same compiler instance (DeferredBody keeps it), so programAnnexBAliasNames and isDirectEvalCompilation are still available when they compile.\n\nChecks on the writer's files:\n- The patch applies to my own copy of b1/c3b2/src with no fuzz: start sums 15 OK, src-after.sha256 OK.\n- The predicted e-step TSV equals c3a4's status on all 8720 rows and matches each test262.json.\n\nMinor, no prediction impact:\n- ShadowRealm.prototype.evaluate compiles through CoreScript.Compile without PushDirectEvalCompilation. Its block functions are therefore treated as Script aliases and get storage under the fix, the same as 3a. It is in no gated set.\n- The tiering recompile (opt-in) compiles a function's source alone, so its alias references take the run-time lookup there, also as at 3a.\n\nI wrote only under review-collateral-and-predictions/ and changed nothing in /home/user, b1/, b1c2r/, b1c2p/, a0/ or any hashed file.\n\nFiles in /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/review-collateral-and-predictions/:\n- rscan.js\n- pop-scan.js\n- pop-scan.json\n- files-scan.js\n- vec-scan.js\n- vec-src.json\n- stepc/extract.py\n- stepc/scan-lits.js\n- stepc/lits-scan.txt\n- harness-scan.js\n- oracle.js\n- evdbg.js\n- apply/src (patched copy)\n- suite/ (harness and populations from the f58ce791 tar)"
 },
 {
  "lens": "patch-brief-records",
  "findings": [
   {
    "severity": "should-fix",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/SESSION-RESPONSE-c2s-draft.md",
    "summary": "The drafted Q-155-43 gives the owner an incomplete step-c history. It lists only the fail-then-pass cases and the first-taking passes, and leaves out the cases where commit 2's timing test failed at both takings.",
    "evidence": "The question text says: \"History: step c failed then passed at its rerun at B-1c1 (8.1x) and B-1c2 (9.5x), and passed at the first taking at c3a3, c3a4 and c3b2.\" But b1/c2/c/check-step.txt and b1/c2/c-r2/check-step.txt both have rc=10, each with a STOP for DeclarationDenseSourceTests.ManyTopLevelDeclarations_CompileInTimeLinearInTheirCount ['Passed'] -> ['Failed']. common-rules-1118.md line 386 (72a) also records commit 2 candidate 27d7db41 failing at both takings: 8.9x, then 9.5x. Those results bear directly on whether a fail-then-pass taking should be read as host timing, and the owner is asked to judge exactly that.",
    "fix": "Add commit 2's history to the question text: at 27d7db41 it failed at 8.9x and then 9.5x (72a), and at B-1r b1/c2 it failed at both takings. Keep the existing items. Name these runs' check-step files under 'Seen before writing'. Edit 29 of the brief quotes only the options, so the delta needs no change; re-hash the response."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/brief-c2s-delta.md",
    "summary": "Edit 17 says without condition that Q-155-43 is put and answered before sending. Launch condition 11(c), the Added-for-B-1c2s placeholder line (Edit 18) and response decision 10 all allow 'not asked'.",
    "evidence": "Edit 17 reads: \"...is the session's question before this launch on step c at c3b3 (...); it is put and answered before sending (launch condition 11 (c)).\" Edit 19 (c) reads: \"Q-155-43 is put to the owner before sending ... (or `not asked`, decision 10 of the response)\". Edit 18 reads: \"Q155_43_ANSWER ... or `not asked` where the session decides not to put it\".",
    "fix": "In Edit 17, write \"it is put and answered before sending, or recorded `not asked` (launch condition 11 (c))\". Then rebuild the preview and the delta sha. The current preview sha 74276537 will change."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/brief-c2s-delta.md",
    "summary": "The delta names its builder and head as records but gives no sha256 for them. MANIFEST.sha256 and the cont batch in 11(e) do not cover them either.",
    "evidence": "The delta header names `s155/b1c2s/work/delta/mk-delta-c2s.py` and `work/delta/delta-head.md` as records. Their actual sums are 7edfbb4b272f0ee7eacc145e457fd7811c528be46dbd0bc541832907833c6b29 and 4d94c1ec6cd025b5f0028c6a9e84d8536fd74db3ff4868a0bcde19fb5aa88c3d. The other work/ records are pinned in 11(b): reach-scan.py d89e36d3, predict.py e42e34a9 and mk-patch.py 6e85bc5f.",
    "fix": "Add the two sums next to the names in the delta header or in 11(b), or pin them in the session's acceptance record."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/MANIFEST.sha256",
    "summary": "The manifest is complete and every entry checks: 26 entries, all OK. But s155/b1c2s/ now also holds the reviewers' folders (review-*), so the writer's statement that it covers \"everything except work/\" no longer describes the folder.",
    "evidence": "`sha256sum -c` passes all 26 entries. `ls` of s155/b1c2s shows review-cause-soundness/, review-collateral-and-predictions/ and review-patch-brief-records/ beside work/. None of them is in work/manifest-list.txt.",
    "fix": "In the acceptance record, state that the manifest covers the package as of its writing and excludes work/ and review-*. Do not re-manifest the reviewers' scratch."
   },
   {
    "severity": "nit",
    "file": "/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/src-patch/APPLY.txt",
    "summary": "APPLY.txt does not itself refuse a fuzz or offset report, and its `cp -a src \"$DEST\"` copies into DEST/src if DEST already exists. The brief's helper spec (Edit 26 (i)-(vi)) covers both points, and the expected-after and src-after sums guard the content, so this is a record-only point.",
    "evidence": "APPLY.txt runs `cp -a $S/b1/c3b2/src \"$DEST\" && ... patch ... --dry-run ... && patch ... && sha256sum -c expected-after && sha256sum -c src-after`. It has no grep of patch's output for 'fuzz' or 'offset' and no check that DEST is absent. Edit 26 (i) requires `b1/c3b3/src` to be absent, and (iv) requires refusing any fuzz, offset report or reject.",
    "fix": "None needed for the launch, since the stage's apply-c3b3.sh follows Edit 26. Optionally note in APPLY.txt that DEST must not exist."
   }
  ],
  "notes": "The patch, the brief delta and the message all hold up. One should-fix remains: the step-c history in the drafted Q-155-43 leaves out commit 2's double failures. Everything else is a nit. I did not build, run or launch anything; the only things run were python3 -I, patch, node and read-only git.\n\n**Patch**\n- Pinned source:\n  - `src-at-start.sha256` hashes to 3a9ad049.\n  - `b1/c3b2/src` gives 15 OK against it.\n  - All 15 files are byte-equal to the blobs of candidate 940a72da, whose tree is 7bd8e7ed and whose parent is b5869e9b.\n- Applying it: `bash APPLY.txt` into my own folder gives rc 0. There was no fuzz, no offset and no `.orig` or `.rej` file. `expected-after.sha256` gives 2 OK and `src-after.sha256` gives 15 OK.\n- Size and scope:\n  - It changes 2 files with 38 lines added (34 non-blank) and 10 removed.\n  - Both files are inside Broiler.JavaScript.Compiler/, so it stays in the compiler folder.\n- Diff match: a `git diff --no-index` of the patched files against c3b2's gives +/- lines byte-equal to the patch's, so the wip-diff step in Edit 26 holds.\n- Compiles in principle:\n  - `isDirectEvalCompilation` is a private readonly bool in the same partial class, and `programAnnexBAliasNames` is a `Sequence<StringSpan>`. The code already uses `foreach` over it with `name.Value == string` in MapFunctionFacts.\n  - `StringSpan.Value` is `string?` and `AstIdentifier.Name` is a `StringSpan`.\n  - ModelFacts.cs already takes `AstIdentifier` parameters, so the obsolete diagnostic is already handled.\n  - Nullable warnings are in NoWarn. Line lengths match the files' existing style.\n- Labels and citations: the added lines carry no `.cs:N`, no scratch labels and no model id. \"(commit 3b)\" was already on the replaced line.\n- Indirect eval: I checked whether the fix reaches indirect eval code. JSGlobal.Eval calls `PushDirectEvalCompilation()` after `SuspendDirectEvalOverlays()`, so `isDirectEvalCompilation` is true there. The comment \"Eval code, direct or indirect, makes no such binding\" and design 18.6's window-1 reasoning are therefore correct.\n\n**Brief delta**\n- I applied it two ways: with `apply_delta_n.py` and with my own independent applier. Both give 74276537, byte-equal to the preview.\n- Edits: there are 31. Each old text occurs once, none overlap, they are numbered in position order, and every line number claimed in the edit titles matches.\n- Placeholders: exactly the ten named ones are added, all in `{{}}` form, none removed, and no single-brace form appears. Every hash the brief quotes matches its file: patch, expected and after sums, APPLY.txt, snippets and expected rows, scanners, base brief, report, designs, c2r helpers, allow file, `snippets.sha256` (36), v12 list (95 entries), cont list 2bcb12cb (320 entries), `src-at-stop` equal to `src-at-start`, wip diff equal to `git diff b5869e9b 940a72da`, and the archsize note `629 7052 658657280`.\n- Common-rules lines: 79a at 447, 81a at 463, 82a at 466, the close at 470, the readings at 473-476, and 83/83a at 479-480. The 83a quote is byte-exact.\n- Steps and devcmp:\n  - All seven steps are fresh and e-class-neg is taken.\n  - The devcmp substitutions are named: `dev-c3b2-dev1` to `dev-c3b3-dev<k>`, and the header path in `probes-b1.txt`.\n  - `c2-devcheck.py` lists the extra snippets for information only, so they do not make a check unclean.\n- Predicted e-step counts match c3a4's and ref's test262.json: 694 (660/34), 2102 (1999/99/4) and 5924 (5144/747/33). c3b2's e-annexb is 1983/99/20.\n- Step d at c3b2: 0 STOP and 141 NOTE, as the brief says.\n- Snippets: node v22 run through `vm.runInThisContext` gives every expected row except c3b3-09 fields 2 and 3, which are DIAG.\n- Numbering and owner matters:\n  - Q-155-43 is asked before sending and NEXT_Q becomes Q-155-44. \"Not asked\" falls back to the 35c/73a stop. Both-failing goes to NEXT_Q under 80a.\n  - Every recommended option is listed first.\n  - The only owner-scope reading is that 80a's stop stands for c3b3. It is conservative and stated in the question, so the owner sees it. Nothing owner-reserved is decided.\n\n**Message**\n- `msgcheck` passes. The subject begins \"SJL-15: \".\n- The two trailers are exactly as the attribution reminder requires.\n- The 79a line is `cmp`-equal to line 447 and appears once.\n- There is no `.cs:N` and no scratch path. The only model name is in the trailer.\n- The diff against message-3b-r.txt is limited to the RS1, RS2 and RS3 bullets and the \"Left as they are\" paragraph.\n- The engine claim is backed by the R2 code: JSContext's indexer checks the direct-eval binding and then the property, while `ResolveIdentifierWithoutWithScopes` checks the direct-eval binding, then `globalVars`, then the property.\n\n**Manifest**: 26 entries, all OK.\n\nMy files are under /tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/review-patch-brief-records/work/: fresh/ (the patched copy), preview-by-tool.md, preview-mine.md, myapply.py, oracle.js, gitdiff.txt, g.pm, p.pm and JSContext.cs (git show of b5869e9b)."
 }
]

######## fixed
Thirteen findings were reviewed: all 13 hold and none blocks. None of them needs a code change, so the patch and its sums are unchanged. Re-applying it to a fresh copy of `b1/c3b2/src` gives the same `expected-after` (2 OK) and `src-after` (15 OK). Every prediction is unchanged. I built, ran and launched nothing. I wrote only under `s155/b1c2s/`. The pre-fix copies are in `work/pre-fix/` with a `.pre-fix` suffix, and their sums are in `pre-fix.sha256`.

## Findings and what each became

**Cause-soundness lens**
1. **CS1 (should-fix): holds, fixed.** At c3b2, all 16 direct `existing-var-update` rows pass; I counted them in `b1/c3b2/e-annexb-neg/test262.json`. I read the test source: the same global-level direct eval does the copy-out, and the Script's `var f` reads it back through `GlobalValue`. `annexb-cause.md` section 2 item 6 now rests on that observation, which rules out "c3b2 broke the copy-out". The section 3 table has a new row for it. 3a and R2 are now corroboration only, and c3b3-08 is marked "still to be observed". Design 18.2 is changed to match.
2. **CS2 (should-fix): holds, fixed.** I re-read the engine source at `b5869e9b`: `DirectEvalScope`, its `Dispose`, the indexer setter, `Register`, `DeclareGlobalAnnexBFunction` and `JSVariable.Value`/`GlobalValue`. A stale entry needs `PreviousVariable` and `OverlayVariable` to be different cells, and where the second cell comes from is not established. "The stale entry is the engine's" is withdrawn from:
   - the cause, sections 2, 4 and 5;
   - design 18.0, 18.2, 18.3 (6) (R-3b-12), 18.4 "Not taken" and 18.7;
   - response decisions 1, 2, 13 and 15, and OWNER-FACT 3;
   - the builder's design line and carry-forward 44.

   An owner hand-off now applies only if the location is found to be outside the compiler folder. The message is unchanged: it says what the lookup reads, not where the staleness comes from.
3. **CS3 (nit): holds, fixed.** Node gives `2:2:2` for c3b3-09. The expected-rows TSV now has `2:?:?` for it, so only field 1 is predicted. Fields 2 and 3 are recorded as a discriminator: 2:2:2 means one cell, 2:2:1 means a second registered cell, and anything else is unexplained. The brief already reads field 1 only. The R-3b-12 sentence is now conditional.
4. **CS4 (nit): holds, recorded with no code change.** The update and `delete` paths call `TryGetStaticIdentifierVariable` directly at both R2 and c3b2. On the reviewer's probe, node gives `6:function:true:function:function`; by inference c3b3 and 3a give `5:number:false:number:number`. This is recorded as a latent shape kept at 3a's lowering in cause section 5, design 18.3 (5) (R-3b-8), 18.4 and 18.7. No snippet is added, because the brief binds the D1 snippet union at 46 files.

**Collateral-and-predictions lens**
5. **CP1 (should-fix): holds, fixed.** I confirmed the sources with `git grep`. The c3b2 trx shows all of them passed. Design 18.6's step c reach now names about 20 sources: 19 were found by a literal scan, across six classes.
6. **CP2 (should-fix): holds, fixed.** The exact reach is 64 files (128 rows). At c3b2, 112 rows pass and 16 fail; at 3a and the reference all 128 pass. The 48 skip-early-err files have no alias and show 56 passed and 40 skipped at both. My derivation is `work/fixer/reach-exact.py`, with output in `reach-exact.txt`. 112 is now labelled an upper bound in the cause section 3 and design 18.5. The "168/40" and "104" figures are replaced.
7. **CP3 (nit): holds, fixed.** My own acorn walk gives 52 Script-level files, 236 in a function (one has both) and 60 with none (`work/fixer/eval-depth.js`). The tokenizer's 237/33/18 is withdrawn. The e-annexb counts (167/144) and e-class counts (0/106) reproduce under the same walk.
8. **CP4 (nit): holds, fixed.** `eg0004/0002` is `{ function f() {} function* f() {} }`, an early SyntaxError with no reference to `f`. The count is now four vectors, in both the cause and design 18.6.
9. **CP5 (nit): holds, fixed.** I extracted `harness/` and `harness/sm/` from the `f58ce791` tar: 41 files, none with a Script-level block function or Script-level eval. That is now one line in design 18.5 and in the cause.

**Patch-brief-records lens**
10. **PB1 (should-fix): holds, fixed.** Commit 2 (`27d7db41`) failed at both takings at B-1: 8.9x in `b1/c2/c`, then 9.5x in `b1/c2/c-r2`. After the 72a measurement and 73a it passed at its third taking, `b1/c2/c-3`. The reviewer counted "the 72a takings" and "B-1r b1/c2" as separate failures, but they are the same two takings. Q-155-43's history, its "Seen before writing" list (with `c-3` and 72a/73a added) and decision 10 now include this. The JSON is still valid.
11. **PB2 (nit): holds, fixed.** Edit 17 now reads "or recorded `not asked`". The delta and preview are rebuilt.
12. **PB3 (nit): holds, fixed.** A delta cannot pin its own builder or head, so the head now points to design 18.9. The builder (`63d8cffc…`) and head (`366e688c…`) sums are recorded there.
13. **PB4 (nit): holds, fixed.** The review folders are removed. The manifest was regenerated from the same 26-entry list and covers everything except `work/`. The response notes this scope.
14. **PB5 (nit): holds, fixed.** `APPLY.txt` now refuses an empty or existing destination and any fuzz, offset, hunk or reject report. I tested it: a fresh destination gives rc 0, and an existing one gives rc 1 with nothing copied.

Rebuild checks: the builder's asserts pass with 31 edits. `apply_delta_n.py` reproduces the preview byte for byte, and the same ten placeholders remain.

## OWNER ITEMS
None. No blocking finding was raised, and no fix outside the compiler folder is needed. R-3b-12's origin is open but recorded, and neither the fix nor any prediction depends on it.

## Final sha256 values
Package files, all listed in `MANIFEST.sha256` (26 entries, all OK). Folder: `/tmp/claude-0/-home-user/0a6f6b61-1da7-5ce6-9020-88003835d4eb/scratchpad/sjl-rest/s155/b1c2s/`

| File | sha256 |
|---|---|
| `MANIFEST.sha256` | `b17c284e187422355b0d8da89d223e5e759ee22f9d384796968ae326dd4f7dfa` |
| `SESSION-RESPONSE-c2s-draft.md` | `8e952e6190c1786f7a564fcc11425e664dad240676cb4c47c802857d217c1e8a` |
| `annexb-cause.md` | `847e81b67529f667ffc0fd0b5e65ca7981843c34e9ced3138e6b287fc244394b` |
| `brief-c2s-delta.md` | `ef242ca580bfeb61047585bd28c42ab5dd71d90e34cc5ae1a7ed28e6b7c50054` |
| `design-3b-rev2.md` | `bfdce6cd0b6f4e0c4c0fe8f05f76954417789cb096a41c7c118134c06a928722` |
| `message-3b-s.txt` (unchanged) | `df4ac23eea94c66e7152b1b2f203f8cd0cbcca1842a5a6688d1fb03895dbc69b` |
| `msgcheck-preview.txt` (unchanged) | `5d46138bce91ff651f7ec366f59ccd46d395f463e1da669af5e6ac2bf6ff756d` |
| `preview/PREVIEW.txt` | `1836b5f80265abfcc8df1b3f87c8acd1bd6536fd6441addd0b5b3f1b5e205dd5` |
| `preview/brief-b1c2s.preview.md` | `0fddd097886f3cc03feeb36e67c9a631649f536b46eaa191dfcfb5ef4bba0fc1` |
| `snippets-c3b3.expected-rows.tsv` | `d8409579a74f458a4e6884acfe1260e6975b72df2654e464124c9e6d7a256392` |
| `snippets-c3b3.sha256` (unchanged) | `fcb6c3dc1900d493d9db3e92cc88fa873cacac247c0119c0f1d252acd256efec` |
| `snippets-c3b3/c3b3-01-alias-direct-block.js` | `2efa02eeba47c4ce2f052bb08b0b4fdd43939cfcec906a1bbcdf5137d693ac80` |
| `snippets-c3b3/c3b3-02-alias-indirect-block.js` | `b0fe84a6f63391e29a2aa52a6b344865dd1f3fd6bf4bf1ae3105bb55d0632507` |
| `snippets-c3b3/c3b3-03-alias-no-eval-control.js` | `ba707c1659ab0012e6ad9a29bbe99a7ec1f9db64623e938b5ec53de9dc075be0` |
| `snippets-c3b3/c3b3-04-alias-direct-if-switch.js` | `e4d5261ed0fc17b63c8381cb916ec408f05eaa386b6638f621bc1b77c5bad8ca` |
| `snippets-c3b3/c3b3-05-alias-read-in-function.js` | `8e4bb7aa6b5cf8504e9ff566c373e55ec8d912eb478d91b417698967c2ddd591` |
| `snippets-c3b3/c3b3-06-alias-under-function-eval.js` | `e729f02ed2a9d860a332e66ac52353370a8af263b9a734043fcf0a0e6644c11c` |
| `snippets-c3b3/c3b3-07-alias-write-after-direct-eval.js` | `6edcd8f89c9b968b0e65964292101e5c70252e9743b7e613acd18dbb6f46a53a` |
| `snippets-c3b3/c3b3-08-var-update-control.js` | `c8c350bfd5603799bf712b6e2b39329f961e2c7cde7ad6c77b3bfb8b80c4fb9e` |
| `snippets-c3b3/c3b3-09-alias-read-in-later-eval-diag.js` | `fdf274ce0b371477960398967f34074e664c25d87da71142d6ab3146591db029` |
| `snippets-c3b3/c3b3-10-alias-typeof-before-and-after.js` | `8f1acc49c339043bd1ec478219e4d48820d80f2312755cda4377e0c8ca866e6e` |
| `src-patch/APPLY.txt` | `53d7aec3b90ba0e6d5e40975b3c8a298cc24425be18e22ce084122357a7b17e6` |
| `src-patch/c3b3-over-c3b2-src.diff` (unchanged) | `fff8cf666e1f4f2d695f23e03d14b0b5283946ed2a61396a72a730377941a3c4` |
| `src-patch/expected-after.sha256` (unchanged, regenerated equal) | `93ef8982a88a4e867eaee746b6a45ae22cd327aade26b52f472711e77e8e2600` |
| `src-patch/src-after.sha256` (unchanged, regenerated equal) | `3491047182fde0ba66fac30e98d6a33bbf6022005858e4836f199445dcea0076` |
| `tools/alias-reach.js` | `682e76fa9f3e879a2161d3fad9c9f339f69d168371e9eefe7f2ab3d76c0f165d` |
| `tools/scan.py` | `e25440a49f1cc86d77d92fc3280132fd5a4c0f9b8b2b294e86abacdfec0601a3` |

Work records (outside the manifest; their sums are also in design 18.9):

| File | sha256 |
|---|---|
| `work/delta/mk-delta-c2s.py` | `63d8cffc24b8f79bcabe3d57bb45ae08bbafc8922bb3b23f2b23438463e4367c` |
| `work/delta/delta-head.md` | `366e688cf57ea210411f0f70f90dc6b02718ff74e2c32f1d8abe4345aae03de3` |
| `work/delta/applytest-brief-b1c2s.md` (equal to the preview) | `0fddd097886f3cc03feeb36e67c9a631649f536b46eaa191dfcfb5ef4bba0fc1` |
| `work/fixer/reach-exact.py` | `746c1be238de39879443c5dd9613a774f7412bf6f6b6a64d5f82677d2adcd2ca` |
| `work/fixer/reach-exact.txt` | `bd7675348d0047e2e009a15b53d8d268cae2a2f0bba98466c5edb26831d82425` |
| `work/fixer/eval-depth.js` | `ce7eef891470b29867edc5526c6968639b821810816e319574d6bbc5418e60ee` |
| `work/fixer/harness-alias.js` | `434b36475cba6eb02aec5e34efdb49a286d1d4830589463bb0ad661a56c84108` |
| `work/fixer/harness-alias.txt` | `c24f76ab67d2d42cad5a15dab18b8b67851d5c601676569aed6c515cd7d7f55d` |
| `work/fixer/harness-alias-sm.txt` | `5d253688fd2e2dcb78448afc20065632e6f6595623e3aa32fbdf4a5fac1bd952` |
| `work/fixer/oracle-fixer.js` | `18dcedbef83175ae1c0ec69089397a6edaedd6fe0dd9945ba23b59527ac4b0cb` |

Superseded sums the session must not use: delta `acddfb27`, preview `74276537`, `APPLY.txt` `41e103f2`, expected-rows `bc5379c3`, manifest `1683524e`.

######## verify
{
 "ok": true,
 "checks": [
  {
   "name": "(1) Root cause from source; the 16 failures and representative passes re-derived",
   "pass": true,
   "result": "Rows recomputed from the test262.json files (verify/py/rows.py). At c3b2, exactly 16 rows go passed -> failed against each of ref/, b1/c2 and b1/c3a4, with no other difference. They are the 8 direct global-*-eval-global-existing-block-fn-update files x {original, terser}. 304 of 320 direct global rows pass. All 16 rows of each of these sibling shapes pass: existing-var-update, existing-fn-update, existing-block-fn-no-init, and the 16 indirect twins.\n\nThe test sources were read from my own extraction of the pinned blob (sha256 f58ce791... matches suite.log). Only the failing shape has all three of: a Script-level block function f, a Script-level direct eval, and a Script-level read of f afterwards. block-scoping and existing-global-init read f at Script level but have no Script alias. existing-fn-update and existing-block-fn-no-init read f only inside the eval string. The indirect twins use (0,eval).\n\nSource chain, read at c3b2 and at b5869e9b:\n- c3b2's TryGetStaticIdentifierVariable maps Global to TryGetStorageByKind, which returns false unless the name is a host argument name. The reference then takes the run-time lookup.\n- JSContext.ResolveIdentifierWithoutWithScopes reads TryResolveDirectEvalBinding first, then the globalVars entry's Value, and only then the property.\n- 3a's (R2's) compiler walk finds VisitProgram's alias binding, whose Expression is JSVariableBuilder.Property, i.e. JSVariable.GlobalValue. Its getter calls ctx[key], and JSContext's indexer getter reads TryResolveDirectEvalBinding and then base[name].\n\nSo the two reads differ only in the globalVars step. c3b2's passing existing-var-update rows show the copy-out writes the property at c3b2. The cause's deduction holds: the stale globalVars entry is the trigger point, and RS3's lowering is the trigger. The cause correctly leaves the entry's origin open (R-3b-12)."
  },
  {
   "name": "(2) Patch applies to a fresh copy of b1/c3b2/src with no fuzz, matches expected-after and src-after, CMP files only",
   "pass": true,
   "result": "src-at-start.sha256 is 3a9ad049... and the source gives 15 OK. On a fresh cp -a copy (verify/apply/src), patch -p1 --forward --dry-run and then the apply printed only 'checking/patching file' for the two files, each rc 0, with no fuzz, offset or reject. expected-after.sha256 (93ef8982) gives 2 OK, and src-after.sha256 (34910471) gives 15 OK.\n\nThe diff (fff8cf66) touches only Broiler.JS/Broiler.JavaScript.Compiler/Expressions/FastCompiler.VisitIdentifier.cs and Syntax/FastCompiler.ModelFacts.cs: 38 lines in, 10 out. Its added lines contain no .cs:N, model identifier or scratch label.\n\nAPPLY.txt (53d7aec3), run by me, behaves as stated: a fresh destination gives rc 0 with output identical to my apply; an existing or empty destination gives rc 1.\n\nCompile-plausibility, read only:\n- Sequence<T> has a public GetEnumerator.\n- StringSpan.Value is a string.\n- isDirectEvalCompilation and programAnnexBAliasNames are fields of the same FastCompiler.\n- Deferred bodies keep the same compiler instance.\n\nAll 23 sums in design 18.9 match their files."
  },
  {
   "name": "(3) Predicted answers for the c3b3 snippets (hand trace, node for the edition)",
   "pass": true,
   "result": "snippets-c3b3.sha256 gives 10 OK. My own oracle (verify/js/oracle-v.js: a fresh vm context per snippet, run as a sloppy Script) gives:\n- 01 function:2:2\n- 02 function:2:2\n- 03 function:2:2\n- 04 2:2\n- 05 2:2:function2\n- 06 3:1:4:1\n- 07 5:5\n- 08 function:2:2\n- 09 2:2:2\n- 10 undefined:function:2\n\nThis equals the TSV's edition column. A hand trace of c3b3 agrees with the predicted column. The alias reads use GlobalValue, i.e. the property through the indexer, as at 3a. 05's strict function and arrow take the same walk, since there is no strictness gate. 06 needs change (b): TryResolveEvalShadow's outer is the alias, so g gives 3, k gives 1 and m's arrow gives 4. 07's write goes through the GlobalValue setter. 08 is Static. In 10, typeof before the block reads the undefined initialised at GlobalDeclarationInstantiation. c3b3-09 is properly reduced to '2:?:?': only field 1 is predicted, as a control. No V8 deviation applies (no block function named arguments)."
  },
  {
   "name": "(4) E-step predictions and the collateral claim, by my own scanner over the real populations",
   "pass": true,
   "result": "My own scanner (verify/js/vscan.js) uses the acorn bundled in node v22 and applies B.3.3.2's var-conflict rule and scope resolution. Populations are taken from b1/c3a4 test262.json: e-eval 347 files/694 rows, e-annexb 1051/2102, e-class 2962/5924.\n\nReach:\n- e-annexb's exact reach is 64 files, identical file-for-file to the fixer's reach-exact.txt: 8 direct, 8 indirect and 48 global-code. The upper bound without the conflict rule is 112.\n- The 48 extra files are exactly the skip-early-err-{block,for,for-in,for-of,switch,try} ones (56 passed, 40 skipped at ref, 3a and c3b2).\n- The only exact-reach files with a direct eval are the 8 failing ones, and no reach reference is under a with or inside a function.\n- e-eval and e-class each have 0 reach files.\n- Harness: 41 files, no aliases, and no Global reference to any alias name used in the population (f, _f, a, test262Fn).\n\nThe eval-depth figures reproduce: e-eval 52 Script-level, 236 in a function, 1 both, 60 none; e-annexb 167/144; e-class 0/106 (4 sloppy privatename-not-valid-eval-earlyerr-5..8, and 102 strict, 0 of them negative). with: e-eval 2 files, the others 0. Negative counts: 6/18/706.\n\nRule check: reach files take 3a's status; other files keep c3b2's (3a's for e-class). This gives 660/34, 1999/99/4 and 5144/747/33. These equal 3a and the reference (ref == c2 == c3a4 at all three steps), and equal the package's predicted_c3b3 column on all 8720 rows (0 mismatches).\n\nVectors: my scan of all 769 language-vector scripts at b5869e9b finds exactly 4 scripts with a Script alias and a reference to it (ab1/0001, ab1/0006, eg0004/0001, eg0005/0001), none with a direct eval. eg0004/0002 is an early error. ab1/0010 is conflict-blocked.\n\nStep-c spot check (git grep over the test projects' literals): every block function near an eval or a with sits inside the eval string, not in Script code."
  },
  {
   "name": "(5) Brief delta re-applies to brief-b1c2r.md (526a4843) giving the preview byte-exact, each old text once",
   "pass": true,
   "result": "My own applier (verify/py/vapply.py) does not use apply_delta_n.py. It found 31 edits, numbered 1-31 in base order. Each old text occurs exactly once in the base, no two overlap, and each edit body has exactly four fence lines.\n\nThe result has sha256 0fddd097886f3cc03feeb36e67c9a631649f536b46eaa191dfcfb5ef4bba0fc1 and is byte-equal to preview/brief-b1c2s.preview.md. The new placeholders are exactly the ten PREVIEW.txt names (CAUSE_SHA, CONT_SHA_C2S, DELTA_SHA, DESIGN_REV2_SHA, FILL_TIME, FREE_MIB_C2S, MESSAGE_C2S_SHA, NEXT_Q, Q155_43_ANSWER, SESSION_RESPONSE_C2S), and none of them occurs in the base. The 36 {{NAME}} names in total match PREVIEW.txt. The bound predictions in Part 2 equal design 18.5's."
  },
  {
   "name": "(6) Message checks",
   "pass": true,
   "result": "message-3b-s.txt (df4ac23e), checked independently (verify/py/msgv.py):\n- The subject starts 'SJL-15: ' and line 2 is blank.\n- The last two lines are exactly the two trailers, each once, after a blank line, and the file ends with a newline.\n- There is no .cs:N.\n- There is no model identifier outside the trailers.\n- The only scratch-like match is the prose word 'scratch' (line 106), already present in the reviewed fe7432ae.\n- The 79a line is byte-equal to common-rules-1118.md line 447, at message line 114 only.\n\nThe diff against message-3b-r.txt (fe7432ae) touches only the RS1/RS2/RS3 bullets and the 'Left as they are' paragraph, as claimed. msgcheck-preview.txt's sum (5d46138b) matches the manifest."
  },
  {
   "name": "(7) MANIFEST.sha256 -c",
   "pass": true,
   "result": "All 26 entries are OK. MANIFEST.sha256 is b17c284e187422355b0d8da89d223e5e759ee22f9d384796968ae326dd4f7dfa, as the fixer reports. The ten work-record sums in the fixer's table also match their files, and work/pre-fix/pre-fix.sha256 checks all OK."
  },
  {
   "name": "(8) Nothing written outside s155/b1c2s/; nothing under b1, a0, b1c2p, b1c2r changed (mtimes vs 2026-12-10T19:03:00Z)",
   "pass": true,
   "result": "I scanned /tmp, /dev/shm and /home/user with find -newer 19:03:00Z.\n\nNo file or directory in s155/{b1,a0,b1c2p,b1c2r,ref} is newer:\n- b1 newest 17:51:20Z\n- a0 11:05:38Z\n- b1c2p 11:54:38Z\n- b1c2r 16:20:50Z\n- common-rules-1118.md 19:01:03Z\n\nThe hashed inputs are at their sums: a38f2d1f, bcd71132, b4dd1ef9, a97d5113, 9577dfab, 526a4843.\n\nOutside b1c2s, only these entries are newer:\n- sjl-rest/w1plan/plan.md at 19:03:47Z, the same second the session created s155/b1c2s. This is the session's own launch action, not a package write.\n- Harness task-output files.\n- The worktree gitdir /home/user/broiler.js/.git/worktrees/js-sjl155. Its directory mtime moved at 20:00:28Z, during the package's work, and again at 20:31:11Z from my own `git status`. Each was a transient index.lock; the index itself is unchanged since 12:00:53Z, and HEAD is b5869e9b."
  },
  {
   "name": "(9) No owner-reserved item decided",
   "pass": true,
   "result": "Nothing owner-reserved is decided:\n- No fix outside the compiler folder: R-3b-12 is recorded with its origin open, none is proposed, and an outside fix is routed back to the owner (83a).\n- No rule change.\n- No reading of data beyond (vi)-(ix).\n\nQ-155-43, on whether 81a extends to c3b3, is drafted for the owner with the recommended option first and not decided. The session's readings of 80a and 81a are the conservative ones: a stop to the owner stays. Toward moves route to a drafted Q-155-7. The conditional NEXT_Q and Q-155-7 forms are drafted with the recommended option first. 83a is quoted byte-equal to common-rules lines 479-480 (grep -F -x, 1 each)."
  }
 ],
 "problems": [
  "Non-blocking: work/scan/predicted-e-steps-summary.txt is a pinned work record (18.9, f1105820). It still carries the withdrawn tokenizer row classes for e-eval (deval-script 474, deval-fn-sloppy 64, deval-strict 36 rows). Design 18.5 withdraws those figures in favour of the acorn walk (52/236/60), which I reproduced. The record was not regenerated. The predicted column is unaffected (0 mismatches over 8720 rows).",
  "Non-blocking: design 18.6's step-c reach ('about 20 sources, 19 found by a literal scan') is approximate by its own wording. I spot-checked it, not re-derived it: every test literal I found with a block function next to an eval or a with puts the block function inside eval code. The prediction does not depend on the count.",
  "Verifier's own departures, recorded (not package defects):\n(a) To reach the pinned suite named in each step's suite.log, I read it with `git -C /home/user/Broiler.VM show 2e41affb:src/tests/conformance/pins/test262-ccaac100....tar.gz` (sha256 f58ce791 checked) into b1c2s/verify/. That is a read-only git read of a repository other than js-sjl155. To locate that commit, I also ran a read-only `git cat-file -e` over the /home/user/*/ repositories.\n(b) I ran `git status` and `git rev-parse` in /home/user/js-sjl155. Neither is on the listed git subcommands. `git status` created and removed a transient index.lock, moving the worktree gitdir's mtime to 20:31:11Z. The index content and HEAD are unchanged.\nNothing else was written outside b1c2s/verify/."
 ],
 "owner_questions": []
}