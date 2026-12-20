using System.Collections.Generic;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Engine;

/// <summary>
/// Variables that lie between the <c>with</c> objects a function closes over and are found by name
/// (<see cref="JSContext.CaptureWithAndEvalScopes"/>): the variable environment of a function that holds a sloppy direct eval,
/// or variables around a direct eval call (<see cref="JSContext.PushEvalCodeScopes"/>).
/// </summary>
/// <param name="OuterWithObjects">How many of the captured <c>with</c> objects are outside the environment.</param>
/// <param name="Code">
/// The source the function is written in, or null for variables around a direct eval call, which no eval introduced: only the
/// eval code and the functions it creates look those up by name.
/// </param>
/// <param name="FunctionStart">Where the function begins in that source.</param>
/// <param name="Bindings">
/// The table of the variables the function's evals introduced. It is the frame's own, not a copy, so a variable introduced or
/// deleted after the capture is seen, also once the frame is gone.
/// </param>
internal readonly record struct CapturedEvalEnvironment(int OuterWithObjects, string Code, int FunctionStart, Dictionary<uint, JSVariable> Bindings);
