// FF4 x FF6: the V010 shape in a generator (the body is rewritten into a state machine).
function* g(a, b = function () { return a; }) { var a = 2; yield a + ',' + b(); }
print(g(1).next().value);
