// Building AI Agents Using C#
// Chapter 9: Planning, Reasoning, and Multi-Step Workflows
// Section 9.4 — Explicit Planning for Complex Tasks
// Reference: Chapter 9, §9.4
// ----------------------------------------------------------------------

public record PlanStep(int Number, string Action, string Why);

async Task<List<PlanStep>> CreatePlanAsync(string goal)
{
    var messages = new List<ChatMessage>
    {
        new SystemChatMessage(
            "Break the user's goal into an ordered list of concrete steps. " +
            "Each step should be a single action. Return JSON: " +
            "[{number, action, why}]. Keep it to at most 6 steps."),
        new UserChatMessage(goal)
    };
    var json = (await _client.CompleteChatAsync(messages)).Content[0].Text;
    return System.Text.Json.JsonSerializer
        .Deserialize<List<PlanStep>>(json) ?? new();
}
