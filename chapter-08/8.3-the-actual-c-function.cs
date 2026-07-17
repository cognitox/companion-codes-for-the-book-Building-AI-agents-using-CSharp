// Building AI Agents Using C#
// Chapter 8: Tool Calling and Function Invocation
// Section 8.3 — The Actual C# Function
// Reference: Chapter 8, §8.3
// ----------------------------------------------------------------------

static string GetWeather(string city)
{
    // In reality, call a weather API here. Stubbed for the example.
    return city.ToLower() switch
    {
        "paris" => "18C, light rain expected this afternoon.",
        "tokyo" => "27C, clear skies.",
        _        => "Weather data is unavailable for that city."
    };
}
