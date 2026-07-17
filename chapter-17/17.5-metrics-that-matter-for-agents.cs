// Building AI Agents Using C#
// Chapter 17: Observability and Monitoring for Production Agents
// Section 17.5 — Metrics That Matter for Agents
// Reference: Chapter 17, §17.5
// ----------------------------------------------------------------------

private static readonly Meter Meter = new("Agent");
private static readonly Counter<long> TokensUsed =
    Meter.CreateCounter<long>("agent.tokens.used");
private static readonly Histogram<double> StepsPerRequest =
    Meter.CreateHistogram<double>("agent.steps.per_request");

// After a completion:
TokensUsed.Add(completion.Usage.TotalTokenCount);
// After the loop:
StepsPerRequest.Record(stepCount);
