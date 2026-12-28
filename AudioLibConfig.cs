using System;
using System.Collections.Generic;
using System.Drawing;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

/// <summary>Library options. Client can adjust, carefully. TODO serialize, user edit.</summary>
public sealed class AudioLibConfig
{
    /// <summary>Supported types. Standard windows file type format.</summary>
    public static string AudioFileTypes { get; set; } = "*.wav;*.mp3;*.m4a;*.flac;*.txt";

    /// <summary>Used consistently internally.</summary>
    public static int SampleRate { get; set; } = 44100;

    // /// <summary>NAudio doesn't publish this for their API.</summary>
    // public static float MaxVolume { get; set; } = 1.0f;

    // /// <summary>Maximum gain.</summary>
    // public static float MaxGain { get; set; } = 5.0f;

    /// <summary>Standard formatting.</summary>
    public static string TimestampFormat { get; set; } = @"mm\.ss\.fff";

    /// <summary>Max clip size in minutes. Has a direct effect on memory usage.</summary>
    public static int MaxClipMinutes { get; set; } = 10;

    /// <summary>Stream buffer size. Readonly.</summary>
    public static int ReadBuffSize { get { return SampleRate; } }

    // /// <summary>Resolution of UI. Readonly.</summary>
    // public static float VolumeResolution { get { return MaxVolume / 50; } }

    // /// <summary>Max clip size in samples. Has a direct effect on memory usage. Readonly.</summary>
    // public static int MaxSamples { get { return MaxClipMinutes * 60 * SampleRate; } }

    #region Snap parameters
    /// <summary>Snap for time converter. 1.0 sec</summary>
    public static int SnapTimeCoarse { get; set; } = 1000;

    /// <summary>Snap for time converter. 0.1 sec</summary>
    public static int SnapTimeFine { get; set; } = 100;

    /// <summary>Snap for bar converter. BEATS_PER_BAR * SUBDIVS_PER_BEAT = 4 * 8.</summary>
    public static int SnapBarCoarse { get; set; } = 32;

    /// <summary>Snap for bar converter. SUBDIVS_PER_BEAT = 8.</summary>
    public static int SnapBarFine { get; set; } = 8;

    /// <summary>Snap for sample converter. Number of samples.</summary>
    public static int SnapSampleCoarse { get; set; } = 10000;

    /// <summary>Snap for sample converter. Number of samples.</summary>
    public static int SnapSampleFine { get; set; } = 1000;
    #endregion
}
