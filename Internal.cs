using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using Ephemera.NBagOfTricks;

[assembly: InternalsVisibleTo("Ephemera.AudioLib.Test")]

namespace Ephemera.AudioLib;

/// <summary>Helper.</summary>
internal static class Translator
{
    /// <summary>Make me a translator.</summary>
    /// <param name="mode">Which flavor.</param>
    /// <returns>New translator.</returns>
    public static ITranslator Create(WaveSelectionMode mode)
    {
        return mode switch
        {
            WaveSelectionMode.Time => new TimeTranslator(),
            WaveSelectionMode.Bar => new BarTranslator(),
            WaveSelectionMode.Sample => new SampleTranslator(),
            _ => throw new NotImplementedException(),
        };
    }
}

/// <summary>Utilities for manipulating volume.
/// Perceived loudness is logarithmic, so a dB slider gives equal audible change
/// for equal slider travel; the bottom is treated as mute.
/// </summary>
internal static class VolumeOps
{
    public const double MIN_VOLUME_DB = -60;
    public const double MAX_VOLUME_DB = +10;

    public const double MIN_VOLUME_LIN = 0.0;
    public const double MAX_VOLUME_LIN = 3.0;

    /// <summary>Converts a slider position in dB to the linear gain.</summary>
    public static double DbToVolume(double db)
    {
        db = MathUtils.Constrain(db, MIN_VOLUME_DB, MAX_VOLUME_DB);
        return Math.Pow(10.0, db / 20.0);
    }

    /// <summary>Inverse of DbToVolume().</summary>
    public static double VolumeToDb(double vol)
    {
        var db = Math.Log10(vol) * 20.0;
        db = MathUtils.Constrain(db, MIN_VOLUME_DB, MAX_VOLUME_DB);
        return db;
    }

    /// <summary>The volume readout ("-12.0 dB", or "Mute" at the bottom of the range).</summary>
    public static string FormatDb(double db)
    {
        return db <= MIN_VOLUME_DB ? "Mute" : $"{db:F2} dB";
    }
}
