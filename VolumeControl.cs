using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

/// <summary>Volume control.</summary>
public class VolumeControl : UserControl
{
    #region Types
    /// <summary>Transfer curve.</summary>
    public enum Taper { Linear, Log }
    #endregion

    #region Fields
    /// <summary>If user resets. This is the first value assigned to Value.</summary>
    double _resetVal = double.NaN;

    /// <summary>The brush.</summary>
    readonly SolidBrush _brush = new(Color.White);

    /// <summary>For drawing text.</summary>
    readonly StringFormat _format = new() { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };
    #endregion

    double _minDb = -60;
    double _maxDb = +12;
    double _gain = 1.0;


    #region Properties
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double MinDb { get { return _minDb; } set { _minDb = value; } }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double MaxDb { get { return _maxDb; } set { _maxDb = value; } }


    #endregion


    ///////////////////// from VolumeControl.cs //////////////////////////



    void SetVolumeFromMouse(int x) ///// new
    {
        // linear Volume = (float)x / Width;

        double dbVolume = (1 - (double)x / Width) * _minDb;

        if (x <= 0)
            Gain = 0;
        else
            Gain = Math.Pow(10, dbVolume / 20);
    }

    /// <summary>
    /// The gain for this control. 
    /// </summary>
    [DefaultValue(1.0f)] // unity
    public double Gain ///// new
    {
        get
        {
            return _gain;
        }
        set
        {
            if (value < 0.0f)     value = 0.0f;
            if (value > 1.0f)     value = 1.0f;

            if (_gain != value)
            {
                _gain = value;
                VolumeChanged?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
        }
    }

    #region Properties
    /// <summary>How the meter responds.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Taper Response { get; set; } = Taper.Linear;

    /// <summary>Optional label.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Label { get; set; } = "";

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _brush.Color; } set { _brush.Color = value; } }

    /// <summary>Fader orientation</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Orientation Orientation { get; set; } = Orientation.Horizontal;

    // /// <summary>Per step resolution of this slider.</summary>
    // [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    // public double Resolution
    // {
    //     get { return _resolution; }
    //     set { _resolution = value; Rescale(); }
    // }
    double _resolution = 0.1;

    /// <summary>Minimum Value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Minimum
    {
        get { return _minimum; }
        set { _minimum = value; Rescale(); }
    }
    double _minimum = 0.0;

    /// <summary>Maximum Value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Maximum
    {
        get { return _maximum; }
        set { _maximum = value; Rescale(); }
    }
    double _maximum = 10.0;

    /// <summary>The current value of the slider. May be gain or db depending on Response.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double Value
    {
        get { return _value; }
        set
        {
            _value = MathUtils.Constrain(value, _minimum, _maximum, _resolution);
            if (double.IsNaN(_resetVal))
            {
                _resetVal = value;
            }
            Invalidate();
        }
    }
    double _value = 1.0;
    #endregion

    #region Events
    /// <summary>Volume changed event.</summary>
    public event EventHandler? VolumeChanged; ///// new

    /// <summary>VolumeControl value changed event.</summary>
    public event EventHandler? ValueChanged;
    #endregion

    #region Lifecycle
    /// <summary>
    /// Creates a new VolumeControl control.
    /// </summary>
    public VolumeControl()
    {
        SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        InitializeComponent();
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
    /// From Designer.
    /// </summary>
    private void InitializeComponent()
    {
        this.SuspendLayout();
        this.Name = "VolumeControl";
        this.Size = new System.Drawing.Size(150, 30);
        this.ResumeLayout(false);
    }
    #endregion

    #region Calcs
    /// <summary>
    /// If min or max or resolution changed by client.
    /// </summary>
    void Rescale()
    {
        _minimum = MathUtils.Constrain(_minimum, _minimum, _maximum, _resolution);
        _maximum = MathUtils.Constrain(_maximum, _minimum, _maximum, _resolution);
        _value = MathUtils.Constrain(_value, _minimum, _maximum, _resolution);
        Invalidate();
    }
    #endregion

    #region Drawing
    /// <summary>
    /// Draw the slider.
    /// </summary>
    protected override void OnPaint(PaintEventArgs pe)
    {
        // Setup.
        pe.Graphics.Clear(BackColor);

        // Draw the bar.
        if (Orientation == Orientation.Horizontal)
        {
            double x = (_value - Minimum) / (Maximum - Minimum);
            pe.Graphics.FillRectangle(_brush, ClientRectangle.Left, ClientRectangle.Top, ClientRectangle.Width * (float)x, ClientRectangle.Height);
        }
        else
        {
            double y = 1.0 - (_value - Minimum) / (Maximum - Minimum);
            pe.Graphics.FillRectangle(_brush, ClientRectangle.Left, ClientRectangle.Height * (float)y, ClientRectangle.Width, ClientRectangle.Bottom);
        }

        // Text.
        string sval = _value.ToString("#0." + new string('0', MathUtils.DecPlaces(_resolution)));
        if (Label != "")
        {
            Rectangle r = new(ClientRectangle.X, ClientRectangle.Y, ClientRectangle.Width, ClientRectangle.Height / 2);
            pe.Graphics.DrawString(Label, Font, Brushes.Black, r, _format);

            r = new(ClientRectangle.X, ClientRectangle.Height / 2, ClientRectangle.Width, ClientRectangle.Height / 2);
            pe.Graphics.DrawString(sval, Font, Brushes.Black, r, _format);
        }
        else
        {
            pe.Graphics.DrawString(sval, Font, Brushes.Black, ClientRectangle, _format);
        }
    }
    //protected override void OnPaint(PaintEventArgs pe) ///// new
    //{
    //    StringFormat format = new StringFormat();
    //    format.LineAlignment = StringAlignment.Center;
    //    format.Alignment = StringAlignment.Center;

    //    pe.Graphics.DrawRectangle(Pens.Black, 0, 0, this.Width - 1, this.Height - 1);
    //    double db = 20 * Math.Log10(Volume);
    //    double percent = 1 - (db / MinDb);

    //    pe.Graphics.FillRectangle(Brushes.LightGreen, 1, 1, (int)((this.Width - 2) * percent), this.Height - 2);
    //    string dbValue = $"{db:F2} dB";
    //    // if(Double.IsNegativeInfinity(db))
    //    // {
    //    //     dbValue = "-\x221e db"; // -8 dB
    //    // }

    //    pe.Graphics.DrawString(dbValue, this.Font,
    //        Brushes.Black, this.ClientRectangle, format);
    //    // Calling the base class OnPaint
    //    //base.OnPaint(pe);
    //}
    #endregion



    #region Mouse events
    /// <summary>
    /// Handle dragging.
    /// </summary>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            SetValueFromMouse(e);
        }

        base.OnMouseMove(e);
    }
    //protected override void OnMouseMove(MouseEventArgs e) ///// new
    //{
    //    if (e.Button == MouseButtons.Left)
    //    {
    //        SetVolumeFromMouse(e.X);
    //    }

    //    base.OnMouseMove(e);
    //}

    /// <summary>
    /// Handle dragging.
    /// </summary>
    protected override void OnMouseDown(MouseEventArgs e)
    {
        switch(e.Button)
        {
            case MouseButtons.Left:
                SetValueFromMouse(e);
                break;

            case MouseButtons.Right:
                Value = _resetVal;
                break;
        }

        base.OnMouseDown(e);
    }
    //protected override void OnMouseDown(MouseEventArgs e) ///// new
    //{
    //    SetVolumeFromMouse(e.X);

    //    base.OnMouseDown(e);
    //}

    /// <summary>
    /// ommon updater.
    /// </summary>
    /// <param name="e"></param>
    void SetValueFromMouse(MouseEventArgs e)
    {
        double oldval = Value;
        // Calculate the new value.
        double newval = Orientation == Orientation.Horizontal ?
            Minimum + e.X * (Maximum - Minimum) / Width :
            Minimum + (Height - e.Y) * (Maximum - Minimum) / Height;

        // This factors in the resolution.
        Value = newval;
        if(oldval != Value)
        {
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Handle the nudge key.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Control)
        {
            if (e.KeyCode == Keys.Down)
            {
                Value -= _resolution;
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
            else if (e.KeyCode == Keys.Up)
            {
                Value += _resolution;
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        base.OnKeyDown(e);
    }
    #endregion
}


/// <summary>Simple toolstrip container for the slider.</summary>
[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
public class ToolStripVolumeControl : ToolStripControlHost
{
    #region Fields
    /// <summary>Contained control.</summary>
    readonly VolumeControl _slider;
    #endregion

    #region Properties mapped to contained control
    /// <summary>Optional label.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Label { get { return _slider.Label; } set { _slider.Label = value; } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _slider.DrawColor; } set { _slider.DrawColor = value; } }

    ///// <summary>Per step resolution of this slider.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    //public double Resolution { get { return _slider.Resolution; } set { _slider.Resolution = value; } }

    /// <summary>Minimum Value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Minimum { get { return _slider.Minimum; } set { _slider.Minimum = value; } }

    /// <summary>Maximum Value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public double Maximum { get { return _slider.Maximum; } set { _slider.Maximum = value; } }

    /// <summary>The current value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double Value { get { return _slider.Value; } set { _slider.Value = value; } }

    /// <summary>Optional border.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public BorderStyle BorderStyle { get { return _slider.BorderStyle; } set { _slider.BorderStyle = value; } }
    #endregion

    #region Events
    /// <summary>VolumeControl value changed event.</summary>
    public event EventHandler? ValueChanged;
    #endregion

    /// <summary>
    /// Make one.
    /// </summary>
    public ToolStripVolumeControl() : base(new VolumeControl())
    {
        _slider = (VolumeControl)Control;
        AutoSize = false;
        Width = _slider.Width;
        _slider.Orientation = Orientation.Horizontal;
        _slider.ValueChanged += (_, __) => ValueChanged?.Invoke(this, EventArgs.Empty);
    }
}
