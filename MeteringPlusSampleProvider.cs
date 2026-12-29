using System;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Ephemera.AudioLib;

/// <summary>
/// TODO1 averaging, damping, peak/hold. For now, simple average.
/// Simple SampleProvider that passes through audio unchanged and raises
/// an event every n samples with the maximum sample value from the period
/// for metering purposes
/// </summary>
public class MeteringPlusSampleProvider : ISampleProvider
{
    #region Fields
    /// <summary>The input.</summary>
    readonly ISampleProvider _source;

    readonly float[] _maxSamples;
    int _sampleCount;
    readonly int _channels;
    readonly StreamVolumeEventArgs _args;

    #endregion

    #region Properties
    /// <inheritdoc />
    public WaveFormat WaveFormat => _source.WaveFormat;

    /// <summary>Number of Samples per notification.</summary>
    public int SamplesPerNotification { get; set; }
    #endregion

    #region Events
    /// <summary>Raised periodically to inform the user of the max volume.</summary>
    public event EventHandler<StreamVolumeEventArgs>? StreamVolume;
    #endregion

    #region Public functions
    /// <summary>
    /// Constructor. Raises 10 stream volume events per second
    /// </summary>
    /// <param name="source">source sampler provider</param>
    /// <param name="samplesPerNotification">Number of samples between notifications</param>
    public MeteringPlusSampleProvider(ISampleProvider source)
    {
        if (source is null) throw new ArgumentNullException(nameof(source));

        _source = source;
        _channels = _source.WaveFormat.Channels;
        _maxSamples = new float[_channels];
        SamplesPerNotification = _source.WaveFormat.SampleRate / 10;
        
        // create objects up front giving GC little to do in Read().
        _args = new StreamVolumeEventArgs() { MaxSampleValues = _maxSamples };

        // _waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, _channels);            
    }

    /// <inheritdoc />
    /// <remarks>Reads samples from this sample provider.</remarks>
    public int Read(Span<float> buffer)
    {
        // if (_currentSource is null) { return 0; }

        // ISampleProvider prov;
        // lock (_lock) { prov = _currentSource; }

        // var readBuffer = new float[buffer.Length]; //TODO1 create once then just clear - avoid GC
        // var req = buffer.Length;
        // var index = 0;
        // int numRead = prov.Read(readBuffer.AsSpan(0, req));
        // for (int i = 0; i < numRead; i++)
        // {
        //     buffer[index++] = readBuffer[i];
        // }

        // return numRead;

        // Drain the source.
        int numRead = _source.Read(buffer);

        if (StreamVolume != null)
        {
            for (int index = 0; index < numRead; index += _channels)
            {
                for (int channel = 0; channel < _channels; channel++)
                {
                    float sampleValue = Math.Abs(buffer[index + channel]);
                    _maxSamples[channel] = Math.Max(_maxSamples[channel], sampleValue);
                }
                _sampleCount++;
                if (_sampleCount >= SamplesPerNotification)
                {
                    StreamVolume(this, _args);
                    _sampleCount = 0;
                    Array.Clear(_maxSamples, 0, _channels);
                }
            }
        }

        return numRead;
    }
}
#endregion

/// <summary>Event args for aggregated stream volume.</summary>
public class StreamVolumeEventArgs : EventArgs
{
    /// <summary>Max sample values array (one for each channel)</summary>
    public float[]? MaxSampleValues { get; set; }
}
