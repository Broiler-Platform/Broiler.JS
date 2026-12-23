var outer = "o";
class S { static { var outer = "i"; var td16 = 1; } }
print("3d-16-static-block-var => " + outer + "," + ("td16" in globalThis) + "," + typeof td16);
/* =>
3d-16-static-block-var => o,false,undefined
*/
