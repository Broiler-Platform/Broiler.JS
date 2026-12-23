function f() { var x = 'a'; with ({ x: 1 }) { return typeof x + ':' + typeof eval('x'); } }
print("3b-03-with-eval-reads-with-object => " + (f()));
/* =>
3b-03-with-eval-reads-with-object => number:number
*/
