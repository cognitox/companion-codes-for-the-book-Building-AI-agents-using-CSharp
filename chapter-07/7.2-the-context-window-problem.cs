// Building AI Agents Using C#
// Chapter 7: Memory, State, and Conversation History
// Section 7.2 — The Context Window Problem
// Reference: Chapter 7, §7.2
// ----------------------------------------------------------------------

private void TrimToWindow(int maxMessages)
{
    // Always keep index 0 (the system prompt).
    int excess = _history.Count - maxMessages;
    if (excess > 0)
    {
        // Remove oldest non-system messages.
        _history.RemoveRange(1, excess);
    }
}
