// Building AI Agents Using C#
// Chapter 4: Working with Large Language Models from C#
// Section 4.5 — Getting Structured Output
// Reference: Chapter 4, §4.5
// ----------------------------------------------------------------------

using System.Text.Json;

var options = new ChatCompletionOptions
{
    ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
};

var messages = new List<ChatMessage>
{
    new SystemChatMessage(
        "Classify the sentiment of the user's text. " +
        "Reply ONLY with JSON: {\"sentiment\":..., \"confidence\":..., \"reason\":...}"),
    new UserChatMessage("I absolutely love how clean this API feels!")
};

ChatCompletion completion = await client.CompleteChatAsync(messages, options);
string json = completion.Content[0].Text;

SentimentResult result = JsonSerializer.Deserialize<SentimentResult>(json,
    new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

Console.WriteLine($"{result.Sentiment} ({result.Confidence:P0}): {result.Reason}");
