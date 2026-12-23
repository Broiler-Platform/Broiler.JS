var r = (0, eval)("var b1 = 0; b1 ||= function () {}; var c1 = 1; c1 &&= () => 1; var d1; d1 ??= class {}; [b1.name, c1.name, d1.name].join()");
print("3f-02-indirect-logical => " + r);
/* =>
3f-02-indirect-logical => b1,c1,d1
*/
