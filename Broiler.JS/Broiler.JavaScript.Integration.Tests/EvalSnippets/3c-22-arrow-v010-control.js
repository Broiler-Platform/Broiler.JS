var h = (a, b = () => a) => { var a = 2; return a + "," + b(); };
print("3c-22-arrow-v010-control => " + h(1));
/* =>
3c-22-arrow-v010-control => 2,1
*/
