using MCPServer.TTS.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MCPServer.TTS;

public static class DependencyInjection
{
    public static IServiceCollection AddTts(this IServiceCollection services)
    {
        services.AddSingleton<TtsService>();
        return services;
    }
}
