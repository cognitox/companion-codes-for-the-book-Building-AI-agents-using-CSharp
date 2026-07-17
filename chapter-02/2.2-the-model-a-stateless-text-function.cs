// Building AI Agents Using C#
// Chapter 2: AI Agent Architecture and Core Concepts
// Section 2.2 — The Model: A Stateless Text Function
// Reference: Chapter 2, §2.2
// ----------------------------------------------------------------------

// A simplified view of what every chat model does under the hood.
public interface IChatModel
{
    // Takes the whole conversation so far, returns the model's next message.
    Task<ChatMessage> CompleteAsync(IReadOnlyList<ChatMessage> messages);
}

public record ChatMessage(string Role, string Content);
// Role is one of: "system", "user", "assistant", "tool"
