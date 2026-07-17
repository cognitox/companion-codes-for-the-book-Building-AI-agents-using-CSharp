// Building AI Agents Using C#
// Chapter 16: Deploying C# AI Agents to the Cloud
// Section 16.7 — Health Checks and Readiness
// Reference: Chapter 16, §16.7
// ----------------------------------------------------------------------

builder.Services.AddHealthChecks();
// ...
app.MapHealthChecks("/health");
