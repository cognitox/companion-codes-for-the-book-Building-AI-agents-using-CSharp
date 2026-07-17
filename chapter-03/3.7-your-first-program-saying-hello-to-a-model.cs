// Building AI Agents Using C#
// Chapter 3: Setting Up the C# Development Environment
// Section 3.7 — Your First Program: Saying Hello to a Model
// Reference: Chapter 3, §3.7
// ----------------------------------------------------------------------

using Microsoft.Extensions.Configuration;
using OpenAI.Chat;

// 1. Load configuration, including the user secret we set earlier.
var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

string apiKey = config["OpenAI:ApiKey"]
    ?? throw new InvalidOperationException("Set OpenAI:ApiKey with user-secrets.");

// 2. Create a client for a specific model.
ChatClient client = new(model: "gpt-4o-mini", apiKey: apiKey);

// 3. Send one user message and wait for the reply.
ChatCompletion completion = await client.CompleteChatAsync(
    "In one sentence, explain what an AI agent is.");

// 4. Print the model's answer.
Console.WriteLine(completion.Content[0].Text);
