// Building AI Agents Using C#
// Chapter 9: Planning, Reasoning, and Multi-Step Workflows
// Section 9.6 — Reflection: Letting the Agent Check Its Own Work
// Reference: Chapter 9, §9.6
// ----------------------------------------------------------------------

async Task<string> ReflectAndReviseAsync(string goal, string draft, string evidence)
{
    var messages = new List<ChatMessage>
    {
        new SystemChatMessage(
            "Critique the draft against the goal and evidence. If it is " +
            "accurate and complete, return it unchanged. Otherwise return " +
            "an improved version. Return only the final text."),
        new UserChatMessage(
            $"GOAL: {goal}\n\nEVIDENCE: {evidence}\n\nDRAFT: {draft}")
    };
    return (await _client.CompleteChatAsync(messages)).Content[0].Text;
}
