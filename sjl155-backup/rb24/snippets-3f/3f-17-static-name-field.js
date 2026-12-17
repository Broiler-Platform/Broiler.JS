// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. An anonymous class whose static name field is '' or an object: the explicit name's HasPlaceholderName test (design-3f R-3f-7; the one listed move away).
var r18 = (0, eval)("var a18; a18 ??= class { static name = '' }; var b18 = class { static name = '' }; JSON.stringify([a18.name, b18.name])");
var n18 = 0;
var C18 = class { static name = { toString() { n18++; return 'x'; } } };
print("3f-17-static-name-field => " + r18 + "|" + n18 + "|" + typeof C18.name);
