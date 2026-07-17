// Building AI Agents Using C#
// Chapter 13: Security, Identity, and Safe Agent Design
// Section 13.6 — Output Validation and Content Safety
// Reference: Chapter 13, §13.6
// ----------------------------------------------------------------------

// Validate a model-produced value before using it in an action.
static bool IsValidRefundAmount(string raw, out decimal amount)
{
    return decimal.TryParse(raw, out amount)
        && amount > 0
        && amount <= 100m;   // policy cap; larger amounts require a human
}
