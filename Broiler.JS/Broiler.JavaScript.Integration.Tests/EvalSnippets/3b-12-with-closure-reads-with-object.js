function m(x) { with ({ x: 9000 }) return function (y) { return x + y; }; }
print("3b-12-with-closure-reads-with-object => " + (m(3)(10)));
/* =>
3b-12-with-closure-reads-with-object => 9010
*/
