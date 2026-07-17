// Building AI Agents Using C#
// Chapter 8: Tool Calling and Function Invocation
// Section 8.4 — The Tool-Use Loop
// Reference: Chapter 8, §8.4
// ----------------------------------------------------------------------

var options = new ChatCompletionOptions();
options.Tools.Add(getWeatherTool);

var messages = new List<ChatMessage>
{
    new SystemChatMessage("You are a helpful weather assistant."),
    new UserChatMessage("Should I bring an umbrella in Paris today?")
};

while (true)
{
    ChatCompletion completion =
        await client.CompleteChatAsync(messages, options);

    // Case 1: the model wants to call one or more tools.
    if (completion.FinishReason == ChatFinishReason.ToolCalls)
    {
        // Record the model's tool request in the history.
        messages.Add(new AssistantChatMessage(completion));

        foreach (ChatToolCall call in completion.ToolCalls)
        {
            string result = DispatchTool(call);   // run the real function
            // Feed the result back, tagged with the call's id.
            messages.Add(new ToolChatMessage(call.Id, result));
        }
        continue; // loop so the model can use the results
    }

    // Case 2: the model produced a final answer.
    Console.WriteLine(completion.Content[0].Text);
    break;
}
