// Building AI Agents Using C#
// Chapter 4: Working with Large Language Models from C#
// Section 4.3 — Controlling the Model with Parameters
// Reference: Chapter 4, §4.3
// ----------------------------------------------------------------------

ChatCompletionOptions options = new()
{
    Temperature = 0.2f,          // lower = more focused and repeatable
    MaxOutputTokenCount = 500    // cap the length (and cost) of the reply
};

ChatCompletion completion =
    await client.CompleteChatAsync(messages, options);
