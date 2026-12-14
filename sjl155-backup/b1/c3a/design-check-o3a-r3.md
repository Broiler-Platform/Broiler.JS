# Design check of o3a's second remade source (src-r3; RB-6b, after c3a-dev1, before the third mk-tree)

Written 2026-12-14 by RB-6b's implementer, after src-r3's final bytes (src-sums-o3a-r3.txt, sha256 954e927d96fd8828934312b7976771c6ba8a3616491a0abb46e67941e3cd4f8f) and
before mk-tree; the diagnosis and the prediction it rests on are in b1/notes/RB-6b-actions.log (lines 22 and 23), written
before this source. src-r3 is src-r2 with exactly one change, in Scope/FastFunctionScope.cs (a declared path):
GetWithFallbackVariables (src-r3 L710-742) leaves out an eval shadow named arguments (L723-726 the comment, L732 the test),
as GetVisibleVariables already leaves out every eval shadow (L670-708, unchanged).

| Design item | Code |
|---|---|
| design-3a 3.5 item 1: the holder's binding "is kept out of the compile-time overlay (IsEvalShadow, GetVisibleVariables), as eval shadows are", and eval code run from the body finds it through TryResolveDirectEvalBinding | src-r3 FastFunctionScope.cs L732 completes "kept out of the overlay" for the overlay's second list (the shadowed subset the direct-eval and with overlays are built with, VisitCallExpression.cs CaptureDirectEvalShadowedBindings and CaptureWithFallbackShadowedBindings, unchanged), so an overlay no longer publishes the enclosing arguments onto the holder's binding through JSContext.Register |
| design-3a 3.3 (M2's arrow-boundary shadow of arguments, read under with as 3a's binding, the with lookup first) | the same line: the shadow is an eval shadow named arguments |
| Reach | only eval shadows named arguments, every one of which is 3a's (the base never shadows arguments: VisitIdentifier.cs's exclusion, kept; holder bindings are new); no general-name eval shadow, no other overlay entry changes |

Every other byte of the twelve files is src-r2's (diff -r: this hunk only). design-check-o3a.md (78d52f37) and its addendum
design-check-o3a-r2.md (52f0287d) map every other item unchanged; in FastFunctionScope.cs the CreatedArguments and
CreateCreatedArguments lines move down by five (src-r3 L1075-1109). RESULT: no file outside the twelve, no behaviour
the design does not state (the design's own statement in 3.5 item 1 completed), no test change, no change outside the
compiler folder: no stop before mk-tree.
