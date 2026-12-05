using System;
using System.Collections.Generic;
using NAudio.Wave;


namespace Ephemera.AudioLib;

/// <summary>
/// Sample provider that supports hot swapping of input. Mainly used to supply input to
/// WaveOut which doesn't like having its input switched.
/// </summary>
public class SwappableSampleProvider : ISampleProvider  //TODO1 Make this like AudioFileReader?
{
    #region Fields
    /// <summary>The current input. Null means none.</summary>
    ISampleProvider? _currentInput = null;
    #endregion

    #region Properties
    /// <inheritdoc />
    public WaveFormat WaveFormat { get { return _waveFormat; } }
    WaveFormat _waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, 2);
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
        if (input == null) throw new ArgumentNullException(nameof(input));

        if (!input.WaveFormat.Equals(WaveFormat))
        {
            throw new ArgumentException($"Invalid format {WaveFormat}");
        }

        //var bab = input.WaveFormat != WaveFormat;
        //if (input.WaveFormat != WaveFormat)
        //{
        //    throw new ArgumentException($"Invalid format {WaveFormat}");
        //}

        //public override bool Equals(object obj)
        //var other = input.WaveFormat;


        //var bb = input.WaveFormat.waveFormatTag == WaveFormat.waveFormatTag &&
        var bb =
        //input.WaveFormat.WaveFormatTag == WaveFormat.WaveFormatTag &&
        input.WaveFormat.Channels == WaveFormat.Channels &&
        input.WaveFormat.SampleRate == WaveFormat.SampleRate &&
        input.WaveFormat.AverageBytesPerSecond == WaveFormat.AverageBytesPerSecond &&
        input.WaveFormat.BlockAlign == WaveFormat.BlockAlign &&
        input.WaveFormat.BitsPerSample == WaveFormat.BitsPerSample;






        lock (this) { _currentInput = input; }
    }


    //return waveFormatTag == other.waveFormatTag &&
    //channels == other.channels &&
    //sampleRate == other.sampleRate &&
    //averageBytesPerSecond == other.averageBytesPerSecond &&
    //blockAlign == other.blockAlign &&
    //bitsPerSample == other.bitsPerSample;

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
        lock (this) { prov = _currentInput; }

        var readBuffer = new float[buffer.Length];
        var req = buffer.Length;
        var index = 0;
        int numRead = prov.Read(readBuffer.AsSpan(0, req));
        for (int i = 0; i < numRead; i++)
        {
            buffer[index++] = readBuffer[i];
        }

        return numRead;

        // TODO1? // If no source is assigned, output silence to keep the audio device alive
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
