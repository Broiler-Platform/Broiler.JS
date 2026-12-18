// [S] static block: model gives it an Arguments binding; eval("arguments")
var r; try { class C { static { r = eval("typeof arguments"); } } } catch (e) { r = e.constructor.name; }
print("o12 " + r);
