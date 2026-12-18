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

    /// <summary>Everything internal.</summary>
    public static int SampleRate { get; set; } = 44100;

    /// <summary>NAudio doesn't publish this for their API.</summary>
    public static float MaxVolume { get; set; } = 1.0f;

    /// <summary>Maximum gain.</summary>
    public static float MaxGain { get; set; } = 5.0f;

    /// <summary>Standard formatting.</summary>
    public static string TimestampFormat { get; set; } = @"mm\.ss\.fff";

    /// <summary>Max clip size in minutes. Has a direct effect on memory usage.</summary>
    public static int MaxClipMinutes { get; set; } = 10;

    /// <summary>Stream buffer size. Readonly.</summary>
    public static int ReadBuffSize { get { return SampleRate; } }

    /// <summary>Resolution of UI. Readonly.</summary>
    public static float VolumeResolution { get { return MaxVolume / 50; } }

    /// <summary>Max clip size in samples. Has a direct effect on memory usage. Readonly.</summary>
    public static int MaxSamples { get { return MaxClipMinutes * 60 * SampleRate; } }





    // msec
    //const int MSEC_PER_SECOND = 1000;
    //const int SEC_PER_MINUTE = 60;
    public static int SnapTimeCoarse { get; set; } = 1000; // 1.0 sec
    public static int SnapTimeFine { get; set; } = 100; // 0.1 sec

    // subdivs
    // const int SUBDIVS_PER_BEAT = 8;
    // const int BEATS_PER_BAR = 4;
    // const int SUBDIVS_PER_BAR = SUBDIVS_PER_BEAT * BEATS_PER_BAR;
    public static int SnapBarCoarse { get; set; } = 32; // BEATS_PER_BAR * SUBDIVS_PER_BEAT
    public static int SnapBarFine { get; set; } = 8; // SUBDIVS_PER_BEAT

    // samples
    public static int SnapSampleCoarse { get; set; } = 10000;
    public static int SnapSampleFine { get; set; } = 1000;

}
