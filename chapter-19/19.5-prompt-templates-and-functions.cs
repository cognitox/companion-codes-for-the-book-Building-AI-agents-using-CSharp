// Building AI Agents Using C#
// Chapter 19: Building Agents with Semantic Kernel
// Section 19.5 — Prompt Templates and Functions
// Reference: Chapter 19, §19.5
// ----------------------------------------------------------------------

var summarize = kernel.CreateFunctionFromPrompt(
    "Summarize the following text in {{$sentences}} sentences:\n{{$input}}");

var summary = await kernel.InvokeAsync(summarize, new KernelArguments
{
    ["input"] = longArticleText,
    ["sentences"] = "3"
});
