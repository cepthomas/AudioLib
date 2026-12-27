using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.DirectoryServices;
using System.Drawing;
using System.Net;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Ephemera.NBagOfTricks;
//using static Ephemera.AudioLib.VolumeOps;

namespace Ephemera.AudioLib;

/// <summary>Volume control.</summary>
public class Fader : UserControl
{
    #region Fields
    /// <summary>The brush.</summary>
    readonly SolidBrush _brush = new(Color.White);

    /// <summary>For drawing text.</summary>
    readonly StringFormat _format = new() { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };

    /// <summary>Current value/position of the fader.</summary>
    float _value = 0.0f;

    ///// <summary>Dragging.</summary>
    //Point? _mousePos = null;
    //float _mouseVal = 0.0f;


    List<VolumeOps.CurvePoints> _points = [];

    List<string> _labels = [];



    /// <summary>Say hi..</summary>
    readonly ToolTip toolTip = new()
    {
        AutomaticDelay = 0,
        AutoPopDelay = 0,
        InitialDelay = 300,
        ReshowDelay = 0
    };
    #endregion

    #region Properties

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
    public float Volume { get { return VolumeOps.DbToVolume(_value); } }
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
        (_points, _labels) = VolumeOps.BuildTable(Taper.Log, Width);
        base.OnLoad(e);
    }
    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="e"></param>
    protected override void OnResize(EventArgs e)
    {
        (_points, _labels) = VolumeOps.BuildTable(Taper.Log, Width);
        base.OnResize(e);
    }

    #region Drawing
    /// <summary>
    /// Draw the slider.
    /// </summary>
    protected override void OnPaint(PaintEventArgs pe)
    {
        // Setup.
        pe.Graphics.Clear(BackColor);

        float db = VolumeOps.VolumeToDb(Volume);
        //float percent = 1 - (db / VolumeOps.MIN_DB); // -infinity?? "-\x221e db"

        // Convert volume to pixel.

        // Draw the box.
        //var cr = ClientRectangle;
        //Rectangle rect = Orientation == Orientation.Horizontal ?
        //    new(cr.Left, cr.Top, (int)(cr.Width * percent), cr.Height) :
        //    new(cr.Left, cr.Top, cr.Width, (int)(cr.Height * percent));
        //pe.Graphics.FillRectangle(_brush, rect);


        //// debug stuff
        //int dd = Width / 10;
        //for (int i = 0; i < Width; i += dd)
        //{
        //    pe.Graphics.DrawLine(Pens.Black, i, 0, i, Height);
        //}

        // Text.
        //var sdb = VolumeOps.FormatDb(db);
        //pe.Graphics.DrawString(sdb, Font, Brushes.Black, cr.Left, cr.Top, _format);
    }
    //protected override void OnPaint(PaintEventArgs pe)
    //{
    //    // Setup.
    //    pe.Graphics.Clear(BackColor);

    //    float db = VolumeOps.VolumeToDb(Volume);
    //    float percent = 1 - (db / VolumeOps.MIN_DB); // -infinity?? "-\x221e db"

    //    var cr = ClientRectangle;
    //    Rectangle rect = Orientation == Orientation.Horizontal ?
    //        new(cr.Left, cr.Top, (int)(cr.Width * percent), cr.Height) :
    //        new(cr.Left, cr.Top, cr.Width, (int)(cr.Height * percent));
    //    pe.Graphics.FillRectangle(_brush, rect);

    //    //// debug stuff
    //    //int dd = Width / 10;
    //    //for (int i = 0; i < Width; i += dd)
    //    //{
    //    //    pe.Graphics.DrawLine(Pens.Black, i, 0, i, Height);
    //    //}

    //    // Text.
    //    var sdb = VolumeOps.FormatDb(db);
    //    pe.Graphics.DrawString(sdb, Font, Brushes.Black, cr.Left, cr.Top, _format);
    //}
    #endregion

    #region User input events
    /// <summary>
    /// Resets the fader.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        UpdateValue(1.0f);

        base.OnMouseDoubleClick(e);
    }

    ///// <summary>
    ///// Handle dragging.
    ///// </summary>
    ///// <param name="e"></param>
    //protected override void OnMouseDown(MouseEventArgs e)
    //{
    //    // Capture start of drag.
    //    _mousePos = e.Location;
    //    base.OnMouseDown(e);
    //}

    ///// <summary>
    ///// Handle dragging.
    ///// </summary>
    ///// <param name="e"></param>
    //protected override void OnMouseUp(MouseEventArgs e)
    //{
    //    // End drag.
    //    _mousePos = null;
    //    base.OnMouseUp(e);
    //}






    /// <summary>
    /// Handle dragging.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        //Debug.WriteLine($"POS {_mousePos}");
        if (e.Button == MouseButtons.Left)
        {
            // Get info and display it

            //var newval = Orientation == Orientation.Horizontal ?
            //    MathUtils.Map(e.X, 0, Width, 0, VolumeOps.MAX_DB) :
            //    MathUtils.Map(e.Y, Height, 0, 0, VolumeOps.MAX_DB);
            //UpdateValue(newval);
        }

        base.OnMouseMove(e);
    }
    //protected override void OnMouseMove(MouseEventArgs e)
    //{
    //    //Debug.WriteLine($"POS {_mousePos}");
    //    if (e.Button == MouseButtons.Left)
    //    {
    //        var newval = Orientation == Orientation.Horizontal ?
    //            MathUtils.Map(e.X, 0, Width, VolumeOps.MIN_DB, VolumeOps.MAX_DB) :
    //            MathUtils.Map(e.Y, Height, 0, VolumeOps.MIN_DB, VolumeOps.MAX_DB);

    //        //var newval = Orientation == Orientation.Horizontal ?
    //        //    MathUtils.Map(e.X, 0, Width, 0, VolumeOps.MAX_DB) :
    //        //    MathUtils.Map(e.Y, Height, 0, 0, VolumeOps.MAX_DB);

    //        UpdateValue(newval);
    //    }



    //    //if (_mousePos.HasValue && e.Button == MouseButtons.Left)
    //    //{
    //    //    // Determine how far the mouse moved and adjust  value.
    //    //    // (now - last) * units-per-pixel
    //    //    var delta = Orientation == Orientation.Horizontal ?
    //    //        (float)(e.Location.X) * Width :
    //    //        (float)(e.Location.Y) * Height;

    //    //    Debug.WriteLine($"DEL {delta}");

    //    //    var newval = (_value + delta) / (VolumeOps.MAX_DB - VolumeOps.MIN_DB);

    //    //    Debug.WriteLine($"NUV {newval}");

    //    //    UpdateValue(newval);
    //    //    _mousePos = e.Location;
    //    //}

    //    base.OnMouseMove(e);
    //}

    /// <summary>
    /// Common stuff independent of update source.
    /// </summary>
    /// <param name="newval"></param>
    void UpdateValue(float newval)
    {
        if (newval != _value)
        {
            //_value = MathUtils.Constrain(newval, VolumeOps.MIN_DB, VolumeOps.MAX_DB);
            //toolTip.SetToolTip(this, $">>> {VolumeOps.FormatDb(_value)}");

            VolumeChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
    }
    //void UpdateValue(float newval)
    //{
    //    if (newval != _value)
    //    {
    //        _value = MathUtils.Constrain(newval, VolumeOps.MIN_DB, VolumeOps.MAX_DB);
    //        toolTip.SetToolTip(this, $">>> {VolumeOps.FormatDb(_value)}");

    //        VolumeChanged?.Invoke(this, EventArgs.Empty);
    //        Invalidate();
    //    }
    //}

    /// <summary>
    /// Handle the nudge key.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        switch (e.Control, e.KeyCode)
        {
            case (true, Keys.Down):
                _value -= 1.0f;// _resolution;
                UpdateValue(_value);
                e.Handled = true;
                break;

            case (true, Keys.Up):
                _value += 1.0f;// _resolution;
                UpdateValue(_value);
                e.Handled = true;
                break;

            default:
                break;
        }

        base.OnKeyDown(e);
    }
    #endregion
}


/// <summary>Simple toolstrip container for the slider.</summary>
[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
public class ToolStripFader : ToolStripControlHost
{
    #region Fields
    /// <summary>Contained control.</summary>
    readonly Fader _fader;
    #endregion

    #region Properties mapped to contained control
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
