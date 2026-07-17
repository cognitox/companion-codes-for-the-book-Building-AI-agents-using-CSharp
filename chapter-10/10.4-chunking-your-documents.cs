// Building AI Agents Using C#
// Chapter 10: Retrieval-Augmented Generation with C#
// Section 10.4 — Chunking Your Documents
// Reference: Chapter 10, §10.4
// ----------------------------------------------------------------------

static IEnumerable<string> Chunk(string text, int maxChars = 1500, int overlap = 200)
{
    for (int start = 0; start < text.Length; start += maxChars - overlap)
    {
        int length = Math.Min(maxChars, text.Length - start);
        yield return text.Substring(start, length);
        if (start + length >= text.Length) break;
    }
}
