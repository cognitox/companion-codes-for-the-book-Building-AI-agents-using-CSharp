// Building AI Agents Using C#
// Chapter 19: Building Agents with Semantic Kernel
// Section 19.4 — Automatic Function Calling
// Reference: Chapter 19, §19.4
// ----------------------------------------------------------------------

using Microsoft.SemanticKernel.Connectors.OpenAI;

kernel.Plugins.AddFromType<WeatherPlugin>();

var settings = new OpenAIPromptExecutionSettings
{
    // This one line enables the whole tool-calling loop.
    ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions,
    Temperature = 0.2
};

var answer = await kernel.InvokePromptAsync(
    "Should I take an umbrella in Paris today?",
    new(settings));

Console.WriteLine(answer);
