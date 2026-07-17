// Building AI Agents Using C#
// Chapter 6: Building Your First C# AI Agent
// Section 6.3 — The Agent Class
// Reference: Chapter 6, §6.3
// ----------------------------------------------------------------------

using OpenAI.Chat;

public class Agent
{
    private readonly ChatClient _client;
    private readonly AgentOptions _options;
    private readonly List<ChatMessage> _history = new();

    public Agent(AgentOptions options)
    {
        _options = options;
        _client = new ChatClient(model: options.Model, apiKey: options.ApiKey);

        // The system prompt is the first message and stays for the session.
        _history.Add(new SystemChatMessage(options.SystemPrompt));
    }

    public async Task<string> SendAsync(string userMessage)
    {
        // 1. Observe: record the user's input.
        _history.Add(new UserChatMessage(userMessage));

        // 2. Think: ask the model, given the whole conversation.
        var completionOptions = new ChatCompletionOptions
        {
            Temperature = _options.Temperature,
            MaxOutputTokenCount = _options.MaxOutputTokens
        };

        ChatCompletion completion =
            await _client.CompleteChatAsync(_history, completionOptions);

        string answer = completion.Content[0].Text;

        // 3. Remember: record the assistant's reply for future turns.
        _history.Add(new AssistantChatMessage(answer));

        return answer;
    }

    // Start a fresh session, keeping only the system prompt.
    public void Reset()
    {
        _history.RemoveRange(1, _history.Count - 1);
    }

    public int MessageCount => _history.Count;
}
