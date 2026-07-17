// Building AI Agents Using C#
// Chapter 10: Retrieval-Augmented Generation with C#
// Section 10.3 — Embeddings: Turning Meaning into Numbers
// Reference: Chapter 10, §10.3
// ----------------------------------------------------------------------

using OpenAI.Embeddings;

EmbeddingClient embedder =
    new(model: "text-embedding-3-small", apiKey: apiKey);

OpenAIEmbedding embedding =
    await embedder.GenerateEmbeddingAsync("How do I get my money back?");

ReadOnlyMemory<float> vector = embedding.ToFloats();
Console.WriteLine($"Vector has {vector.Length} dimensions.");
