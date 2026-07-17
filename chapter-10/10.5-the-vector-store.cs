// Building AI Agents Using C#
// Chapter 10: Retrieval-Augmented Generation with C#
// Section 10.5 — The Vector Store
// Reference: Chapter 10, §10.5
// ----------------------------------------------------------------------

public record Document(string Text, ReadOnlyMemory<float> Embedding);

public class InMemoryVectorStore
{
    private readonly List<Document> _docs = new();

    public void Add(string text, ReadOnlyMemory<float> embedding)
        => _docs.Add(new Document(text, embedding));

    public IEnumerable<string> Search(ReadOnlyMemory<float> query, int topK)
        => _docs
            .OrderByDescending(d => Cosine(d.Embedding.Span, query.Span))
            .Take(topK)
            .Select(d => d.Text);

    private static float Cosine(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        float dot = 0, na = 0, nb = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            na  += a[i] * a[i];
            nb  += b[i] * b[i];
        }
        return dot / (MathF.Sqrt(na) * MathF.Sqrt(nb) + 1e-9f);
    }
}
