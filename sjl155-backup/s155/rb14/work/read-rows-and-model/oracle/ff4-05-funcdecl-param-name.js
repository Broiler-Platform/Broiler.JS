function f(a, b = () => a) { function a() {} return typeof a + ',' + typeof b(); }
print(f(1));
