# Design check of commit 3b's candidate source (b1/c3b/src), before mk-tree

Written 2026-12-15T04:43:20Z (date -u read at the start) by the RB-9 implementer, after the source's final bytes. Source: b1/c3b/src,
src-sums-o3b.txt 9a7197693e7b2df772e6fc214dd42cd888cf370be7c9f1091154ae165a9fb817 (6 entries, sha256sum -c OK), paths.txt (the six declared paths), deleted.txt (empty), message
message-3b.txt 7e558367d2221a3b1d2534f21665c9f8c8794d4cee655260d8f485861bbeb6b3. Code lines below are src's (S/ = Broiler.JS/Broiler.JavaScript.Compiler/ in src); R2 lines are
52425115's. The design: rb2c/design-3b.md b78c9cae; amendment 65d67383; correction-1 0b6ca328; correction-2 c3ce5699;
correction-3 3480d9ca; correction-4 62aa75db (each later text governs over the earlier ones where they differ). Nothing
here was built or run; the reachability of 2.2's members is a code reading, confirmed only by c3b-compile-1.

## 1. Declared paths (design-3b 3.0; amendment 4.3)

Six, all under Broiler.JS/Broiler.JavaScript.Compiler/: DirectEvalSupport.cs, Expressions/FastCompiler.VisitCallExpression.cs,
Expressions/FastCompiler.VisitIdentifier.cs, FastCompiler.cs, Syntax/FastCompiler.ModelFacts.cs,
Syntax/FastCompiler.Resolutions.cs. No caller of TryGetStaticIdentifierVariable changes (signature unchanged);
Parse.cs, SharedTreeWalk.cs, FastFunctionScope.cs and every file outside the folder are untouched.

## 2. Each design item to its code

| Design item | Code (src) | Note |
|---|---|---|
| A-1 / SP-1: the map filled in MapResolutions' reference callback, carried by ParseResolutions, copied by the constructor | S/Syntax/FastCompiler.Resolutions.cs L138-158 (reference callback L143-148, sort L157), ParseResolutions L101-121 (new members L113-120); S/FastCompiler.cs L212 | one walk; model.Resolve called once per reference (L145), shared with 3a's Keep (L146) |
| A-2 / SP-2: entry (Offset, Name, Kind, FallbackKind, HasWithEntry); no-throw binary search | Resolutions.cs L79-92 (NameReferenceKind, NameReference), L161-187 (NameReferenceFor L162, KindOf L180-187), L204-241 (NameReferenceOf L210: a miss or a name mismatch reads no answer) | 3a's two dictionaries and TryGetFacts unchanged |
| A-3 / SP-3: duplicate-offset throw over every reference | Resolutions.cs L189-202 (SortNameReferences L191, throw L198) | risk 1 |
| design-3b 3.1 dispatch, arguments at its head (A-4 / SP-4) | S/Expressions/FastCompiler.VisitIdentifier.cs L293-312 | no answer and arguments: TryGetStaticByWalk; Dynamic with a With entry: the walk; other Dynamic: FallbackKind; else Kind |
| TryGetStorageByKind (3.1; 3.5 site (a)) | VisitIdentifier.cs L314-326 (the Global test L319) | Global without storage: no binding (run-time lookup); else the walk, which never throws |
| IsHostArgumentName over the argsList field (3.1; D-08; correction-1 4.3 AP-8) | VisitIdentifier.cs L328-332; field S/FastCompiler.cs L103, set L214 | |
| GlobalAnswerHasStorage (3.5) | VisitIdentifier.cs L334-337 | sites (a) L319, (b) L80-83, (c) L404 |
| TryGetStaticByWalk = the base body unchanged | VisitIdentifier.cs L339-365 (R2 L276-301, body text equal) | |
| 3.2 the undefined fold (M6) | VisitIdentifier.cs L398-413 | Global without storage folds; Static/Dynamic/Global-with-storage not folded; Inherited and no answer keep the base's fold by binding presence (TryGetStaticByWalk, equal to the base's route for them) |
| 3.3 M5 restored, narrowed to arguments (A-6 / SP-6) | VisitIdentifier.cs L41-42 | this, super, eval, undefined no longer declined by name |
| 3.3 M1 met by absence, base walk rule kept (A-8 / SP-8) | VisitIdentifier.cs L73-74 (R2 L70-71) | no loop added |
| 3.3 M2 = 3a's CheckCrossedBoundaries (A-5 / SP-5) | VisitIdentifier.cs L121 (unchanged call), Resolutions.cs CheckCrossedBoundaries unchanged in code | no second count throw |
| 3.3 M8 with FallbackKind from 3b's map, site (b) (A-7 / SP-7) | VisitIdentifier.cs L76-83 | before `outer = v` (L85; R2 L73) |
| 3.4 item 1: a With-entry answer takes the base walk and with lookup | VisitIdentifier.cs L302-303 | arguments keeps 3a's routes (L362-366 at R2, unchanged) |
| 3.4 item 2: the eval callee with a With entry, single probe, only the argument list's this changes | S/Expressions/FastCompiler.VisitCallExpression.cs L106-149 (the walk's binding L118-121, the probe L122-143, VisitArguments(evalThis) L149), the Block L280-288 | Execute's own @this (thisArg) unchanged; a callee the walk binds keeps the base (L118-121) |
| 3.4 item 3 / A-10 / SP-9 / SP-36: the gate on offsets, the walk to the owner, binding stops, null Function no plan (SP-35) | VisitCallExpression.cs L710-763 (InheritedArgumentsPlanWithCount, L724; its members L701-709): TryGetReferenceFacts read L726 (correction-1 2.3); walk L730 (TryGetBlockScopedArguments' walk); part 1 L732-734; part 2 L736-745; no owner L748-749; strict offset test L754-760 | the plan is built only when the callee's answer has a With entry (L265) |
| M7 restored (A-17): FunctionFactsOf(owner), throwing miss | VisitCallExpression.cs L751-753 | |
| correction-1 1.2 item 1: store as the last argument | VisitCallExpression.cs L259-279 (store L266-271; Block(Store, Constant(InheritedContext)) as the call's last argument, L279) | the Call node keeps its shape; the tail-call re-emit appends true after it |
| correction-1 1.2 item 6: pass-on at eval code's own top level only where the callee answer has no With entry | VisitCallExpression.cs L272-277 | reading (r2): scope.Top.Function == null |
| correction-1 1.2 item 2: take at Execute's first statement, slot cleared, before any early return | S/DirectEvalSupport.cs L235-237, before ThrowIfNegative at L238 (R2 L129) | all three overloads reach the third |
| correction-1 1.2 item 3: second slot set just before the run, cleared in a finally | DirectEvalSupport.cs L358-369 (R2 L248) | after the compile (L356-357) |
| correction-1 1.2 item 4 / correction-2 2.3: prologue local #evalArgumentsPlan beside #evalNewTarget; take or clear | S/FastCompiler.cs L273-289 (the local L279-288); helpers DirectEvalSupport.cs L143-160 | SkipRegistration; typed local (reading r4) |
| correction-1 1.2 item 5: eval code's Inherited arguments reads the local | VisitIdentifier.cs L471-494 | reading (r1): Kind Inherited only |
| A-11 / correction-1 2.2: with objects captured at the store, HasProperty and @@unscopables at the read, GetWithObjectBindingValue, fallback ResolveIdentifierWithoutWithScopes | DirectEvalSupport.cs L92-103 (the plan class), L105-114 (the two [ThreadStatic] slots), L116-135 (store: the innermost N of CaptureWithScopes), L169-196 (ResolveInheritedArguments) | ResolveWithObject and ResolveIdentifier not used |
| correction-2 2.3 / correction-3 1-2 / correction-4 1 (SP-33, SP-34, SP-37): EvalArgumentsWriteScan | S/FastCompiler.cs L991-1185 (class L1012); run once at L219-222, after Prepare (L218), before the prologue local (L283-288) | rule (i) L1018-1026 (HoistingScope) and L1083-1084 (function statement) |
| A-13 / SP-11 / correction-1 4.3 CS-9: Script alias names in the declaration callback | Resolutions.cs L354-372 (MapScriptAnnexBAlias L360), called L153; copied S/FastCompiler.cs L213 | null var scope counted as Script |
| A-14 / 3.5: IsScriptAnnexBAliasName with the 114a wording | S/Syntax/FastCompiler.ModelFacts.cs L345-367 | list scan (SP-12) |
| SP-29 / CI-17: the SI-1 comments | Resolutions.cs L436-441 (R2 L288-292), L510-517 (R2 L364-365) | comment only |
| SP-14 / CI-24 (a): EvalOptions deleted | DirectEvalSupport.cs (R2 L606-611 removed) | git grep at R2: its definition the only occurrence (04:37:43Z) |
| SP-14 / CI-24 (b): the "same list" sentence reworded | DirectEvalSupport.cs L268-272 | CI-24's wording |
| 3.6 what 3b keeps (A-16, 123a, 124a) | no change to holders, frames, CreateFunction.cs, FastFunctionScope.cs, VisitWithStatement, the overlays | |

## 3. Confirmations the texts ask for before mk-tree

- **correction-1 4.4 / 1.2 store and take**: the store is the last argument evaluated (L279's last argument is the
  Block; the IL generator re-emits a tail call with one more argument, true, after all of them: ILCodeGenerator.VisitCall.cs
  at R2 L58-68); the take is Execute's first statement, before ThrowIfNegative and every early return (L131-142, L168-169,
  L180-181 at R2). Yes.
- **correction-1 2.2's members reachable from the compiler assembly** [code reading; the compile check confirms]:
  JSContext.CaptureWithScopes (public, R2 L1465); JSValue.HasProperty(JSValue) (public virtual, Runtime JSValue.cs L851);
  JSContext.CurrentIntrinsicConstructor (internal static, R2 L2168; Engine AssemblyInfo.cs L10 InternalsVisibleTo
  Broiler.JavaScript.Compiler, the project's assembly name being its own); JSContext.GetWithObjectBindingValue (public, R2
  L1786); JSContext.ResolveIdentifierWithoutWithScopes (public, R2 L1667); KeyString.ToJSValue (public extension,
  Runtime KeyStringCoreExtensions.cs L19); KeyStrings.Symbol (public). No member is unreachable on paper: no 83a stop.
- **correction-2 2.6**: the scan runs before the prologue local is made (L222 before L283); the prologue clears the
  second slot on both branches (TakeProgramArgumentsPlan and ClearProgramArgumentsPlan both null the slot); the scan
  skips non-arrow functions only (L1086); HoistingScope is the eval program's own (jScript's, L1018).
- **correction-4 2.3 (replacing correction-3 1.4 and 3)**:
  - the scan overrides VisitVariableDeclarator (L1089-1103: Identifier and Init), VisitCase (L1105-1118: Test and
    Statements), VisitObjectProperty (L1120-1129: Key, Value, Init) and visits AstTryStatement.CatchParam (L1131-1142);
    an arrow's Params reach the declarator hook through base.VisitFunctionExpression (AstReduce's Modified over Params
    with the virtual VisitVariableDeclarator, AstVisitor.cs L392 at R2); no override returns null (each returns its
    input or base's result);
  - the declarator hook tests NamesArguments(Identifier) (L1093), the try hook NamesArguments(CatchParam) (L1135), the
    class hook its Identifier (L1146), each setting found;
  - NamesArguments (L1036-1079) recurses over array elements, object-pattern Values, spread arguments and an Assign
    default's Left; a null Key or a Key that is no AstIdentifier is no key (L1063); it is used for targets, never
    IdentifierNameCollector;
  - for-in/of reads Init (L1172, L1180), never Target;
  - the plan builder's one walk stops on an own non-shadow arguments or a holder cell (L732-734), or an arrow whose
    body's HoistingScope holds arguments (L736-745); at its end a null Function builds no plan (L748-749).
- **correction-2 1.5 / correction-3 5 (L3A-29)**: no throw added by the scan; 3b's new throws are A-3 (Resolutions.cs L198), the
  eval/undefined reach of 3a's TryGetFacts and CheckCrossedBoundaries (M5), M7's FunctionFactsOf (VisitCallExpression.cs L753), the eval
  branch's TryGetReferenceFacts (L726, only where the callee answer has a With entry), and KindOf's unknown kind
  (Resolutions.cs L186, unreachable: the model has four kinds).

## 4. Readings that fill a [sketch] (no behaviour beyond the design's)

- (r1) The plan read applies only where 3b's map answers eval code's `arguments` Inherited; a Dynamic answer (eval
  code's own with; an arrow's own direct eval) keeps 3a's route (design-3b 3.4 item 1; correction-1 1.3).
- (r2) The pass-on is stored where scope.Top.Function is null (eval code's top level and its blocks); a direct eval in
  an arrow of eval code builds its own plan or none, by SP-35 none (correction-1 1.2 item 6 literal; correction-2 4.2's
  reading for T053185).
- (r3) The stored plan holds the with objects innermost first; with fewer objects on the chain than N, no plan; the
  @@unscopables symbol is read from the intrinsic Symbol, else the context's Symbol property (TryResolveWithObject's
  form, R2 L1556).
- (r4) #evalArgumentsPlan is a typed local (CreateVariable type: DirectEvalSupport.InheritedArgumentsPlan), not a
  JSVariable; it is not registered (SkipRegistration, and the register loop takes JSVariable locals only); arrows capture
  it through the closure boxes, which take any type (ClosureSeparator BoxHelper.For).
- (r5) The callee probe is emitted only where the walk finds no binding of eval and the callee answer has a With entry,
  and it runs before the arguments (EvaluateCall's order, the base with-callee branch's form).
- (r6) The helper names follow correction-1's hand-over (StoreInheritedArgumentsPlan, PassOnInheritedArgumentsPlan,
  TakeProgramArgumentsPlan, ClearProgramArgumentsPlan, ResolveInheritedArguments); design-3b 3.0's
  ResolveInheritedArgumentsCallee and TakeInheritedArgumentsThis are not made: their work is the emitted single probe
  (3.4 item 2's run-time form) and the take of correction-1 1.2.
- (r7) The ReadExpression of eval code's `arguments` under a plan: typeof and a throwing read both read
  ResolveInheritedArguments (its fallback is the lookup without with scopes, which finds the caller's binding).

## 5. Points for the review (not deviations)

- A generator or async body's FlattenBlocks may lift the last argument's Block (the store) out ahead of the call's other
  arguments (VisitCallExpression.cs MayHoist's remarks): a direct eval with a plan in a sloppy async function or
  generator with a with. No gated input on SP-25's list holds one [inference]; named for risk 5.
- The tail-call re-emit keeps the stored plan's order; Execute's take clears it on the JSTailCall path (L131-142 at R2).
- design-3b 9.2's Modules tests (SP-22): the development check (launch-v13.sh dev) builds Broiler.JavaScript only
  (run-step-v13.sh L244), so it cannot run Broiler.JavaScript.Modules.Tests; a session point is drafted in the report.
- correction-4's review nits 1-2 (its 2.2 arrow-var bullet and section 7's observation; citations) change no code.

## 6. Result

No design deviation found: every change lies in the six declared paths and maps to a design item above; no member of
2.2 is unreachable on paper; no owner question. mk-tree may follow.
