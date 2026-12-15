using System;
using System.Collections.Generic;
using System.Drawing;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

/// <summary>Convenience for managing clip selection range ops.</summary>
public class ClipSelection
{
    #region Backing fields
    // default means not set/invalid.
    int _start = -1;
    int _end = -1;
    readonly int _maxLen = 0;
    bool _fixedSel = false;
    #endregion

    // arbitrary visible gap
    public static int MIN_SEL = 10;

    /// <summary>Default constructor.</summary>
    ClipSelection()
    {
    }

    /// <summary>Normal constructor.</summary>
    /// <param name="maxLen">Range of possible values.</param>
    public ClipSelection(int maxLen)
    {
        _maxLen = maxLen;
    }

    /// <summary>Normal constructor.</summary>
    /// <param name="start"></param>
    /// <param name="end"></param>
    /// <param name="maxLen">Range of possible values.</param>
    public ClipSelection(int start, int end, int maxLen)
    {
        _maxLen = maxLen;
        Start = start;
        End = end;
    }

    /// <summary>
    /// Copy constructor.
    /// </summary>
    /// <param name="from"></param>
    public ClipSelection(ClipSelection from)
    {
        _start = from._start;
        _end = from._end;
        _maxLen = from._maxLen;
        _fixedSel = from._fixedSel;
    }

    /// <summary>Attempt to maintain a fixed selection length when start is changed.</summary>
    public bool FixedSel
    {
        get
        {
            return _fixedSel;
        }
        set
        {
            _fixedSel = value;
        }
    }

    /// <summary>Start is inclusive.</summary>
    public int Start
    {
        get
        {
            return _start;
        }
        set
        {
            int currentLen = Length;
            _start = MathUtils.Constrain(value, 0, _maxLen);
            if (_end < _start)
            {
                _end = _fixedSel ? _start + currentLen : _start + MIN_SEL;
            }
            _end = MathUtils.Constrain(_end, _start, _maxLen);
        }
    }

    /// <summary>End is exclusive.</summary>
    public int End
    {
        get
        {
            return _end;
        }
        set
        {
            _end = MathUtils.Constrain(value, 0, _maxLen);
            _start = MathUtils.Constrain(_start, 0, _end);
        }
    }

    /// <summary>The current selection length or 0 if invalid.</summary>
    public int Length
    {
        get { return Valid ? _end - _start : 0; }
    }

    /// <summary>Has it been initialized.</summary>
    public bool Valid
    {
        get { return _start > -1 && _end > -1 && +_maxLen > 0; }
    }

    /// <summary>
    /// Set start and end to invalid.
    /// </summary>
    public void Reset()
    {
        _start = -1;
        _end = -1;
    }

    /// <summary>For humans.</summary>
    /// <returns>.</returns>
    public override string ToString()
    {
        return $"Start:{Start} End:{End} Length:{Length}";
    }
}
