using System;
using System.Collections.Generic;
using NAudio.Wave;


namespace Ephemera.AudioLib;

/// <summary>
/// Sample provider that supports hot swapping of input. Mainly used to supply input to
/// WaveOut which doesn't like having its input switched.
/// All input source wave formats must match this one.
/// </summary>
public class SwappableSampleProvider : ISampleProvider
{
    #region Fields
    /// <summary>The current input. Null means none.</summary>
    ISampleProvider? _currentInput = null;

    /// <summary>Synchronizing.</summary>
    readonly System.Threading.Lock _lock = new();
    #endregion

    #region Properties
    /// <inheritdoc />
    public WaveFormat WaveFormat { get { return _waveFormat; } }
    readonly WaveFormat _waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, 2);
    #endregion

    #region Public functions
    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="channels">Number of channels:  1 0r 2.</param>
    public SwappableSampleProvider(int channels)
    {
        if (channels != 1 && channels != 2) throw new ArgumentNullException(nameof(channels));

        _waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, channels);            
    }

    /// <summary>
    /// Sets the input source.
    /// </summary>
    /// <param name="input">New input or null to disable.</param>
    public void SetInput(ISampleProvider? input)
    {
        ArgumentNullException.ThrowIfNull(input);
        // beacuse Equals() doesn't seem to work:
        if (input.WaveFormat.GetHashCode() != WaveFormat.GetHashCode()) { throw new ArgumentException($"Invalid format {input.WaveFormat}"); }

        lock (_lock) { _currentInput = input; }
    }

    /// <summary>
    /// Reads samples from this sample provider.
    /// ISampleProvider implementation.
    /// </summary>
    /// <param name="buffer">Sample buffer.</param>
    /// <returns>Number of samples read.</returns>
    public int Read(Span<float> buffer)
    {
        if (_currentInput is null) { return 0; }

        ISampleProvider prov;
        lock (_lock) { prov = _currentInput; }

        var readBuffer = new float[buffer.Length];
        var req = buffer.Length;
        var index = 0;
        int numRead = prov.Read(readBuffer.AsSpan(0, req));
        for (int i = 0; i < numRead; i++)
        {
            buffer[index++] = readBuffer[i];
        }

        return numRead;

        // TODO2? // If no source is assigned, output silence to keep the audio device alive
        // if (source == null)
        // {
        //     Array.Clear(buffer, offset, count);
        //     return count;
        // }
        //
        // int samplesRead = source.Read(buffer, offset, count);
        //
        // // If the source ends early, pad the rest with silence so playback doesn't stop
        // if (samplesRead < count)
        // {
        //     Array.Clear(buffer, offset + samplesRead, count - samplesRead);
        // }
    }
}
#endregion
