// Building AI Agents Using C#
// Chapter 6: Building Your First C# AI Agent
// Section 6.2 — Defining Configuration
// Reference: Chapter 6, §6.2
// ----------------------------------------------------------------------

public record AgentOptions
{
    public required string Model { get; init; }
    public required string ApiKey { get; init; }
    public required string SystemPrompt { get; init; }
    public float Temperature { get; init; } = 0.3f;
    public int MaxOutputTokens { get; init; } = 800;
}
