function A(){ var g = () => { var arguments = 1; { function arguments(){} } return typeof arguments; }; return g(); }
function B(a = 1){ var arguments; { function arguments(){} } return typeof arguments; }
function C(){ var g = () => { var b = typeof arguments; { function arguments(){} } return b + "|" + typeof arguments; function arguments(){ } }; return g(); }
print("A => " + A() + "; B => " + B() + "; C => " + C());
