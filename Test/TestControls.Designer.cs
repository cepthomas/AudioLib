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
        tsfad1 = new ToolStripFader();
        toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
        tsBtn = new System.Windows.Forms.ToolStripButton();
        toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
        tsmet1 = new ToolStripMeter();
        toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
        met1 = new Meter();
        pan1 = new Panner();
        btnYo = new System.Windows.Forms.Button();
        toolTip1 = new System.Windows.Forms.ToolTip(components);
        met2 = new Meter();
        fad2 = new Fader();
        fad1 = new Fader();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        toolStrip1.SuspendLayout();
        SuspendLayout();
        // 
        // tvInfo
        // 
        tvInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        tvInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        tvInfo.Location = new System.Drawing.Point(13, 378);
        tvInfo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        tvInfo.MatchUseBackground = true;
        tvInfo.MaxText = 10000;
        tvInfo.Name = "tvInfo";
        tvInfo.Prompt = "";
        tvInfo.Size = new System.Drawing.Size(681, 183);
        tvInfo.TabIndex = 5;
        tvInfo.WordWrap = true;
        // 
        // toolStrip1
        // 
        toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
        toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsfad1, toolStripSeparator4, tsBtn, toolStripSeparator1, tsmet1, toolStripSeparator5 });
        toolStrip1.Location = new System.Drawing.Point(0, 0);
        toolStrip1.Name = "toolStrip1";
        toolStrip1.Size = new System.Drawing.Size(708, 43);
        toolStrip1.TabIndex = 25;
        toolStrip1.Text = "toolStrip1";
        // 
        // tsfad1
        // 
        tsfad1.AccessibleName = "toolStripFader1";
        tsfad1.AutoSize = false;
        tsfad1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        tsfad1.DrawColor = System.Drawing.Color.White;
        tsfad1.Label = "tsfad1";
        tsfad1.MaxValue = 10D;
        tsfad1.MinValue = 0D;
        tsfad1.Name = "tsfad1";
        tsfad1.Size = new System.Drawing.Size(150, 40);
        tsfad1.Text = "toolStripFader1";
        tsfad1.ToolTipText = "TT on tsfad1";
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
        tsmet1.Label = "tsmet1";
        tsmet1.Maximum = 100D;
        tsmet1.Minimum = 0D;
        tsmet1.Name = "tsmet1";
        tsmet1.Response = Meter.Ballistic.Linear;
        tsmet1.Size = new System.Drawing.Size(150, 40);
        tsmet1.Text = "toolStripVuMeter1";
        tsmet1.ToolTipText = "TT on tsmet1";
        // 
        // toolStripSeparator5
        // 
        toolStripSeparator5.Name = "toolStripSeparator5";
        toolStripSeparator5.Size = new System.Drawing.Size(6, 43);
        // 
        // met1
        // 
        met1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        met1.DrawColor = System.Drawing.Color.LightGreen;
        met1.Label = "met1";
        met1.Location = new System.Drawing.Point(91, 81);
        met1.Maximum = 100D;
        met1.Minimum = 0D;
        met1.Name = "met1";
        met1.Orientation = System.Windows.Forms.Orientation.Vertical;
        met1.Response = Meter.Ballistic.Log;
        met1.Size = new System.Drawing.Size(58, 278);
        met1.TabIndex = 27;
        toolTip1.SetToolTip(met1, "TT on met1");
        // 
        // pan1
        // 
        pan1.BackColor = System.Drawing.Color.MintCream;
        pan1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        pan1.DrawColor = System.Drawing.Color.Plum;
        pan1.Location = new System.Drawing.Point(188, 313);
        pan1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        pan1.Name = "pan1";
        pan1.Size = new System.Drawing.Size(143, 46);
        pan1.TabIndex = 30;
        toolTip1.SetToolTip(pan1, "TT on pan1");
        // 
        // btnYo
        // 
        btnYo.Location = new System.Drawing.Point(350, 259);
        btnYo.Name = "btnYo";
        btnYo.Size = new System.Drawing.Size(100, 100);
        btnYo.TabIndex = 39;
        btnYo.UseVisualStyleBackColor = true;
        // 
        // met2
        // 
        met2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        met2.DrawColor = System.Drawing.Color.LimeGreen;
        met2.Label = "met2";
        met2.Location = new System.Drawing.Point(188, 146);
        met2.Maximum = 100D;
        met2.Minimum = 0D;
        met2.Name = "met2";
        met2.Orientation = System.Windows.Forms.Orientation.Horizontal;
        met2.Response = Meter.Ballistic.Linear;
        met2.Size = new System.Drawing.Size(274, 44);
        met2.TabIndex = 40;
        toolTip1.SetToolTip(met2, "TT on met2");
        // 
        // fad2
        // 
        fad2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        fad2.DrawColor = System.Drawing.Color.LightSteelBlue;
        fad2.Label = "fad2";
        fad2.Location = new System.Drawing.Point(188, 81);
        fad2.MaxValue = 1D;
        fad2.MinValue = 0D;
        fad2.Name = "fad2";
        fad2.Orientation = System.Windows.Forms.Orientation.Horizontal;
        fad2.Size = new System.Drawing.Size(274, 46);
        fad2.TabIndex = 41;
        fad2.Taper = Taper.Linear;
        // 
        // fad1
        // 
        fad1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        fad1.DrawColor = System.Drawing.Color.Thistle;
        fad1.Label = "fad1";
        fad1.Location = new System.Drawing.Point(13, 81);
        fad1.MaxValue = 10D;
        fad1.MinValue = -60D;
        fad1.Name = "fad1";
        fad1.Orientation = System.Windows.Forms.Orientation.Vertical;
        fad1.Size = new System.Drawing.Size(62, 279);
        fad1.TabIndex = 42;
        fad1.Taper = Taper.Log;
        // 
        // label1
        // 
        label1.AutoSize = true;
        label1.Location = new System.Drawing.Point(41, 52);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(31, 20);
        label1.TabIndex = 43;
        label1.Text = "log";
        // 
        // label2
        // 
        label2.AutoSize = true;
        label2.Location = new System.Drawing.Point(199, 54);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(25, 20);
        label2.TabIndex = 44;
        label2.Text = "lin";
        // 
        // TestControls
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(708, 567);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(fad1);
        Controls.Add(fad2);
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
    private System.Windows.Forms.Button btnYo;

    private ToolStripFader tsfad1;
    private ToolStripMeter tsmet1;

    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.ToolStripButton tsBtn;

    private Panner pan1;
    private Meter met1;
    private Meter met2;
    private Fader fad2;
    private Fader fad1;

    private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.Timer timer1;
    private System.Windows.Forms.ToolTip toolTip1;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
}