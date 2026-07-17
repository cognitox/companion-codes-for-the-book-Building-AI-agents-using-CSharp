// Building AI Agents Using C#
// Chapter 12: Integrating Agents with APIs, Databases, and Files
// Section 12.5 — Reading and Writing Files as Tools
// Reference: Chapter 12, §12.5
// ----------------------------------------------------------------------

public class FileSearchTool
{
    private readonly string _root;
    public FileSearchTool(IConfiguration config)
        => _root = Path.GetFullPath(config["Files:RootDir"]!);

    public async Task<string> ReadFileAsync(string relativePath)
    {
        // Resolve and confine: the path must stay inside _root.
        string full = Path.GetFullPath(Path.Combine(_root, relativePath));
        if (!full.StartsWith(_root, StringComparison.OrdinalIgnoreCase))
            return "Access denied: path is outside the allowed directory.";

        if (!File.Exists(full))
            return $"File not found: {relativePath}";

        string text = await File.ReadAllTextAsync(full);
        return text.Length > 4000 ? text[..4000] + "\n...[truncated]" : text;
    }
}
