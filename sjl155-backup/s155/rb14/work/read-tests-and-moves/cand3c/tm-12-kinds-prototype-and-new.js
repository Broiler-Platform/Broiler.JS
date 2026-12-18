// FF6: which kinds have a prototype property and are constructors.
function isCtor(f) { try { Reflect.construct(String, [], f); return true; } catch (e) { return false; } }
var fs = [function () {}, async function () {}, function* () {}, async function* () {}, () => {}, async () => {}, { m() {} }.m, class {}];
print(fs.map((f) => (Object.prototype.hasOwnProperty.call(f, 'prototype') ? 'p' : '-') + (isCtor(f) ? 'c' : '-')).join());
