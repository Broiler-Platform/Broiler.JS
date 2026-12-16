// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF3 (MentionsArguments). A write-only arguments and a copy-out-only arguments over parameters that may now be scalar.
function w(a) { arguments = 5; return a + ":" + typeof globalThis.arguments; }
function x(a) { { function arguments() {} } return a + typeof a; }
print("3e-18-write-only-and-copy-out-arguments => " + w(1) + "|" + x(1));
