var h = new Function('a', 'undefined', 'return a + ":" + typeof undefined;');
print("3b-09-function-ctor-params-static => " + (h(1, 2)));
/* =>
3b-09-function-ctor-params-static => 1:number
*/
