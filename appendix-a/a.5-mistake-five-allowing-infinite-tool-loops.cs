// Building AI Agents Using C#
// Appendix A: Ten Mistakes That Make AI Agents Fail in Production
// Section A.5 — Mistake Five: Allowing Infinite Tool Loops
// Reference: Appendix A, §A.5
// ----------------------------------------------------------------------

// Never let the agent loop run unbounded.
const int MaxSteps = 8;
for (var step = 0; step < MaxSteps; step++)
{
    var result = await agent.StepAsync(state);
    if (result.IsComplete) return result.Answer;
    if (result.RepeatsPreviousAction)               // stuck detector
        return Fallback("Agent made no progress; escalating.");
}
return Fallback("Step limit reached without completion.");
