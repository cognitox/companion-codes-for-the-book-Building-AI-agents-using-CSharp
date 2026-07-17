// Building AI Agents Using C#
// Chapter 8: Tool Calling and Function Invocation
// Section 8.4 — The Tool-Use Loop
// Reference: Chapter 8, §8.4
// ----------------------------------------------------------------------

using System.Text.Json;

static string DispatchTool(ChatToolCall call)
{
    switch (call.FunctionName)
    {
        case "get_weather":
            using (JsonDocument args = JsonDocument.Parse(call.FunctionArguments))
            {
                string city = args.RootElement.GetProperty("city").GetString()!;
                return GetWeather(city);
            }
        default:
            return $"Unknown tool: {call.FunctionName}";
    }
}
