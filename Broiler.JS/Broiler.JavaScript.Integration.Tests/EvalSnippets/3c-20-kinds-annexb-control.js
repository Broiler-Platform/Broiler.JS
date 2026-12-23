function f() { { function p() {} function* g() {} async function h() {} async function* ag() {} } return [typeof p, typeof g, typeof h, typeof ag].join(); }
print("3c-20-kinds-annexb-control => " + f());
/* =>
3c-20-kinds-annexb-control => function,undefined,undefined,undefined
*/
