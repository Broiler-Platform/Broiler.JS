{ function arguments() { return "fa"; } }
var r = (() => typeof arguments)();
print("3e-20-script-block-function-arguments => " + typeof arguments + "|" + r + "|" + arguments());
/* =>
3e-20-script-block-function-arguments => function|function|fa
*/
