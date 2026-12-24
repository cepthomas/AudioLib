using System;
using System.ComponentModel;
using System.Diagnostics;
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

    #region Fields
    /// <summary>The brush.</summary>
    readonly SolidBrush _brush = new(Color.White);

    /// <summary>For drawing text.</summary>
    readonly StringFormat _format = new() { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };

    double _volume = 0.0; // safe value. unity is 1.0.

    /// <summary>In motion.</summary>
    bool _dragging = false;
    Point _lastMouse = new();
    #endregion

    #region Properties
    // /// <summary>How the meter responds.</summary>
    // [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    // [DefaultValue(Taper.Log)]
    // public Taper Taper { get; set; } = Taper.Log;

    /// <summary>Optional label.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Text { get; set; } = "";

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _brush.Color; } set { _brush.Color = value; } }

    /// <summary>Fader orientation</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(Orientation.Vertical)]
    public Orientation Orientation { get; set; } = Orientation.Horizontal;

    ///// <summary>Minimum Value of the slider. Units depend on Taper.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //[DefaultValue(VolumeOps.MIN_VOLUME_DB)]
    //public double MinValue { get; set; } = VolumeOps.MIN_VOLUME_DB;

    ///// <summary>Maximum Value of the slider.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //[DefaultValue(VolumeOps.MAX_VOLUME_DB)]
    //public double MaxValue = VolumeOps.MAX_VOLUME_DB;

    // /// <summary>The current value.</summary>
    // [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    // [DefaultValue(0.0)]
    // public double Value { get; private set; } = 0.0;

    /// <summary>The current volume aka gain.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [DefaultValue(0.0)]
    public double Volume { get { return _volume; } }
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
    // double LogToLinear(double log)
    // {
    //     var val = Math.Pow(10.0, log / 20.0);
    //     return val;
    // }

    // /// <summary>
    // /// For volume to db.
    // /// </summary>
    // /// <param name="lin"></param>
    // /// <returns></returns>
    // double LinearToLog(double lin)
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
        //var pct = Value / VolumeOps.MAX_VOLUME_DB;

        double db = VolumeOps.VolumeToDb(Volume);
        double percent = 1 - (db / VolumeOps.MIN_VOLUME_DB); // -infinity?? "-\x221e db"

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
    /// <summary>
    /// Handle dragging.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseDown(MouseEventArgs e)
    {
        _lastMouse = e.Location;

        // if (sliderRectangle.Contains(e.X, e.Y))
        // {
        //     _dragging = true;
        //     dragY = e.Y - sliderRectangle.Y;
        // }

        switch (e.Button)
        {
            case MouseButtons.Left:
                _dragging = true;
                SetValueFromMouse(e);
                break;

            case MouseButtons.Right:
                // reset??
                Volume = 0.5;
                break;
        }

        base.OnMouseDown(e);
    }

    /// <summary>
    ///
    /// </summary>
    protected override void OnMouseUp(MouseEventArgs e)
    {
        _dragging = false;
        _lastMouse = new();

        base.OnMouseUp(e);
    }

    /// <summary>
    /// Handle dragging.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseMove(MouseEventArgs e)
    {

        if (_dragging && e.Button == MouseButtons.Left)
        {
            SetValueFromMouse(e);
            Invalidate();
        }

        base.OnMouseMove(e);
    }





    /// <summary>Common updater.</summary>
    /// <param name="e"></param>
    void SetValueFromMouse(MouseEventArgs e)
    {
        // var newval = Orientation == Orientation.Horizontal ?
        //     MathUtils.Map(e.X, 0, Width, 0, VolumeOps.MAX_VOLUME_DB) :
        //     MathUtils.Map(e.Y, Height, 0, 0, VolumeOps.MAX_VOLUME_DB);
        // Value = newval;
        // Volume = VolumeOps.DbToVolume(newval);

        // if (Orientation == Orientation.Horizontal)
        // {
        //     double dbVolume = (1 - (double)e.X / Width) * VolumeOps.MIN_VOLUME_DB;
        // }
        // else
        // {
        //     double dbVolume = ((double)e.Y / Width) * VolumeOps.MIN_VOLUME_DB;
        // }

        double db = Orientation == Orientation.Horizontal ?
            (1 - (double)e.X / Width) * VolumeOps.MIN_VOLUME_DB :
            ((double)e.Y / Width) * VolumeOps.MIN_VOLUME_DB;

        db = MathUtils.Constrain(db, 0, VolumeOps.MAX_VOLUME_DB);
        _volume = VolumeOps.DbToVolume(db); 
        VolumeChanged?.Invoke(this, EventArgs.Empty);
        Invalidate();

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
                Value -= 1.0;// _resolution;
                VolumeChanged?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
                break;

            case (true, Keys.Up):
                Value += 1.0;//_resolution;
                VolumeChanged?.Invoke(this, EventArgs.Empty);
                e.Handled = true;
                break;

            _:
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
    /// <summary>Optional label.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Text { get { return _slider.Text; } set { _slider.Text = value; } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _slider.DrawColor; } set { _slider.DrawColor = value; } }

    ///// <summary>Per step resolution of this slider.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //public double Resolution { get { return _slider.Resolution; } set { _slider.Resolution = value; } }

    ///// <summary>Minimum Value of the slider.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //public double MinValue { get { return _slider.MinValue; } set { _slider.MinValue = value; } }

    ///// <summary>Maximum Value of the slider.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //public double MaxValue { get { return _slider.MaxValue; } set { _slider.MaxValue = value; } }

    // /// <summary>The current value of the slider.</summary>
    // [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    // public double Value { get { return _slider.Value; } }// set { _slider.Value = value; } }

    /// <summary>The current value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double Volume { get { return _slider.Volume; } }// set { _slider.Value = value; } }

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
