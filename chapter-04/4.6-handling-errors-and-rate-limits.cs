// Building AI Agents Using C#
// Chapter 4: Working with Large Language Models from C#
// Section 4.6 — Handling Errors and Rate Limits
// Reference: Chapter 4, §4.6
// ----------------------------------------------------------------------

try
{
    var completion = await client.CompleteChatAsync(messages);
    return completion.Content[0].Text;
}
catch (ClientResultException ex) when (ex.Status == 429)
{
    // Too many requests: wait and retry, or surface a friendly message.
    Console.WriteLine("The service is busy. Please try again shortly.");
    return null;
}
