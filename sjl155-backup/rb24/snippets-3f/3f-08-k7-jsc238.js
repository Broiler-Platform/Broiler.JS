// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. K7's first form (JSC-238): an anonymous class with a static computed member, by declarator and by assignment.
var k9 = 'q', n9 = 'name';
var C9 = class { static [k9]() {} };
var D9; D9 = class { static [k9]() {} };
var E9 = class { static [n9]() {} };
print("3f-08-k7-jsc238 => " + C9.name + "|" + D9.name + "|" + typeof E9.name);
