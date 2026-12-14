# Design check of o3a's source (RB-6b, before mk-tree)

Written 2026-12-14 by RB-6b's implementer, after the source's final bytes (`src-sums-o3a.txt`) and before mk-tree. It
maps each item of the design to its code, file:line in `b1/c3a/src` (paths under `Broiler.JS/Broiler.JavaScript.Compiler/`;
`RES` = `Syntax/FastCompiler.Resolutions.cs`, `WALK` = `Syntax/SharedTreeWalk.cs`). Governing texts, in order:
`rb6a/design-3a-amendment-2026-12-14-117a.md` (1226fca1), `rb6a/design-3a-amendment-2026-12-14.md` (dddcaf31),
`rb2b/design-3a.md` (1777c696). Nothing was built or run to write it.

## 1. Files (amendment 3.2: twelve declared paths; nothing else)

All twelve, and only they, are in `paths.txt`; `deleted.txt` is empty. No file outside the compiler folder, no test, no
project file. Undeclared files are only called (VisitProgram.cs `GetOrCreateDirectEvalRootVariable`, ruling (li)), not
changed. RESULT: no file outside 3.2's list.

## 2. M1: the typed walk and the maps (design-3a 3.2; amendment A-1, A-2, A-3, A-5, A-13, A-14)

| Item | Code |
|---|---|
| Typed walk, a switch over the node types reading public children, source order | WALK L63-385 |
| Exhaustiveness without a test: a static table of the kinds handled, compared with `SyntaxKind` in the static constructor; an unhandled node type throws | WALK L23-47 (table, 83 kinds), L49-57 (static ctor), L382-383 (default throws). Paper check: the table holds all 83 `SyntaxKind` members and the switch all 83 node classes of PublicAPI.txt |
| The walk inside `ParseProgram`'s parse-thread lambda, after `Build`; only compact facts leave (A-1, A-2, SP-1, SP-2) | Parse.cs L31-37 (optional `mapResolutions`, third tuple element of the `internal` nested type `ParseResolutions`), L63-66 |
| `MapResolutions` static, returns the compact facts | RES L102-113 |
| Constructor: three-name deconstruction, `mapResolutions: true` in both branches; maps kept beside L205-207, before the for-loop pass (H-1) | FastCompiler.cs L192-201 |
| Only Dynamic answers kept; two maps (references, bindings); a second entry at one offset throws | RES L117-138 (Keep), L15-16 (fields) |
| Each entry's reason derived by the model's rule (With / Function: DirectEvalInBody / Parameters: DirectEvalInParameters or body eval without parameter expressions; otherwise BlockFunction, `arguments` only); throws: not With/Function/Parameters, BlockFunction for another name, innermost derived reason differs from `Resolution.Reason` | RES L144-171 (EntryReason), L126-127 (innermost check) |
| Binding function's own entry ("the function whose Parameters scope binds the name", from `Resolution.Fallback`'s scope node); `HasSloppyDirectEvalEntry`; `FirstLowered` | RES L130-132, L30-68 |
| Key: the identifier's own offset, checked against the name; a for-loop temporary (a ':' in its name) misses (H-1); another name throws; references then bindings (H-2) | RES L261-285 |
| Holder facts: four more get-only fields of the one FF2 class, copied once in `MapFunctionFacts` (EnvironmentOf, holder set) (A-3, SP-3) | ModelFacts.cs L237-264, L300-322 |
| A-14: per block function `arguments` its alias kind (`BlockFunctionAlias`, `Arguments`, `VarOrFunction`, `None`; `NotApplicable` otherwise) and holder offset (-1 unless BlockFunctionAlias with a function's or arrow's variable scope), two more FF2 fields; an `internal` enum | RES L179-224 (MapArgumentsAlias), L229-240 (59b's walk), ModelFacts.cs L266-285 (enum) |
| Clause 2 (holder): BlockFunctionAlias, 59b's variable scope a function's or arrow's (Kind neither Script nor EvalCode) | RES L190-201 |
| Clause 1 inside clause 2 (cross-check, throws) | RES L244-255, called L110-111 |
| H-4 retention: no Resolution, Scope, Declaration or SyntaxNode kept | RES L23-96 (only ints, strings, enums, bools) |
| A-5 retention comments reworded (comment only) | FastCompiler.cs L85-98, L172-175; ModelFacts.cs L28-31 |
| Strict code first (A-4, SP-4): the facts are read only for sloppy functions; rule (b) tests `!IsStrictMode` first | CreateFunction.cs L347; VisitCallExpression.cs L160-164 |

## 3. M2: eval-shadow decision from the model (design-3a 3.3; amendment A-6; second amendment 4.3)

| Item | Code |
|---|---|
| Boundary from the model (`DirectEvalInParameters || DirectEvalInBody`), sloppy only | CreateFunction.cs L337-352 |
| `TryResolveEvalShadow` takes the `AstIdentifier`, gated by the reference's answer (`HasSloppyDirectEvalEntry`); callers pass their identifier | VisitIdentifier.cs L29-44, L456; VisitAssignmentExpression.cs L206, L729; VisitCallExpression.cs L467 |
| Consistency check: crossed boundaries against the SloppyDirectEval entries, less the binding function's own, by function offset, before the chain is built; throws | VisitIdentifier.cs L109; RES L292-317 |
| The `arguments` route after the comment at L338-339 (A-6), before `TryGetBlockScopedArguments` and the direct-eval check; first 3a entry decides; BlockFunction -> the holder's binding; SloppyDirectEval -> the eval shadow at the boundary, chained by the model's entries; under `with` the with lookup first with the binding as fallback (`WithObjectLookupOr`) | VisitIdentifier.cs L354-366, L481-495; RES L322-347, L380-436 |
| `TryGetArgumentsEvalShadow` = the walk and chain for `arguments` without the with guard | RES L380-436 (`ArgumentsChain`, with `facts`) |
| The binding function's own entries keep the base lowering (MS-4) | RES L64-68 (`FirstLowered`), L296-301; VisitIdentifier.cs L54-73 (base walk unchanged) |
| No shadow for an undeclared name | VisitIdentifier.cs L105-107 (base, unchanged); RES L424-425 |
| Program scope (second amendment 4.3, SP-28): case (iii) a program-level or eval-level declared `arguments` is the outer by L79-81's rule; cases (i)/(ii) none, never the Script root's materialised object; nothing of 3a calls `MaterializeArgumentsBinding` where the root scope has no function | RES L388-421 (L396-399 case (ii) refusal; L402-405 L79-81's rule; L415-418 materialise only where `Function != null`) |
| Eval code: case (ii) cannot arise; any eval-level binding met, in the eval program's scope or on the root, is case (iii) | RES L399 (`!isDirectEvalCompilation`) |
| Eval-level source-order dependence (4.3 bullet; ruling (li)): settled from M1's model facts by making the root binding ahead through `GetOrCreateDirectEvalRootVariable` (VisitProgram.cs not changed) | RES L203-205 (fact); FastCompiler.cs L301-306 |
| Lexical program declarations (review point 3): a `let`/`const`/`class` `arguments` in the program scope is met by the walk and forwarded by GetValue/SetValue (`IsLexical`), case (iii) | RES L402-405 |
| The assignment paths route an `arguments` target the same way | VisitAssignmentExpression.cs L194-201 (simple and compound), L716-727 (destructuring) |

## 4. M3: rule (b) (design-3a 3.4; amendment A-8)

| Item | Code |
|---|---|
| An arrow's sloppy direct eval (parameters or body) declares into the arrow's own frame by the arrow's own facts, not `parameterInitializerDepth`; strict first; `disallowArgumentsDeclaration` unchanged; reason restated (A-8) | VisitCallExpression.cs L154-164 |

## 5. M4: the block-function `arguments` binding (design-3a 3.5; amendment A-9, A-10, A-14; second amendment 4.3, 6.3)

| Item | Code |
|---|---|
| Holder handed from CreateFunction to the body block, after the parameter list is compiled, before the body | CreateFunction.cs L20-23, L407-410, L428 |
| The holder's binding in the body's scope, never the root's `arguments` slot, an eval-shadow-like binding flagged `IsEvalShadow` (kept out of the overlay); an existing own eval shadow of `arguments` returned instead of a second | VisitBlock.cs L36-41; FastFunctionScope.cs L1070-1104 (`CreatedArguments`, `CreateCreatedArguments`) |
| Registered on the holder's frame after the parameter initialisers (the eval shadows' registration precedes them) | VisitBlock.cs L217-221 (first statement of the body block, after `bodyInits` and the eval shadows at CreateFunction L427-432) |
| VisitBlock makes no hoisted var `arguments` for the holder | VisitBlock.cs L51-52, L69-70 |
| Its outer: the model's next entry outward: an arrow boundary's eval shadow (made by M2's chain step), another holder's binding, the enclosing non-arrow function's materialised binding; for a non-arrow holder its own parameters' binding; program scope / eval top level per 4.3 | RES L380-436, L446-452 |
| SP-32: a holder arrow with `DirectEvalInParameters` makes or reuses its parameter-level eval shadow of `arguments` (registered with the eval shadows before the parameter initialisers), its outer by item 2's rule; then the binding, after them | RES L449 (chain starts at the arrow itself, which it crosses as a boundary), L430-434 (shadow made in `cs.EvalShadows`) |
| One binding per holder that is its own eval boundary (the chain starts outside such an arrow) | RES L449 |
| The declaration's evaluation sets the binding (`Value = fobj`), tested before the non-simple arrow's skip; the copy-out takes the declaration from all four callers (A-14) | FastCompiler.cs L776-801 (L794-798 set; L355-375 `CreatedArgumentsOf` in RES with the offset check, throws on mismatch); callers FastCompiler.cs L658, L735, L767; VisitSwitchStatement.cs L423 |
| 53b's alias test: `None` for a plain declaration skips (in place of `ParameterNamesContain`); `Arguments`, `VarOrFunction`, `None` for a generator/async declaration (V-1) and `BlockFunctionAlias` with holder -1 (V-2) keep the base's whole path; `ParameterNamesContain` kept (read on the generator/async path) | FastCompiler.cs L789-801, L803-833 (base path unchanged, L827); ModelFacts.cs L331 |
| References read the holder's binding (BlockFunction route), `typeof` keeps GetValue, a throwing read GetValueChecked, assignments write `SetValue` (forwarding) | VisitIdentifier.cs L362-366; VisitAssignmentExpression.cs L197-201, L719-727 |
| SP-34: the K1 binding half (VisitRuntimeFunctionDeclaration) not changed | FastCompiler.cs L695-707 unchanged |
| A-14 / (xlix) V-3: the switch path makes no hoisted var of its own; VisitSwitchStatement.cs changes one argument only | VisitSwitchStatement.cs L423 |

## 6. M5: the frame-held tail call (design-3a 3.6)

| Item | Code |
|---|---|
| Sloppy, `DirectEvalOrWithWithin`, and (i) a holder or (ii) an arrow with a body eval; not generator/async | RES L458-463 |
| A catch that rethrows on the frame-pop try (`Catch(p, Throw(p, typeof(JSValue)))`), `p` declared with the body's locals | CreateFunction.cs L474-475, L496-513 |

## 7. Carried items (amendment 3.1, 10.5-10.7)

| Item | Code |
|---|---|
| S-3 (a): `ParserOptions`, its presets, their comment, `var parserOptions` deleted | FastCompiler.cs (R1 L114-129, L149 removed) |
| S-3 (b): `CompileEvalRequestFor` deleted | Parse.cs (R1 L73-87 removed) |
| SI-3 (a): 114a's comment reworded in note 2 section 4's words | FastCompiler.cs L159-166 |
| Not taken by 3a (no code): S-3 (c), `CaptureDirectEvalPrivateNames`, S-4 inside and outside the folder (120a), SI-3 (b), FF1's reference, the jump fallbacks, Execute's binding parameters, 114a-M4 and SI-4 (118a) | none (files untouched or lines unchanged) |

## 8. Readings made filling the design's [sketch] code (no stop; each inside the declared paths and the stated behaviour)

1. **The `arguments` exclusion.** design-3a 3.3's sketch lifts `TryResolveEvalShadow`'s `arguments` exclusion for arrows
   because the `arguments` branch routes them; here the route is its own method (`TryGetArgumentsRoute` with
   `ArgumentsChain`, "`TryResolveEvalShadow`'s walk and chain for `arguments` without its with guard") and
   `TryResolveEvalShadow` keeps the base exclusion, so the general walk never builds an `arguments` chain the route
   declined (a non-arrow function's own `arguments` keeps the base's exclusion, as 3.3 says).
2. **The consistency check's two halves.** A crossed boundary not among the entries always throws; a named boundary not
   crossed throws only where the walk ended at the binding itself, not at a shadow or a holder's binding made earlier
   (which already carries the outer boundaries).
3. **Writes under `with`.** The assignment route is not taken where the innermost entry is `With` (3.1's [open] "whether
   it needs more than the reference's answer"): the base's with-aware write stays there. No snippet or probe writes
   `arguments` under `with`. Drafted below as a session point.
4. **A non-arrow holder** gets no parameter-level eval shadow of `arguments`: its `Parameters` scope binds `arguments`
   (EnvironmentFacts.Arguments), so the model gives no `Parameters` SloppyDirectEval entry after its BlockFunction entry,
   and 3.5 item 2's end names "its own parameters' materialised binding"; a shadow there would replace that binding in
   the function's root scope.
5. **Alias facts are recorded for every block function named `arguments`**; strict ones are `None` and are never read
   (the copy-out returns first under strict mode).
6. **The holder's binding is made in the body block** through a field handed from CreateFunction (as
   `pendingAnnexBFunctionNames` is) and registered as that block's first statement, so that it is constructed (the block's
   inits) before it is registered.

## 9. Session points drafted (recommendation first, alternative not taken)

- SP-B1 (reading 3): keep the base's write path under `with` for an `arguments` target. Alternative not taken: a
  with-object-first write with 3a's binding as fallback (more code on a path no input reaches).
- SP-B2 (eval-level order, ruling (li)): make eval code's own top-level Annex B `arguments` var on the root before the code
  compiles, when M1's facts say the model makes that alias. Alternative not taken: leave the lazy creation (the outcome
  would depend on compile order, against 4.3's bullet).

RESULT: no file outside the twelve, no behaviour the design does not state (the readings above fill [sketch] or [open]
items), no test change: no stop before mk-tree.
