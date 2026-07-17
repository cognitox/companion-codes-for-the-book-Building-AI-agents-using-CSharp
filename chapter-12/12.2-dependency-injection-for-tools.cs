// Building AI Agents Using C#
// Chapter 12: Integrating Agents with APIs, Databases, and Files
// Section 12.2 — Dependency Injection for Tools
// Reference: Chapter 12, §12.2
// ----------------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

var config = new ConfigurationBuilder().AddUserSecrets<Program>().Build();

var services = new ServiceCollection();
services.AddSingleton<IConfiguration>(config);
services.AddHttpClient();                       // provides IHttpClientFactory
services.AddSingleton<WeatherTool>();
services.AddSingleton<OrderDatabaseTool>();
services.AddSingleton<FileSearchTool>();

var provider = services.BuildServiceProvider();
