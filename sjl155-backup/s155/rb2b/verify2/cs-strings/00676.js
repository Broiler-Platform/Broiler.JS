eval = function(n){ return n * 10; };
function f(){ var x = eval(5); return x + 1; }
'' + f();