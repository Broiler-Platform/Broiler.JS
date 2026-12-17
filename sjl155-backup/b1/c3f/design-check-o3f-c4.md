# Design check of o3f's remade source c1 (commit 3f, stage RB-26)

Written 2026-12-17 at RB-26 by the addendum writer and source remaker, before any build, mk-tree or run. It maps each
requirement of `s155/rb24/design-3f.md` (`f05dd7a5`, frozen, accepted under ruling (xc)) as the owner's answers 148a
("List all (Recommended)"), 149a ("With NE1's commit 6 (Recommended)"), 151a ("Trace, then addendum (Recommended)") and
152a ("Functions only at declarators (Recommended)") fix it, and of the dated addendum
`s155/rb26/design-3f-addendum-2026-12-17.md` (written in this stage), to the line of `b1/c3f/src-c1` that carries it;
each item not taken to the evidence that it is kept out; each item 149a leaves to NE1's commit-6 half to the evidence
that it is as at o3e. It replaces `design-check-o3f.md` (`3aa78b89`, RB-25, kept unedited) for the candidate; every
row below that RB-25's check also carried was re-read against src-c1. Line numbers are src-c1's unless marked "o3e"
(the copies under `b1/c3f/read/o3e`, each `git hash-object --no-filters` equal to o3e's blob) or "src" (RB-25's).

| Input | sha256 (8) |
|---|---|
| `b1/c3f/paths.txt` (the 5 declared paths, LC_ALL=C sorted; unchanged) | efa84fd6 |
| `b1/c3f/deleted.txt` (empty; unchanged) | e3b0c442 |
| `b1/c3f/remake-c1.md` (the diagnosis and prediction, listed before src-c1 existed) | c0aa06f1 |
| `b1/c3f/src-sums-o3f-c1.txt` (the 5 src-c1 files) | 7d3f1b88 |
| `b1/c3f/src-c1-vs-o3e.diff` (diff -u per file, 536 lines, +230/-41) | bfa41263 |
| `b1/c3f/src-c1-vs-src.diff` (the remake alone: VD and one VA comment, 36 lines) | 8491d780 |
| `rb26/work/make_src_c1.py` (2 edits, each asserted found once) | c16dfb4d |
| `b1/c3f/line-ends-o3f-c1.txt` (BOM and CRLF kept per file, RESULT OK) | 4a1810c3 |
| `b1/c3f/message-3f-c1.txt` (design 11 under 148a and the addendum, trailers by cat) | 2014fff8 |

src-c1's sums: VisitAssignmentExpression `20d3f298` (src `54ca3911`), VisitObjectLiteral `e5b5ea39` (= src),
FastCompiler `ccc1e636` (= src), VisitVariableDeclaration `9d2318bb` (src `cd8499dc`), ModelFacts `7ecc7ee1` (= src).

Abbreviations (all under `Broiler.JS/Broiler.JavaScript.Compiler/`): MF `Syntax/FastCompiler.ModelFacts.cs`, FC
`FastCompiler.cs`, VD `Statements/FastCompiler.VisitVariableDeclaration.cs`, VA
`Expressions/FastCompiler.VisitAssignmentExpression.cs`, VO `Expressions/FastCompiler.VisitObjectLiteral.cs`; read
only: CC `Declarations/FastCompiler.CreateClass.cs`, CF `Declarations/FastCompiler.CreateFunction.cs`, MO
`Statements/FastCompiler.Module.cs`, FL `ForLoopPreparation.cs`, JV `Broiler.JS/Broiler.JavaScript.Runtime/JSVariable.cs`.

## 1. The declared list (design 3.0; 149a; the brief)

Exactly the 5 files of design 3.0's table, all inside the compiler folder: MF, FC, VD, VA, VO; no 6th path (the
remake's two edits are in VD and VA). `deleted.txt` empty; no docs hop. CC, CF, MO, FL, JV, the bridge, the AST, the
Frontend (74a), the runtime (83a), tests and projects are unchanged; none is in `paths.txt`.

## 2. The model's answers in the compiler (design 3.0 rows 1-2, 3.1): unchanged from src (MF and FC byte-equal)

| Requirement | src-c1 |
|---|---|
| `FunctionParameterFacts` gains `NamedEvaluationName` and `NamedEvaluationByKey` | MF L250, L307-L313 |
| `MapFunctionFacts` copies the two answers in its one pass | MF L407-L415; remarks L364-L365 |
| `MapClassNamedEvaluations(model)`: one pass over `model.Scopes`, keyed by the class's end; a second class at one end throws | MF L451-L466 (throw L461-L462); `NamedEvaluationAnswer` MF L431 |
| `NamedEvaluationNameOf(AstExpression)` | MF L797-L802 |
| `IsNamedEvaluation(AstExpression, out bool byKey)` | MF L809-L827 |
| The class map keyed by the `End` token's end; a missing class throws | MF L829-L838 |
| FC: the field and its one call | FC L107-L111, L240-L242 |
| No `inferredFunctionName` | `grep -c` of `inferredFunctionName` over the added lines of `src-c1-vs-o3e.diff`: 0 |
| Step c: no per-site scan or walk | the scope pass MF L454 once per compile (FC L242); one lookup per site; the remake adds one type test per named declarator |

## 3. VisitVariableDeclaration (design 3.2 as 152a and the addendum restate it)

| Requirement | src-c1 |
|---|---|
| `NamedEvaluationNameOf(d.Init)` once, before the hint | VD L60-L64 |
| (a) the hint is the model's name where `d.Init` is an `AstClassExpression` and the name is not null | VD L68-L69 (o3e L63-L64), unchanged from src |
| (b) the clear where the model answers none, as at o3e | VD L91-L92 (o3e L80-L81) |
| (b) else, **where the initializer is not a class expression** (152a; addendum C), the model's name passed explicitly through `PrepareAnonymousFunctionNameForField` | VD L93-L94 (comment VD L85-L90). `d.Init` is read as the hint reads it: the bridge keeps a parenthesised initializer's inner node |
| A class at a declarator keeps o3e's path: named by the hint at creation, no wrapper, no clear where the model names it | VD L68-L69 and L93 (`else if (d.Init is not AstClassExpression)`); o3e's own test at L80-L81 also left an anonymous class unwrapped |
| The stores that follow unchanged | o3e L82-L149 = src-c1 L95-L162 (no hunk there) |

## 4. VisitAssignmentExpression (design 3.3): unchanged from src but for one comment sentence

| Requirement | src-c1 |
|---|---|
| The name once beside L192, for `=`, `&&=`, `||=`, `??=`; L192 stays | VA L192, L193-L199 |
| `=` arms: clear conditions and explicit names from the model | VA L228, L240, L289; L250, L295 |
| `ShadowAssign`, `AssignIdentifier` take the name | VA L208, L214, L405; L234, L574 |
| `AssignIdentifier`'s `=` arm | VA L586-L588 |
| Logical arms, static slot (the V041 arm; L2, L3, L4, L8) | VA L321-L335 |
| Logical arms, no static slot (L5) | VA L592-L597, used at L610, L619 |
| `ShadowAssign`'s `=` and logical arms (L7) | VA L421-L426, L455-L466 |
| SI-4(1) comment nit (comment only, no behaviour) | VA L248-L249 now read "For a writable binding named after the source binding this equals the setter's own inference." |

## 5. VisitObjectLiteral (design 3.4): byte-equal to src

VO L61, L64-L65, L67-L71 (`ApplyFieldFunctionName`), L89-L92 (the spill), L237-L238, L286-L287, L385-L386,
L435-L436 (the four arms), o3e L169 and L411-L417 unchanged (src-c1 L177, L425-L431).

## 6. CreateClass, the sites left, the compiler's own NamedEvaluation (design 3.5-3.7)

- CC unchanged: `className` (CC L696), the hint read at entry (CC L251-L252), static fields through VO (CC L574),
  methods and accessors (CC L606-L679). 3f changes its two inputs only: the hint's producer (VD L68-L69) and the field
  gate (VO L61-L65).
- Sites left (design 3.6): `CreateAssignment`, `PrepareDestructuringInitializer` (src-c1 VA L718-L818, L1258-L1269: no
  hunk), CF L401, JV, MO, FL: none changed.
- Design 3.7: the clears are kept, each gated by the model's "none" (VD L91, VA L228, L240, L289, L421; the
  parenthesised logical clear VA L307-L319): none added, none removed. The explicit wrapper is added where 152a keeps
  it (functions and arrows at declarators; every `=` and logical arm).

## 7. Every answer 3f changes: design 3.9 under 148a, with the addendum's L8 and restated L3, L4 and A1 (151a, 152a)

| Line | Form | The src-c1 that names it | Message (`message-3f-c4.txt`, 973117f8; a row reading "as RB-25" keeps the -c1 wording, carried unchanged) |
|---|---|---|---|
| L1 | indirect-eval code's top-level `var` declarators (V039, V042) | VD L93-L94 | "a top-level var declarator ... in indirect-eval code (the V039 and V042 probes)" |
| L2 | logical assignments to such a root `var` (V041) | VA L321-L335 | "a logical assignment to such a var (the V041 probe)" |
| **L8** (addendum B) | a direct eval's code at a Script's top level: a `var` new to the Script, and logical assignments to it, where the calling Script holds a binding the eval captures | VD L93-L94; VA L321-L335 | "the same declarators and logical assignments in a direct eval's code at a script's top level, for a var new to the script, where the script declares a binding of its own" |
| L3 (restated) | a direct eval's code inside a sloppy function, a `var` new to the function on the root-variable route, and logical assignments to it | VD L93-L94; VA L321-L335 | "the same in a direct eval's code inside a function, for a var new to the function" |
| L4 (restated; addendum c5 I.5) | a function's non-captured, var-scoped binding held as a plain `JSValue` local (a `var`, a parameter, a function declaration's binding; o3e VisitBlock L181, L237-L238), and a class static block's plain `var`; declarators and logical assignments (a function declaration's binding: a logical assignment only) | VD L93-L94; VA L321-L335 | "a function's plain local var, parameter or function declaration's binding, or a class static block's plain var, by a declarator or a logical assignment" (`message-3f-c4.txt`) |
| L5 | a `var` inside `with` stored to the object; logical assignments to a with object's or the global object's property | VD L93-L94; VA L592-L597, L610, L619 | as RB-25 |
| L6 (addendum c4 H.4 (2), c5 I.5) | a `const` for-loop head's declarator; a function, arrow or class assigned or logically assigned to a head name in a `const` head's test or update; a class so assigned in a `let` head's update where the update holds no function or arrow expression (o3e FL L943, L1023, L1050; a `let` head's test keeps the source binding, FL L1002-L1019) | VD L64, L68-L69 (the class's hint), L93-L94 (a function's wrapper); VA L250, L295, L588 (the `=` arms), L321-L335 (S2, the logical arms) | "a const for-loop head's binding, a function, arrow or class assigned or logically assigned to it in the head's test or update, and a class so assigned in a let head's update, which took a temporary's name or none" (`message-3f-c4.txt`) |
| L7 | the eval shadow's and arguments route's writes where the forwarded target is not a `JSVariable` | VA L423-L426, L460-L465 | as RB-25 |
| **L9** (addendum c4 B.2, 154a) | a logical assignment, or an L7 `=` write, of an anonymous function, arrow or class to a read-only binding (a sloppy named function expression's own name, a `const`, a class's inner name; a module's import bindings, c4 H.4 (1)): o3e's setter names nothing there (JV L217-L229), 3f names the value before the write | VA L321-L335 (S2), L421-L426 (S3), L455-L466 (S4), L592-L597 used at L610 and L619 (S5) | "and a logical assignment, or such a write, to a read-only binding (a function expression's own name, a const, a class's inner name or an import), which named nothing before" (`message-3f-c3.txt`) |
| **A1** (restated under 153a and 154a, addendum c4 C.3; c5 I.1-I.4) | at the logical arms (L2-L5, L7, L8, L9) and at L7's `=` write (L9's included): an anonymous class whose own `name` data property (a static `name` element's value, or one a static block defines) has the runtime string `""` or `"native"` (a string; a Symbol with no, an empty or a `"native"` description; an object whose runtime string is one of them) is renamed where the store does not itself name it, a read-only binding included; an object held there is converted to a string at least once there (o3e: none), which runs user code by the object's `ToString` (an ordinary object's or a function's `toString`, an array's elements, an error's `name` and `message`), so a throwing conversion throws and a cyclic one recurses without bound there; at a writable `JSVariable` the carve-out holds (the setter's own test) and the count is o3e's plus one only where 3f's test answers false, equal where it matches or throws; the runtime's re-entry flag gives the forms with no user call (c5 I.4); a declarator adds no call | VA L321-L335 (the static-slot logical arm: L2, L3, L4, L6, L8, L9), L592-L597 used at L610 and L619 (AssignIdentifier's logical arm: L5, L9), L455-L466 (ShadowAssign's logical arm: L7, L9), L421-L426 (ShadowAssign's `=` write: L7, L9); JV's `HasPlaceholderName` (L24-L45, read only: L29-L31 a data property only, L33 the runtime string, L36-L37 `"native"`, L43-L44 `""` while pending), JSSymbol.ToString (L91) and the runtime's `ToString` overrides (JSObject.DynamicDispatch L32-L51, JSArray L100-L112, JSError L96) decide; **not** VD (L93: no wrapper for a class) | "One away from it, at a logical assignment and at an eval shadow's or an arguments write by plain assignment, not at a declarator: an anonymous class whose own name property, set by a static element or a static block, has the string empty or "native" ..." (`message-3f-c4.txt`) |

Gated moves stay V039, V041, V042 only (addendum E).

## 8. Not taken, kept out

As `design-check-o3f.md` section 8 (each row re-read against src-c1: no hunk at FC's `VisitFunctionExpression`, CC
undeclared, no hunk in VA L718-L818 or L1258-L1269, no clear added in ShadowAssign's logical arm, 148a's option 1 taken,
VO's literal strings kept, MF's separate end-keyed pass, MO undeclared), and, new at c1: **152a's options 2 and 3 not
taken**: no widened A1 at declarators (VD L93 skips a class), and `Runtime/JSVariable.cs` not declared (the runtime's
placeholder test is unchanged; no 6th path).

## 9. 149a: NE1's commit-6 half, left as at o3e

K7's destructuring defaults (R-3f-1): `CreateAssignment`, `PrepareDestructuringInitializer`, CF L401 unchanged. The
class name before static elements at other sites, the e-class-neg default-export row included (R-3f-2): CC and MO
unchanged; the hint only at a declarator (VD L68-L69). Literal-key strings (R-3f-3): VO L67-L71. The re-plan's
CreateClass site met through its inputs (section 6).

## 10. Comment rule and hygiene

`comment-rule-o3f-c1.md`: over the 230 added lines and the 1086 comment lines of the 5 src-c1 files, `.cs:N` 0, labels
0, model tokens 0; the remake's comments cite row NE1, commit 3f and answers 131a, 148a and 152a; new comment lines at
most 120 columns (asserted).

## 11. Observations for the review (no design change)

- O-1 (RB-25's, restated): size +230/-41 against design 3.0's estimate of about +120/-30.
- O-2, O-3: as RB-25's (VO's computed branch tests the key answer; the static-slot logical arm's call equals the
  parenthesised arm's form).
- O-4 (rewritten at -c4 under 155a, "List reach-0, no stop (Recommended)", addendum c5 I.1-I.4; the -c3 text under 154a
  stays in `design-check-o3f-c3.md`): at the logical arms (VA L321-L335, L455-L466, and AssignIdentifier's `NamedRight`
  L592-L597 at L610 and L619) and at ShadowAssign's `=` write (VA L421-L426), the wrapper's `HasPlaceholderName` call
  (JV L24-L45, read only) reads a class's own `name` data property, whether a static element or a static block made it,
  and takes its runtime string through the value's `ToString` (L33: a Symbol's description or `""`, JSSymbol L91; an
  ordinary object's or a function's user `toString`; an array's elements and an error's `name` and `message` through
  their overrides; c5 I.2). Where the store names nothing at o3e (an eval code's root variable, a plain local or
  parameter, a with object's or the global object's property, an eval shadow's or arguments write whose forwarded target
  is not a `JSVariable`, and a read-only binding: a sloppy named function expression's own name, a `const`, a class's
  inner name, an import; JV L217-L229), o3e converts nothing and 3f at least once, so a throwing conversion throws there
  (before a read-only write's TypeError) and a cyclic array or two `toString` methods returning each other's object
  recurse without bound there; the re-entry flag (JSObject.DynamicDispatch L37-L46) makes every later test of a
  self-returning or once-thrown object call nothing (c5 I.4). At a writable `JSVariable` o3e's setter tests the same
  way: the count is o3e's plus one only where 3f's test answers false, and nothing moves where it matches or throws (c5
  I.1). A class whose own `name` has the string `""` while pending (L43-L44) or `"native"` (L36-L37) is renamed at the
  same sites where the store does not itself name it. At a read-only binding a function, arrow or class whose own `name`
  is the creation default now takes the name (L9, toward). 153a, 154a and 155a list these under A1 and L9 (and c5
  I.2-I.4) with no code change; a declarator adds no call (VD L93, 152a). Reach 0 (addendum c5 I.6: LOGOP and ARGSW over
  every gated population and the step-c sources, no class on a right side and no read-only target; STATICNAME 0 and
  SHADOW_ASG 0, c4 C.3.2). This -c4 file differs from `design-check-o3f-c3.md` (37a5149b, not edited) only in section
  7's header, its L4, L6 and A1 rows and this O-4; -c3 differed from `design-check-o3f-c2.md` in section 7's L9 and A1
  rows and O-4. The candidate's message is `message-3f-c4.txt`.
