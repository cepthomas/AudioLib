using System;
using System.Collections.Generic;
using System.Drawing;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

// Public facing API stuff.

#region Types
/// <summary>How to handle stereo files. None means use original.</summary>
public enum StereoCoercion { None, Left, Right, Mono }

/// <summary>How to select.</summary>
public enum WaveSelectionMode { Bar, Time, Sample };

/// <summary>How to snap.</summary>
public enum SnapType { None, Fine, Coarse };

/// <summary>Transfer shape.</summary>
public enum Taper { Linear, Log }

/// <summary>Library error.</summary>
public class AudioLibException(string message) : Exception(message) { }
#endregion
