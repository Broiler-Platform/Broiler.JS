// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF3 (ArgumentsMapped). A sloppy function whose first arguments reference sits in a strict arrow: mapped by the owner's facts.
function p(a) { var g = () => { "use strict"; return arguments; }; var o = g(); a = 9; return String(o[0]); }
print("3e-17-mapped-first-in-strict-arrow => " + p(1));
