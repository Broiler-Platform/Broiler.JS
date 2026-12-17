# Design check of o3f's source (commit 3f, stage RB-25)

Written 2026-12-17 at RB-25 by the source writer, before any build, mk-tree or run. It maps each requirement of
`s155/rb24/design-3f.md` (`f05dd7a5`, frozen; accepted under ruling (xc); session decisions of
`SESSION-RESPONSE-rb24-draft.md` `ccdb4d24` 1-19 taken, decision 4 now the owner's reading under 149a, ruling (xci)) as
the owner's answers 148a (Q-155-116, "List all (Recommended)") and 149a (Q-155-117, "With NE1's commit 6
(Recommended)") fix it, to the line of `b1/c3f/src` that carries it; each item the design does not take to the evidence
that it is kept out; and each item 149a leaves to NE1's commit-6 half to the evidence that it is as at o3e. Line numbers
are src's unless marked "o3e" (the copies under `b1/c3f/read/o3e`, each equal to the blob of `9c7a5dda`).

| Input | sha256 (8) |
|---|---|
| `b1/c3f/paths.txt` (the 5 declared paths, LC_ALL=C sorted) | efa84fd6 |
| `b1/c3f/deleted.txt` (empty) | e3b0c442 |
| `b1/c3f/src-sums-o3f.txt` (the 5 src files) | dbe14724 |
| `b1/c3f/src-vs-o3e.diff` (diff -u per file, 532 lines, +226/-39) | 55f899ec |
| `b1/c3f/work/make_src_o3f.py` (35 edits, each asserted at its count) | 93ae5e33 |
| `b1/c3f/line-ends-o3f.txt` (BOM and CRLF kept per file, RESULT OK) | fd1f3ff3 |
| `b1/c3f/message-3f.txt` (design 11 under 148a/149a, trailers by cat) | cf76ffc1 |

Abbreviations (all under `Broiler.JS/Broiler.JavaScript.Compiler/`): MF `Syntax/FastCompiler.ModelFacts.cs`, FC
`FastCompiler.cs`, VD `Statements/FastCompiler.VisitVariableDeclaration.cs`, VA
`Expressions/FastCompiler.VisitAssignmentExpression.cs`, VO `Expressions/FastCompiler.VisitObjectLiteral.cs`; outside
the declared list, read only: CC `Declarations/FastCompiler.CreateClass.cs`, CF `Declarations/FastCompiler.CreateFunction.cs`,
MO `Statements/FastCompiler.Module.cs`, FL `ForLoopPreparation.cs`, JV `Broiler.JS/Broiler.JavaScript.Runtime/JSVariable.cs`.

## 1. The declared list (design 3.0; 149a)

Exactly the 5 files of design 3.0's table, all inside the compiler folder: MF, FC, VD, VA, VO. Every one changes (edit
counts 8, 2, 2, 17, 6). `deleted.txt` is empty; no docs hop. No 6th path is needed: every edit the design names lands in
these files (sections 2-5). Unchanged, as design 3.0 "Unchanged" says and 149a reads the re-plan's CreateClass site
("met at 3f through its inputs"): CC, CF, MO, FL, the bridge, the AST, the Frontend (74a), the runtime (83a), tests and
projects. None of them is in `paths.txt`, so the candidate holds o3e's blob for each.

## 2. The model's answers in the compiler (design 3.0 rows 1-2, 3.1)

| Requirement | src |
|---|---|
| `FunctionParameterFacts` gains `NamedEvaluationName` (string or null) and `NamedEvaluationByKey` (bool) | MF L250 (constructor parameters), L307-L313 (properties, commented) |
| `MapFunctionFacts` copies `model.NamedEvaluationName(facts.Node)` and `model.NamedEvaluationKey(facts.Node) != null` in its one pass (two lookups per function, linear) | MF L407-L415; remarks L364-L365 |
| A new `MapClassNamedEvaluations(model)`: one pass over `model.Scopes`, each `ClassBody` scope whose `Node` is a `Lib.ClassNode`, the class's name and key flag by the class's end (`Span.Offset + Span.Length`); a second class at one end throws | MF L451-L466 (the throw L461-L462); value type `NamedEvaluationAnswer(Name, ByKey)` MF L431 (a code reading: the design names no type) |
| Accessor `NamedEvaluationNameOf(AstExpression)`: `FunctionFactsOf` for an `AstFunctionExpression { IsStatement: false }`, the class map for an `AstClassExpression`, null for every other node | MF L797-L802 |
| Accessor `IsNamedEvaluation(AstExpression, out bool byKey)`: the same reads; false/false for every other node | MF L809-L827 |
| The class map keyed by the `AstClassExpression`'s `End` token's end; a class the map does not hold throws, as `FunctionFactsOf` does | MF L829-L838 (key L833, throw L837); `using Broiler.JavaScript.Ast.Statements;` MF L5 |
| FC: the class map's field beside `functionFactsByOffset`, its comment naming the row and the answers | FC L107-L111 |
| FC: its one call beside `MapFunctionFacts` | FC L240-L242 |
| No `inferredFunctionName` (design 3.1): every name is a value wrapper | `grep -c '^+.*inferredFunctionName'` over the diff: 0; CF unchanged |
| Step c (design 6): no scan of the model's scopes or functions per site, no per-site walk | the only scope pass is MF L454 (once per compile, in the constructor, FC L242); each site asks one dictionary lookup (MF L799-L800, L814, L819, L834) |

## 3. VisitVariableDeclaration (design 3.2)

| Requirement | src |
|---|---|
| `NamedEvaluationNameOf(d.Init)` once, before the hint | VD L60-L64 |
| (a) the hint is the model's name where `d.Init` is an `AstClassExpression` and the name is not null | VD L68-L69 (o3e L63-L64: `{ Identifier: null }` and `id.Name.Value`) |
| (b) the clear where the model answers none, as today | VD L89-L90 (o3e L80-L81) |
| (b) else the model's name passed explicitly through `PrepareAnonymousFunctionNameForField` | VD L91-L92 (comment VD L85-L88) |
| The stores that follow (numeric, lexical, with-static, with-or-index) unchanged | o3e L82-L149 = src L93-L160 (diff: no hunk there) |

## 4. VisitAssignmentExpression (design 3.3)

| Requirement | src |
|---|---|
| The name once, beside L192, for `=`, `&&=`, `||=`, `??=` only; L192 stays (the parenthesised clear's condition) | VA L192 (unchanged), L193-L199 |
| `=` arms: each clear condition becomes "the model answers none" | VA L228 (o3e L221), L240 (o3e L233), L289 (o3e L282) |
| `=` arms: each explicit `identifier.Name.Value` becomes the model's name | VA L250 (o3e L243), L295 (o3e L288) |
| `ShadowAssign` and `AssignIdentifier(identifier, right, op)` take the name in place of the suppress flag | VA L208, L214 (calls); L405 (ShadowAssign); L234 (call), L574 (AssignIdentifier, a 4th parameter; its one caller) |
| `AssignIdentifier`'s `=` arm tests "a name is passed" and names with it | VA L586-L588 (o3e L551-L553) |
| Logical arms, static slot: a new arm beside the parenthesised one, in its form (`Prepare...ForDestructuring(Visit(right), name, true)`, then `ThroughSpeculativeSlot` or `BinaryOperation.Assign`), before the numeric arms | VA L321-L335 (the parenthesised arm VA L301-L319 unchanged; numeric arm VA L339) |
| Logical arms, no static slot: `AssignIdentifier`'s compound arm wraps both `Visit(right)` when a name is passed | VA L592-L597 (one local function), used at VA L610 and L619 (o3e L568, L577) |
| `ShadowAssign`'s `=` arm: the clear with `identifier` where none is passed (equal); explicit naming where one is | VA L421-L422 (clear, o3e L396-L397), L423-L426 (named) |
| `ShadowAssign`'s logical arm wraps `Visit(right)` where a name is passed; no clear added | VA L455-L466 (o3e L432); doc VA L402-L404 |

## 5. VisitObjectLiteral (design 3.4)

| Requirement | src |
|---|---|
| (a) `ApplyFieldFunctionName` tests the model's answer; its computed branch is the key answer; the literal branch keeps `GetPropertyFunctionName`'s string | VO L61 (o3e L58), L64-L65 (o3e L61: `property.Computed` -> the key answer), L67-L71 unchanged |
| (b) `SpillComputedPropertyKey`: for a data entry the model's key answer; method, constructor, getter, setter keep the shape test | VO L89-L92 (o3e L83) |
| (c) the four arms split: a data entry names where the model passes a name, with today's key; method and constructor keep the shape test | VO L237-L238 (o3e L227-L228), L286-L287 (o3e L274-L275), L385-L386 (o3e L371-L372), L435-L436 (o3e L419-L420) |
| Non-computed `__proto__` data entry: never reaches a naming arm (fast path only without one; slow path `continue`s first) | o3e L169, L411-L417 unchanged (src L177, L425-L431) |

## 6. CreateClass, the sites left, the compiler's own NamedEvaluation after 3f (design 3.5-3.7)

- CC unchanged (not in `paths.txt`): `className` (CC L696), the hint read at entry (CC L251-L252), static field naming
  through VO's `ApplyFieldFunctionName` (CC L574), method and accessor naming (CC L606-L679). 3f changes only its two
  inputs: the hint's producer (VD L68-L69) and the field gate (VO L61-L65); instance fields reach the gate from CF L955.
- Sites left (design 3.6): `CreateAssignment` and `PrepareDestructuringInitializer` (VA o3e L676-L776, L1216-L1227 =
  src L718-L818, L1258-L1269: no hunk), CF L401, JV's setters, MO L124-L133 and L238-L245, FL L742, L904 and its
  temporaries: none is changed.
- Design 3.7: the shape test `IsAnonymousFunctionDefinition` is reduced to the parenthesised-target flag (VA L192, read at
  VA L307), the method and constructor arms (VO L238, L287, L386, L436), the method/accessor spill (VO L91) and the
  destructuring family (VA L1268); the clears are kept, each gated by the model's "none" (VD L89, VA L228, L240, L289,
  L421; the parenthesised logical clear VA L307-L319 unchanged): none added, none removed; `anonymousClassNameHint` kept
  (VD L69); `InferenceName` and MO's shape test kept.

## 7. Every answer 3f changes: design 3.9 under 148a ("List all")

148a: 3f names at every site design 3.9 lists (L1-L7 toward the specification, A1 away); the message names each.

| Line | Form | The src that names it | Message |
|---|---|---|---|
| L1 | indirect-eval code's top-level `var` declarators (V039, V042) | VD L91-L92 (the root variable's store, VD L132-L160, infers no name) | "a top-level var declarator ... in indirect-eval code (the V039 and V042 probes)" |
| L2 | `||=`, `&&=`, `??=` to such a root `var` (V041) | VA L321-L335 (static slot) | "a logical assignment to such a var (the V041 probe)" |
| L3 | a direct eval's code in a sloppy function, a `var` new to the function on the root-variable route, and logical assignments to it | VD L91-L92; VA L321-L335 | "the same declarators and logical assignments in a direct eval's code inside a function" |
| L4 | a function's non-captured `var` or parameter held as a plain `JSValue` local; declarators and logical assignments | VD L91-L92; VA L321-L335 (the `=` arm already named, VA L295) | "a function's plain local var or parameter" |
| L5 | a `var` inside `with` stored to the object; `||=`, `&&=`, `??=` to a with object's or the global object's property | VD L91-L92 (with-or-index arm); VA L592-L597, L610, L619 | "a var inside with stored to the object, and a logical assignment to a with object's or the global object's property" |
| L6 | the for-loop pass's temporaries: a `const` head's declarator; a class in a `let` head's test or update | VD L64, L68-L69, L91-L92 (the model's name, not the temporary's); VA L250, L295, L588 | "a const for-loop head's binding, and a class assigned in a let head's test or update" |
| L7 | the eval shadow's and the arguments route's writes where the forwarded target is not a `JSVariable` | VA L423-L426, L460-L465 | "an eval shadow's write, and a write to arguments through its holder's binding" |
| A1 | an anonymous class whose static `name` field holds `""` at such a site; an object-valued static `name` field's `toString` once more | the same wrappers (JV's `HasPlaceholderName`, read only, decides) | "One away from it: ..." |

Gated moves stay V039, V041, V042 only (design 9; no src line adds a gated reach beyond 3.9's).

## 8. Not taken, kept out

| Not taken (design) | Evidence it is out |
|---|---|
| naming at node creation (`VisitFunctionExpression`, CreateClass) for every site (3.2) | FC's `VisitFunctionExpression` (o3e L1214-L1216; design L1217) has no hunk; CC not declared |
| reading the model inside `CreateAssignment` / `PrepareDestructuringInitializer` (3.3 (i)) | no hunk in VA src L718-L818, L1258-L1269 |
| a clear in ShadowAssign's logical arm for a parenthesised target (3.3 (ii)) | VA L455-L466 adds a wrapper only where a name is passed; no clear call added (grep of the diff's added `Constant("")` lines: 0) |
| naming only at V041's arm (3.3 (iii), Q-155-116 option 2) | 148a took option 1; all arms of section 4 |
| the model's `KeyName` for literal keys (3.4, R-3f-3) | VO L67-L71 keep `GetPropertyFunctionName`; the literal arms keep `key` |
| CreateClass reading the model for its own class (3.5) | CC not declared |
| the start offset, a walk callback, folding into `MapScopeDeclarations` (3.1; decision 6) | MF L451-L466 a separate pass keyed by the end; `MapScopeDeclarations` (src L573-L628) has no hunk |
| removing the shape test entirely (3.7) | section 6 |
| a split into "the map" and "the sites" (3.0) | one candidate over 5 files |
| passing the AST identifier's name where it differs from the model's (3.9 L6) | VD L68-L69, L91-L92 and VA L250, L295 pass the model's name |
| wrapping only where the store is not a `JSVariable` (R-3f-7) | the wrappers of section 4 do not test the store |
| clear wherever the model answers none (decision 3) | section 6: no clear added |
| Module.cs reading the model (decision 7) | MO not declared |

## 9. 149a: NE1's commit-6 half, left as at o3e

- K7 destructuring defaults (R-3f-1): `CreateAssignment`, `PrepareDestructuringInitializer` and its callers, CF L401
  unchanged (section 8); `[(a) = function () {}] = []` keeps o3e's `"a"`.
- The class name before static elements at every site but a declarator, the e-class-neg default-export row included
  (R-3f-2): CC and MO unchanged; the hint is still set at a declarator only (VD L68-L69).
- Literal-key strings (R-3f-3): VO L67-L71, the literal arms' `key`.
- The re-plan's CreateClass site is met through its inputs (149a): section 6, first item.

## 10. Comment rule and hygiene

New and reworded comments cite row NE1, commit 3f and answers 131a, 132a and 148a only: no residual label, step
label, `b1/` path or `<file>.cs:<line>` (greps-v13.sh L18/L20's forms restated over the 226 added lines:
`comment-rule-o3f.md`). Comment lines at most 120 columns (asserted by the script). The class-node locals in MF are
written with C#'s verbatim-identifier prefix in code (no comment line), as at o3e L197.

## 11. Observations for the pre-build review (no design change)

- O-1: the size is +226/-39 against design 3.0's estimate of about +120/-30; the excess is mostly doc comments of the
  class map and the accessors (an estimate, not a requirement).
- O-2: `ApplyFieldFunctionName`'s computed branch now tests the model's key answer in place of `property.Computed`
  (design 3.4 (a) "its computed branch is the key answer"): equal wherever a name is passed (a computed key's
  anonymous definition answers by key; a literal key by name).
- O-3: the new static-slot logical arm (VA L321-L335) uses `BinaryOperation.Assign` as the parenthesised arm does; the
  arm it precedes at o3e (L320-L323) reaches the same call through `Assign(...)`, whose logical-operator path is
  `BinaryOperation.Assign(exp, Visit(right), op)` (o3e L657-L674), so only the wrapper differs.
