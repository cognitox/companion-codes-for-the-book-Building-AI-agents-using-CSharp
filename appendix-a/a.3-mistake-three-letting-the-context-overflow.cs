// Building AI Agents Using C#
// Appendix A: Ten Mistakes That Make AI Agents Fail in Production
// Section A.3 — Mistake Three: Letting the Context Overflow
// Reference: Appendix A, §A.3
// ----------------------------------------------------------------------

// Keep the running conversation within a token budget.
const int MaxContextTokens = 8000;
while (Estimate(messages) > MaxContextTokens && messages.Count > 2)
{
    // Preserve the system prompt at index 0; drop the oldest exchange.
    messages.RemoveAt(1);
}
// For long sessions, replace dropped turns with a running summary.
