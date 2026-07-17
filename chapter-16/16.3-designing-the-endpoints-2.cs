// Building AI Agents Using C#
// Chapter 16: Deploying C# AI Agents to the Cloud
// Section 16.3 — Designing the Endpoints
// Reference: Chapter 16, §16.3
// ----------------------------------------------------------------------

app.MapGet("/chat/stream", async (string conversationId, string message,
    AgentService agent, HttpContext ctx) =>
{
    ctx.Response.Headers.Append("Content-Type", "text/event-stream");

    await agent.HandleStreamingAsync(conversationId, message, async fragment =>
    {
        await ctx.Response.WriteAsync($"data: {fragment}\n\n");
        await ctx.Response.Body.FlushAsync();
    });
});
