function f([a], b) { var a; var c = () => a; a = 3; return c() + ',' + a; }
function r(...a) { var a; return a.length; }
print(f([5]) + ';' + r(1, 2));
