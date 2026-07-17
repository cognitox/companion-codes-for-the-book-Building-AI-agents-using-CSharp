// Building AI Agents Using C#
// Chapter 17: Observability and Monitoring for Production Agents
// Section 17.3 — Structured Logging
// Reference: Chapter 17, §17.3
// ----------------------------------------------------------------------

public class AgentService
{
    private readonly ILogger<AgentService> _logger;
    public AgentService(ILogger<AgentService> logger) => _logger = logger;

    public async Task<string> HandleAsync(string conversationId, string message)
    {
        // Named fields (conversationId, length) are captured structurally.
        _logger.LogInformation(
            "Agent request received {ConversationId} length {Length}",
            conversationId, message.Length);

        // ... run the loop ...

        _logger.LogInformation(
            "Tool invoked {ToolName} durationMs {Duration}",
            "get_order", 42);

        return "...";
    }
}
