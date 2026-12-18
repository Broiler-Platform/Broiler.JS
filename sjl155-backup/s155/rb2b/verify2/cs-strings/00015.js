try {
  async function * f(p = eval("var arguments")) {}
  f();
  'no error';
} catch (e) {
  e.name;
}