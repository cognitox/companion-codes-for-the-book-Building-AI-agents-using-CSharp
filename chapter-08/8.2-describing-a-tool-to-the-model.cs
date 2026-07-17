// Building AI Agents Using C#
// Chapter 8: Tool Calling and Function Invocation
// Section 8.2 — Describing a Tool to the Model
// Reference: Chapter 8, §8.2
// ----------------------------------------------------------------------

using OpenAI.Chat;

ChatTool getWeatherTool = ChatTool.CreateFunctionTool(
    functionName: "get_weather",
    functionDescription:
        "Get the current weather for a city. Use this whenever the user " +
        "asks about weather, temperature, or whether to bring an umbrella.",
    functionParameters: BinaryData.FromString(
    """
    {
        "type": "object",
        "properties": {
            "city": {
                "type": "string",
                "description": "The city name, e.g. 'Paris' or 'Tokyo'."
            }
        },
        "required": ["city"]
    }
    """));
