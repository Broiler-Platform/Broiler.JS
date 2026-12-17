# c3g-diag-1 reading (RB-30, commit 3g, answer 158a; design-3g 7.3)

- candidate: o3g 0d4460883911a0fed2708ecb2187071aa5168d23 (diag-1/archive.txt)
- trx: diag-1/trx/Broiler.JavaScript.Compiler.Tests.trx sha256 57509f711174af043c5d24b17c58c8dfafcd639acc3e575fc18a0e0dd9d57eb5; 52 results, counters total 52
- expected: b1/c3f-g/c/rows.tsv sha256 94df923a6f4b35795aa5f7bd189b8d4fa2a994143291a8f79e45e7c47a5ecd8b, its 52 keys in the three classes (DeferralPopulationTests 18, CaptureLayoutTests 11, FreeNameScanTests 23)
- read as check-step-v13.py reads a step-c trx: key 'c|<project>|<testName>', outcomes as a sorted list

| # | class | test (testName after the class) | c3f-g step c | c3g-diag-1 | duration | equal |
|---|---|---|---|---|---|---|
| 1 | DeferralPopulationTests | ABindingWithNoCellOfItsOwnIsBoundAndNotCellBacked | ['Passed'] | ['Passed'] | 00:00:00.0210000 | yes |
| 2 | DeferralPopulationTests | ADirectEvalMakesTheSiteUndeferrableRatherThanCapturing | ['Passed'] | ['Passed'] | 00:00:00.0310000 | yes |
| 3 | DeferralPopulationTests | ADynamicBodyPoisonsTheFunctionsAboveItAndNotThoseBesideIt | ['Passed'] | ['Passed'] | 00:00:00.0590000 | yes |
| 4 | DeferralPopulationTests | AFunctionReadingAnEnclosingLocalCaptures | ['Passed'] | ['Passed'] | 00:00:00.0160000 | yes |
| 5 | DeferralPopulationTests | AFunctionReferencingOnlyGlobalsIsCaptureFree | ['Passed'] | ['Passed'] | 00:00:00.0190000 | yes |
| 6 | DeferralPopulationTests | AFunctionReferencingOnlyItsOwnBindingsIsCaptureFree | ['Passed'] | ['Passed'] | 00:00:00.0190000 | yes |
| 7 | DeferralPopulationTests | ANamedFunctionExpressionDoesNotCaptureItsOwnName | ['Passed'] | ['Passed'] | 00:00:00.0170000 | yes |
| 8 | DeferralPopulationTests | AParameterSharingTheOuterSpellingCapturesNothing | ['Passed'] | ['Passed'] | 00:00:00.0180000 | yes |
| 9 | DeferralPopulationTests | AProgramTopLevelVarIsCellBackedDESPITEBeingAGlobalProperty | ['Passed'] | ['Passed'] | 00:00:00.0140000 | yes |
| 10 | DeferralPopulationTests | ATopLevelLexicalBindingIsCountedAsBoundButNotFunctionOwned | ['Passed'] | ['Passed'] | 00:00:00.0110000 | yes |
| 11 | DeferralPopulationTests | AWithStatementMakesTheSiteUndeferrable | ['Passed'] | ['Passed'] | 00:00:00.0210000 | yes |
| 12 | DeferralPopulationTests | AnInnerDeclarationSharingTheOuterSpellingCapturesNothing | ['Passed'] | ['Passed'] | 00:00:00.0210000 | yes |
| 13 | DeferralPopulationTests | AnOrdinaryEnclosingLocalIsBothBoundAndCellBacked | ['Passed'] | ['Passed'] | 00:00:00.0160000 | yes |
| 14 | DeferralPopulationTests | CaptureIsTransitiveThroughAnInterveningFunction | ['Passed'] | ['Passed'] | 00:00:00.0200000 | yes |
| 15 | DeferralPopulationTests | CountingChangesNoAnswer | ['Passed'] | ['Passed'] | 00:00:00.3310000 | yes |
| 16 | DeferralPopulationTests | EveryFunctionSiteIsClassifiedExactlyOnce | ['Passed'] | ['Passed'] | 00:00:00.0509999 | yes |
| 17 | DeferralPopulationTests | TheSameBodyTextIsCaptureFreeOrNotDependingOnTheENCLOSINGScope | ['Passed'] | ['Passed'] | 00:00:00.0230000 | yes |
| 18 | DeferralPopulationTests | TheSwitchIsOffByDefault | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 19 | CaptureLayoutTests | ACaptureInsideACatchAndAWithFreeBodyIsPredicted | ['Passed'] | ['Passed'] | 00:00:00.0280000 | yes |
| 20 | CaptureLayoutTests | ACaptureThreeLevelsDownIsPredictedAtEveryLevel | ['Passed'] | ['Passed'] | 00:00:00.0200000 | yes |
| 21 | CaptureLayoutTests | ANamedFunctionEXPRESSIONSelfNameIsHandedInAndIsPredicted | ['Passed'] | ['Passed'] | 00:00:00.0360000 | yes |
| 22 | CaptureLayoutTests | APerIterationLoopCellIsPredicted | ['Passed'] | ['Passed'] | 00:00:00.0560000 | yes |
| 23 | CaptureLayoutTests | ASelfReferentialFUNCTIONDECLARATIONCapturesItsOwnName | ['Passed'] | ['Passed'] | 00:00:00.0190000 | yes |
| 24 | CaptureLayoutTests | AShadowedNameIsNotPredictedAndIsNotCaptured | ['Passed'] | ['Passed'] | 00:00:00.0240000 | yes |
| 25 | CaptureLayoutTests | ASimpleCaptureIsPredictedExactly | ['Passed'] | ['Passed'] | 00:00:00.0180000 | yes |
| 26 | CaptureLayoutTests | AWriteThroughACaptureIsPredicted | ['Passed'] | ['Passed'] | 00:00:00.0190000 | yes |
| 27 | CaptureLayoutTests | SyntheticBindingsAreExcludedRatherThanCountedAsMisses | ['Passed'] | ['Passed'] | 00:00:00.0370000 | yes |
| 28 | CaptureLayoutTests | TheCheckerIsShownToCatchAMissBeforeItsZeroIsTrusted | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 29 | CaptureLayoutTests | TheSwitchIsOffByDefault | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 30 | FreeNameScanTests | ACatchParameterBindsOnlyInsideItsHandler | ['Passed'] | ['Passed'] | 00:00:00.0020000 | yes |
| 31 | FreeNameScanTests | ADirectEvalOrWithMakesTheBodyUndeferrable | ['Passed'] | ['Passed'] | 00:00:00.0100000 | yes |
| 32 | FreeNameScanTests | AHoistedDeclarationBindsAReferenceThatPrecedesIt | ['Passed'] | ['Passed'] | 00:00:00.0020000 | yes |
| 33 | FreeNameScanTests | ALoopVariableAndItsBodyResolveTogether | ['Passed'] | ['Passed'] | 00:00:00.0050000 | yes |
| 34 | FreeNameScanTests | ANamedFunctionExpressionBindsItsOwnName | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 35 | FreeNameScanTests | AParameterBindsAndAnUndeclaredNameDoesNot | ['Passed'] | ['Passed'] | 00:00:00.0930000 | yes |
| 36 | FreeNameScanTests | APropertyNameIsNotAReference | ['Passed'] | ['Passed'] | 00:00:00.0110000 | yes |
| 37 | FreeNameScanTests | AVarIsFunctionScopedAndALetIsBlockScoped | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 38 | FreeNameScanTests | ArgumentsIsBoundByAFunctionAndNotByAnArrow | ['Passed'] | ['Passed'] | 00:00:00.0030000 | yes |
| 39 | FreeNameScanTests | CaptureIsTransitiveThroughANestedFunction | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 40 | FreeNameScanTests | DestructuringBindsItsTargetsAndReadsItsDefaults | ['Passed'] | ['Passed'] | 00:00:00.0070000 | yes |
| 41 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var f = function () { return function () { return "···) | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 42 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var f = function () { return function (outer) { re"···) | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 43 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var f = function () { return x; };") | ['Passed'] | ['Passed'] | 00:00:00.0020000 | yes |
| 44 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var f = function () { try { } catch (q) { } return"···) | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 45 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var f = function () { { var x = 1; } return x; };") | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 46 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var f = function (a) { return function () { return"···) | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 47 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var f = function (a) { return function (b) { retur"···) | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 48 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var f = function (o) { return { a: 1, b: o.c }; };") | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 49 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var f = function (x) { return x; };") | ['Passed'] | ['Passed'] | 00:00:00.0080000 | yes |
| 50 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var f = function ({ a, b = fallback }) { return a "···) | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 51 | FreeNameScanTests | TheOnePassFormAgreesWithAnIndependentOracle(source: "var o = function () { f(); function f() { return z"···) | ['Passed'] | ['Passed'] | 00:00:00.0010000 | yes |
| 52 | FreeNameScanTests | TheOnePassFormGivesEachNestedFunctionItsOwnSet | ['Passed'] | ['Passed'] | 00:00:00.0070000 | yes |

- missing rows: 0
- extra rows: 0
- rows with another outcome list: 0

RESULT: AS PREDICTED. 52 of 52 rows present, 0 extra, every one ['Passed'], equal to the 52 rows of b1/c3f-g/c/rows.tsv (18 + 11 + 23). No design revision under 158a.
