using MCPServer.TTS.Services;
using ModelContextProtocol.Server;

namespace MCPServer.Tools;

[McpServerToolType]
public class SpeechTool(TtsService tts)
{
    [McpServerTool]
    public async Task<bool> Speak(string text)
    {
        return await tts.SpeechAsync(text, "ru");
    }
}