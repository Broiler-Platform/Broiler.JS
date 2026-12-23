var h = (a, g = () => a) => { var a; var r = a; a = 2; return r + "," + a + "," + g(); };
print("3c-09-arrow-var-noinit-seeded => " + h(1));
/* =>
3c-09-arrow-var-noinit-seeded => 1,2,1
*/
