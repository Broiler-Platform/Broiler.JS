{ { function f() { return 1; } } let f; }
eval('{ function f() { return 2; } }');
print("3b-17-bridge-only-alias-global-eval => " + (typeof f + ':' + f()));
/* =>
3b-17-bridge-only-alias-global-eval => function:2
*/
