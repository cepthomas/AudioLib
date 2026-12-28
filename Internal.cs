using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

/// <summary>Helper.</summary>
internal static class Translator
{
    /// <summary>Make me a translator.</summary>
    /// <param name="mode">Which flavor.</param>
    /// <returns>New translator.</returns>
    internal static ITranslator Create(WaveSelectionMode mode)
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
    //internal const float MIN_DB = -60.0f;
    //internal const float MAX_DB = +10.0f;

    //internal const float MIN_LIN = 0.0f;
    //internal const float MAX_LIN = 3.0f;




    /// <summary>Used for negative infinity.</summary>
    internal const int NINF = int.MinValue;



    /// <summary>Converts a slider position in dB to the linear gain.</summary>
    internal static float DbToVolume(float db)
    {
        //db = MathUtils.Constrain(db, MIN_DB, MAX_DB);
        return (float)Math.Pow(10.0f, db / 20.0f);
    }

    /// <summary>Inverse of DbToVolume().</summary>
    internal static float VolumeToDb(float vol)
    {
        var db = (float)Math.Log10(vol) * 20.0;
        //db = MathUtils.Constrain(db, MIN_DB, MAX_DB);
        return (float)db;
    }

    /// <summary>The volume readout ("-12.0 dB", or "Mute" at the bottom of the range).</summary>
    internal static string FormatDb(float db)
    {
        return db == NINF ? "Mute" : $"{db:F2} dB";
    }
}
