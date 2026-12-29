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
    ISampleProvider? _currentSource = null;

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
    /// <param name="source">New source or null to disable.</param>
    public void SetInput(ISampleProvider? source)
    {
        ArgumentNullException.ThrowIfNull(source);
        // TODO beacuse Equals() doesn't seem to work:
        if (source.WaveFormat.GetHashCode() != WaveFormat.GetHashCode()) { throw new ArgumentException($"Invalid format {source.WaveFormat}"); }

        lock (_lock) { _currentSource = source; }
    }

    /// <inheritdoc />
    /// <remarks>Reads samples from this sample provider.</remarks>
    public int Read(Span<float> buffer)
    {
        if (_currentSource is null) { return 0; }

        ISampleProvider prov;
        lock (_lock) { prov = _currentSource; }

        var readBuffer = new float[buffer.Length]; // TODO1 create once then just clear - avoid GC
        var req = buffer.Length;
        var index = 0;
        int numRead = prov.Read(readBuffer.AsSpan(0, req));
        for (int i = 0; i < numRead; i++)
        {
            buffer[index++] = readBuffer[i];
        }

        return numRead;
    }
}
#endregion
