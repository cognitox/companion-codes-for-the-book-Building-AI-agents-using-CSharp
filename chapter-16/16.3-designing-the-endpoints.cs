// Building AI Agents Using C#
// Chapter 16: Deploying C# AI Agents to the Cloud
// Section 16.3 — Designing the Endpoints
// Reference: Chapter 16, §16.3
// ----------------------------------------------------------------------

public record ChatRequest(string ConversationId, string Message);
public record ChatResponse(string Reply);

app.MapPost("/chat", async (ChatRequest req, AgentService agent) =>
{
    if (string.IsNullOrWhiteSpace(req.Message))
        return Results.BadRequest("Message is required.");

    string reply = await agent.HandleAsync(req.ConversationId, req.Message);
    return Results.Ok(new ChatResponse(reply));
});

app.Run();
