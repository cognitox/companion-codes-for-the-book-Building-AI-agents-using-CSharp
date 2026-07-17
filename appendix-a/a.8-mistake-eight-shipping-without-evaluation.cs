// Building AI Agents Using C#
// Appendix A: Ten Mistakes That Make AI Agents Fail in Production
// Section A.8 — Mistake Eight: Shipping Without Evaluation
// Reference: Appendix A, §A.8
// ----------------------------------------------------------------------

// Run the agent against a fixed test set and score every change.
foreach (var testCase in evaluationSet)
{
    var answer = await agent.RunAsync(testCase.Input);
    var score = await judge.ScoreAsync(
        input: testCase.Input,
        answer: answer,
        expected: testCase.Expected);      // correctness, groundedness, safety
    results.Add(score);
}
Assert.True(results.Average(r => r.Correctness) >= Baseline);
