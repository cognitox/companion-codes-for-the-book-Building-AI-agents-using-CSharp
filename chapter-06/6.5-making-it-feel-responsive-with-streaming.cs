// Building AI Agents Using C#
// Chapter 6: Building Your First C# AI Agent
// Section 6.5 — Making It Feel Responsive with Streaming
// Reference: Chapter 6, §6.5
// ----------------------------------------------------------------------

public async Task<string> SendStreamingAsync(
    string userMessage, Action<string> onFragment)
{
    _history.Add(new UserChatMessage(userMessage));

    var sb = new System.Text.StringBuilder();

    await foreach (StreamingChatCompletionUpdate update
        in _client.CompleteChatStreamingAsync(_history))
    {
        foreach (var part in update.ContentUpdate)
        {
            onFragment(part.Text);   // e.g. Console.Write
            sb.Append(part.Text);    // accumulate the full reply
        }
    }

    string full = sb.ToString();
    _history.Add(new AssistantChatMessage(full));  // store the complete text
    return full;
}
