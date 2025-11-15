using McpServer;
using McpServer.Services;
using ModelContextProtocol.Server;
using Microsoft.AspNetCore.SignalR;
using Nash_Manassas.Hub;

var builder = WebApplication.CreateBuilder(args);

// CORS- Required for React, MCP + SignalR
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
    {
        policy.AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials() // Required for SignalR WebSockets
            .WithOrigins("http://localhost:3000");
    });
});

// HttpClient for your external API Calls
builder.Services.AddHttpClient<ProjectApiClient>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5000/");
});

// MCP Tools
builder.Services.AddSingleton<ProjectMcpTools>();

// Signal R
builder.Services.AddSignalR();

// MCP server registration
builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithPromptsFromAssembly()
    .WithResourcesFromAssembly()
    .WithTools<ProjectMcpTools>();
  //  .WithToolsFromAssembly(typeof(ProjectMcpTools).Assembly);

// Listen on port 5001
builder.WebHost.UseUrls("http://localhost:5001");


var app = builder.Build();

// WebSockets- required for MCP and SignalR connection
app.UseWebSockets();

// CORS
app.UseCors("AllowReact");

// Inspect tools for debugging
var toolTypes = typeof(ProjectMcpTools).Assembly.GetTypes()
    .Where(t => t.GetCustomAttributes(typeof(McpServerToolTypeAttribute), true).Any());

foreach (var tool in toolTypes)
{
    Console.WriteLine($"Tool: {tool.Name}");
    var methods = tool.GetMethods()
        .Where(m => m.GetCustomAttributes(typeof(McpServerToolAttribute), true).Any());

    foreach (var method in methods)
    {
        Console.WriteLine($"  Method: {method.Name} -> JSON-RPC: {ToSnakeCase(method.Name)}");
    }
}

// Simple PascalCase -> snake_case converter
string ToSnakeCase(string name)
{
    return string.Concat(
        name.Select((x, i) => i > 0 && char.IsUpper(x) ? "_" + char.ToLower(x) : char.ToLower(x).ToString())
    );
}

// Map MCP endpoint
app.MapMcp("/mcp");

// SignalR Hub Endpoint
app.MapHub<ProjectHub>("/hubs/projects");

// Test Endpoint
app.MapGet("/", () => "MCP Server is running!");

app.MapGet("/health", () => "Its working");

app.Run();