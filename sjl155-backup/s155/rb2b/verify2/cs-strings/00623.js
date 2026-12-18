var log = "";
function h() {
  eval(`
    log += (delete q);
    {
      function q() { log += "q"; }
      log += (delete q);
    }
  `);
  return q;
}
h()();
log;