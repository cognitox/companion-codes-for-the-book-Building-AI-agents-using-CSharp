// Building AI Agents Using C#
// Appendix A: Ten Mistakes That Make AI Agents Fail in Production
// Section A.4 — Mistake Four: Uncontrolled Cost Explosions
// Reference: Appendix A, §A.4
// ----------------------------------------------------------------------

// Enforce a per-request budget and record spend for monitoring.
var options = new ChatOptions { MaxOutputTokens = 800 };
budget.EnsureUnderLimit(currentRequest);      // throws if over cap

var response = await client.GetResponseAsync(messages, options);

costTracker.Record(
    userId: currentUser,
    inputTokens: response.Usage.InputTokenCount,
    outputTokens: response.Usage.OutputTokenCount);
