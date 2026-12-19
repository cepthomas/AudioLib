using System;
using System.Collections.Generic;
using System.Drawing;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

/// <summary>Abstraction based on selection mode. Does text parsing, formatting, snap.</summary>
public interface ITranslator
{
    /// <summary>Parse formatted text.</summary>
    /// <param name="input">The text.</param>
    /// <returns>Corresponding sample or -1 if invalid.</returns>
    int Parse(string input);

    /// <summary>Make a readable string.</summary>
    /// <param name="sample">Which sample.</param>
    /// <returns>The string or error string if invalid.</returns>
    string Format(int sample);

    /// <summary>Snap to neighbor.</summary>
    /// <param name="sample">Test sample.</param>
    /// <param name="snap">How tight.</param>
    /// <returns>Snapped sample.</returns>
    int Snap(int sample, SnapType snap);

    /// <summary>Set tempo in BPM. TODO1 Only used for Bar mode - abstract model?</summary>
    double Tempo { set; }
}
