using System;
using System.Collections.Generic;
using System.Drawing;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

#region Types
/// <summary>How to handle stereo files. None means use original.</summary>
public enum StereoCoercion { None, Left, Right, Mono }

/// <summary>How to select.</summary>
public enum WaveSelectionMode { Bar, Time, Sample };

/// <summary>How to snap.</summary>
public enum SnapType { None, Fine, Coarse };

/// <summary>Library error.</summary>
public class AudioLibException(string message) : Exception(message) { }
#endregion

/// <summary>Helper.</summary>
public static class Translator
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
