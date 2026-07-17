// Building AI Agents Using C#
// Chapter 8: Tool Calling and Function Invocation
// Section 8.5 — Making Tools Reusable
// Reference: Chapter 8, §8.5
// ----------------------------------------------------------------------

public class AgentTool
{
    public required ChatTool Definition { get; init; }
    public required Func<string, Task<string>> ExecuteAsync { get; init; }
    public string Name => Definition.FunctionName;
}

public class ToolRegistry
{
    private readonly Dictionary<string, AgentTool> _tools = new();

    public void Register(AgentTool tool) => _tools[tool.Name] = tool;

    public IEnumerable<ChatTool> Definitions =>
        _tools.Values.Select(t => t.Definition);

    public async Task<string> DispatchAsync(ChatToolCall call)
    {
        if (!_tools.TryGetValue(call.FunctionName, out var tool))
            return $"Unknown tool: {call.FunctionName}";
        try
        {
            return await tool.ExecuteAsync(call.FunctionArguments.ToString());
        }
        catch (Exception ex)
        {
            return $"Tool '{call.FunctionName}' failed: {ex.Message}";
        }
    }
}
