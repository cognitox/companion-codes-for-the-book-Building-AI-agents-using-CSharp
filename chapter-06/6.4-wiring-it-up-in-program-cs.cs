// Building AI Agents Using C#
// Chapter 6: Building Your First C# AI Agent
// Section 6.4 — Wiring It Up in Program.cs
// Reference: Chapter 6, §6.4
// ----------------------------------------------------------------------

using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var options = new AgentOptions
{
    Model = "gpt-4o-mini",
    ApiKey = config["OpenAI:ApiKey"]
        ?? throw new InvalidOperationException("Set OpenAI:ApiKey."),
    SystemPrompt =
        "You are Study Buddy, a patient tutor. Explain ideas simply, " +
        "use short examples, and end each answer with one question that " +
        "checks the learner's understanding. If asked about something " +
        "unrelated to learning, gently steer back to studying."
};

var agent = new Agent(options);

Console.WriteLine("Study Buddy is ready! Type /reset to start over, /exit to quit.\n");

while (true)
{
    Console.Write("You: ");
    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input)) continue;
    if (input == "/exit") break;
    if (input == "/reset") { agent.Reset(); Console.WriteLine("(session reset)\n"); continue; }

    try
    {
        string reply = await agent.SendAsync(input);
        Console.WriteLine($"\nStudy Buddy: {reply}\n");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[error] {ex.Message}\n");
    }
}
