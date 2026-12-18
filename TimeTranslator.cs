using System;
using System.Collections.Generic;
using System.Linq;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

// Uses: Minutes:Seconds.Milliseconds.

/// <summary>Translator for audio time.</summary>
internal class TimeTranslator : ITranslator
{
    #region Constants for readability
    /// <summary>Msec per second.</summary>
    const int MPS = 1000;

    /// <summary>Seconds per minute.</summary>
    const int SPM = 60;
    #endregion

    #region Properties
    /// <inheritdoc />
    public double BPM { get; set; }
    #endregion

    #region Public functions
    /// <inheritdoc />
    public int Parse(string input)
    {
        // input is min:sec.msec => 1:2.3 or 1:2 or 1
        var parts = input.SplitByTokens(":.").ToList();
        //while (parts.Count < 3) parts.Add(":0"); // pad??

        int min = 0;
        int sec = 0;
        int msec = 0;

        int tmsec = -1;
        try
        {
            if (parts.Count > 0) { min = int.Parse(parts[0]); }
            if (parts.Count > 1) { sec = int.Parse(parts[1]); }
            if (parts.Count > 2) { msec = int.Parse(parts[2]); }

            var valid = 
                min >= 0 && min < AudioLibConfig.MaxClipMinutes &&
                sec >= 0 && sec < SPM &&
                msec >= 0 && msec < MPS;

            tmsec = valid ? min * SPM * MPS + sec * MPS + msec : -1;
        }
        catch
        {
            // Bad parse.
        }

        return tmsec >= 0 ? MsecToSample(tmsec) : -1;
    }

    /// <inheritdoc />
    public string Format(int sample)
    {
        if (sample >= 0)
        {
            var tmsec = SampleToMsec(sample);
            int min = tmsec / (SPM * MPS) % SPM;
            int sec = tmsec / MPS % SPM;
            int msec = tmsec % MPS;

            return $"{min:00}:{sec:00}.{msec:000}";
        }
        return "Invalid sample";
    }

    /// <inheritdoc />
    public int Snap(int sample, SnapType snap)
    {
        var tmsec = SampleToMsec(sample);
        tmsec = snap switch
        {
            SnapType.Coarse => MathUtils.Clamp(tmsec, AudioLibConfig.SnapTimeCoarse, true), // 1.0 second
            SnapType.Fine => MathUtils.Clamp(tmsec, AudioLibConfig.SnapTimeFine, true), // 0.1 second
            _ => tmsec, // msec
        };

        return MsecToSample(tmsec);
    }
    #endregion

    #region Private functions
    /// <summary>
    /// Convert.
    /// </summary>
    /// <param name="msec"></param>
    /// <returns></returns>
    int MsecToSample(double msec)
    {
        double sample = AudioLibConfig.SampleRate * msec / MPS;
        return (int)sample;
    }

    /// <summary>
    /// Convert.
    /// </summary>
    /// <param name="sample"></param>
    /// <returns></returns>
    int SampleToMsec(int sample)
    {
        double msec = (double)MPS * sample / AudioLibConfig.SampleRate;
        return (int)Math.Round(msec);
    }
    #endregion
}
