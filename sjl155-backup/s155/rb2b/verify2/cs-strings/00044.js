var shadowRealm = new ShadowRealm();
globalThis.r1 = shadowRealm.evaluate("try { 'compiled:' + (0, eval)('6 * 7'); } catch (e) { e.name + ':' + e.message; }");
globalThis.r2 = shadowRealm.evaluate("try { 'compiled:' + Function('return 6 * 7')(); } catch (e) { e.name + ':' + e.message; }");
globalThis.r3 = shadowRealm.evaluate("try { 'compiled:' + new ShadowRealm().evaluate('6 * 7'); } catch (e) { e.name + ':' + e.message; }");
globalThis.r4 = shadowRealm.evaluate("new ShadowRealm().evaluate(\"(0, eval)('6 * 9')\")");