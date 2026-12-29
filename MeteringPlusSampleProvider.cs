using System;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Ephemera.AudioLib;

/// <summary>
/// Simple SampleProvider that passes through audio unchanged and raises
/// an event every n samples with the maximum sample value from the period
/// for metering purposes
/// </summary>
public class MeteringPlusSampleProvider : ISampleProvider
{
    #region Fields
    /// <summary>The input.</summary>
    readonly ISampleProvider _source;

    /// <summary>Max in recent buffer.</summary>
    readonly float[] _peaks;

    /// <summary>RMS in recent buffer.</summary>
    readonly float[] _rms;

    /// <summary>xx.</summary>
    int _sampleCount;

    /// <summary>Create statically to avoid using GC in Read().</summary>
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
        _peaks = new float[_source.WaveFormat.Channels];
        _rms = new float[_source.WaveFormat.Channels];
        SamplesPerNotification = _source.WaveFormat.SampleRate / 10;
        
        _args = new StreamVolumeEventArgs() { Peaks = _peaks, RMS = _rms };

        // _waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, _channels);            
    }

    /// <inheritdoc />
    /// <remarks>Reads samples from this sample provider.</remarks>
    public int Read(Span<float> buffer)
    {
        // TODO1 float MathUtils.RMS(float[] inputArray)

        // Drain the source.
        int numRead = _source.Read(buffer);

        // Is anyone listening?
        if (StreamVolume != null)
        {
            int channels = _source.WaveFormat.Channels;

            // Iterate each sample.
            for (int index = 0; index < numRead; index += channels)
            {
                // Iterate each channel in sample.
                for (int channel = 0; channel < channels; channel++)
                {
                    float sampleValue = Math.Abs(buffer[index + channel]);
                    _peaks[channel] = Math.Max(_peaks[channel], sampleValue);
                }
                _sampleCount++;

                if (_sampleCount >= SamplesPerNotification)
                {
                    StreamVolume(this, _args);
                    _sampleCount = 0;
                    Array.Clear(_peaks, 0, channels);
                    Array.Clear(_rms, 0, channels);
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
    /// <summary>Peak values, one for each channel.</summary>
    public float[]? Peaks { get; set; }
}
