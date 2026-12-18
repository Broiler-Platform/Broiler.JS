function p() { return (() => { var r = typeof arguments; { function arguments() {} } return r + ":" + typeof arguments; })(); } console.log("p", p());
function q() { return (() => { var g = () => eval("typeof arguments"); var r = g(); { function arguments() {} } return r + ":" + g(); })(); } console.log("q", q());
function s() { var h = () => { var g = () => eval("typeof arguments"); var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); } console.log("s", s());
