// Building AI Agents Using C#
// Chapter 7: Memory, State, and Conversation History
// Section 7.2 — The Context Window Problem
// Reference: Chapter 7, §7.2
// ----------------------------------------------------------------------

private async Task SummarizeOldTurnsAsync(int keepRecent)
{
    if (_history.Count <= keepRecent + 1) return; // +1 for system prompt

    // Messages to compress: everything except the system prompt
    // and the most recent 'keepRecent' messages.
    var toSummarize = _history
        .Skip(1)
        .Take(_history.Count - 1 - keepRecent)
        .ToList();

    var summaryPrompt = new List<ChatMessage>
    {
        new SystemChatMessage(
            "Summarize the following conversation into a short paragraph " +
            "capturing key facts, decisions, and the user's goals. " +
            "Write it as notes the assistant can rely on later."),
        new UserChatMessage(string.Join("\n",
            toSummarize.Select(m => m.Content[0].Text)))
    };

    var summary = (await _client.CompleteChatAsync(summaryPrompt))
        .Content[0].Text;

    // Rebuild history: system prompt + summary + recent messages.
    var recent = _history.Skip(_history.Count - keepRecent).ToList();
    _history.Clear();
    _history.Add(new SystemChatMessage(_options.SystemPrompt));
    _history.Add(new SystemChatMessage("Conversation so far: " + summary));
    _history.AddRange(recent);
}
