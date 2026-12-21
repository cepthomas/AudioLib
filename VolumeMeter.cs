using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

/// <summary>Implements a volume meter. TODO1 averaging, damping, peak/hold. For now, simple average.</summary>
public class VolumeMeter : UserControl
{
    /// <summary>Transfer curve.</summary>
    public enum Ballistic { Linear, Log, Vu, Ppm }

    #region Fields
    /// <summary>Storage.</summary>
    readonly double[] _buff = [];

    /// <summary>Storage.</summary>
    int _buffIndex = 0;

    /// <summary>The pen.</summary>
    readonly Pen _pen = new(Color.Black, 1);

    /// <summary>The brush.</summary>
    readonly SolidBrush _brush = new(Color.White);

    /// <summary>For drawing text.</summary>
    readonly StringFormat _format = new() { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };
    #endregion

    #region Properties
    /// <summary>How the meter responds.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Ballistic Response { get; set; } = Ballistic.Linear;

    /// <summary>Optional label.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Label { get; set; } = "";

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _brush.Color; } set { _brush.Color = value; } }

    /// <summary>Minimum value. If Log type, this is in db - usually -60;</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Minimum { get; set; } = 0;

    /// <summary>Maximum value. If Log type, this is in db - usually +18.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Maximum { get; set; } = 100;

    /// <summary>Meter orientation.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Orientation Orientation { get; set; } = Orientation.Horizontal;
    #endregion

    #region Lifecycle
    /// <summary>
    /// Basic volume meter.
    /// </summary>
    public VolumeMeter()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        InitializeComponent();
        Name = "VuMeter";

        int buffSize = 16;
        _buff = new double[buffSize];
        for (int i = 0; i < buffSize; i++)
        {
            _buff[i] = Minimum;
        }
        _buffIndex = 0;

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

    /// <summary>
    /// Designer.
    /// </summary>
    private void InitializeComponent()
    {
        SuspendLayout();
        Name = "VuMeter";
        Size = new(150, 30);
        ResumeLayout(false);
    }
    #endregion

    #region Public functions
    /// <summary>
    /// Add a new data point. Note: should be in the 100 msec update range.
    /// </summary>
    /// <param name="val"></param>
    public void AddValue(double val)
    {
        // Sometimes when minimize, samples can be set to 0.
        if (_buff.Length != 0)
        {
            double newval = Response == Ballistic.Log ? 20 * Math.Log10(val) : val;

            // Store the new value in the ring buffer.
            _buffIndex++;
            _buffIndex %= _buff.Length;
            _buff[_buffIndex] = MathUtils.Constrain(newval, Minimum, Maximum);

            Invalidate();
        }
    }
    #endregion

    #region Private functions
    /// <summary>
    /// Paints the volume meter.
    /// </summary>
    protected override void OnPaint(PaintEventArgs pe)
    {
        pe.Graphics.Clear(BackColor);

        // Draw data.
        double sum = 0;

        for (int i = 0; i < _buff.Length; i++)
        {
            sum += Math.Abs(_buff[i]);
        }
        double percent = (sum / _buff.Length - Minimum) / (Maximum - Minimum);

        if (Orientation == Orientation.Horizontal)
        {
            int w = (int)(ClientRectangle.Width * percent);
            int h = ClientRectangle.Height;
            pe.Graphics.FillRectangle(_brush, 0, 0, w, h);
        }
        else
        {
            int w = ClientRectangle.Width;
            int h = (int)(ClientRectangle.Height * percent);
            pe.Graphics.FillRectangle(_brush, 0, Height - h, w, h);
        }

        if (Label.Length > 0)
        {
            Rectangle r = new(ClientRectangle.X, ClientRectangle.Y, ClientRectangle.Width, ClientRectangle.Height / 2);
            pe.Graphics.DrawString(Label, Font, Brushes.Black, r, _format);
        }
    }
    #endregion
}


/// <summary>Simple toolstrip container for the meter.</summary>
[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
public class ToolStripVolumeMeter : ToolStripControlHost
{
    #region Fields
    /// <summary>Contained control.</summary>
    readonly VolumeMeter _meter;
    #endregion

    #region Properties mapped to contained control
    /// <summary>Optional label.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Label { get { return _meter.Label; } set { _meter.Label = value; } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _meter.DrawColor; } set { _meter.DrawColor = value; } }

    /// <summary>How the meter responds.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public VolumeMeter.Ballistic Response { get { return _meter.Response; } set { _meter.Response = value; } }

    /// <summary>Minimum Value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Minimum { get { return _meter.Minimum; } set { _meter.Minimum = value; } }

    /// <summary>Maximum Value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Maximum { get { return _meter.Maximum; } set { _meter.Maximum = value; } }

    /// <summary>Optional border.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public BorderStyle BorderStyle { get { return _meter.BorderStyle; } set { _meter.BorderStyle = value; } }
    #endregion

    /// <summary>
    /// Make one.
    /// </summary>
    public ToolStripVolumeMeter() : base(new VolumeMeter())
    {
        _meter = (VolumeMeter)Control;
        AutoSize = false;
        Width = _meter.Width;
        _meter.Orientation = Orientation.Horizontal;
    }

    /// <summary>
    /// Add a new data point. Note: should be in the 100 msec update range.
    /// </summary>
    /// <param name="val"></param>
    public void AddValue(double val) { _meter.AddValue(val); }
}
