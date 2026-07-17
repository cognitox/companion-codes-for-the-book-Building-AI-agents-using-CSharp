// Building AI Agents Using C#
// Chapter 4: Working with Large Language Models from C#
// Section 4.5 — Getting Structured Output
// Reference: Chapter 4, §4.5
// ----------------------------------------------------------------------

public record SentimentResult(
    string Sentiment,      // "positive", "negative", or "neutral"
    double Confidence,     // 0.0 to 1.0
    string Reason);
