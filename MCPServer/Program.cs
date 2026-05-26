using MCPServer.Tasks;
using MCPServer.Tools;
using MCPServer.TTS;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

builder.Services.AddSingleton<SpeechTool>();
builder.Services.AddTasks();
builder.Services.AddTts();

var app = builder.Build();
app.MapMcp();
app.Run();