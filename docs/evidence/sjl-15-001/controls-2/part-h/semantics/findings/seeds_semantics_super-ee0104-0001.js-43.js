function* 
g(a = class extends Object { constructor() { super(); this.v = 6; } }) { yield new a().v; } g().next().value