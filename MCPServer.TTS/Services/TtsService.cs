using MCPServer.TTS.Utils;
using NAudio.Wave;

namespace MCPServer.TTS.Services;

public sealed class TtsService
{
    public int TotalStep { get; set; } = 8;
    public float Speed { get; set; } = 1.20f;
    public List<string> VoiceStylePaths = ["Assets/voice_styles/M4.json"];
    public TextToSpeech TextToSpeech { get; set; } = Helper.LoadTextToSpeech("Assets/onnx");


    public async Task<bool> SpeechAsync(string text, string lang)
    {
        var style = Helper.LoadVoiceStyle(VoiceStylePaths);
        var (wav, _) = TextToSpeech.Call(
                text,
                lang,
                style,
                TotalStep,
                Speed);

        using var waveOut = new WaveOutEvent();

        var tcs = new TaskCompletionSource();

        waveOut.PlaybackStopped += (_, _) =>
        {
            tcs.TrySetResult();
        };

        waveOut.Init(new FloatArraySampleProvider(wav));

        waveOut.Play();

        await tcs.Task;

        return tcs.Task.IsCompletedSuccessfully;
    }
}