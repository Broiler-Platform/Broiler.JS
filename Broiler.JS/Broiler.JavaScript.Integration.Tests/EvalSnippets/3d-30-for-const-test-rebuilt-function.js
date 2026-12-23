var seen = [];
for (const i = 0; (function () { seen.push(typeof t); var t = 1; { let u = 2; seen.push(u); } return i < 0; })(); ) {}
print("3d-30-for-const-test-rebuilt-function => " + seen.join(",") + "," + typeof t);
/* =>
3d-30-for-const-test-rebuilt-function => undefined,2,undefined
*/
