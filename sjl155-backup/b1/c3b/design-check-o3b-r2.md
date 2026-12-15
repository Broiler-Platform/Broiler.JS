# Design check of commit 3b's remake o3b-r2 (b1/c3b/src-r2), written before mk-tree

Written 2026-12-15 at RB-9c (B1_STAGE=RB-9) by the executor, after src-r2's final bytes (06:36:24Z) and before any
mk-tree, build or run. Read only: the files of src-r2 by grep -n and sed -n.

## 1. What governs

| Text | sha256 (8) | Where |
|---|---|---|
| design-3b | b78c9cae | s155/rb2c/design-3b.md (not edited) |
| amendment; correction-1 | 65d67383; 0b6ca328 | s155/rb8/ |
| corrections 2, 3, 4 (the later governs) | c3ce5699, 3480d9ca, 62aa75db | s155/rb8b/ |
| RB-9b diagnosis (SI-3, SI-8's routes) | 8a17c8e4 | s155/rb9b/diagnosis-3b17-2026-12-15.md |
| the dated remake text (governs over correction-1..4 where it differs) | 01f9ef09 | s155/rb9c/design-3b-remake-r2-2026-12-15.md |
| its reviewed drafts | draft-src-sums.txt (6), o3b-to-o3b-r2.draft.diff | s155/rb9c/ (MANIFEST 07d34eae, 26 OK) |
| rulings and answers | (lxii), (lxiii), (lxiv); 126a, 127a, 128a | records ce068b58 L1091-L1099 |

The remake text's three review nits are recorded in (lxiv) (no re-hash): its diff adds 95 lines (89 non-blank), not
89; its stage-log stamps (the 06:22:21Z DEPARTURE line's stat stamp 06:21:56Z governs); section 6.3's command sketch
(every 'c3b-compile-1' becomes 'c3b-modules-1', dn()'s dotnet-env label included).

## 2. Source identity

- src-r2 = o3b's src (b1/c3b/src, -c OK against src-sums-o3b.txt, each cmp-equal to rb9c/read/o3b-*) with the draft
  diff's 7 hunks applied, each old text found once: VisitCallExpression.cs 4, FastCompiler.cs 2, Resolutions.cs 1.
- All six files cmp-equal to rb9c/draft-src; src-sums-o3b-r2.txt cmp-equal to rb9c/draft-src-sums.txt.
- DirectEvalSupport.cs a6f25112, VisitIdentifier.cs 86d2ea94, ModelFacts.cs c1122fd0 byte-equal to o3b.
- Line ends (line-ends-o3b-r2.txt): CRLF lines 98 and 31 as at R2 and o3b, 0 elsewhere; BOM kept; final LF.
- Declared paths: paths.txt, the same six; deleted.txt empty; message-3b.txt 7e558367 unchanged (remake text 7,
  R-3b-13 under 126a: design-3b 11's text).

Line numbers below are src-r2's (VCE = Expressions/FastCompiler.VisitCallExpression.cs, FC = FastCompiler.cs, RES =
Syntax/FastCompiler.Resolutions.cs, VI = Expressions/FastCompiler.VisitIdentifier.cs).

## 3. Each remake item to its code

| Remake item (text section) | Design requirement | Code in src-r2 | o3b |
|---|---|---|---|
| Item 2 ((lxiii); 3.3) | design-3b 3.4 item 3's last step: the owner's arguments binding exists wherever a plan is built; the count is read before the captured bindings | VCE L150-157 (comment), L158 `var planWithCount = hasEvalReference && evalReference.HasWithEntry ? InheritedArgumentsPlanWithCount(identifier) : 0;`, L159-160 `if (planWithCount > 0) MaterializeArgumentsBinding();`, ahead of L161 CaptureDirectEvalLexicalBindings and L162 CaptureDirectEvalBindings; `identifier` (L93), `hasEvalReference`/`evalReference` (L112) declared before; MaterializeArgumentsBinding is VI L617 (internal, same partial class) | L149-151, L265 |
| Item 2, the moved local | L265's declaration removed; the store branch reads the moved local | VCE L279 `if (planWithCount > 0)`, L282 `Constant(planWithCount)` | L265-266 |
| Item 1 (SI-1; 2.3 items 1-4) | correction-1 1.2 item 1: the store follows every argument's evaluation, where FlattenBlocks would lift it (scope.Top.Generator != null) | VCE L278 `var handsOverPlan = false;`, L284 and L293 `handsOverPlan = true;` (store and pass-on branches), L296-305 (comment), L306-321 (the spill: `#evalArgs` of paramArray.Type, `#evalCallee` of evalCallee.Type where evalCalleeProbe == null, Assign, the operands replaced by the locals; test L310 `handsOverPlan && scope.Top.Generator != null`), L323 the Call (text unchanged), L324-335 o3b's two returns verbatim inside `if (argumentsLocal == null)`, L337-357 the spill Block (probe first where made, then #evalArgs, then #evalCallee, then the Call; `BExpression.Block(spillLocals, spillBody)`) | L264-288 |
| Item 3, SI-5 (4.1) | M7 (design-3b 3.4 item 3): FunctionFactsOf(owner) asked where there is a plan, after the count; not asked with count 0 | VCE L793 InheritedArgumentsPlanWithCount; the call before the count removed; L828-832 comment and `if (count > 0) FunctionFactsOf(owner);` after the count loop | L751-753 |
| Item 3, SI-9 (4.2) | correction-1 1.2 item 6: pass-on at the eval program's own root only (not the implicit constructor's field-initializer scope) | FC L109-112 the readonly field `evalArgumentsPlanScope` (comment L109-111); FC L294 `evalArgumentsPlanScope = fx;` in the constructor's `if (isDirectEvalCompilation)` block, beside `evalArgumentsPlan` (L293), fx the program root made at FC L238; VCE L270-276 (comment widened), L286-288 the gate `evalArgumentsPlan != null && scope.Top.Function == null && ReferenceEquals(scope.Top.RootScope, evalArgumentsPlanScope) && hasEvalReference && !evalReference.HasWithEntry` | L259-263, L272; FC L105-107, L288 |
| Item 3, SI-10 (4.3) | the CheckHolderChain comment rewrapped, words unchanged | RES L515-516 (two lines for o3b's three) | L515-517 |
| Item 6 (7) | SI-6, SI-7, SI-8's text, R-3b-13 (126a), R-3b-14, R-3b-15's remainder, SI-11, R9c-r1: recorded, no code | none (DirectEvalSupport.cs byte-equal to o3b) | |

## 4. Points read for this check

- **SP-R9c-1 (R9c-r1):** the ruled test `scope.Top.Generator != null` is kept (VCE L310), as the member-call branch asks
  it; at program roots and the implicit-constructor scope it takes the order-equal spill (remake text 2.2, 7).
- **SP-R9c-2:** SI-9 by root-scope identity (FC field), not `RootScope.MemberInits == null`.
- **SP-R9c-3:** own `BParameterExpression` locals (VCE L312, L317), not pooled temps.
- **Strictness of item 2:** MaterializeArgumentsBinding is called only where planWithCount > 0 (VCE L159), which needs
  a reference answer with a With entry (L158) and an owner function at the walk's end (VCE L817-818: `s?.Function is not
  { } owner` returns 0); a Script or eval program top level, and a strict owner (no with), never reach it.
- **Item 1's reach:** only where a plan is stored or passed on (handsOverPlan) and the scope has a Generator; every
  other call keeps o3b's statements (VCE L324-335), so plain-function plan sites keep o3b's tree.
- **Not changed:** the take at Execute, the store and pass-on members, the eval prologue's take or clear
  (correction-2 2.3; FC L284-293 apart from L294), the probe form, the M2/M8 checks, the Annex B alias list, the fold.

## 5. Procedure readings (not design)

- b1/c3b/commit-id.txt (aa899686, naming o3b) is in the cont list, and a cont-listed path is listed once only
  (cont-check refuses a second listing; a changed file takes a new path). It is not rewritten: o3b-r2's id goes to
  commit-id-o3b-r2.txt, and RB-10's commit folder files its own commit-id.txt naming the candidate it gates. The remake
  text 8 step 4's 'then commit-id.txt' is read so.
- c3b-dev2 runs snippets-d-82 with the expected file 43e835d5 unchanged ((lxiv)); the four 3bd-* rows run in
  c3b-diag-1 only (128a), from rb9c/snippets-dev-r2 (cont-listed in this stage's first batch).

## 6. Result

Every remake item maps to code inside the six declared paths, as the dated text and its reviewed drafts state; the
drafts' bytes are the source. **No design deviation; no owner question. mk-tree may follow.**
