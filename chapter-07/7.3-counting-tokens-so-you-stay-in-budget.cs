// Building AI Agents Using C#
// Chapter 7: Memory, State, and Conversation History
// Section 7.3 — Counting Tokens So You Stay in Budget
// Reference: Chapter 7, §7.3
// ----------------------------------------------------------------------

// Rough estimate; replace with a real tokenizer (e.g. Tiktoken) in production.
private static int EstimateTokens(IEnumerable<ChatMessage> messages)
{
    int chars = messages.Sum(m => m.Content[0].Text.Length);
    return chars / 4;  // ~4 characters per token
}

// Usage in the agent loop:
if (EstimateTokens(_history) > _tokenBudget)
    await SummarizeOldTurnsAsync(keepRecent: 8);
