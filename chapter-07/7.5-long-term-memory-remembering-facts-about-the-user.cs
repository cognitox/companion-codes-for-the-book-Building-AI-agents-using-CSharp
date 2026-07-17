// Building AI Agents Using C#
// Chapter 7: Memory, State, and Conversation History
// Section 7.5 — Long-Term Memory: Remembering Facts About the User
// Reference: Chapter 7, §7.5
// ----------------------------------------------------------------------

public record UserFact(string Category, string Fact);

// After a session, ask the model to extract durable facts as JSON.
async Task<List<UserFact>> ExtractFactsAsync(IEnumerable<string> transcript)
{
    var messages = new List<ChatMessage>
    {
        new SystemChatMessage(
            "Extract durable facts about the user worth remembering for " +
            "future sessions (preferences, constraints, goals). " +
            "Return a JSON array of {category, fact}. Skip trivia."),
        new UserChatMessage(string.Join("\n", transcript))
    };
    var json = (await _client.CompleteChatAsync(messages)).Content[0].Text;
    return System.Text.Json.JsonSerializer
        .Deserialize<List<UserFact>>(json) ?? new();
}
