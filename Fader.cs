using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.DirectoryServices;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Ephemera.NBagOfTricks;
using static Ephemera.AudioLib.VolumeOps;

namespace Ephemera.AudioLib;

/// <summary>Curve shape.</summary>
public enum Taper { Linear, Log }

/// <summary>Volume control. Single channel only.</summary>
public class Fader : UserControl
{
    #region Types
    /// <summary>Define one band in the table. Each band contains the same number of pixels.</summary>
    /// <param name="StartValue">Starting value in client units.</param>
    /// <param name="Label">Optional for tick labels.</param>
    record struct CurveBand(int StartValue, string Label);

    /// <summary>Mapped point per pixel.</summary>
    /// <param name="Value">Value in client units.</param>
    /// <param name="Volume">Corresponding real volume.</param>
    /// <param name="Label">Point label.</param>
    record struct CurvePoint(int Value, float Volume, string Label);
    #endregion

    #region Fields
    /// <summary>Current position of the fader in pixels.</summary>
    int _currentPos = 0;

    /// <summary>Position for unity.</summary>
    int _refPos = 0;

    /// <summary>Describes the mapping curve.</summary>
    List<CurvePoint> _points = [];

    /// <summary>Major index labels.</summary>
    List<string> _labels = [];
    
    /// <summary>The brush.</summary>
    readonly SolidBrush _brush = new(Color.Yellow);

    /// <summary>For drawing text.</summary>
    readonly StringFormat _format = new() { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };

    /// <summary>Say hi...</summary>
    readonly ToolTip toolTip = new()
    {
        AutomaticDelay = 0,
        AutoPopDelay = 0,
        InitialDelay = 300,
        ReshowDelay = 0
    };
    #endregion

    #region Constants TODO configurable?
    /// <summary>For keyboard level adjust.</summary>
    const int NUDGE = 5;
    #endregion

    #region Built in curves
    static readonly CurveBand[] _linearTable =
    [
        new (0,   "---"),
        new (20,  ""),
        new (40,  ""),
        new (60,  ""),
        new (80,  ""),
        new (100, ""), // default/unity
        new (200, ""),
        new (300, ""),
        new (400, "***"),
    ];

    static readonly CurveBand[] _logTable =
    [
        new(NINF, "-∞"),
        new(-40,  "-40"),
        new(-30,  "-30"),
        new(-20,  "-20"),
        new(-10,  "-10"),
        new( -5,  "-5"),
        new(  0,  "-0-"), // default/unity
        new( +5,  "+5"),
        new(+10,  "+10"),
    ];
    #endregion

    #region Properties
    /// <summary>Current curve shape.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(Taper.Log)]
    public Taper Taper
    {
        get { return _taper; }
        set { _taper = value; BuildTable(); }
    }
    Taper _taper = Taper.Log;

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _brush.Color; } set { _brush.Color = value; } }

    /// <summary>Fader orientation</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(Orientation.Vertical)]
    public Orientation Orientation { get; set; } = Orientation.Horizontal;

    /// <summary>The current volume aka gain.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [DefaultValue(0.0)]
    public float Volume { get { return _points[_currentPos].Volume; } }
    #endregion

    #region Events
    /// <summary>Volume changed.</summary>
    public event EventHandler? VolumeChanged;
    #endregion

    #region Lifecycle
    /// <summary>
    /// Default constructor - for designer.
    /// </summary>
    public Fader()
    {
        SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
    }

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _brush.Dispose();
            _format.Dispose();
        }
        base.Dispose(disposing);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="e"></param>
    protected override void OnLoad(EventArgs e)
    {
        BuildTable();
        base.OnLoad(e);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="e"></param>
    protected override void OnResize(EventArgs e)
    {
        BuildTable();
        base.OnResize(e);
    }
    #endregion

    #region Drawing
    /// <summary>
    /// Draw the slider.
    /// </summary>
    protected override void OnPaint(PaintEventArgs pe)
    {
        pe.Graphics.Clear(BackColor);

        var point = _points[_currentPos];

        // Draw the box.
        var cr = ClientRectangle;
        Rectangle rect = Orientation == Orientation.Horizontal ?
           new(cr.Left, cr.Top, _currentPos, cr.Height) :
           new(cr.Left, cr.Top, cr.Width, _currentPos);
        pe.Graphics.FillRectangle(_brush, rect);

        //// debug stuff
        //int dd = Width / 10;
        //for (int i = 0; i < Width; i += dd)
        //{
        //    pe.Graphics.DrawLine(Pens.Black, i, 0, i, Height);
        //}

        // Ref mark.
        if ( Orientation == Orientation.Horizontal)
        {
            pe.Graphics.DrawLine(Pens.Black, _refPos, 0, _refPos, Height);
        }
        else
        {
            pe.Graphics.DrawLine(Pens.Black, 0, _refPos, Width, _refPos);
        }

        // Text.
        var sdb = $"[{point.Label}]";
        pe.Graphics.DrawString(sdb, Font, Brushes.Black, cr.Left, cr.Top, _format);
    }
    #endregion

    #region User input events
    /// <summary>
    /// Resets the fader.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        UpdateValue(_refPos);
        base.OnMouseDoubleClick(e);
    }

    /// <summary>
    /// Handle dragging.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        //Debug.WriteLine($"POS {_mousePos}");
        if (e.Button == MouseButtons.Left) // dragging
        {
            // Get info for pixel and display it.
            int newpos = Orientation == Orientation.Horizontal ? e.X : e.Y;
            UpdateValue(newpos);
        }

        base.OnMouseMove(e);
    }

    /// <summary>
    /// Handle the nudge key.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        switch (e.Control, e.KeyCode)
        {
            case (true, Keys.Down):
                _currentPos -= NUDGE;
                UpdateValue(_currentPos);
                e.Handled = true;
                break;

            case (true, Keys.Up):
                _currentPos += NUDGE;
                UpdateValue(_currentPos);
                e.Handled = true;
                break;

            default:
                break;
        }

        base.OnKeyDown(e);
    }
    #endregion

    #region Private functions
    /// <summary>Common stuff independent of update source.</summary>
    /// <param name="newpos">New position/pixel</param>
    void UpdateValue(int newpos)
    {
        if (newpos != _currentPos)
        {
            _currentPos = MathUtils.Constrain(newpos, 0, _points.Count);
            var point = _points[_currentPos];
            toolTip.SetToolTip(this, point.Label);

            VolumeChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>Create an approximation of the response curve.</summary>
    void BuildTable()
    {
        // Resets.
        _points = [];
        _labels = [];
        _refPos = 0;

        int size = Orientation == Orientation.Horizontal ? Width : Height;
        var bands = _taper == Taper.Log ? _logTable : _linearTable;

        // Insert a quiet zone at the bottom.
        int zeroSize = 10;
        for (int i = 0; i < zeroSize; i++)
        {
            _points.Add(new(NINF, 0.0f, "-∞"));
        }

        // Do the bands.
        int numBands = bands.Length - 1;
        int pixPerBand = (size - zeroSize) / numBands;
        int bandNum = 0;
        while (bandNum < numBands && _points.Count < size)
        {
            var thisBand = bands[bandNum];
            var nextBand = bands[bandNum + 1];
            _labels.Add(thisBand.Label);
            for (int i = 0; i < pixPerBand; i++)
            {
                if (i == NINF)
                {
                    _points.Add(new(NINF, 0.0f, "-∞"));
                }
                else
                {
                    float val = MathUtils.Map((float)i, 0, pixPerBand, thisBand.StartValue, nextBand.StartValue);
                    var ival = (int)Math.Round(val);

                    // Capture ref/default.
                    if (MathUtils.IsClose(val, 1.0))
                    {
                        _refPos = _points.Count;
                    }

                    if (_taper == Taper.Log)
                    {
                        _points.Add(new(ival, DbToVolume(val), FormatDb(val)));
                    }
                    else
                    {
                        _points.Add(new(ival, val, $"{ival}"));
                    }
                }
            }

            bandNum++;
        }
    }
    #endregion

#if DEBUG
    internal List<object> Dump() // TODO2
    {
        var sst = $"{Orientation} {Taper} {Volume} {_currentPos} {_refPos}";
        //var spoints = string.Join(",", _points.Select(p => p.Volume.ToString()).ToList());
        //var slabels = string.Join(",", _labels);
        return new() { sst, _points, _labels };
    }
#endif
}


/// <summary>Simple toolstrip container for the slider.</summary>
[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
public class ToolStripFader : ToolStripControlHost
{
    #region Fields
    /// <summary>Contained control.</summary>
    readonly Fader _fader;
    #endregion
    // public Taper Taper
    // public Color DrawColor { get { return _brush.Color; } set { _brush.Color = value; } }
    // public Orientation Orientation { get; set; } = Orientation.Horizontal;
    // public float Volume { get { return _points[_currentPos].Volume; } }

    #region Properties mapped to contained control
    /// <summary>Current curve shape.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(Taper.Log)]
    public Taper Taper { get { return _fader.Taper; } set { _fader.Taper = value; } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _fader.DrawColor; } set { _fader.DrawColor = value; } }

    /// <summary>The current value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float Volume { get { return _fader.Volume; } }

    /// <summary>Optional border.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public BorderStyle BorderStyle { get { return _fader.BorderStyle; } set { _fader.BorderStyle = value; } }
    #endregion

    #region Events
    /// <summary>Fader value changed event.</summary>
    public event EventHandler? VolumeChanged;
    #endregion

    /// <summary>
    /// Make one.
    /// </summary>
    public ToolStripFader() : base(new Fader())
    {
        _fader = (Fader)Control;
        AutoSize = false;
        Width = _fader.Width;
        Height = 28;
        _fader.Orientation = Orientation.Horizontal;
        _fader.VolumeChanged += (_, __) => VolumeChanged?.Invoke(this, EventArgs.Empty);
    }
}
