using NAudio.Wave;

namespace MCPServer.TTS.Utils;

public sealed class FloatArraySampleProvider(
    float[] samples,
    int sampleRate = 44100,
    int channels = 1) : ISampleProvider
{
    private int _position;

    public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(
            sampleRate,
            channels);

    public int Read(float[] buffer, int offset, int count)
    {
        int availableSamples = samples.Length - _position;

        int samplesToCopy = Math.Min(availableSamples, count);

        for (int i = 0; i < samplesToCopy; i++)
        {
            buffer[offset + i] = samples[_position + i];
        }

        _position += samplesToCopy;

        return samplesToCopy;
    }
}