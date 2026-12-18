// [S] var arguments initialised from the arguments object (simple and separate)
function s(a) { var arguments; return typeof arguments + ":" + arguments.length; }
function p(a = 1) { var arguments; return typeof arguments + ":" + arguments.length; }
function q(a) { var arguments = 5; return arguments; }
print("o18 " + s(1, 2) + " " + p(1, 2) + " " + q());
