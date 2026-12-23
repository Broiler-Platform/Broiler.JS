class C { static f = () => { try { undeclared3c06 = 1; return "sloppy"; } catch (e) { return e.name; } }; }
print("3c-06-static-field-arrow-store => " + C.f() + ":" + typeof undeclared3c06);
/* =>
3c-06-static-field-arrow-store => ReferenceError:undefined
*/
