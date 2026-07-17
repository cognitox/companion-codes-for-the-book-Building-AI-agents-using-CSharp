// Building AI Agents Using C#
// Chapter 19: Building Agents with Semantic Kernel
// Section 19.6 — Memory and Filters
// Reference: Chapter 19, §19.6
// ----------------------------------------------------------------------

public class SafetyFilter : IFunctionInvocationFilter
{
    public async Task OnFunctionInvocationAsync(
        FunctionInvocationContext context, Func<FunctionInvocationContext, Task> next)
    {
        // Guardrail: inspect/validate before the function runs (Chapter 13).
        // e.g., check arguments, enforce limits, or block the call.
        await next(context);        // proceed to the actual function
        // Post-processing: validate or log the result (Chapter 14/17).
    }
}
