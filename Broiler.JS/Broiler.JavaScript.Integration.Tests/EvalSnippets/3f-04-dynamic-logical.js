var o4 = { a4: null };
with (o4) { a4 ??= function () {}; }
globalThis.u4 = null;
u4 ??= () => 1;
print("3f-04-dynamic-logical => " + o4.a4.name + "|" + u4.name);
/* =>
3f-04-dynamic-logical => a4|u4
*/
