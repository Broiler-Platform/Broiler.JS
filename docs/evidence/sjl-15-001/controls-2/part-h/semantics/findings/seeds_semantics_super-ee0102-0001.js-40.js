function* g(a = { m() { return super.constructor === Object; } }.m()) { yield a; } g().next().va
ue