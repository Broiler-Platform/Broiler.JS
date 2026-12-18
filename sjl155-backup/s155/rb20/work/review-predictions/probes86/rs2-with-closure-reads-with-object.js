__reached = true; function m(x) { with ({ x: 9000 }) return function (y) { return x + y; }; } m(3)(10)
