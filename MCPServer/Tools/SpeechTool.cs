using KokoroSharp;
using KokoroSharp.Core;
using ModelContextProtocol.Server;

namespace MCPServer.Tools;

[McpServerToolType]
public class SpeechTool(KokoroTTS tts)
{
    KokoroVoice heartVoice = KokoroVoiceManager.GetVoice("af_bella");
    public bool IsBusy { get; set; }

    [McpServerTool(Title = "Supports only English")]
    public void Speak(string text)
    {
        IsBusy = true;
        
        var synth = tts.SpeakFast(text, heartVoice);

        synth.OnSpeechCompleted += JobCompleted;

        while (IsBusy)
        {
            Task.Delay(TimeSpan.FromSeconds(1));
        }
    }

    public void JobCompleted(SpeechCompletionPacket packet)
    {
        IsBusy = false;
    }
}