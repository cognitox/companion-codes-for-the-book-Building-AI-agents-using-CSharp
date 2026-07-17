// Building AI Agents Using C#
// Chapter 15: Performance, Cost, and Reliability Optimisation
// Section 15.5 — Parallelism with async/await
// Reference: Chapter 15, §15.5
// ----------------------------------------------------------------------

// Sequential: slow — each awaits the previous.
// var a = await GetOrderAsync("1");
// var b = await GetOrderAsync("2");
// var c = await GetOrderAsync("3");

// Parallel: fast — all three run at once.
Task<string>[] lookups =
{
    GetOrderAsync("1"),
    GetOrderAsync("2"),
    GetOrderAsync("3")
};
string[] results = await Task.WhenAll(lookups);
