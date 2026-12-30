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

    // /// <summary>Synchronizing.</summary>
    // readonly System.Threading.Lock _lock = new();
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
    /// <param name="channels">Number of channels: 1 0r 2.</param>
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

        // lock (_lock) { _currentSource = source; }
        System.Threading.Volatile.Write(ref _currentSource, source);
    }

    /// <inheritdoc />
    /// <remarks>Reads samples from this sample provider.</remarks>
    public int Read(Span<float> buffer)
    {
        if (_currentSource is null) { return 0; }

        int numRead = _currentSource.Read(buffer);

        // TODO2?? Keep output alive with silence if the selected source reaches EOF.
        if (numRead < buffer.Length)
        {
            //Array.Clear(buffer, offset + numRead, count - numRead);
        }

        // ISampleProvider prov;
        // lock (_lock) { prov = _currentSource; }
        // var readBuffer = new float[buffer.Length]; // TO-DO1 create once then just clear - avoid GC
        // var req = buffer.Length;
        // var index = 0;
        // int numRead = prov.Read(readBuffer.AsSpan(0, req));
        // for (int i = 0; i < numRead; i++)
        // {
        //     buffer[index++] = readBuffer[i];
        // }

        return numRead;
    }


    // public int ActiveIndex => Volatile.Read(ref _activeIndex);

    // public void Select(int index)
    // {
    //     if ((uint)index >= (uint)_sources.Length)
    //         throw new ArgumentOutOfRangeException(nameof(index), "Index must be 0, 1, or 2.");

    //     Volatile.Write(ref _activeIndex, index);
    // }

    // public int Read(float[] buffer, int offset, int count)
    // {
    //     int index = Volatile.Read(ref _activeIndex);
    //     int read = _sources[index].Read(buffer, offset, count);

    //     // Keep output alive with silence if the selected source reaches EOF
    //     if (read < count)
    //     {
    //         Array.Clear(buffer, offset + read, count - read);
    //     }

    //     return count;
    // }

}
#endregion
