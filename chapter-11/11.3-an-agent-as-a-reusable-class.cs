// Building AI Agents Using C#
// Chapter 11: Building Multi-Agent Systems
// Section 11.3 — An Agent as a Reusable Class
// Reference: Chapter 11, §11.3
// ----------------------------------------------------------------------

public class SpecialistAgent
{
    private readonly ChatClient _client;
    private readonly string _systemPrompt;

    public string Name { get; }

    public SpecialistAgent(string name, string systemPrompt, ChatClient client)
    {
        Name = name;
        _systemPrompt = systemPrompt;
        _client = client;
    }

    // Stateless per call: give it a task, get a result.
    public async Task<string> RunAsync(string task)
    {
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage(_systemPrompt),
            new UserChatMessage(task)
        };
        return (await _client.CompleteChatAsync(messages)).Content[0].Text;
    }
}
