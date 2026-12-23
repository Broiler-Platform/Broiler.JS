var r15a, r15b, r15c;
for (const f15 = function () {}; ;) { r15a = f15.name; break; }
for (const C15 = class { static n = this.name }; ;) { r15b = C15.name + '/' + C15.n; break; }
for (let D15, i15 = 0; i15 < 2; D15 = class {}, i15++) { if (i15 === 1) r15c = D15.name; }
print("3f-14-for-head-temps => " + r15a + "|" + r15b + "|" + r15c);
/* =>
3f-14-for-head-temps => f15|C15/C15|D15
*/
