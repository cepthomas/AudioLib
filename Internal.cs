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




    #region Types

    /// <summary>Define one band in the table. Each band contains the same number of pixels.</summary>
    /// <param name="StartValue">Starting value in client units.</param>
    /// <param name="Label"></param>
    internal record struct CurveBand(int StartValue, string Label);

    /// <summary>Mapped point per pixel.</summary>
    /// <param name="Value">Client value.</param>
    /// <param name="Volume">Corresponding real volume.</param>
    /// <param name="Label">Point label.</param>
    internal record struct CurvePoints(int Value, float Volume, string Label);
    #endregion

    #region Builtin curves
    static readonly CurveBand[] LinearTable =
    [
        new (0,   "---"),
        new (20,  ""),
        new (40,  ""),
        new (60,  ""),
        new (80,  ""),
        new (100, ""),
        new (200, ""),
        new (300, ""),
        new (400, "***"),
    ];

    static readonly CurveBand[] DbTable =
    [
        new(NINF, "-∞"),
        new(-40,  "-40"),
        new(-30,  "-30"),
        new(-20,  "-20"),
        new(-10,  "-10"),
        new( -5,  "-5"),
        new(  0,  "-0-"),
        new( +5,  "+5"),
        new(+10,  "+10"),
    ];
    #endregion



    /// <summary>Create an approximation of the response curve.</summary>
    /// <param name="taper">Log or linear</param>
    /// <param name="size">Arbitrary number of points - usually size of containing control</param>
    /// <returns>Tuple of the points, and labels for the bands</returns>
    internal static (List<CurvePoints> points, List<string> labels) BuildTable(Taper taper, int size)
    {
        var bands = taper == Taper.Log ? DbTable : LinearTable;

        // Calced table.
        var points = new List<CurvePoints>();
        // Labels.
        var labels = new List<string>();

        // Insert a quiet zone at the bottom.
        int zeroSize = 10;
        for (int i = 0; i < zeroSize; i++)
        {
            points.Add(new(NINF, 0.0f, "-∞"));
        }

        // Do the bands.
        int numBands = bands.Length - 1;
        int pixPerBand = (size - zeroSize) / numBands;
        int bandNum = 0;
        while (bandNum < numBands && points.Count < size)
        {
            var thisBand = bands[bandNum];
            var nextBand = bands[bandNum + 1];
            labels.Add(thisBand.Label);
            for (int i = 0; i < pixPerBand; i++)
            {
                if (i == NINF)
                {
                    points.Add(new(NINF, 0.0f, "-∞"));
                }
                else
                {
                    float val = MathUtils.Map((float)i, 0, pixPerBand, thisBand.StartValue, nextBand.StartValue);
                    var ival = (int)Math.Round(val);
                    if (taper == Taper.Log)
                    {
                        points.Add(new(ival, DbToVolume(val), FormatDb(val)));
                    }
                    else
                    {
                        points.Add(new(ival, val, $"{ival}"));
                    }
                }
            }

            bandNum++;
        }

        return (points, labels);
    }


}
