function f() { (() => { { function arguments() {} } })(); return typeof arguments; } console.log(f());
function k() { return (() => { eval("var arguments = 1"); return typeof arguments; })(); } console.log(k());
function m() { var a = () => { { function arguments() {} } return typeof arguments; }; return a() + ":" + typeof arguments; } console.log(m());
