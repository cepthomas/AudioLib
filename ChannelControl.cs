using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using Ephemera.NBagOfTricks;
using Ephemera.NBagOfUis;


namespace Ephemera.AudioLib;


// TODO1 harmonize with MidiLib?
// TODO1 needs debug
// TODO1 hook up meter(s).
// TODO1 NBagOfUis\Slider.cs: log/db for volume use.  >>> NAudio3\src\NAudio.WinForms\Gui\VolumeSlider.cs
// TODO1 NBagOfUis\Meter.cs: Add damped/vu, peak/hold  >>> NAudio3\src\NAudio.WinForms\Gui\VolumeMeter.cs


#region Types
/// <summary>Channel playing.</summary>
public enum ChannelState { Normal, Solo, Mute }
#endregion


[DesignTimeVisible(true)]
public partial class ChannelControl : UserControl
{
    #region Fields
    readonly Color _bgo = DefaultBackColor;

    #endregion

    #region Properties - functional
    /// <summary>For muting/soloing.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public ChannelState State { get; set; }

    /// <summary>Control is selected</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public bool Selected
    {
        get { return _selected; }
        set { _selected = value; BackColor = _selected ? SelectedColor : BackColor; }
    }
    bool _selected = false;

    /// <summary>Current volume.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public double Volume
    {
        get { return sldVolume.Value; }
        set { sldVolume.Value = value; }
    }

    /// <summary>Current pan.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public double Pan
    {
        get { return panChannel.Value; }
        set { panChannel.Value = value; }
    }
    #endregion

    #region Properties - cosmetic
    /// <summary>Main info for user.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public string Info1
    {
        get { return lblInfo.Text; }
        set { lblInfo.Text = value; }
    }

    /// <summary>Extra text for tooltip.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Browsable(false)]
    public string Info2
    {
        set { toolTip.SetToolTip(lblInfo, value); }
    }

    /// <summary>Drawing the active elements of a control.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Color DrawColor
    {
        set
        {
            sldVolume.DrawColor = value;
            panChannel.DrawColor = value;
            meter1.DrawColor = value;
            meter2.DrawColor = value;
        }
        get
        {
            return sldVolume.DrawColor;
        }
    }

    /// <summary>Drawing the control when selected.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public Color SelectedColor { get; set; } = Color.LightPink;
    #endregion

    #region Events
    /// <summary>Notify host of UI changes.</summary>
    public class StateChangeEventArgs : EventArgs { }
    public event EventHandler<StateChangeEventArgs>? StateChange;

    /// <summary>Notify host of UI changes.</summary>
    public class SelectChangeEventArgs : EventArgs { public bool MultiSelect { get; set; } = false; }
    public event EventHandler<SelectChangeEventArgs>? SelectChange;

    /// <summary>Notify host of UI changes.</summary>
    public class InfoClickEventArgs : EventArgs { }
    public event EventHandler<InfoClickEventArgs>? InfoClick;
    #endregion

    #region Lifecycle
    /// <summary>
    /// Normal constructor.
    /// </summary>
    public ChannelControl()
    {
        SetStyle(ControlStyles.DoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        InitializeComponent();

        //??? if (Options.HasFlag(DisplayOptions.Fx))
        //lblInfo, sldVolume, panChannel, lblSolo, lblMute,  btnFx, meter1, meter2, 

        // Volume slider.
        sldVolume.Minimum = 0.0;
        sldVolume.Maximum = AudioLibConfig.MaxVolume;
        sldVolume.Resolution = AudioLibConfig.VolumeResolution;
        sldVolume.Label = "volume";
        //sldVolume.ValueChanged += Volume_ValueChanged;
        sldVolume.BackColor = _bgo;

        // Pan
        panChannel.Value = 0;
        panChannel.BackColor = _bgo;
        //panChannel.ValueChanged += PanChannel_ValueChanged;

        // Solo/mute checkboxes.
        lblSolo.Click += SoloMute_Click;
        lblSolo.BackColor = _bgo;

        lblMute.Click += SoloMute_Click;
        lblMute.BackColor = _bgo;

        // FX
        btnFx.BackColor = _bgo;
        btnFx.Click += Fx_Click;

        // Info textbox.
        lblInfo.AutoEllipsis = true;
        lblInfo.Click += ChannelInfo_Click;
        lblInfo.BackColor = _bgo;

        // Meters
        meter1.BackColor = _bgo;
        meter2.BackColor = _bgo;

        // Finalize the control.
        toolTip.InitialDelay = 100;
    }

    /// <summary>
    /// Apply customization from system. Properties should be valid now.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
    }
    #endregion

    #region Handlers for user selections
    /// <summary>
    /// User clicked info aka selected it. Maybe host would like to do something.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    void ChannelInfo_Click(object? sender, EventArgs e)
    {
        InfoClick?.Invoke(this, new());
    }

    /// <summary>
    /// Handles solo and mute.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// <exception cref="AudioLibException"></exception>
    void SoloMute_Click(object? sender, EventArgs e)
    {
        var lbl = sender as Label;

        // Figure out state.
        if (lbl == lblSolo)
        {
            if (lblSolo.BackColor == DrawColor) // on
            {
                State = ChannelState.Normal;
                lblSolo.BackColor = _bgo;
            }
            else // off
            {
                State = ChannelState.Solo;
                lblSolo.BackColor = DrawColor;
                lblMute.BackColor = _bgo;
            }
        }
        else if (lbl == lblMute)
        {
            if (lblMute.BackColor == DrawColor) // on
            {
                State = ChannelState.Normal;
                lblMute.BackColor = _bgo;
            }
            else // off
            {
                State = ChannelState.Mute;
                lblMute.BackColor = DrawColor;
                lblSolo.BackColor = _bgo;
            }
        }
        else
        {
            throw new AudioLibException($"Unknown label {lbl}");
        }

        // Notify host.
        StateChange?.Invoke(this, new());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// <exception cref="NotImplementedException"></exception>
    void Fx_Click(object? sender, EventArgs e)
    {

    }

    /// <summary>
    /// User item selection(s).
    /// </summary>
    /// <param name="e"></param>
    protected override void OnMouseClick(MouseEventArgs e)
    {
        // Debug.WriteLine($"OnMouseClick {_ctrl}");

        if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
        {
            // Multiselect
            Selected = !Selected;
            SelectChange?.Invoke(this, new() { MultiSelect = true });
        }
        else
        {
            // Single select
            Selected = !Selected;
            SelectChange?.Invoke(this, new() { MultiSelect = false });
        }

        base.OnMouseClick(e);
    }

    // protected override void OnMouseEnter(EventArgs e)
    // protected override void OnMouseLeave(EventArgs e)
    // protected override void OnMouseDown(MouseEventArgs e)
    // protected override void OnMouseUp(MouseEventArgs e)
    #endregion

    #region Misc
    /// <summary>Read me.</summary>
    public override string ToString()
    {
        return lblInfo.Text;
    }
    #endregion
}
