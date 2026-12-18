// reviewer oracle only: an arrow in an instance field of a constructor-less class: a store to an undeclared name throws
class C { f = () => { try { undeclaredRv02 = 1; return "sloppy"; } catch (e) { return e.name; } }; }
print("rv-02-instance-field-arrow-store => " + new C().f() + ":" + typeof undeclaredRv02);
