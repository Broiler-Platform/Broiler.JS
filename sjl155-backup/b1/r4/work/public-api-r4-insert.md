## Public API changes, 2026-12-17 (commit 3e's compiler scope member, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not merged)

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `FastFunctionScope.MentionsArguments` | `Compiler` | removed | Commit 3e's row FF3: the compiler reads the semantic model's `ArgumentsNeeded` and `ArgumentsMapped` in place of its own scan of a function for `arguments`, which set this property; that test of the scan is deleted with it. Nothing outside the compiler read it. No other member changes |

## Public API changes, 2026-12-17 (commit 3d's compiler scope members, milestone SJL-15, work package SJL-15.5, on branch `sjl-15-5`, not merged)

| Member | Assembly | Disposition | What it does now |
| --- | --- | --- | --- |
| `FastFunctionScope.IsGeneratorFunction` and `FastFunctionScope.IsAsyncFunction`, and the constructor `FastFunctionScope(FastPool, AstFunctionExpression, ...)`, which gains two optional parameters `bool isGeneratorFunction = false` and `bool isAsyncFunction = false` after `previousNewTarget` | `Compiler` | added (the properties); changed (the constructor's parameters) | The compiler's own scope record of commit 3d's row SC1: a function's generator and async kinds, the semantic model's facts, which the function's creator passes and a nested block's scope copies; the scope no longer reads the syntax tree's flags. They are public as the type's other members are; nothing outside the compiler calls them or the constructor |

