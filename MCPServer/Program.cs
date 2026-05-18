using KokoroSharp;
using MCPServer.Tasks;
using MCPServer.Tools;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly();

builder.Services.AddSingleton(KokoroTTS.LoadModel());
builder.Services.AddSingleton<SpeechTool>();
builder.Services.AddTasks();
builder.Services.AddSingleton<SchedulerTool>();

var app = builder.Build();
app.MapMcp();
app.Run();