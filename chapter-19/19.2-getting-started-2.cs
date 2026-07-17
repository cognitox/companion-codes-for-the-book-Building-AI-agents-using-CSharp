// Building AI Agents Using C#
// Chapter 19: Building Agents with Semantic Kernel
// Section 19.2 — Getting Started
// Reference: Chapter 19, §19.2
// ----------------------------------------------------------------------

using Microsoft.SemanticKernel;

var builder = Kernel.CreateBuilder();

builder.AddOpenAIChatCompletion(
    modelId: "gpt-4o-mini",
    apiKey: apiKey);

Kernel kernel = builder.Build();

// A simple prompt, no tools yet:
var result = await kernel.InvokePromptAsync(
    "In one sentence, what is Semantic Kernel?");
Console.WriteLine(result);
