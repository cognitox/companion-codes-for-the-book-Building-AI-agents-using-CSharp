// Building AI Agents Using C#
// Chapter 17: Observability and Monitoring for Production Agents
// Section 17.4 — Distributed Tracing with OpenTelemetry
// Reference: Chapter 17, §17.4
// ----------------------------------------------------------------------

builder.Services.AddOpenTelemetry()
    .WithTracing(t => t
        .AddSource("Agent")
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()   // captures model/API HTTP calls
        .AddOtlpExporter());
