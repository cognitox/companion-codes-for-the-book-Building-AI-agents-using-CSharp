// Building AI Agents Using C#
// Chapter 14: Testing, Debugging, and Evaluating AI Agents
// Section 14.3 — Evaluating the Model's Output
// Reference: Chapter 14, §14.3
// ----------------------------------------------------------------------

[Fact]
public async Task Weather_answer_mentions_the_city_and_a_recommendation()
{
    string answer = await agent.SendAsync("Umbrella in Paris today?");

    Assert.Contains("Paris", answer, StringComparison.OrdinalIgnoreCase);
    Assert.Matches("umbrella|rain|dry|clear", answer.ToLower());
    Assert.True(answer.Length < 600);
}
