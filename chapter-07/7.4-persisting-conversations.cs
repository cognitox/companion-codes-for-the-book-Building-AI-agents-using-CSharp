// Building AI Agents Using C#
// Chapter 7: Memory, State, and Conversation History
// Section 7.4 — Persisting Conversations
// Reference: Chapter 7, §7.4
// ----------------------------------------------------------------------

public interface IConversationStore
{
    Task SaveAsync(string sessionId, IReadOnlyList<StoredMessage> messages);
    Task<List<StoredMessage>> LoadAsync(string sessionId);
}

public record StoredMessage(string Role, string Text);

public class FileConversationStore : IConversationStore
{
    private readonly string _dir;
    public FileConversationStore(string dir) { _dir = dir; Directory.CreateDirectory(dir); }

    public async Task SaveAsync(string sessionId, IReadOnlyList<StoredMessage> messages)
    {
        string path = Path.Combine(_dir, sessionId + ".json");
        await File.WriteAllTextAsync(path,
            System.Text.Json.JsonSerializer.Serialize(messages));
    }

    public async Task<List<StoredMessage>> LoadAsync(string sessionId)
    {
        string path = Path.Combine(_dir, sessionId + ".json");
        if (!File.Exists(path)) return new();
        string json = await File.ReadAllTextAsync(path);
        return System.Text.Json.JsonSerializer
            .Deserialize<List<StoredMessage>>(json) ?? new();
    }
}
