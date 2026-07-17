// Building AI Agents Using C#
// Chapter 19: Building Agents with Semantic Kernel
// Section 19.3 — Plugins: Tools, the Easy Way
// Reference: Chapter 19, §19.3
// ----------------------------------------------------------------------

using System.ComponentModel;
using Microsoft.SemanticKernel;

public class WeatherPlugin
{
    [KernelFunction("get_weather")]
    [Description("Gets the current weather for a city.")]
    public string GetWeather(
        [Description("The city name, e.g. 'Paris'.")] string city)
    {
        return city.ToLower() switch
        {
            "paris" => "18C, light rain.",
            "tokyo" => "27C, clear.",
            _        => "No data for that city."
        };
    }
}
