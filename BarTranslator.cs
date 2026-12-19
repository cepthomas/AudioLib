using System;
using System.Collections.Generic;
using System.Linq;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

/// <summary>
/// Translator for music time. 0-based - not traditional 1-based (TODOharm support?).
/// Format is bar.beat.subbeat - e.g., 1.1.1 or 4.3.2.
/// </summary>
internal class BarTranslator : ITranslator
{
    #region Fields
    /// <summary>Determined by Tempo.</summary>
    double _samplesPerSubbeat = 0;
    #endregion

    #region Constants
    /// <summary>Arbitrary limit.</summary>
    const int MAX_BARS = 1000;

    /// <summary>Midi resolution. Oddly, this matches MidiLib.</summary>
    const int SUBBEATS_PER_BEAT = 8;

    /// <summary>Standard 4/4 time.</summary>
    const int BEATS_PER_BAR = 4;

    /// <summary>Convenience.</summary>
    const int SUBBEATS_PER_BAR = SUBBEATS_PER_BEAT * BEATS_PER_BAR;
    #endregion

    #region Properties
    /// <inheritdoc />
    public double Tempo
    {
        set
        {
            double secPerBeat = 1.0 / value * 60;
            double smplPerBeat = AudioLibConfig.SampleRate * secPerBeat;
            _samplesPerSubbeat = smplPerBeat / SUBBEATS_PER_BEAT;
        }
    }
    #endregion

    #region Public functions
    /// <inheritdoc />
    public int Parse(string input)
    {
        int sample = -1; 
        try
        {
            int bar = 0, beat = 0, subbeat = 0;
            var parts = input.SplitByToken(".");
            if (parts.Count > 0) { bar = int.Parse(parts[0]); }
            if (parts.Count > 1) { beat = int.Parse(parts[1]); }
            if (parts.Count > 2) { subbeat = int.Parse(parts[2]); }

            var valid =
                bar >= 0 && bar < MAX_BARS &&
                beat >= 0 && beat < BEATS_PER_BAR &&
                subbeat >= 0 && subbeat < SUBBEATS_PER_BEAT;

            if (!valid) throw new ArgumentException($"Invalid input [{input}]");

            int tsubbeat = bar * SUBBEATS_PER_BAR + beat * SUBBEATS_PER_BEAT + subbeat;
            sample = (int)(_samplesPerSubbeat * tsubbeat);
        }
        catch { } // Bad input.

        return sample;
    }

    /// <inheritdoc />
    public string Format(int sample)
    {
        if (sample >= 0)
        {
            var (bar, beat, subbeat, totalsub) = SampleToBar(sample);
            return $"{bar}.{beat:0}.{subbeat:0}";
        }
        else
        {
            return "Invalid sample";
        }
    }

    /// <inheritdoc />
    public int Snap(int sample, SnapType snap)
    {
        var res = SampleToBar(sample);

        var subbeat = snap switch
        {
            SnapType.Coarse => MathUtils.Clamp(res.totalsub, AudioLibConfig.SnapBarCoarse, true),
            SnapType.Fine => MathUtils.Clamp(res.totalsub, AudioLibConfig.SnapBarFine, true),
            _ => res.totalsub,
        };

        sample = (int)(_samplesPerSubbeat * subbeat);

        return sample;
    }
    #endregion

    #region Private functions
    /// <summary>
    /// 
    /// </summary>
    /// <param name="sample"></param>
    /// <returns></returns>
    (int bar, int beat, int subbeat, int totalsub) SampleToBar(int sample)
    {
        int totalSubbeat = (int)Math.Round(sample / _samplesPerSubbeat, 0);

        int res = totalSubbeat;
        int bar = res / SUBBEATS_PER_BAR;
        res -= bar * SUBBEATS_PER_BAR;
        int beat = res / SUBBEATS_PER_BEAT;
        res -= beat * SUBBEATS_PER_BEAT;

        return (bar, beat, res, totalSubbeat);
    }
    #endregion
}
