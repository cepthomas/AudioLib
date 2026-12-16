using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib;

/// <summary>The control.</summary>
public partial class TimeBar : UserControl
{
    #region Fields
    /// <summary>For tracking mouse moves.</summary>
    int _lastXPos = 0;

    /// <summary>For drawing text.</summary>
    readonly StringFormat _format = new() { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };

    /// <summary>For drawing text.</summary>
    readonly SolidBrush _textBrush = new(Color.Black);

    /// <summary>For drawing markers.</summary>
    readonly Pen _penMark = new(Color.Red, 2);

    /// <summary>For drawing progress.</summary>
    readonly Pen _penProgress = new(Color.LightGray, 2);

    /// <summary>How to snap.</summary>
    readonly SnapType _snap = SnapType.Fine;

    /// <summary>Viewing flavor.</summary>
    ITranslator _translator = new SampleTranslator();
    #endregion

    #region Designer fields
    readonly ToolTip toolTip;
    readonly IContainer components;
    #endregion

    #region Properties
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public WaveSelectionMode SelectionMode { set => _translator = Translator.Create(value); }

    /// <summary>Where we be now in samples.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public int Current { get { return _current; } set { _current = value; Invalidate(); } } // Refresh
    int _current = 0;

    /// <summary>Total length in samples.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public int Length { get { return _length; } set { _length = value; Invalidate(); } }
    int _length = 0;

    /// <summary>Current user selection. NB: Set makes a copy of original.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public ClipSelection Selection { get { return _sel; } set { _sel = new(value); Invalidate(); } }
    ClipSelection _sel = new(0); // default

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Color ProgressColor { set { _penProgress.Color = value; Invalidate(); } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Color MarkColor { set { _penMark.Color = value; Invalidate(); } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Color TextColor { set { _textBrush.Color = value; Invalidate(); } }

    /// <summary>Big font.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Font FontLarge { get; set; } = new("Microsoft Sans Serif", 20, FontStyle.Regular, GraphicsUnit.Point, 0);

    /// <summary>Baby font.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Font FontSmall { get; set; } = new("Microsoft Sans Serif", 10, FontStyle.Regular, GraphicsUnit.Point, 0);

    /// <summary>Optional background.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Bitmap? Thumbnail { get { return _thumbnail; } set { _thumbnail = value; Invalidate(); } }
    Bitmap? _thumbnail = null;
    #endregion

    #region Events
    /// <summary>Value changed by user.</summary>
    public event EventHandler? CurrentChanged;
    #endregion

    #region Lifecycle
    /// <summary>
    /// Constructor.
    /// </summary>
    public TimeBar()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

        components = new Container();

        SuspendLayout();

        toolTip = new(components)
        {
            AutomaticDelay = 0,
            AutoPopDelay = 0,
            InitialDelay = 300,
            ReshowDelay = 0
        };

        Name = "TimeBar";

        ResumeLayout(false);
    }

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            toolTip.Dispose();
            _textBrush.Dispose();
            _penMark.Dispose();
            _penProgress.Dispose();
            _format.Dispose();
        }
        base.Dispose(disposing);
    }
    #endregion

    #region Public functions
    /// <summary>
    /// Go around the block.
    /// </summary>
    public void Reset()
    {
        _thumbnail?.Dispose();
        _thumbnail = null;
        _current = 0;
        _length = 0;
        _sel.Reset();

        Invalidate();
    }
    #endregion

    #region Drawing
    /// <summary>
    /// Draw the slider.
    /// </summary>
    protected override void OnPaint(PaintEventArgs pe)
    {
        // Validate times.
        _current = MathUtils.Constrain(_current, 0, _length);

        // Draw the thumbnail.
        if (Thumbnail is not null)
        {
            pe.Graphics.DrawImage(Thumbnail, 0, 0);
        }
        else // simple background
        {
            pe.Graphics.Clear(BackColor);
        }

        // Show the selection.
        if (_sel.Valid)
        {
            int xst = SampleToPixel(_sel.Start, Width, 0, _length);
            int xend = SampleToPixel(_sel.End, Width, 0, _length);
            pe.Graphics.DrawLine(_penMark, xst, 0, xst, Height);
            pe.Graphics.DrawLine(_penMark, xend, 0, xend, Height);
            //pe.Graphics.DrawRectangle(_penMark, xst, 0, xend, Height);
        }

        // Draw the progress.
        int x = SampleToPixel(_current, Width, 0, _length);
        pe.Graphics.DrawLine(_penProgress, x, 0, x, Height);
        //int dstart = SampleToPixel(_start);
        //int dend = SampleToPixel(_current);
        //pe.Graphics.FillRectangle(_brushProgress, dstart, 0, dend, Height);

        // Draw text.
        _format.Alignment = StringAlignment.Center;
        var sss = _translator.Format(_current);
        pe.Graphics.DrawString(_translator.Format(_current), FontLarge, _textBrush, ClientRectangle, _format);
        //_format.Alignment = StringAlignment.Near;
        //pe.Graphics.DrawString(ConverterOps.Format(_sel.Start), FontSmall, _textBrush, ClientRectangle, _format);
        _format.Alignment = StringAlignment.Far;
        pe.Graphics.DrawString(_translator.Format(_length), FontSmall, _textBrush, ClientRectangle, _format);
    }
    #endregion

    #region UI handlers
    /// <summary>
    /// Handle mouse position changes.
    /// </summary>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (e.X != _lastXPos)
        {
            var sample = PixelToSample(e.X, Width, 0, _length);
            sample = _translator.Snap(sample, _snap);
            toolTip.SetToolTip(this, _translator.Format(sample));
            _lastXPos = e.X;
        }

        base.OnMouseMove(e);
    }

    /// <summary>
    /// Handle dragging.
    /// </summary>
    protected override void OnMouseDown(MouseEventArgs e)
    {
        var sample = PixelToSample(e.X, Width, 0, _length);
        _current = _translator.Snap(sample, _snap);
        CurrentChanged?.Invoke(this, new EventArgs());
        base.OnMouseDown(e);
    }
    #endregion

    #region Private functions
    /// <summary>Convert X pos to sample index.</summary>
    /// <param name="pixel">Control pixel X.</param>
    /// <param name="width">Control width.</param>
    /// <param name="sampleMin"></param>
    /// <param name="sampleMax"></param>
    /// <returns>Corresponding sample or -1 if not visible.</returns>
    int PixelToSample(int pixel, int width, int sampleMin, int sampleMax)
    {
        return (pixel >= 0 && pixel < width && sampleMax > sampleMin) ?
            MathUtils.Map(pixel, 0, width, sampleMin, sampleMax) :
            -1;
    }

    /// <summary>Find sample visible location.</summary>
    /// <param name="sample"></param>
    /// <returns>The pixel or -1 if not visible.</returns>
    /// <param name="width">Control width.</param>
    /// <param name="sampleMin"></param>
    /// <param name="sampleMax"></param>
    int SampleToPixel(int sample, int width, int sampleMin, int sampleMax)
    {
        return (sample >= 0 && sampleMax > sampleMin) ?
            MathUtils.Map(sample, sampleMin, sampleMax, 0, width) :
            -1;
    }
    #endregion
}
