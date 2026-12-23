class C { static f = function () { return this === undefined; }; }
var g = C.f;
print("3c-05-static-field-function => " + g());
/* =>
3c-05-static-field-function => true
*/
