using System;
using System.ComponentModel;
using System.Diagnostics;
using System.DirectoryServices;
using System.Drawing;
using System.Net;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

// #region Types
// /// <summary>Transfer shape.</summary>
// public enum Taper { Linear, Log }
// #endregion

/// <summary>Volume control.</summary>
public class Fader : UserControl
{
    // TODO1 AudioLibConfig.MaxVolume??

    readonly ToolTip toolTip = new();// components);

    #region Fields
    /// <summary>The brush.</summary>
    readonly SolidBrush _brush = new(Color.White);

    /// <summary>For drawing text.</summary>
    readonly StringFormat _format = new() { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };

    //float _volume = 1.0f;

    /// <summary>Current value/position of the fader.</summary>
    float _value = 0.0f;

    /// <summary>In motion.</summary>
    bool _dragging = false;
    Point _mousePos = new();
    #endregion

    #region Properties
    // /// <summary>How the meter responds.</summary>
    // [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    // [DefaultValue(Taper.Log)]
    // public Taper Taper { get; set; } = Taper.Log;

    ///// <summary>Optional label.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //public string Text { get; set; } = "";

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _brush.Color; } set { _brush.Color = value; } }

    /// <summary>Fader orientation</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(Orientation.Vertical)]
    public Orientation Orientation { get; set; } = Orientation.Horizontal;

    ///// <summary>Minimum Value of the slider. Units depend on Taper.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //[DefaultValue(VolumeOps.MIN_DB)]
    //public float MinValue { get; set; } = VolumeOps.MIN_DB;

    ///// <summary>Maximum Value of the slider.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //[DefaultValue(VolumeOps.MAX_DB)]
    //public float MaxValue = VolumeOps.MAX_DB;

    // /// <summary>The current value.</summary>
    // [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    // [DefaultValue(0.0)]
    // public float Value { get; private set; } = 0.0;

    /// <summary>The current volume aka gain.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [DefaultValue(0.0)]
    public float Volume { get { return VolumeOps.DbToVolume(_value); } }
    // {
    //     get
    //     {
    //         return _volume;
    //     }
    //     set
    //     {
    //         if (_volume != value)
    //         {
    //             _volume = value;
    //             Value = VolumeOps.VolumeToDb(value);
    //             // Value = Taper == Taper.Log ? VolumeOps.VolumeToDb(value) : value;
    //             Recalc();
    //             VolumeChanged?.Invoke(this, EventArgs.Empty);
    //             Invalidate();
    //         }
    //     }
    // }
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

        toolTip.SetToolTip(this, "WooHoo!!!");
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
    #endregion

    #region Calcs
    ///// <summary>
    ///// If min or max or resolution changed by client.
    ///// </summary>
    //void Recalc()
    //{
    //    MinValue = MathUtils.Constrain(MinValue, MinValue, MaxValue, _resolution);
    //    MaxValue = MathUtils.Constrain(MaxValue, MinValue, MaxValue, _resolution);
    //    Value = MathUtils.Constrain(Value, MinValue, MaxValue, _resolution);
    //}

    // /// <summary>
    // /// For db to volume.
    // /// </summary>
    // /// <param name="log"></param>
    // /// <returns></returns>
    // float LogToLinear(float log)
    // {
    //     var val = Math.Pow(10.0, log / 20.0);
    //     return val;
    // }

    // /// <summary>
    // /// For volume to db.
    // /// </summary>
    // /// <param name="lin"></param>
    // /// <returns></returns>
    // float LinearToLog(float lin)
    // {
    //     var val = Math.Log10(lin) * 20.0;
    //     return val;
    // }
    #endregion

    #region Drawing
    /// <summary>
    /// Draw the slider.
    /// </summary>
    protected override void OnPaint(PaintEventArgs pe)
    {
        // Setup.
        pe.Graphics.Clear(BackColor);

        // Draw the bar.  //////////// consider Taper too!
        //var pct = Value / VolumeOps.MAX_DB;

        float db = VolumeOps.VolumeToDb(Volume);
        float percent = 1 - (db / VolumeOps.MIN_DB); // -infinity?? "-\x221e db"

        // x y w h
        var cr = ClientRectangle;
        //Rectangle rh = new(cr.Left, cr.Top, (int)(cr.Width * percent), cr.Height);
        //Rectangle rv = new(cr.Left, cr.Top, cr.Width, (int)(cr.Height * percent));


        Rectangle xxx = Orientation == Orientation.Horizontal ?
            new(cr.Left, cr.Top, (int)(cr.Width * percent), cr.Height) :
            new(cr.Left, cr.Top, cr.Width, (int)(cr.Height * percent));

        pe.Graphics.FillRectangle(_brush, xxx);

        //// debug stuff
        //int dd = Width / 10;
        //for (int i = 0; i < Width; i += dd)
        //{
        //    pe.Graphics.DrawLine(Pens.Black, i, 0, i, Height);
        //}

        // Text.
        var sdb = VolumeOps.FormatDb(db);
        pe.Graphics.DrawString(sdb, Font, Brushes.Black, cr.Left, cr.Top, _format);
    }
    #endregion

    #region User input events

    // dblclk - vol -> 1.0f == val -> 0.0db
    // move+down - adjust val +- mouse delta
    // hover - current val tooltip

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {


        base.OnMouseDoubleClick(e);
    }



    /// <summary>
    /// Handle dragging.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseDown(MouseEventArgs e)
    {
        _mousePos = e.Location;

        // if (sliderRectangle.Contains(e.X, e.Y))
        // {
        //     _dragging = true;
        //     dragY = e.Y - sliderRectangle.Y;
        // }

        //switch (e.Button)
        //{
        //    case MouseButtons.Left:
        //        _dragging = true;
        //        SetValueFromMouse(e);
        //        break;

        //    case MouseButtons.Right:
        //        // reset??
        //        Volume = 0.5;
        //        break;
        //}

        base.OnMouseDown(e);
    }

    /// <summary>
    ///
    /// </summary>
    protected override void OnMouseUp(MouseEventArgs e)
    {
        _dragging = false;
        _mousePos = new();

        base.OnMouseUp(e);
    }

    /// <summary>
    /// Handle dragging.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            // Determine how far the mouse moved and adjust value.

            //if (Orientation == Orientation.Horizontal)
            //{
            //    var delta = (float)(e.Location.X - _mousePos.X) * Width / (VolumeOps.MAX_DB - VolumeOps.MIN_DB);
            //}
            //else
            //{
            //    var delta = (float)(e.Location.Y - _mousePos.Y) * Height / (VolumeOps.MAX_DB - VolumeOps.MIN_DB);
            //}

            var delta = Orientation == Orientation.Horizontal ?
                (float)(e.Location.X - _mousePos.X) * Width :
                (float)(e.Location.Y - _mousePos.Y) * Height;


            UpdateValue(_value + delta / (VolumeOps.MAX_DB - VolumeOps.MIN_DB));

            _mousePos = e.Location;




            //var mval = GetValueFromMouse(e);
            //Invalidate();
        }




        //if (_dragging && e.Button == MouseButtons.Left)
        //{
        //    SetValueFromMouse(e);
        //    Invalidate();
        //}

        base.OnMouseMove(e);
    }

    float GetValueFromMouse(MouseEventArgs e)
    {
        var val = Orientation == Orientation.Horizontal ?
            MathUtils.Map(e.X, 0, Width, VolumeOps.MIN_DB, VolumeOps.MAX_DB) :
            MathUtils.Map(e.Y, Height, 0, VolumeOps.MIN_DB, VolumeOps.MAX_DB);
        return val;
    }

    /// <summary>
    /// Common stuff independent of update source.
    /// </summary>
    /// <param name="newval"></param>
    void UpdateValue(float newval)
    {
        if (newval != _value)
        {
            _value = MathUtils.Constrain(newval, VolumeOps.MIN_DB, VolumeOps.MAX_DB);
            toolTip.SetToolTip(this, $">>> {VolumeOps.FormatDb(_value)}");

            VolumeChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
    }

    /// <summary>Common updater.</summary>
    /// <param name="e"></param>
    void SetValueFromMouse_XX(MouseEventArgs e)
    {
        var newval = Orientation == Orientation.Horizontal ?
            MathUtils.Map(e.X, 0, Width, VolumeOps.MIN_DB, VolumeOps.MAX_DB) :
            MathUtils.Map(e.Y, Height, 0, VolumeOps.MIN_DB, VolumeOps.MAX_DB);
        UpdateValue(newval);
        //_volume = VolumeOps.DbToVolume(newval);

        // if (Orientation == Orientation.Horizontal)
        // {
        //     float dbVolume = (1 - (float)e.X / Width) * VolumeOps.MIN_DB;
        // }
        // else
        // {
        //     float dbVolume = ((float)e.Y / Width) * VolumeOps.MIN_DB;
        // }

        //float db = Orientation == Orientation.Horizontal ?
        //    (1 - (float)e.X / Width) * VolumeOps.MIN_DB :
        //    ((float)e.Y / Width) * VolumeOps.MIN_DB;
        //db = MathUtils.Constrain(db, 0.0, VolumeOps.MAX_DB);
        //_volume = VolumeOps.DbToVolume(db); 
        //VolumeChanged?.Invoke(this, EventArgs.Empty);
        //Invalidate();

        // float dbVolume = (1 - (float)x / Width) * MinDb;
        // if (x <= 0)
        //     Volume = 0;
        // else
        //     Volume = (float)Math.Pow(10, dbVolume / 20);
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
    readonly Fader _slider;
    #endregion

    #region Properties mapped to contained control
    ///// <summary>Optional label.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //public string Text { get { return _slider.Text; } set { _slider.Text = value; } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _slider.DrawColor; } set { _slider.DrawColor = value; } }

    ///// <summary>Per step resolution of this slider.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //public float Resolution { get { return _slider.Resolution; } set { _slider.Resolution = value; } }

    ///// <summary>Minimum Value of the slider.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //public float MinValue { get { return _slider.MinValue; } set { _slider.MinValue = value; } }

    ///// <summary>Maximum Value of the slider.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //public float MaxValue { get { return _slider.MaxValue; } set { _slider.MaxValue = value; } }

    // /// <summary>The current value of the slider.</summary>
    // [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    // public float Value { get { return _slider.Value; } }// set { _slider.Value = value; } }

    /// <summary>The current value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float Volume { get { return _slider.Volume; } }// set { _slider.Value = value; } }

    /// <summary>Optional border.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public BorderStyle BorderStyle { get { return _slider.BorderStyle; } set { _slider.BorderStyle = value; } }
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
        _slider = (Fader)Control;
        AutoSize = false;
        Width = _slider.Width;
        Height = 28;
        _slider.Orientation = Orientation.Horizontal;
        _slider.VolumeChanged += (_, __) => VolumeChanged?.Invoke(this, EventArgs.Empty);
    }
}
