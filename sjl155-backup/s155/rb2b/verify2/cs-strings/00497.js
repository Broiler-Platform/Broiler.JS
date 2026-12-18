 {
  sv(arguments.toString(), '[object Arguments]', 'before');
  {
    sv(arguments(), undefined, 'call-before-decl');
    function arguments() {}
    sv(arguments(), undefined, 'call-after-decl');
  }
  sv(typeof arguments, 'function', 'after');
}());
__ok;