// Building AI Agents Using C#
// Chapter 4: Working with Large Language Models from C#
// Section 4.4 — Streaming Responses
// Reference: Chapter 4, §4.4
// ----------------------------------------------------------------------

await foreach (StreamingChatCompletionUpdate update
    in client.CompleteChatStreamingAsync(history))
{
    foreach (var part in update.ContentUpdate)
    {
        Console.Write(part.Text);   // print each fragment as it arrives
    }
}
Console.WriteLine();
