// FF6: the function kind each form takes, read through its prototype's constructor name.
var P = (f) => Object.getPrototypeOf(f).constructor.name;
class K { static async am() {} static *gm() {} static async *agm() {} #p() {} static get g() { return 1; } static t() { return 1; } }
var o = { async m() {}, *g() {}, async *ag() {}, get x() { return 1; } };
print([P(function () {}), P(async function () {}), P(function* () {}), P(async function* () {}), P(async () => {}), P(() => {}),
  P(K.am), P(K.gm), P(K.agm), P(K.t), P(Object.getOwnPropertyDescriptor(K, 'g').get), P(o.m), P(o.g), P(o.ag), P(Object.getOwnPropertyDescriptor(o, 'x').get)].join());
