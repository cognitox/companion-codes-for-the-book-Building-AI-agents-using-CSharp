// Building AI Agents Using C#
// Chapter 10: Retrieval-Augmented Generation with C#
// Section 10.7 — Answering with Retrieved Context
// Reference: Chapter 10, §10.7
// ----------------------------------------------------------------------

async Task<string> AskAsync(InMemoryVectorStore store, string question)
{
    // 1. Embed the question and retrieve the most relevant chunks.
    var qEmbedding = (await embedder.GenerateEmbeddingAsync(question)).ToFloats();
    var context = string.Join("\n---\n", store.Search(qEmbedding, topK: 4));

    // 2. Build a grounded prompt.
    var messages = new List<ChatMessage>
    {
        new SystemChatMessage(
            "Answer the question using ONLY the context below. " +
            "If the answer is not in the context, say you don't know. " +
            "Do not use outside knowledge.\n\nCONTEXT:\n" + context),
        new UserChatMessage(question)
    };

    // 3. Let the model answer from the retrieved facts.
    return (await client.CompleteChatAsync(messages)).Content[0].Text;
}
