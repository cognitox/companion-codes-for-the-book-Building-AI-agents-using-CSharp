// Building AI Agents Using C#
// Chapter 14: Testing, Debugging, and Evaluating AI Agents
// Section 14.4 — Debugging Agents: Read the Trace
// Reference: Chapter 14, §14.4
// ----------------------------------------------------------------------

// A minimal trace logger you can grow into full telemetry (Chapter 17).
void LogStep(string kind, string detail) =>
    Console.WriteLine($"[{DateTime.UtcNow:HH:mm:ss}] {kind}: {detail}");

// In the loop:
LogStep("MODEL_REQUEST", $"{messages.Count} messages, {EstimateTokens(messages)} tokens");
// ... after a tool call:
LogStep("TOOL_CALL", $"{call.FunctionName}({call.FunctionArguments})");
LogStep("TOOL_RESULT", result);
