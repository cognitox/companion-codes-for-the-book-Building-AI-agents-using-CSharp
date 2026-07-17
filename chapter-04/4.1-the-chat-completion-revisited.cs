// Building AI Agents Using C#
// Chapter 4: Working with Large Language Models from C#
// Section 4.1 — The Chat Completion, Revisited
// Reference: Chapter 4, §4.1
// ----------------------------------------------------------------------

using OpenAI.Chat;

ChatClient client = new(model: "gpt-4o-mini", apiKey: apiKey);

List<ChatMessage> messages = new()
{
    new SystemChatMessage("You are a concise assistant for .NET developers."),
    new UserChatMessage("What is dependency injection, in two sentences?")
};

ChatCompletion completion = await client.CompleteChatAsync(messages);
Console.WriteLine(completion.Content[0].Text);
