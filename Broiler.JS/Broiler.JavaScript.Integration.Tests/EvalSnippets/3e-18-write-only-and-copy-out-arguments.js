function w(a) { arguments = 5; return a + ":" + typeof globalThis.arguments; }
function x(a) { { function arguments() {} } return a + typeof a; }
print("3e-18-write-only-and-copy-out-arguments => " + w(1) + "|" + x(1));
/* =>
3e-18-write-only-and-copy-out-arguments => 1:undefined|1number
*/
