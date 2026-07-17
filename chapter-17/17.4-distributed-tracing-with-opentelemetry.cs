// Building AI Agents Using C#
// Chapter 17: Observability and Monitoring for Production Agents
// Section 17.4 — Distributed Tracing with OpenTelemetry
// Reference: Chapter 17, §17.4
// ----------------------------------------------------------------------

using System.Diagnostics;

private static readonly ActivitySource Source = new("Agent");

public async Task<string> RunToolAsync(ChatToolCall call)
{
    using Activity? span = Source.StartActivity("tool.execute");
    span?.SetTag("tool.name", call.FunctionName);

    var sw = Stopwatch.StartNew();
    string result = await _registry.DispatchAsync(call);
    span?.SetTag("tool.duration_ms", sw.ElapsedMilliseconds);
    span?.SetTag("tool.result_length", result.Length);

    return result;
}
