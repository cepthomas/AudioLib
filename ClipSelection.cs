using System;
using System.Collections.Generic;
using System.Drawing;
using Ephemera.NBagOfTricks;


namespace Ephemera.AudioLib;

/// <summary>Convenience for clip selection range.</summary>
public class ClipSelection
{
    public ClipSelection() { }

    public ClipSelection(int start, int end)
    {
        End = end;
        Start = start;
    }

    public int Start
    {
        get { return _start; }
        set { _start = value; if (_end <= _start) _end = -1; }
    }
    int _start = -1; // invalid

    // end is exclusive
    public int End
    {
        get { return _end; }
        set { _end = value; if (_end <= _start) _start = -1; }
    }
    int _end = -1; // invalid

    public int Length
    {
        get { return _start == -1 || _end == -1 ? 0 : _end - _start; }
    }

    public bool Valid
    {
        get { return _start != -1 && _end != -1; }
    }

    public override string ToString()
    {
        return $"Start:{Start} End:{End} Length:{Length}";
    }
}
