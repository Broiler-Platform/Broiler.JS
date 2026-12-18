// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): CI-11: delete arguments in a holder arrow at a Script's top level
var r = (() => { eval(""); return delete arguments; })();
var s = (() => { eval("var arguments = 1"); return delete arguments; })();
print("c3e-10-delete-arguments-holder => " + r + ":" + s);
