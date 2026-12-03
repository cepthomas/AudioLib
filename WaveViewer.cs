using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using System.Diagnostics;
using NAudio.Wave;
using Ephemera.NBagOfTricks;


namespace Ephemera.AudioLib;

/// <summary>Simple mono wave display.</summary>
public partial class WaveViewer : UserControl
{
    #region Fields
    /// <summary>For drawing text.</summary>
    readonly StringFormat _format = new() { LineAlignment = StringAlignment.Center, Alignment = StringAlignment.Center };

    /// <summary>The data buffer.</summary>
    float[] _vals = [];

    /// <summary>Extent of _vals.</summary>
    float _minVal = 0;

    /// <summary>Extent of _vals.</summary>
    float _maxVal = 0;

    /// <summary>Last pixel seen.</summary>
    int _lastXPos = 0;

    /// <summary>How to snap.</summary>
    SnapType _snap = SnapType.Fine;

    /// <summary>Map between data and view. Essentially the zoom factor.</summary>
    int _samplesPerPixel = 0;

    /// <summary>First visible sample.</summary>
    int _visStartSample = 0;

    /// <summary>How many visible samples.</summary>
    int _visNumSamples = 0;

    /// <summary>Viewing flavor.</summary>
    ITranslator _translator = new SampleTranslator();

    /// <summary>For drawing text.</summary>
    readonly SolidBrush _textBrush = new(Color.Black);

    /// <summary>Cosmetics.</summary>
    readonly Pen _penWave = new(Color.Black, 1);

    /// <summary>Cosmetics.</summary>
    readonly Pen _penGrid = new(Color.LightGray, 1);

    /// <summary>Cosmetics.</summary>
    readonly Pen _penMark = new(Color.Red, 1);

    /// <summary>Debug.</summary>
    readonly bool _trace = true;
    #endregion

    #region Designer fields
    readonly ToolTip toolTip;
    readonly IContainer components;
    #endregion

    #region Properties
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public WaveSelectionMode SelectionMode { set => _translator = Translator.Create(value); }

    /// <summary>The waveform color.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Color WaveColor { set { _penWave.Color = value; Invalidate(); } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Color GridColor { set { _penGrid.Color = value; Invalidate(); } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Color MarkColor { set { _penMark.Color = value; Invalidate(); } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Color TextColor { set { _textBrush.Color = value; Invalidate(); } }

    /// <summary>For drawing text.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Font TextFont { get; set; } = new("Calibri", 10, FontStyle.Regular, GraphicsUnit.Point, 0);

    /// <summary>Owner can add some menu items.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public List<ToolStripItem> ExtraMenuItems { get; set; } = [];

    /// <summary>Client gain adjustment.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public float Gain { get { return _gain; } set { _gain = value; Invalidate(); } }
    float _gain = 1.0f;


    /// <summary>Current user selection.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public Selection Sel { get { return _sel; } set { _sel = value; Recalc(); } }
    Selection _sel = new();
    //Selection _sel = Selection.NONE;



    ///// <summary>Selection start sample. -1 means no selection.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    //public int SelStart { get { return _selStart; } set { _selStart = value; Recalc(); } }
    //int _selStart = -1;

    ///// <summary>Selection length in samples. 0 means to the end.</summary>
    //[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    //public int SelLength { get { return _selLength; } set { _selLength = value; Recalc(); } }
    //int _selLength = 0;



    /// <summary>General purpose marker location. -1 means no marker.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
    public int Marker { get { return _marker; } set { _marker = value; Recalc(); } }
    int _marker = -1;
    #endregion

    #region Events
    /// <summary>Value changed by user. Notify owner for display.</summary>
    public enum WhatChange { None, Gain, Marker, SelStart, SelLength, Trace }
    public event EventHandler<StateChangeEventArgs>? StateChange;
    public class StateChangeEventArgs : EventArgs
    {
        public WhatChange What { get; set; } = WhatChange.None;
        public object? Value { get; set; } = null;
    }
    #endregion

    #region Lifecycle
    /// <summary>
    /// Default constructor.
    /// </summary>
    public WaveViewer()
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

        ContextMenuStrip = new(components);
        ContextMenuStrip.Opening += ContextMenuStrip_Opening;

        Name = "WaveViewer";

        ResumeLayout(false);
    }

    /// <summary>
    /// Get everything from data source. Client must do this before setting selection.
    /// </summary>
    /// <param name="prov">Source</param>
    public void Init(ISampleProvider prov)
    {
        _vals = AudioUtils.ReadAll(prov);

        _maxVal = _vals.Length > 0 ? _vals.Max() : 0;
        _minVal = _vals.Length > 0 ? _vals.Min() : 0;
        //prov.Rewind();

        //_selStart = -1;
        //_selLength = 0;
        _sel = null;// Selection.NONE;
        _marker = -1;

        Reset();
    }

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _penWave.Dispose();
            _penGrid.Dispose();
            _penMark.Dispose();
            _format.Dispose();
            toolTip.Dispose();
            TextFont.Dispose();
            components.Dispose();
        }
        base.Dispose(disposing);
    }
    #endregion

    #region Context menu
    /// <summary>
    /// Create context menu.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    void ContextMenuStrip_Opening(object? sender, CancelEventArgs e)
    {
        ContextMenuStrip!.Items.Clear();

        // Set up main menu.
        ContextMenuStrip.Items.Add("Reset View", null, (_, __) => Reset());
        ContextMenuStrip.Items.Add("Fit Gain", null, (_, __) => FitGain());
        ContextMenuStrip.Items.Add("Reset Gain", null, (_, __) => ResetGain());
        ContextMenuStrip.Items.Add(new ToolStripSeparator());
        ContextMenuStrip.Items.Add("Snap Coarse", null, (_, __) => SetSnap(SnapType.Coarse));
        ContextMenuStrip.Items.Add("Snap Fine", null, (_, __) => SetSnap(SnapType.Fine));
        ContextMenuStrip.Items.Add("Snap Off", null, (_, __) => SetSnap(SnapType.None));

        if (_sel is not null) // (_sel.Start >= 0 && _sel.Length > 0)
        {
            ContextMenuStrip.Items.Add(new ToolStripSeparator());
            ContextMenuStrip.Items.Add("Go To Selection", null, (_, __) => GoToSelection());
            ContextMenuStrip.Items.Add("Remove Selection", null, (_, __) => { _sel = null; Invalidate(); });
            //ContextMenuStrip.Items.Add("Remove Selection", null, (_, __) => { _sel.Start = -1; _sel.Length = 0; Invalidate(); });
        }

        if (_marker >= 0)
        {
            ContextMenuStrip.Items.Add(new ToolStripSeparator());
            ContextMenuStrip.Items.Add("Go To Marker", null, (_, __) => GoToMarker());
            ContextMenuStrip.Items.Add("Remove Marker", null, (_, __) => Marker = -1 );
        }

        // Owner might have something to add.
        ExtraMenuItems.ForEach(m => ContextMenuStrip.Items.Add(m));
    }
    #endregion

    #region UI handlers
    /// <summary>
    /// Handle mouse wheel.
    ///  - ctrl-scroll => zoom
    ///  - shift-scroll => Y gain
    ///  - scroll => X pan
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseWheel(MouseEventArgs e)
    {
        HandledMouseEventArgs hme = (HandledMouseEventArgs)e;
        hme.Handled = true; // This prevents the mouse wheel event from getting back to the parent.

        // Y gain adjustment multiplier.
        const float GAIN_INCREMENT = 0.05f;
        // X zoom adjustment multiplier. Pixel.
        const int ZOOM_INCREMENT = 10;
        // Number of pixels to X pan. Pixel.
        const int PAN_INCREMENT_PIXELS = 10;

        // Which way? Assume up => right, in.
        bool up = e.Delta > 0;
        Trace($"delta:{e.Delta} up:{up}");

        switch (ModifierKeys)
        {
            case Keys.None: // X pan
                {
                    if ((_visStartSample + _visNumSamples < _vals.Count()) || !up)
                    {
                        // How far to shift.
                        int change = _samplesPerPixel * PAN_INCREMENT_PIXELS;
                        change *= up ? 1 : -1; // assume right=up
                        int centerSample = _visStartSample + _visNumSamples / 2;
                        CenterAt(centerSample + change);
                        Trace($"CenterAt:{centerSample + change}");
                    }
                }
                break;

            case Keys.Control: // X zoom at mouse
                {
                    int change = _samplesPerPixel / ZOOM_INCREMENT;
                    if (change == 0) change = 1; // ensure min
                    _samplesPerPixel += up ? -change : +change;
                    int centerSample = Internal.PixelToSample(e.Location.X, Width, 0, _vals.Length);
                    CenterAt(centerSample);
                    Trace($"CenterAt:{centerSample}");
                }
                break;

            case Keys.Shift: // Y gain
                {
                    _gain += up ? GAIN_INCREMENT : -GAIN_INCREMENT;
                    _gain = (float)MathUtils.Constrain(_gain, 0.0, AudioLibConfig.MaxGain);
                    StateChange?.Invoke(this, new() { Value =  Gain = _gain });
                    Invalidate();
                }
                break;
        };

        base.OnMouseWheel(e);
    }

    /// <summary>
    /// Handle mouse clicks to select things.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseClick(MouseEventArgs e)
    {
        var sample = Internal.PixelToSample(e.X, Width, _visStartSample, _visStartSample + _visNumSamples);
        sample = _translator.Snap(sample, _snap);
        StateChangeEventArgs? args = null;

        if (sample >= 0)
        {
            switch (e.Button, ModifierKeys)
            {
                case (MouseButtons.Left, Keys.Alt): // marker
                    _marker = sample;
                    Recalc();
                    args = new() { What = WhatChange.Marker };
                    break;

                case (MouseButtons.Left, Keys.Control): // sel start
                    _sel = new(sample, _sel.End);//.Length + _sel.Start - sample);
                    Recalc();
                    args = new() { What = WhatChange.SelStart };
                    break;

                case (MouseButtons.Left, Keys.Shift): // sel end
                    //_selLength = sample - _selStart;
                    _sel = new(_sel.Start, sample);
                    Recalc();
                    args = new() { What = WhatChange.SelLength };
                    break;


                //case (MouseButtons.Left, Keys.Control): // sel start
                //    //_selStart = sample;
                //    _sel = new(sample, _sel.Length + _sel.Start - sample);
                //    Recalc();
                //    args = new() { What = WhatChange.SelStart };
                //    break;

                //case (MouseButtons.Left, Keys.Shift): // sel end
                //    //_selLength = sample - _selStart;
                //    _sel = new(_sel.Start, sample - _sel.Start);
                //    Recalc();
                //    args = new() { What = WhatChange.SelLength };
                //    break;

                default:
                    // Nada.
                    break;
            }

            if (args is not null)
            {
                StateChange?.Invoke(this, args);
                Invalidate();
            }
        }

        base.OnMouseDoubleClick(e);
    }

    /// <summary>
    /// Handle mouse move. Just for tooltip currently.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (e.X != _lastXPos)
        {
            var sample = Internal.PixelToSample(e.X, Width, _visStartSample, _visStartSample + _visNumSamples);
            sample = _translator.Snap(sample, _snap);
            toolTip.SetToolTip(this, _translator.Format(sample));
            _lastXPos = e.X;
        }

        base.OnMouseMove(e);
    }

    /// <summary>
    /// Key press.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        e.Handled = true;

        switch (e.KeyCode)
        {
            case Keys.G: // reset gain to default
                ResetGain();
                break;

            case Keys.H: // reset everything to initial full view
                Reset();
                break;

            case Keys.M: // go to marker
                GoToMarker();
                break;

            case Keys.S: // go to selection
                GoToSelection();
                break;

            case Keys.F: // snap fine
                SetSnap(SnapType.Fine);
                break;

            case Keys.C: // snap coarse
                SetSnap(SnapType.Coarse);
                break;

            case Keys.N: // snap none
                SetSnap(SnapType.None);
                break;

            default:
                e.Handled = false;
                break;
        }

        base.OnKeyDown(e);
    }

    /// <summary>
    /// Resize handler.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnResize(EventArgs e)
    {
        Recalc();
        base.OnResize(e);
    }
    #endregion

    #region Drawing
    /// <summary>
    /// Paint the waveform. In simple mode support just the waveform with no zoom, pan, etc.
    /// </summary>
    protected override void OnPaint(PaintEventArgs pe)
    {
        const int Y_NUM_LINES = 5;
        const float Y_SPACING = 0.25f;
        const int X_NUM_LINES = 10; // approximately

        // Setup.
        pe.Graphics.Clear(BackColor);

        if (_vals is null || _vals.Length == 0)
        {
            pe.Graphics.DrawString("No data", TextFont, _textBrush, ClientRectangle, _format);
            return;
        }

        // Draw everything from bottom up.

        // Y grid lines.
        _penGrid.Width = 1;
        for (int i = -Y_NUM_LINES; i <= Y_NUM_LINES; i++)
        {
            float val = i * Y_SPACING;
            float yGrid = MathUtils.Map(val, -Y_NUM_LINES * Y_SPACING, Y_NUM_LINES * Y_SPACING, 0, Height);

            // Some special treatments.
            switch (i)
            {
                case 0:
                    // Origin is a bit thicker.
                    _penGrid.Width = 5;
                    pe.Graphics.DrawLine(_penGrid, 50, yGrid, Width, yGrid);
                    _penGrid.Width = 1;
                    pe.Graphics.DrawString($"{-val:0.00}", TextFont, _textBrush, 25, yGrid, _format);
                    break;
                        
                case Y_NUM_LINES:
                case -Y_NUM_LINES:
                    // No label.
                    break;
                        
                default:
                    // The main lines.
                    pe.Graphics.DrawLine(_penGrid, 50, yGrid, Width, yGrid);
                    pe.Graphics.DrawString($"{-val:0.00}", TextFont, _textBrush, 25, yGrid, _format);
                    break;
            }
        }

        // X grid lines.
        // Calc the x increment and fit to a fine or coarse set.
        int sampincr = RoundGranular(_visNumSamples / X_NUM_LINES);
        HashSet<int> set = [];

        // Try coarse.
        for (int incr = _visStartSample; incr < _visStartSample + _visNumSamples; incr++)
        {
            set.Add(_translator.Snap(incr, SnapType.Coarse));
        }
        if (set.Count < 5)
        {
            // Try fine.
            for (int incr = _visStartSample; incr < _visStartSample + _visNumSamples; incr++)
            {
                set.Add(_translator.Snap(incr, SnapType.Fine));
            }
        }
        var list = set.OrderBy(x => x).ToList();

        // Shorten if too long.
        if (list.Count > 10)
        {
            int prune = list.Count / 10 + 1;
            List<int> newList = [];
            for (int i = 0; i < list.Count; i++)
            {
                if (i % prune == 0)
                {
                    newList.Add(list[i]);
                }
            }
            list = newList;
        }

        // Show them.
        _format.Alignment = StringAlignment.Far;
        for (int xs = 1; xs < list.Count; xs++)
        {
            float xGrid = MathUtils.Map(list[xs], _visStartSample, _visStartSample + _visNumSamples, 0, Width);
            pe.Graphics.DrawLine(_penGrid, xGrid, 0, xGrid, Height);
            pe.Graphics.DrawString($"{_translator.Format(list[xs])}", TextFont, _textBrush, xGrid, 10, _format);
        }
        _format.Alignment = StringAlignment.Center;

        // Show info.
        var info = new List<string>
        {
            $"Gain:{_gain:0.00}",
            $"Snap:{_snap}",
            $"SelStart:{_translator.Format(_sel.Start)}",
            $"SelLength:{_translator.Format(_sel.Length)}",
            $"Marker:{_translator.Format(_marker)}",
            // $"VisStart:{ConverterOps.Format(_visibleStart)}",
            // $"VisLength:{ConverterOps.Format(_visibleLength)}"
        };
        //pe.Graphics.DrawString(string.Join("  ", info), TextFont, _textBrush, Width / 2, Height - 10, _format);

        // Then the data.
        if (_samplesPerPixel > 0)
        {
            var peaks = AudioUtils.GetPeaks(_vals, _visStartSample, _samplesPerPixel, Width);

            for (int i = 0; i < peaks.Count; i++)
            {
                // +1 => 0  -1 => Height
                int max = (int)MathUtils.Map(peaks[i].max * _gain, 1.0f, -1.0f, 0, Height);
                int min = (int)MathUtils.Map(peaks[i].min * _gain, 1.0f, -1.0f, 0, Height);

                // Make sure there's always at least one dot.
                if (max == min)
                {
                    if (max > 0) { min--; }
                    else { max++; }
                }

                pe.Graphics.DrawLine(_penWave, i, max, i, min);
            }
        }
        else // Not enough data - just show what we have.
        {
            for (int i = 0; i < _vals.Length; i++)
            {
                // +1 => 0  -1 => Height
                int yVal = (int)MathUtils.Map(_vals[i] * _gain, 1.0f, -1.0f, 0, Height);
                pe.Graphics.DrawRectangle(_penWave, i, yVal, 1, 1);
            }
        }

        // Selection?
        if (_sel.Valid)// != Selection.NONE)
        {
            int x = Internal.SampleToPixel(_sel.Start, Width, _visStartSample, _visStartSample + _visNumSamples);
            if (x >= 0)
            {
                pe.Graphics.DrawLine(_penMark, x, 0, x, Height);
                pe.Graphics.FillPolygon(_penMark.Brush, new PointF[] { new(x, 10), new(x + 10, 15), new(x, 20) });
            }

            int end = _sel.Length > 0 ? _sel.Start + _sel.Length : _vals.Length;

            x = Internal.SampleToPixel(end, Width, _visStartSample, _visStartSample + _visNumSamples);
            if (x >= 0)
            {
                pe.Graphics.DrawLine(_penMark, x, 0, x, Height);
                pe.Graphics.FillPolygon(_penMark.Brush, new PointF[] { new(x, 10), new(x - 10, 15), new(x, 20) });
            }
        }

        // Marker?
        if (_marker >= 0)
        {
            int x = Internal.SampleToPixel(_marker, Width, _visStartSample, _visStartSample + _visNumSamples);
            if (x >= 0)
            {
                pe.Graphics.DrawLine(_penMark, x, 0, x, Height);
                pe.Graphics.FillEllipse(_penMark.Brush, x - 5, 10, 10, 10);
            }
        }

        // Local func.
        int RoundGranular(int val)
        {
            var numdigits = MathUtils.NumDigits(val);
            var granularity = Math.Pow(10, numdigits - 1);
            return MathUtils.Clamp(val, (int)granularity, false);
        }
    }
    #endregion

    #region Public API
    /// <summary>
    /// Fit the wave exactly.
    /// </summary>
    public void FitGain()
    {
        float max = Math.Max(Math.Abs(_maxVal), Math.Abs(_minVal));
        Gain = 1.0f / max;
        StateChange?.Invoke(this, new() { What = WhatChange.Gain });
    }

    /// <summary>
    /// Go to unity gain.
    /// </summary>
    public void ResetGain()
    {
        Gain = 1.0f;
        StateChange?.Invoke(this, new() { What = WhatChange.Gain });
    }

    /// <summary>
    /// Go to the current selection.
    /// </summary>
    public void GoToSelection()
    {
        if (_sel.Valid)// != Selection.NONE)
        {
            CenterAt(_sel.Start);
        }
    }

    /// <summary>
    /// Go to the current marker.
    /// </summary>
    public void GoToMarker()
    {
        if (_marker >= 0)
        {
            CenterAt(_marker);
        }
    }

    /// <summary>
    /// Set snap.
    /// </summary>
    public void SetSnap(SnapType snap)
    {
        _snap = snap;
        Invalidate();
    }

    /// <summary>
    /// Show original full view.
    /// </summary>
    public void Reset()
    {
        _visStartSample = 0;
        _samplesPerPixel = _vals.Length / Width;
        Recalc();
    }

    /// <summary>
    /// Render a bitmap suitable for navigation.
    /// </summary>
    /// <param name="width"></param>
    /// <param name="height"></param>
    /// <param name="drawColor"></param>
    /// <param name="backColor"></param>
    /// <param name="fit"></param>
    /// <returns></returns>
    public Bitmap RenderThumbnail(int width, int height, Color drawColor, Color backColor, bool fit)
    {
        Bitmap bmp = new(width, height);

        using (Graphics graphics = Graphics.FromImage(bmp))
        using (Pen penDraw = new(drawColor, 1))
        {
            graphics.Clear(backColor);

            float gain = fit ? 0.9f / Math.Max(Math.Abs(_maxVal), Math.Abs(_minVal)) : _gain;
            int samplesPerPixel = _vals.Length / width;

            if (samplesPerPixel > 0)
            {
                var peaks = AudioUtils.GetPeaks(_vals, 0, samplesPerPixel, width);

                for (int i = 0; i < peaks.Count; i++)
                {
                    // +1 => 0  -1 => height
                    int max = (int)MathUtils.Map(peaks[i].max * gain, 1.0f, -1.0f, 0, height);
                    int min = (int)MathUtils.Map(peaks[i].min * gain, 1.0f, -1.0f, 0, height);

                    // Make sure there's always at least one dot.
                    if (max == min)
                    {
                        if (max > 0) { min--; }
                        else { max++; }
                    }

                    graphics.DrawLine(penDraw, i, max, i, min);
                }
            }
            else // Not enough data - just show what we have.
            {
                for (int i = 0; i < _vals.Length; i++)
                {
                    // +1 => 0  -1 => height
                    int yVal = (int)MathUtils.Map(_vals[i] * gain, 1.0f, -1.0f, 0, height);
                    graphics.DrawRectangle(penDraw, i, yVal, 1, 1);
                }
            }
        }

        return bmp;
    }
    #endregion

    #region Private functions
    /// <summary>
    /// Diagnostic.
    /// </summary>
    /// <param name="s"></param>
    void Trace(string s)
    {
        if (_trace)
        {
            StateChange?.Invoke(this, new() { What = WhatChange.Trace, Value = s });
        }
    }

    /// <summary>
    /// Update geometry per user changes. Calls Invalidate().
    /// When changes in: _samplesPerPixel, _visibleStart, _marker, _selStart, _selLength, Width.
    /// </summary>
    void Recalc()
    {
        if (_sel.Valid)// != Selection.NONE)
        {
            int sppMax = _vals.Length / Width;
            _samplesPerPixel = MathUtils.Constrain(_samplesPerPixel, 0, sppMax);

            var selStart = MathUtils.Constrain(_sel.Start, -1, _vals.Length);
            var selLength = MathUtils.Constrain(_sel.Length, 0, _vals.Length - _sel.Start);
            _sel = new(selStart, selLength);

            _marker = MathUtils.Constrain(_marker, -1, _vals.Length);
            _visStartSample = MathUtils.Constrain(_visStartSample, 0, _vals.Length);
            _visNumSamples = Width * _samplesPerPixel;
        }

        Invalidate();
    }

    /// <summary>
    /// Pan to new center location sample.
    /// </summary>
    /// <param name="center">Center around this sample.</param>
    void CenterAt(int center)
    {
        _visStartSample = center - _visNumSamples / 2;
        Recalc();
    }
    #endregion
}
