var k9 = 'q', n9 = 'name';
var C9 = class { static [k9]() {} };
var D9; D9 = class { static [k9]() {} };
var E9 = class { static [n9]() {} };
print("3f-08-k7-jsc238 => " + C9.name + "|" + D9.name + "|" + typeof E9.name);
/* =>
3f-08-k7-jsc238 => C9|D9|function
*/
