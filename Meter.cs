using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

/// <summary>Implements a volume meter.</summary>
public class Meter : UserControl
{
    #region Types
    /// <summary>Transfer shape.</summary>
    public enum MeterShape
    {
        // 0.0 -> 1.0 -> 2/3.0
        Linear,
        // -60/40 -> +10/12/?
        Log,
        // see C:\Dev\Sound\volume\_metering.ntr and
        //   C:\Dev\Sound\volume\_VU Meter (ZenoMOD)\ZenoMOD\zenomod_VU Meter (ZenoMOD).jsfx
        Vu,
        // see C:\Dev\Sound\volume\_metering.ntr
        Ppm
    }
    #endregion

    #region Fields
    float _currentVal = 0.0f;
    float _currentAvg = 0.0f;

#if _BUFF
    /// <summary>Storage.</summary>
    readonly float[] _buff = [];

    /// <summary>Storage.</summary>
    int _buffIndex = 0;
#endif

    /// <summary>The pen.</summary>
    readonly Pen _pen = new(Color.Black, 1);

    /// <summary>The brush.</summary>
    readonly SolidBrush _brush = new(Color.White);

    /// <summary>For drawing text.</summary>
    readonly StringFormat _format = new() { LineAlignment = StringAlignment.Near, Alignment = StringAlignment.Near };
    #endregion

    #region Properties
    /// <summary>How the meter responds.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public MeterShape Shape { get; set; } = MeterShape.Linear;

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _brush.Color; } set { _brush.Color = value; } }

    /// <summary>Meter orientation.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Orientation Orientation { get; set; } = Orientation.Horizontal;
    #endregion

    #region Lifecycle
    /// <summary>
    /// Basic volume meter.
    /// </summary>
    public Meter()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        Name = "Meter";

#if _BUFF
        int buffSize = 16;
        _buff = new float[buffSize];
        _buffIndex = 0;

        for (int i = 0; i < buffSize; i++)
        {
            _buff[i] = VolumeOps.NINF;
        }
#endif
    }

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _pen.Dispose();
            _brush.Dispose();
            _format.Dispose();
        }
        base.Dispose(disposing);
    }
#endregion

    #region Public functions
    /// <summary>
    /// Add a new data point. Note: should be in the 100 msec update range.
    /// </summary>
    /// <param name="val">Usually peak.</param>
    /// <param name="avg">Optional average of some sort.</param>
    public void AddValue(float val, float? avg = null)
    {
        _currentVal = val;
        _currentAvg = avg ?? 0;
#if _BUFF
        // Sometimes when minimize, samples can be set to 0.
        if (_buff.Length != 0)
        {
            float newval = Response == Response.Log ? 20.0f * VolumeOps.VolumeToDb(val) : val;

            // Store the new value in the ring buffer.
            _buffIndex++;
            _buffIndex %= _buff.Length;
            _buff[_buffIndex] = newval; // MathUtils.Constrain(newval, Minimum, Maximum);

            Invalidate();
        }
#endif
    }

    #endregion

    #region Private functions
    /// <summary>
    /// Paints the volume meter.
    /// </summary>
    protected override void OnPaint(PaintEventArgs pe)
    {
        pe.Graphics.Clear(BackColor);

        // Non orientation specific.
        var cr = ClientRectangle;
        var val = Shape == MeterShape.Log ? VolumeOps.VolumeToDb(_currentVal) : _currentVal;





        // Draw data. TODO1 over 1.0f is in red. Store/display peak. Something with avg.

        if (Orientation == Orientation.Horizontal)
        {
            // Arbitrary: 1.0f at 80% of size. 0.0f at 0%.
            int refloc = cr.Width * 80 / 100;

            // Draw normal part.




            if (_currentVal > 1.0f)
            {
                // Draw 0-1.0 normal, 1.0-N red
            }
            else
            {
                // Draw normal
            }




            //int w = (int)(cr.Width * percent);
            //int h = cr.Height;
            //pe.Graphics.FillRectangle(_brush, 0, 0, w, h);
        }
        else
        {
            //int w = cr.Width;
            //int h = (int)(cr.Height * percent);
            //pe.Graphics.FillRectangle(_brush, 0, Height - h, w, h);
        }

        if (Text.Length > 0)
        {
            Rectangle r = new(cr.X, cr.Y, cr.Width, cr.Height / 2);
            pe.Graphics.DrawString(Text, Font, Brushes.Black, r, _format);
        }


#if _BUFF
        float sum = 0;

        for (int i = 0; i < _buff.Length; i++)
        {
            sum += Math.Abs(_buff[i]);
        }
        float percent = 0.5f; // >>>>> (sum / _buff.Length - VolumeOps.MIN_DB) / (VolumeOps.MAX_DB - VolumeOps.MIN_DB);

        if (Orientation == Orientation.Horizontal)
        {
            int w = (int)(cr.Width * percent);
            int h = cr.Height;
            pe.Graphics.FillRectangle(_brush, 0, 0, w, h);
        }
        else
        {
            int w = cr.Width;
            int h = (int)(cr.Height * percent);
            pe.Graphics.FillRectangle(_brush, 0, Height - h, w, h);
        }
#endif

    }
    #endregion
}


/// <summary>Simple toolstrip container for the meter.</summary>
[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
public class ToolStripMeter : ToolStripControlHost
{
    #region Fields
    /// <summary>Contained control.</summary>
    readonly Meter _meter;
    #endregion

    #region Properties mapped to contained control
    /// <summary>Optional label.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override string? Text { get { return _meter.Text; } set { _meter.Text = value; } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _meter.DrawColor; } set { _meter.DrawColor = value; } }

    /// <summary>How the meter responds.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Meter.MeterShape Shape { get { return _meter.Shape; } set { _meter.Shape = value; } }

    /// <summary>Optional border.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public BorderStyle BorderStyle { get { return _meter.BorderStyle; } set { _meter.BorderStyle = value; } }
    #endregion

    /// <summary>
    /// Make one.
    /// </summary>
    public ToolStripMeter() : base(new Meter())
    {
        _meter = (Meter)Control;
        AutoSize = false;
        Width = _meter.Width;
        _meter.Orientation = Orientation.Horizontal;
    }

    /// <summary>
    /// Add a new data point. Note: should be in the 100 msec update range.
    /// </summary>
    /// <param name="val">Usually peak.</param>
    /// <param name="avg">Optional average of some sort.</param>
    public void AddValue(float val, float? avg = null) { _meter.AddValue(val, avg); }
}
