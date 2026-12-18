using System.Collections.Generic;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Engine;

/// <summary>
/// The variable environment of a function that holds a sloppy direct eval, as a function created inside it carries it beside
/// the <c>with</c> objects it closes over (<see cref="JSContext.CaptureWithAndEvalScopes"/>).
/// </summary>
/// <param name="OuterWithObjects">How many of the captured <c>with</c> objects are outside the environment.</param>
/// <param name="FunctionStart">Where the function begins in its source.</param>
/// <param name="Bindings">
/// The table of the variables the function's evals introduced. It is the frame's own, not a copy, so a variable introduced or
/// deleted after the capture is seen, also once the frame is gone.
/// </param>
internal readonly record struct CapturedEvalEnvironment(int OuterWithObjects, int FunctionStart, Dictionary<uint, JSVariable> Bindings);
