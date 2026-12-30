using System;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace Ephemera.AudioLib;

/// <summary>
/// Simple SampleProvider that passes through audio unchanged and raises
/// 10 events per second for metering purposes.
/// Single channel only.
/// Based on MeteringSampleProvider.
/// </summary>
public class RunningMetricsSampleProvider : ISampleProvider
{
    #region Fields
    /// <summary>The input.</summary>
    readonly ISampleProvider _source;

    // /// <summary>Number of Samples per notification.</summary>
    // int SamplesPerNotification { get; set; }

    // /// <summary>Max in recent buffer.</summary>
    // readonly float _peak;

    // /// <summary>Running average.</summary>
    // readonly float _average;

    // /// <summary>Running RMS.</summary>
    // readonly float _rms;

    /// <summary>Create statically to avoid using GC ops in Read().</summary>
    readonly RunningMetricsEventArgs _args;
    #endregion

    #region Properties
    /// <inheritdoc />
    public WaveFormat WaveFormat { get; } = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, 1);
    #endregion

    #region Events
    /// <summary>Raised periodically to inform the user about what's happening.</summary>
    public event EventHandler<RunningMetricsEventArgs>? RunningMetrics;
    #endregion

    #region Public functions
    /// <summary>
    /// Constructor.
    /// </summary>
    /// <param name="source">Source provider</param>
    public RunningMetricsSampleProvider(ISampleProvider source)
    {
        if (source is null) throw new ArgumentNullException(nameof(source));
        if (source.WaveFormat.Channels != 1) throw new AudioLibException($"Must be single channel");
        if (source.WaveFormat.SampleRate != AudioLibConfig.SampleRate) throw new AudioLibException($"Invalid sample rate");

        _source = source;
        // _peaks = new float[_source.WaveFormat.Channels];
        // _rms = new float[_source.WaveFormat.Channels];
        // SamplesPerNotification = _source.WaveFormat.SampleRate / 10;
        
        _args = new RunningMetricsEventArgs();// { Peaks = _peaks, RMS = _rms };

        // _waveFormat = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, _channels);            
    }

    /// <inheritdoc />
    /// <remarks>Reads samples from this sample provider.</remarks>
    public int Read(Span<float> buffer)
    {
        // Pass the source as is.
        int numRead = _source.Read(buffer);

        // Add metrics. Is anyone listening?
        if (RunningMetrics is not null)
        {
            int samplesPerNotif = WaveFormat.SampleRate / 10;
            int numSamples = 0;
            float peak = 0.0f;
            float average = 0.0f;
            float rms = 0.0f;

            // Iterate each sample.
            for (int index = 0; index < numRead; index++)
            {
                float val = Math.Abs(buffer[index]);
                peak = Math.Max(peak, val);
                average += (val - average) / numSamples;
                rms += ((float)Math.Pow(val, 2) - rms) / numSamples;
                numSamples++;

                if (numSamples >= samplesPerNotif)
                {
                    _args.NumSamples = numSamples;
                    _args.Peak = peak;
                    _args.Average = average;
                    _args.RMS = (float)Math.Sqrt(rms);
                    RunningMetrics(this, _args);

                    // Reset for next iteration.
                    numSamples = 0;
                    peak = 0.0f;
                    average = 0.0f;
                    rms = 0.0f;
                }
            }
        }

        return numRead;
    }
}
#endregion


/// <summary>What is happening.</summary>
public class RunningMetricsEventArgs : EventArgs
{
    /// <summary>Peak value.</summary>
    public int NumSamples { get; set; }

    /// <summary>Peak value.</summary>
    public float Peak { get; set; }

    /// <summary>Simple average.</summary>
    public float Average { get; set; }

    /// <summary>RMS.</summary>
    public float RMS { get; set; }
}
