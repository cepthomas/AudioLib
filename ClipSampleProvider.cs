using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Numerics.Tensors;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using Ephemera.NBagOfTricks;

// TODO1 ClipSampleProvider should handle stereo. Then use in Wavicler and ClipPlayer...

namespace Ephemera.AudioLib;

/// <summary>
/// Provider that encapsulates a client supplied audio data subset. When constructed, it reads in the
/// entire file. Does sample rate conversion if needed.
/// Mono output only - coerces stereo input per client call.
/// </summary>
public class ClipSampleProvider : ISampleProvider
{
    #region Fields
    /// <summary>The full buffer from source.</summary>
    readonly float[] _vals = [];
    #endregion

    #region Properties
    /// <inheritdoc />
    public WaveFormat WaveFormat { get; } // = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, 1);

    /// <summary>Overall gain applied to all samples.</summary>
    public float Gain { get; set; } = 1.0f;

    /// <summary>The number of samples per channel.</summary>
    public int SamplesPerChannel { get { return _vals.Length; } }

    /// <summary>The total time.</summary>
    public TimeSpan TotalTime { get { return TimeSpan.FromMilliseconds((int)(1000.0f * _vals.Length / WaveFormat.SampleRate)); } }

    /// <summary>Where we are in the buffer.</summary>
    public int SampleIndex
    {
       get { return _sampleIndex; }
       set { _sampleIndex = _vals.Length > 0 ? MathUtils.Constrain(value, 0, _vals.Length - 1) : 0; }
    }
    int _sampleIndex = 0;

    /// <summary>The current time.</summary>
    public TimeSpan CurrentTime { get { return TimeSpan.FromMilliseconds((int)(1000.0f * _sampleIndex / WaveFormat.SampleRate)); } }

    ///// <summary>Selection start sample.</summary>
    //public int SelStart { get; set; } = 0;

    ///// <summary>Selection length in samples. 0 means to the end.</summary>
    //public int SelLength { get; set; } = 0;




    //MathUtils.Constrain(SelStart + SelLength, 0, _vals.Length) :
    //_vals.Length;

    /// <summary>Current user selection.</summary>
    public ClipSelection Selection { get { return _sel; } set { _sel = value; } }
    ClipSelection _sel = new();// Selection.NONE;


    /// <summary>Original file name if available.</summary>
    public string? FileName { get; init; } = null;
    
    /// <summary>Original file was modified.</summary>
    public bool Resampled { get; init; } = false;
    #endregion

    #region Events

    #endregion

    #region Constructors
    /// <summary>
    /// Constructor from a sample provider, usually AudioFileReader.
    /// Splits or merges stereo per client request.
    /// </summary>
    /// <param name="source">Source provider to use.</param>
    /// <param name="mode">How to handle stereo files.</param>
    public ClipSampleProvider(ISampleProvider source, StereoCoercion mode)
    {
        ISampleProvider prov = (source.WaveFormat.Channels, mode) switch
        {
            // Mono, read as is.
            (1, _) => source,
            // Stereo, read as is.
            (2, StereoCoercion.None) => source,
            (2, StereoCoercion.Mono) => new StereoToMonoSampleProvider(source) { LeftVolume = 0.5f, RightVolume = 0.5f },
            (2, StereoCoercion.Left) => new StereoToMonoSampleProvider(source) { LeftVolume = 1.0f, RightVolume = 0.0f },
            (2, StereoCoercion.Right) => new StereoToMonoSampleProvider(source) { LeftVolume = 0.0f, RightVolume = 1.0f },
            (_, _) => throw new AudioLibException($"Unsupported number of channels: {source.WaveFormat.Channels}")
        };

        // Maybe resample.
        if (prov.WaveFormat.SampleRate != AudioLibConfig.SampleRate)
        {
            prov = new WdlResamplingSampleProvider(prov, AudioLibConfig.SampleRate);
            Resampled = true;
        }

        // Read into memory.
        _vals = AudioUtils_XXX.ReadAll(prov);
        WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, prov.WaveFormat.Channels);
    }

    /// <summary>
    /// Constructor from a file. Splits/merges stereo per client.
    /// </summary>
    /// <param name="fn">File to use.</param>
    /// <param name="mode">How to handle stereo files.</param>
    public ClipSampleProvider(string fn, StereoCoercion mode) : this(new AudioFileReader(fn), mode)
    {
        FileName = fn;
    }

    /// <summary>
    /// Constructor from a supplied buffer. One channel, support stereo?
    /// </summary>
    /// <param name="vals">The data to use.</param>
    public ClipSampleProvider(List<float> vals)
    {
        _vals = [.. vals];
        WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(AudioLibConfig.SampleRate, 1);
    }
    #endregion

    #region Public functions
    /// <summary>
    /// Reads samples from this sample provider. Honors user selection if specified.
    /// </summary>
    /// <param name="buffer">Sample buffer.</param>
    /// <returns>Number of samples read.</returns>
    public int Read(Span<float> buffer)
    {
        int numRead = 0;
        var sel = _sel.Valid ? _sel : new(0, _vals.Length);

        //int end = _sel is null ? _vals.Length : _sel.Start;


        //// Is it a specific selection? Find the end.
        //int end = Sel.Start >= 0 && Sel.Length > 0 ?
        //    MathUtils.Constrain(Sel.Start + Sel.Length, 0, _vals.Length) :
        //    _vals.Length;
        //Selection sel = Sel ?? new(0, _vals.Length);

        // Read area of interest.
        long numToRead = Math.Min(buffer.Length, sel.End - _sampleIndex);
        for (int n = 0; n < numToRead; n++)
        {
            buffer[n] = _vals[_sampleIndex] * Gain;
            numRead++;
            _sampleIndex++;
        }

        return numRead;
    }

    /// <summary>
    /// Go back jack to start of selection.
    /// </summary>
    public void Rewind()
    {
        ClipSelection sel = _sel ?? new(0, _vals.Length);
        SampleIndex = sel.Start;
    }

    /// <summary>
    /// For humans.
    /// </summary>
    public override string ToString()
    {
        var fn = FileName ?? "None";
        var rsmpl = Resampled ? "Resampled" : "";
        return $"{fn} {SamplesPerChannel} {TotalTime} {rsmpl}";
    }
    #endregion
}
