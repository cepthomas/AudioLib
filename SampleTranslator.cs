using System;
using System.Collections.Generic;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

/// <summary>Translator for samples.</summary>
internal class SampleTranslator : ITranslator
{
    #region Properties
    /// <inheritdoc />
    public double Tempo { get; set; }
    #endregion

    #region Public functions    
    /// <inheritdoc />
    public int Parse(string val)
    {
        if (!int.TryParse(val, out int sample)) { sample = -1; }
        return sample;
    }

    /// <inheritdoc />
    public string Format(int sample)
    {
        return sample >= 0 ? $"{sample}" : "Invalid sample";
    }

    /// <inheritdoc />
    public int Snap(int sample, SnapType snap)
    {
        int snapped = snap switch
        {
            SnapType.Coarse => MathUtils.Clamp(sample, AudioLibConfig.SnapSampleCoarse, true),
            SnapType.Fine => MathUtils.Clamp(sample, AudioLibConfig.SnapSampleFine, true),
            _ => sample, // one sample
        };
        return snapped;
    }
    #endregion
}
