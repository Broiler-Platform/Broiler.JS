// [S] K1 'an arrow's parameter' binds the name: no alias
var a = (g) => { { function g() {} } return typeof g; };
var b = (g = 1) => { { function g() {} } return typeof g; };
print("o15 " + a(1) + " " + b());
