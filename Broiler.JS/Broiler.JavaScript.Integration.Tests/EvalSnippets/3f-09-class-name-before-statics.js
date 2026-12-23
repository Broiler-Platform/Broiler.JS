var C10; C10 = class { static n = this.name };
var o10 = { k: class { static n = this.name }, ['k' + 1]: class { static n = this.name } };
var D10 = class { static n = this.name };
print("3f-09-class-name-before-statics => " + C10.n + "|" + o10.k.n + "|" + o10.k1.n + "|" + D10.n);
/* =>
3f-09-class-name-before-statics => C10|k|k1|D10
*/
