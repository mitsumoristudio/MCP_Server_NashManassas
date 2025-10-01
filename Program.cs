
using McpServer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly()
    .WithPromptsFromAssembly()
    .WithResourcesFromAssembly();

builder.WebHost.UseUrls("http://localhost:5001");

builder.Services.AddHttpClient<ProjectApiClient>();

var app = builder.Build();

app.MapMcp();

app.Run();