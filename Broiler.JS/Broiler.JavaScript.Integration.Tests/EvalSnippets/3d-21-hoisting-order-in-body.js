function f() { var r = [typeof a, typeof b]; function a() {} { r.push(typeof c); function c() {} } var b = 1; return r.join(""); }
print("3d-21-hoisting-order-in-body => " + f());
/* =>
3d-21-hoisting-order-in-body => functionundefinedfunction
*/
