namespace Ephemera.AudioLib.Test;

partial class TestControls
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


    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestControls));
        tvInfo = new Ephemera.NBagOfUis.TextViewer();
        timer1 = new System.Windows.Forms.Timer(components);
        toolStrip1 = new System.Windows.Forms.ToolStrip();
        tsvol1 = new ToolStripVolumeControl();
        toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
        tsBtn = new System.Windows.Forms.ToolStripButton();
        toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        tsmet1 = new ToolStripVolumeMeter();
        toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
        met1 = new VolumeMeter();
        pan1 = new Panner();
        btnYo = new System.Windows.Forms.Button();
        toolTip1 = new System.Windows.Forms.ToolTip(components);
        met2 = new VolumeMeter();
        vol1 = new VolumeControl();
        vol2 = new VolumeControl();
        toolStrip1.SuspendLayout();
        SuspendLayout();
        // 
        // tvInfo
        // 
        tvInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        tvInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        tvInfo.Location = new System.Drawing.Point(13, 288);
        tvInfo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        tvInfo.MatchUseBackground = true;
        tvInfo.MaxText = 10000;
        tvInfo.Name = "tvInfo";
        tvInfo.Prompt = "";
        tvInfo.Size = new System.Drawing.Size(681, 189);
        tvInfo.TabIndex = 5;
        tvInfo.WordWrap = true;
        // 
        // toolStrip1
        // 
        toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
        toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsvol1, toolStripSeparator4, tsBtn, toolStripSeparator1, tsmet1, toolStripSeparator5 });
        toolStrip1.Location = new System.Drawing.Point(0, 0);
        toolStrip1.Name = "toolStrip1";
        toolStrip1.Size = new System.Drawing.Size(708, 43);
        toolStrip1.TabIndex = 25;
        toolStrip1.Text = "toolStrip1";
        // 
        // tsvol1
        // 
        tsvol1.AccessibleName = "toolStripVolumeControl1";
        tsvol1.AutoSize = false;
        tsvol1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        tsvol1.DrawColor = System.Drawing.Color.White;
        tsvol1.Label = "tsvol";
        tsvol1.Maximum = 10D;
        tsvol1.Minimum = 0D;
        tsvol1.Name = "tsvol1";
        tsvol1.Resolution = 0.1D;
        tsvol1.Size = new System.Drawing.Size(150, 40);
        tsvol1.Text = "toolStripVolumeControl1";
        // 
        // toolStripSeparator4
        // 
        toolStripSeparator4.Name = "toolStripSeparator4";
        toolStripSeparator4.Size = new System.Drawing.Size(6, 43);
        // 
        // tsBtn
        // 
        tsBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
        tsBtn.Image = (System.Drawing.Image)resources.GetObject("tsBtn.Image");
        tsBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
        tsBtn.Name = "tsBtn";
        tsBtn.Size = new System.Drawing.Size(29, 40);
        tsBtn.Text = "toolStripButton1";
        // 
        // toolStripSeparator1
        // 
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new System.Drawing.Size(6, 43);
        // 
        // tsmet1
        // 
        tsmet1.AutoSize = false;
        tsmet1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        tsmet1.DrawColor = System.Drawing.Color.White;
        tsmet1.Label = "tsmetLin";
        tsmet1.Maximum = 100D;
        tsmet1.Minimum = 0D;
        tsmet1.Name = "tsmet1";
        tsmet1.Response = VolumeMeter.Ballistic.Linear;
        tsmet1.Size = new System.Drawing.Size(150, 40);
        tsmet1.Text = "toolStripVuMeter1";
        // 
        // toolStripSeparator5
        // 
        toolStripSeparator5.Name = "toolStripSeparator5";
        toolStripSeparator5.Size = new System.Drawing.Size(6, 43);
        // 
        // met1
        // 
        met1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        met1.DrawColor = System.Drawing.Color.OrangeRed;
        met1.Label = "metLogV";
        met1.Location = new System.Drawing.Point(313, 72);
        met1.Maximum = 100D;
        met1.Minimum = 0D;
        met1.Name = "met1";
        met1.Orientation = System.Windows.Forms.Orientation.Vertical;
        met1.Response = VolumeMeter.Ballistic.Log;
        met1.Size = new System.Drawing.Size(69, 193);
        met1.TabIndex = 27;
        // 
        // pan1
        // 
        pan1.BackColor = System.Drawing.Color.MintCream;
        pan1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pan1.DrawColor = System.Drawing.Color.White;
        pan1.Location = new System.Drawing.Point(12, 129);
        pan1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        pan1.Name = "pan1";
        pan1.Size = new System.Drawing.Size(188, 46);
        pan1.TabIndex = 30;
        // 
        // btnYo
        // 
        btnYo.Location = new System.Drawing.Point(399, 46);
        btnYo.Name = "btnYo";
        btnYo.Size = new System.Drawing.Size(90, 85);
        btnYo.TabIndex = 39;
        btnYo.UseVisualStyleBackColor = true;
        // 
        // met2
        // 
        met2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        met2.DrawColor = System.Drawing.Color.LimeGreen;
        met2.Label = "metLinH";
        met2.Location = new System.Drawing.Point(12, 195);
        met2.Maximum = 100D;
        met2.Minimum = 0D;
        met2.Name = "met2";
        met2.Orientation = System.Windows.Forms.Orientation.Horizontal;
        met2.Response = VolumeMeter.Ballistic.Linear;
        met2.Size = new System.Drawing.Size(188, 61);
        met2.TabIndex = 40;
        // 
        // vol1
        // 
        vol1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        vol1.DrawColor = System.Drawing.Color.White;
        vol1.Label = "volLinH";
        vol1.Location = new System.Drawing.Point(12, 72);
        vol1.Maximum = 10D;
        vol1.Minimum = 0D;
        vol1.Name = "vol1";
        vol1.Orientation = System.Windows.Forms.Orientation.Horizontal;
        vol1.Resolution = 0.1D;
        vol1.Response = VolumeControl.Taper.Linear;
        vol1.Size = new System.Drawing.Size(188, 38);
        vol1.TabIndex = 41;
        // 
        // vol2
        // 
        vol2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        vol2.DrawColor = System.Drawing.Color.White;
        vol2.Label = "vol2";
        vol2.Location = new System.Drawing.Point(243, 72);
        vol2.Maximum = 10D;
        vol2.Minimum = 0D;
        vol2.Name = "vol2";
        vol2.Orientation = System.Windows.Forms.Orientation.Vertical;
        vol2.Resolution = 0.1D;
        vol2.Response = VolumeControl.Taper.Linear;
        vol2.Size = new System.Drawing.Size(45, 149);
        vol2.TabIndex = 42;
        // 
        // TestControls
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(708, 483);
        Controls.Add(vol2);
        Controls.Add(vol1);
        Controls.Add(met2);
        Controls.Add(btnYo);
        Controls.Add(pan1);
        Controls.Add(met1);
        Controls.Add(toolStrip1);
        Controls.Add(tvInfo);
        Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        Name = "TestControls";
        Text = "TestHost";
        toolStrip1.ResumeLayout(false);
        toolStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
    #endregion

    private NBagOfUis.TextViewer tvInfo;
    private VolumeMeter met1;
    private Panner pan1;
    private VolumeMeter met2;
    private System.Windows.Forms.Button btnYo;
    private VolumeControl vol1;
    private VolumeControl vol2;
    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.ToolStripButton tsBtn;
    private ToolStripVolumeControl tsvol1;
    private ToolStripVolumeMeter     tsmet1;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.Timer timer1;
    private System.Windows.Forms.ToolTip toolTip1;
}