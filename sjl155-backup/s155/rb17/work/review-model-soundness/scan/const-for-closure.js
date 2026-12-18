// review-model-soundness draft: a const C-style head whose test holds a function that reads the head binding.
// ForLoopPreparation L933 AstIdentifierReplacer.Replace rebuilds that function's body block (AstVisitor.cs L253, L394)
// with no HoistingScope; 3d would read the model's list for it by offset.
var seen = [];
for (const i = 0; (function () { seen.push(typeof t); var t = 1; { let u = 2; seen.push(u); } return i < 0; })(); ) {}
console.log("rms-const-for-closure => " + seen.join(",") + "," + typeof t);
