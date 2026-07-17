// Building AI Agents Using C#
// Appendix A: Ten Mistakes That Make AI Agents Fail in Production
// Section A.9 — Mistake Nine: Granting Unbounded Permissions
// Reference: Appendix A, §A.9
// ----------------------------------------------------------------------

// Least privilege: read-only by default; destructive actions gated.
var readOnlyConnection = new SqlConnection(readOnlyConnectionString);

Task<Result> DeleteRecord(int id)
{
    if (!currentUser.HasPermission("records.delete"))
        return Denied("Delete not permitted for this user.");
    if (!confirmation.WasExplicitlyConfirmed(id))
        return NeedsConfirmation(id);      // never delete on the model's say-so alone
    return repository.DeleteAsync(id);
}
