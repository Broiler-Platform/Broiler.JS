// reviewer oracle only: a direct eval in an instance-field arrow of a constructor-less class is strict eval code (its var stays inside)
class C { f = () => { eval("var rv03 = 1"); return typeof rv03; }; }
print("rv-03-instance-field-arrow-eval => " + new C().f() + ":" + typeof rv03);
