// Building AI Agents Using C#
// Chapter 5: Prompt Engineering for Agentic Applications
// Section 5.8 — Keeping Prompts Maintainable in Code
// Reference: Chapter 5, §5.8
// ----------------------------------------------------------------------

public static class Prompts
{
    public static readonly string SupportAgentSystem =
        File.ReadAllText("Prompts/support-agent.txt");
}
