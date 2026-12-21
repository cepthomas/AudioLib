using System.Drawing;
using System.Windows.Forms;
using Ephemera.NBagOfUis;


namespace Ephemera.AudioLib;

partial class ChannelControl
{
    /// <summary> 
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblInfo = new Label();
        toolTip = new ToolTip(components);
        ctrlVol = new VolumeControl();
        panChannel = new Panner();
        lblSolo = new Label();
        lblMute = new Label();
        btnFx = new Button();
        ctrlMeter1 = new VolumeMeter();
        ctrlMeter2 = new VolumeMeter();
        SuspendLayout();
        // 
        // lblInfo
        // 
        lblInfo.BorderStyle = BorderStyle.FixedSingle;
        lblInfo.Location = new System.Drawing.Point(3, 0);
        lblInfo.Name = "lblInfo";
        lblInfo.Size = new System.Drawing.Size(196, 24);
        lblInfo.TabIndex = 1;
        lblInfo.Text = "info";
        // 
        // ctrlVol
        // 
        ctrlVol.BorderStyle = BorderStyle.FixedSingle;
        ctrlVol.Location = new System.Drawing.Point(75, 27);
        ctrlVol.Name = "ctrlVol";
        ctrlVol.Size = new System.Drawing.Size(78, 34);
        ctrlVol.TabIndex = 2;
        // 
        // panChannel
        // 
        panChannel.BorderStyle = BorderStyle.FixedSingle;
        panChannel.Location = new System.Drawing.Point(3, 27);
        panChannel.Name = "panChannel";
        panChannel.Size = new System.Drawing.Size(66, 34);
        panChannel.TabIndex = 3;
        // 
        // lblSolo
        // 
        lblSolo.BorderStyle = BorderStyle.FixedSingle;
        lblSolo.Location = new System.Drawing.Point(205, 0);
        lblSolo.Name = "lblSolo";
        lblSolo.Size = new System.Drawing.Size(22, 19);
        lblSolo.TabIndex = 4;
        lblSolo.Text = "S";
        // 
        // lblMute
        // 
        lblMute.BorderStyle = BorderStyle.FixedSingle;
        lblMute.Location = new System.Drawing.Point(205, 22);
        lblMute.Name = "lblMute";
        lblMute.Size = new System.Drawing.Size(22, 19);
        lblMute.TabIndex = 5;
        lblMute.Text = "M";
        // 
        // btnFx
        // 
        btnFx.FlatStyle = FlatStyle.Flat;
        btnFx.Location = new System.Drawing.Point(163, 27);
        btnFx.Name = "btnFx";
        btnFx.Size = new System.Drawing.Size(36, 34);
        btnFx.TabIndex = 6;
        btnFx.Text = "FX";
        btnFx.UseVisualStyleBackColor = true;
        // 
        // ctrlMeter1
        // 
        ctrlMeter1.BorderStyle = BorderStyle.FixedSingle;
        ctrlMeter1.Location = new System.Drawing.Point(233, 0);
        ctrlMeter1.Name = "ctrlMeter1";
        ctrlMeter1.Size = new System.Drawing.Size(20, 61);
        ctrlMeter1.TabIndex = 7;
        // 
        // ctrlMeter2
        // 
        ctrlMeter2.BorderStyle = BorderStyle.FixedSingle;
        ctrlMeter2.Location = new System.Drawing.Point(259, 0);
        ctrlMeter2.Name = "ctrlMeter2";
        ctrlMeter2.Size = new System.Drawing.Size(20, 61);
        ctrlMeter2.TabIndex = 8;
        // 
        // ChannelControl
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
        AutoScaleMode = AutoScaleMode.Font;
        Controls.Add(ctrlMeter2);
        Controls.Add(ctrlMeter1);
        Controls.Add(btnFx);
        Controls.Add(lblMute);
        Controls.Add(lblSolo);
        Controls.Add(panChannel);
        Controls.Add(ctrlVol);
        Controls.Add(lblInfo);
        Name = "ChannelControl";
        Size = new System.Drawing.Size(284, 65);
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.ToolTip toolTip;
    private VolumeControl ctrlVol;
    private Panner panChannel;
    private System.Windows.Forms.Label lblSolo;
    private System.Windows.Forms.Label lblMute;
    private Button btnFx;
    private VolumeMeter ctrlMeter1;
    private VolumeMeter ctrlMeter2;
}
