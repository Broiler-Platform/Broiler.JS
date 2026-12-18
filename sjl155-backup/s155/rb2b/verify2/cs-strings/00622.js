var log = "";
function h() {
  return eval("log += 'A'; (function(){ return log; })");
}
var f = h();
log + "|" + f();