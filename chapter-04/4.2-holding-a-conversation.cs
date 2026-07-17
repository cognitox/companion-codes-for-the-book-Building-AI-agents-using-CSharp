// Building AI Agents Using C#
// Chapter 4: Working with Large Language Models from C#
// Section 4.2 — Holding a Conversation
// Reference: Chapter 4, §4.2
// ----------------------------------------------------------------------

List<ChatMessage> history = new()
{
    new SystemChatMessage("You are a friendly C# tutor.")
};

while (true)
{
    Console.Write("You: ");
    string? input = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(input)) break;

    history.Add(new UserChatMessage(input));

    ChatCompletion reply = await client.CompleteChatAsync(history);
    string answer = reply.Content[0].Text;

    Console.WriteLine($"Assistant: {answer}");

    // Crucial: add the assistant's reply so the next turn has context.
    history.Add(new AssistantChatMessage(answer));
}
