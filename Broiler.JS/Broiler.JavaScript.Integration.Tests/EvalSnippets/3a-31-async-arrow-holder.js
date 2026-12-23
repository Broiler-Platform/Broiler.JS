var h = async () => { { function arguments() {} } return eval("typeof arguments"); };
h().then((v) => print("3a-31-async-arrow-holder => " + v + "|" + typeof arguments));
/* =>
3a-31-async-arrow-holder => function|undefined
*/
