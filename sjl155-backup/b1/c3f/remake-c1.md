# Remake c1 of o3f's source: diagnosis and prediction (written before src-c1)

Stage RB-26 (B1_STAGE=RB-26), addendum writer and source remaker, 2026-12-17. Under the owner's answer 152a
(Q-155-120, "Functions only at declarators (Recommended)") and ruling (xciii) / RB-25 fix SI-5. This text is written
and listed before `b1/c3f/src-c1` exists; `src-c1` is made from `b1/c3f/src` (sums `src-sums-o3f.txt` dbe14724, never
edited) by one script under `rb26/work`, and the checks below are redone on it. Nothing here was built or run; every
statement is code reading at o3e `9c7a5ddaacead9d2ae993404b62abda1e0d6ac7a` (git show, GIT_OPTIONAL_LOCKS=0) and of
`b1/c3f/src`.

## 1. Diagnosis

- **Where.** `src` `Statements/FastCompiler.VisitVariableDeclaration.cs` (VD): L64 reads the model's name once
  (`NamedEvaluationNameOf(d.Init)`); L68-L69 set `anonymousClassNameHint` to it where `d.Init is AstClassExpression`
  and the name is not null; L89-L92 then, for every declarator whose name is not null, wrap the value in
  `PrepareAnonymousFunctionNameForFieldMethod` (the explicit name), a class included.
- **Why it is wrong for a class.** The hint is read and cleared at CreateClass's entry and becomes the class's
  `className` (CreateClass L251-L252, L696 at o3e, unchanged), so an anonymous class at a declarator is created
  already named, before its static elements run; it is never pending afterwards. The explicit wrapper therefore can
  never rename it. It still calls `Runtime/JSVariable.cs` `HasPlaceholderName` (L24-L45 at o3e; not a declared path,
  unchanged), which reads the class's own `name` data property and calls its `ToString` at L33 **before** the cheap
  pending test at L44. Where the value is an object with a user `toString` (a static `name` field), that call runs
  user code. Where o3e's store infers nothing (a plain local, an eval code's root variable, a with object's
  property, a for-loop temporary), the call is new at 3f; a throwing `toString` then throws from a plain
  declaration (the RB-25 code-soundness lens's should-fix; Q-155-120's Seen). Where the store infers (a Script var,
  a captured `JSVariable`), the call is one more than o3e's.
- **3f-17's count**, traced: C18 is a Script `var` whose store is `JSVariableBuilder.Property` (VisitProgram L261,
  JSVariableBuilder L51), i.e. the `GlobalValue` setter: its inference (JSVariable L376-L378 -> L33) is call 1; it
  then writes `ctx[key]` (L400-L402), whose JSContext indexer setter (Engine/JSContext.cs L1431-L1442) assigns the
  registered `JSVariable`'s `Value` (L217-L222 -> L33): call 2. o3e therefore gives 2 (c3f-diag-1 observed 2). `src`
  adds the declarator wrapper's call: 3. Without it: 2.

## 2. The change (one file; the other four files byte-equal to `src`)

In `src` VD L89-L92, the `else` arm becomes `else if (d.Init is not AstClassExpression)`: the explicit wrapper is
applied only where the initializer is not a class expression. `d.Init` is read as the hint reads it (L68): the bridge
keeps the inner node of a parenthesised initializer (`WasParenthesized`), so `var C = (class {})` is a class here as
it is for the hint. The clear (`name == null`) is unchanged and applies to classes as at o3e (the model answers none
for a named class, where o3e's shape test also said "not an anonymous definition"). The hint (L64-L69) is unchanged.
The comment above L89 (src L85-L88) is reworded to say that a function or arrow is named explicitly and a class is
not, because the hint named it at creation. **Optional comment-only nit SI-4(1)**, taken in the same remake (inside a
declared path, no code change): `src` `Expressions/FastCompiler.VisitAssignmentExpression.cs` L248-L249's sentence
"For a writable binding this is equivalent to the setter's own inference (same target name)." is no longer true where
the model's name differs from the target's (a let head's temporary) and is reworded to "For a writable binding named
after the source binding this equals the setter's own inference." Nothing else changes. Line ends: both edited regions
are LF-only in `src` (VD's CRLF lines are L70-L78, VA's L266-L276 at src; neither touched), so LF is kept.

## 3. Prediction (by code reading; checked later only by c3f-compile, c3f-dev1 and c3f-diag-2)

| Form | o3e | `src` (RB-25) | `src-c1` |
|---|---|---|---|
| Q-155-120's traced input `function f(){ var C = class { static name = { toString(){ throw new Error('t') } } }; return typeof C } f()` | `"function"` (plain local, no call) | throws Error t | `"function"` (o3e's path: no call) |
| 3f-17 `["a18",""]` field 1 | `["",""]` | `["a18",""]` | `["a18",""]` (a18 by the logical arm, A1 restated; b18 by the hint) |
| 3f-17 toString count | 2 | 3 | **2** (= o3e; = predictions-3f.tsv column 6) |
| 3f-17 whole row | `["",""]\|2\|object` | `["a18",""]\|3\|object` | `["a18",""]\|2\|object` |
| an anonymous class at any declarator (hint) | named by the hint | named by the hint | named by the hint (unchanged from o3e and src) |
| 3f-14 `C15` (a `const` for-head class) | `0:2/0:2` (the temporary's name, observed) | `C15/C15` (model hint) | `C15/C15` (model hint; the wrapper was a no-op on a named class) |
| 3f-08 `C9`, `E9`; 3f-09 `D10`; 3f-02 `d1 ??= class {}` (a logical arm) | as observed | as predicted | unchanged from `src` (declarator classes: hint; d1: the logical arm keeps its wrapper) |
| functions, arrows, async functions, generators at declarators (3f-01, -03, -13 f14, -15, -16 and every L1-L8 form) | as observed | named explicitly | unchanged from `src` (the arm still applies) |
| gated populations | | | no move from `src`'s predictions: the only behaviour the remake changes is the static-name toString count at a class declarator (scan class STATICNAME 0 on every gated population, design-3f 3.9 A1 row) |

The remake adds no compile-time cost (one type test per declarator with a name), no new path, no new answer change
toward or away from the specification beyond those 151a/152a list, and it removes from 3f the one away behaviour at
declarators (a class's extra toString call). It is inside design-3f's mechanism (3.2 (b)) as 152a restates it and
inside the 5 declared paths.
