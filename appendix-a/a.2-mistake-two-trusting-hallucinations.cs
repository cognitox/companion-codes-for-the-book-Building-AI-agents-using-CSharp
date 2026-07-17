// Building AI Agents Using C#
// Appendix A: Ten Mistakes That Make AI Agents Fail in Production
// Section A.2 — Mistake Two: Trusting Hallucinations
// Reference: Appendix A, §A.2
// ----------------------------------------------------------------------

// Ground the answer in retrieved sources and forbid unsupported claims.
var context = string.Join("\n---\n", retrievedPassages);
var grounded =
    "Answer the question using ONLY the sources below. " +
    "If the sources do not contain the answer, reply exactly: " +
    "\"I don't have enough information to answer that.\"\n\n" +
    "SOURCES:\n" + context + "\n\nQUESTION: " + userQuestion;
