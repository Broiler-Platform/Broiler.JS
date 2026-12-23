{ function f() { return 1; } }
function g() { eval('var f = 5'); f++; return f; }
function h() { eval('var f = 7'); var r = delete f; return r + ':' + typeof f; }
print("3b-10-alias-update-delete-under-function-eval => " + (g() + ':' + typeof f + ':' + h() + ':' + typeof f));
/* =>
3b-10-alias-update-delete-under-function-eval => 6:function:true:function:function
*/
