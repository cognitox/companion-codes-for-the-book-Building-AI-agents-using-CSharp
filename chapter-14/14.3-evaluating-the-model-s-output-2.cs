// Building AI Agents Using C#
// Chapter 14: Testing, Debugging, and Evaluating AI Agents
// Section 14.3 — Evaluating the Model's Output
// Reference: Chapter 14, §14.3
// ----------------------------------------------------------------------

async Task<int> JudgeAsync(string question, string answer)
{
    var messages = new List<ChatMessage>
    {
        new SystemChatMessage(
            "Score the assistant's answer from 1-5 for accuracy and " +
            "helpfulness. Reply with ONLY the integer."),
        new UserChatMessage($"Q: {question}\nA: {answer}")
    };
    var text = (await client.CompleteChatAsync(messages)).Content[0].Text.Trim();
    return int.TryParse(text, out int score) ? score : 0;
}
