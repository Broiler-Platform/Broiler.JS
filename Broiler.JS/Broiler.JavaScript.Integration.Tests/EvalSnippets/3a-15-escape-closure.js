function f() { var mk = () => { { function arguments() {} } return () => eval("typeof arguments"); }; var k = mk(); return k(); }
print("3a-15-escape-closure => " + f());
/* =>
3a-15-escape-closure => function
*/
