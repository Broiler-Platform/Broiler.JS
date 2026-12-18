// FF4 x FF6: the V010 shape in an async function and an async arrow.
async function f(a, b = () => a) { var a = 2; return a + ',' + b(); }
var h = async (a, b = () => a) => { var a = 3; return a + ',' + b(); };
f(1).then(function (v) { return h(1).then(function (w) { print(v + '|' + w); }); });
