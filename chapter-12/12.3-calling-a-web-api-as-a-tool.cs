// Building AI Agents Using C#
// Chapter 12: Integrating Agents with APIs, Databases, and Files
// Section 12.3 — Calling a Web API as a Tool
// Reference: Chapter 12, §12.3
// ----------------------------------------------------------------------

public class WeatherTool
{
    private readonly HttpClient _http;

    public WeatherTool(IHttpClientFactory factory)
        => _http = factory.CreateClient();

    public async Task<string> GetWeatherAsync(string city)
    {
        try
        {
            // Example endpoint; a real one needs a key and proper URL.
            var url = $"https://api.example-weather.com/v1/current?city={Uri.EscapeDataString(city)}";
            var response = await _http.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return $"Weather service returned {(int)response.StatusCode}. " +
                       $"No data for '{city}'.";

            using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var root = json.RootElement;
            double temp = root.GetProperty("tempC").GetDouble();
            string desc = root.GetProperty("description").GetString() ?? "unknown";
            return $"{city}: {temp}C, {desc}.";
        }
        catch (Exception ex)
        {
            // Return a message the model can act on, not an exception.
            return $"Could not fetch weather for '{city}': {ex.Message}";
        }
    }
}
