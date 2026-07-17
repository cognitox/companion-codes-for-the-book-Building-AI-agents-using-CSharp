// Building AI Agents Using C#
// Chapter 15: Performance, Cost, and Reliability Optimisation
// Section 15.4 — Caching Repeated Work
// Reference: Chapter 15, §15.4
// ----------------------------------------------------------------------

public class CachingEmbedder
{
    private readonly EmbeddingClient _inner;
    private readonly IMemoryCache _cache;

    public CachingEmbedder(EmbeddingClient inner, IMemoryCache cache)
        => (_inner, _cache) = (inner, cache);

    public async Task<ReadOnlyMemory<float>> EmbedAsync(string text)
    {
        string key = "emb:" + text.GetHashCode();
        if (_cache.TryGetValue(key, out ReadOnlyMemory<float> cached))
            return cached;

        var vector = (await _inner.GenerateEmbeddingAsync(text)).ToFloats();
        _cache.Set(key, vector, TimeSpan.FromHours(24));
        return vector;
    }
}
