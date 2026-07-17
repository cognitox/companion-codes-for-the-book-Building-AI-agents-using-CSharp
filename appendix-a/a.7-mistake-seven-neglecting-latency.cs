// Building AI Agents Using C#
// Appendix A: Ten Mistakes That Make AI Agents Fail in Production
// Section A.7 — Mistake Seven: Neglecting Latency
// Reference: Appendix A, §A.7
// ----------------------------------------------------------------------

// Stream the response and parallelise independent work.
await foreach (var update in client.GetStreamingResponseAsync(messages))
    await SendToClientAsync(update.Text);   // user sees words as they arrive

// Independent lookups run together, not one after another.
var results = await Task.WhenAll(
    SearchDocsAsync(query),
    LookupAccountAsync(userId),
    FetchPricingAsync(region));
