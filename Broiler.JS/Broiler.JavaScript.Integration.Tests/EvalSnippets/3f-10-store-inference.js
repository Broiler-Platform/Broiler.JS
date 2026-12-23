var r11; try { throw function () {}; } catch (e) { r11 = e.name; }
var arr11 = [function () {}]; var a11; a11 ??= arr11[0];
var v11; for (v11 of [function () {}]);
print("3f-10-store-inference => " + r11 + "|" + a11.name + "|" + v11.name);
/* =>
3f-10-store-inference => ||
*/
