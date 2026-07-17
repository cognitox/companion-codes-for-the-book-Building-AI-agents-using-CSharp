// Building AI Agents Using C#
// Chapter 10: Retrieval-Augmented Generation with C#
// Section 10.6 — Building the Ingestion Pipeline
// Reference: Chapter 10, §10.6
// ----------------------------------------------------------------------

async Task IngestAsync(InMemoryVectorStore store, string text)
{
    foreach (string chunk in Chunk(text))
    {
        var embedding = await embedder.GenerateEmbeddingAsync(chunk);
        store.Add(chunk, embedding.ToFloats());
    }
}
