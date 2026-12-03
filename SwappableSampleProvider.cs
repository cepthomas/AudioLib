using System;
using System.Collections.Generic;
using NAudio.Wave;


namespace Ephemera.AudioLib;

/// <summary>
/// Sample provider that supports hot swapping of input. Mainly used to supply input to
/// WaveOut which doesn't like having its input switched.
/// Takes stereo or mono input, output is always stereo.
/// </summary>
public class SwappableSampleProvider : ISampleProvider
{
    #region Fields
    /// <summary>The current input. Null means none.</summary>
    ISampleProvider? _currentInput = null;
    #endregion

    #region Properties
    // /// <summary>ISampleProvider implementation.</summary>
    // public WaveFormat WaveFormat { get { return _waveFormat; } }
    #endregion

    // WaveFormat _waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, 2);

    public WaveFormat WaveFormat { get; }

    public SwappableSampleProvider(WaveFormat waveFormat, ISampleProvider initialSource = null)
    {
        WaveFormat = waveFormat ?? throw new ArgumentNullException(nameof(waveFormat));
        if (initialSource != null)
        {
            SetSource(initialSource);
        }
    }



    #region Public functions
    /// <summary>
    /// Sets the input source.
    /// </summary>
    /// <param name="input">New input or null to disable.</param>
    public void SetInput(ISampleProvider? input)
    {
        if (newSource != null && !newSource.WaveFormat.Equals(WaveFormat))
        {
            throw new ArgumentException($"WaveFormat mismatch. Expected {WaveFormat}, got {newSource.WaveFormat}.");
        }



        lock (this)
        {
            _currentInput = input;
            _waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, input.WaveFormat.Channels);
        }

        // Everything is good.
        //if (_currentInput is not null)
        //{
        //    AudioUtils.Rewind(_currentInput);
        //}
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
        lock (this)
        {
            prov = _currentInput;
        }

        var readBuffer = new float[buffer.Length];

        if (prov.WaveFormat.Channels == 1)
        {
            // Convert mono into stereo. Borrowed from MonoToStereoSampleProvider:
            var req = buffer.Length / 2;
            var index = 0;
            var sread = prov.Read(readBuffer.AsSpan(0, req));
            for (var n = 0; n < sread; n++)
            {
                buffer[index++] = readBuffer[n]; // L
                buffer[index++] = readBuffer[n]; // R
            }
            return sread * 2;
        }
        else // Stereo - as is.
        {
            var req = buffer.Length;
            var index = 0;
            int sread = prov.Read(readBuffer.AsSpan(0, req));
            for (int i = 0; i < sread; i++)
            {
                buffer[index++] = readBuffer[i];
            }
            return sread;
        }

        // // If no source is assigned, output silence to keep the audio device alive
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
