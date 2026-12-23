var o3 = { f3: 1 };
with (o3) { var f3 = function () {}; }
print("3f-03-with-var => " + o3.f3.name + "|" + typeof f3);
/* =>
3f-03-with-var => f3|undefined
*/
