// Building AI Agents Using C#
// Chapter 15: Performance, Cost, and Reliability Optimisation
// Section 15.6 — Reliability: Retries and Backoff with Polly
// Reference: Chapter 15, §15.6
// ----------------------------------------------------------------------

using Polly;
using Polly.Retry;

var retryPolicy = new ResiliencePipelineBuilder()
    .AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 4,
        BackoffType = DelayBackoffType.Exponential,   // 1s, 2s, 4s, 8s...
        UseJitter = true,                             // spread out retries
        ShouldHandle = new PredicateBuilder()
            .Handle<HttpRequestException>()
            .HandleResult(r => false)
    })
    .Build();

string answer = await retryPolicy.ExecuteAsync(async _ =>
    (await client.CompleteChatAsync(messages)).Content[0].Text);
