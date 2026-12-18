function o1(){ return (() => { var r = typeof arguments; var arguments; { function arguments(){} } return r + "|" + typeof arguments; })(); }
print("A " + o1(1));
function o2(){ return (() => { var r = typeof arguments; { function arguments(){} } return r + "|" + typeof arguments; function arguments(){ return 1; } })(); }
print("B " + o2(1));
function o3(a = 0){ var r = typeof arguments; var arguments; { function arguments(){} } return r + "|" + typeof arguments; }
print("C " + o3(1));
