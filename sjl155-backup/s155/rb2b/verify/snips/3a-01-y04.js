// SJL-15.5 B-1 redo, commit 3a snippet 3a-01-y04 [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// y04-eval-read-nested-gated.js's program text as transcript L1024 quotes it (byte-equality with the lost file cannot
// be proven), run as a Script; then print. CONDITIONAL on Q-155-57+ (RB-2b, provisional number) #2.
function f() { return (() => { var h = () => { var g = () => eval("typeof arguments"); var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); } f();
print("3a-01-y04 => " + f());
