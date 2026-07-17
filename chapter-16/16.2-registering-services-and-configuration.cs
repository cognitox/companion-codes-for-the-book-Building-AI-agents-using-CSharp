// Building AI Agents Using C#
// Chapter 16: Deploying C# AI Agents to the Cloud
// Section 16.2 — Registering Services and Configuration
// Reference: Chapter 16, §16.2
// ----------------------------------------------------------------------

var builder = WebApplication.CreateBuilder(args);

// Configuration: environment variables and Key Vault in production.
string apiKey = builder.Configuration["OpenAI:ApiKey"]
    ?? throw new InvalidOperationException("OpenAI:ApiKey not configured.");

// Register agent building blocks (from earlier chapters).
builder.Services.AddSingleton(new ChatClient("gpt-4o-mini", apiKey));
builder.Services.AddHttpClient();
builder.Services.AddSingleton<ToolRegistry>();
builder.Services.AddSingleton<IConversationStore, FileConversationStore>();
builder.Services.AddScoped<AgentService>();     // orchestrates per request
builder.Services.AddMemoryCache();

var app = builder.Build();
