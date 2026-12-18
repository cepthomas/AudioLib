using System;
using System.Collections.Generic;
using System.Linq;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

// Uses: Bar.Beat.Subdivision (e.g., 1.1.1 or 4.3.2).


/// <summary>Translator for music time. 0-based - not traditional 1-based.</summary>
internal class BarTranslator : ITranslator
{
    #region Constants
    // Arbitrary limit.
    const int MAX_BARS = 1000;
    // Midi resolution. TODO1-harm with MidiLib? Option for 1-based?
    const int SUBBEATS_PER_BEAT = 8;
    // Standard 4/4 time.
    const int BEATS_PER_BAR = 4;
    // Convenience.
    const int SUBBEATS_PER_BAR = SUBBEATS_PER_BEAT * BEATS_PER_BAR;
    #endregion

    #region Properties
    /// <inheritdoc />
    public double BPM { get; set; } = 90;
    #endregion

    #region Public functions
    /// <inheritdoc />
    public int Snap(int sample, SnapType snap)
    {
        var res = SampleToBar(sample);

        var subbeat = snap switch
        {
            SnapType.Coarse => MathUtils.Clamp(res.totalsub, AudioLibConfig.SnapBarCoarse, true),
            SnapType.Fine => MathUtils.Clamp(res.totalsub, AudioLibConfig.SnapBarFine, true),
            _ => res.totalsub, // subbeat
        };

        return SubbeatToSample(subbeat);
    }

    /// <inheritdoc />
    public int Parse(string input)
    {
        var parts = input.Split(".").ToList();
        // while (parts.Count < 3) parts.Add(".0"); // pad

        int bar = 0;
        int beat = 0;
        int subbeat = 0;

        int tsubbeat = -1;
        try
        {
            if (parts.Count > 0) { bar = int.Parse(parts[0]); }
            if (parts.Count > 1) { beat = int.Parse(parts[1]); }
            if (parts.Count > 2) { subbeat = int.Parse(parts[2]); }

            var valid =
                bar >= 0 && bar < MAX_BARS &&
                beat >= 0 && beat < BEATS_PER_BAR &&
                subbeat >= 0 && subbeat < SUBBEATS_PER_BEAT;

            tsubbeat = valid ? bar * SUBBEATS_PER_BAR + beat * SUBBEATS_PER_BEAT + subbeat : -1;
        }
        catch
        {
            // Bad parse.
        }

        return (tsubbeat >= 0) ? SubbeatToSample(tsubbeat) : -1;
    }

    /// <inheritdoc />
    public string Format(int sample)
    {
        if (sample >= 0)
        {
            var (bar, beat, subbeat, _) = SampleToBar(sample);
            return $"{bar}.{beat:0}.{subbeat:0}";
        }
        else
        {
            return "Invalid sample";
        }
    }
    #endregion

    #region Private functions
    /// <summary>
    /// 
    /// </summary>
    /// <param name="subbeat"></param>
    /// <returns></returns>
    int SubbeatToSample(int subbeat)
    {
        if (subbeat >= 0)
        {
            //double minPerBeat = 1.0 / BPM;
            double secPerBeat = 1.0 / BPM * 60;
            double smplPerBeat = AudioLibConfig.SampleRate * secPerBeat;
            double smplPerSubbeat = smplPerBeat / SUBBEATS_PER_BEAT;

            return (int)(smplPerSubbeat * subbeat);
        }
        return -1;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sample"></param>
    /// <returns></returns>
    (int bar, int beat, int subbeat, int totalsub) SampleToBar(int sample)
    {
        double secPerSample = 1.0 / AudioLibConfig.SampleRate;
        double totalSec = secPerSample * sample;

        double beatsPerSec = BPM / 60;
        double subbeatsPerSec = SUBBEATS_PER_BEAT * beatsPerSec;

        int totalSubbeat = (int)(subbeatsPerSec * totalSec);

        int resSubbeat = totalSubbeat;
        int bar = resSubbeat / SUBBEATS_PER_BAR;
        resSubbeat -= bar * SUBBEATS_PER_BAR;
        int beat = resSubbeat / SUBBEATS_PER_BEAT;
        resSubbeat -= beat * SUBBEATS_PER_BEAT;

        return (bar, beat, resSubbeat, totalSubbeat);
    }
    #endregion
}
