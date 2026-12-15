// SJL-15.5 B-1 redo, commit 3c snippet 3c-20-kinds-annexb-control [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// control: Annex B copies out a plain block function only, not a generator or async one (the replaced Generator/Async reads)
function f() { { function p() {} function* g() {} async function h() {} async function* ag() {} } return [typeof p, typeof g, typeof h, typeof ag].join(); }
print("3c-20-kinds-annexb-control => " + f());
