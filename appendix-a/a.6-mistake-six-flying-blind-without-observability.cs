// Building AI Agents Using C#
// Appendix A: Ten Mistakes That Make AI Agents Fail in Production
// Section A.6 — Mistake Six: Flying Blind Without Observability
// Reference: Appendix A, §A.6
// ----------------------------------------------------------------------

// Trace each step so any request can be reconstructed later.
using var activity = ActivitySource.StartActivity("agent.step");
activity?.SetTag("agent.request_id", requestId);
activity?.SetTag("agent.tool", toolName);

var sw = Stopwatch.StartNew();
var output = await tool.InvokeAsync(args);
logger.LogInformation(
    "Tool {Tool} for {RequestId} took {Ms}ms",
    toolName, requestId, sw.ElapsedMilliseconds);
