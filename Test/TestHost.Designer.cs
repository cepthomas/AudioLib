namespace Ephemera.AudioLib.Test
{
    partial class TestHost
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestHost));
            timer1 = new System.Windows.Forms.Timer(components);
            tvInfo = new Ephemera.NBagOfUis.TextViewer();
            timeBar = new TimeBar();
            wv1 = new WaveViewer();
            wv2 = new WaveViewer();
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            btnOpen = new System.Windows.Forms.ToolStripDropDownButton();
            toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            btnSettings = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            cmbSelMode = new System.Windows.Forms.ToolStripComboBox();
            toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            cmbSnap = new System.Windows.Forms.ToolStripComboBox();
            toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            btnTest = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            btnCaps = new System.Windows.Forms.ToolStripButton();
            sldGain = new Ephemera.NBagOfUis.Slider();
            chkPlay = new System.Windows.Forms.CheckBox();
            btnRewind = new System.Windows.Forms.Button();
            cc1 = new ChannelControl();
            cc2 = new ChannelControl();
            toolTip1 = new System.Windows.Forms.ToolTip(components);
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tvInfo
            // 
            tvInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            tvInfo.Location = new System.Drawing.Point(6, 511);
            tvInfo.MatchUseBackground = true;
            tvInfo.MaxText = 10000;
            tvInfo.Name = "tvInfo";
            tvInfo.Prompt = "";
            tvInfo.Size = new System.Drawing.Size(841, 255);
            tvInfo.TabIndex = 29;
            tvInfo.WordWrap = true;
            // 
            // timeBar
            // 
            timeBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            timeBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            timeBar.Location = new System.Drawing.Point(6, 123);
            timeBar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            timeBar.Name = "timeBar";
            timeBar.Size = new System.Drawing.Size(841, 48);
            timeBar.TabIndex = 24;
            // 
            // wv1
            // 
            wv1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            wv1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            wv1.Location = new System.Drawing.Point(6, 179);
            wv1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            wv1.Name = "wv1";
            wv1.Size = new System.Drawing.Size(841, 158);
            wv1.TabIndex = 26;
            // 
            // wv2
            // 
            wv2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            wv2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            wv2.Location = new System.Drawing.Point(6, 345);
            wv2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            wv2.Name = "wv2";
            wv2.Size = new System.Drawing.Size(841, 158);
            wv2.TabIndex = 32;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { btnOpen, toolStripSeparator2, btnSettings, toolStripSeparator8, toolStripLabel1, cmbSelMode, toolStripSeparator4, toolStripLabel2, cmbSnap, toolStripSeparator5, btnTest, toolStripSeparator3 });
            toolStrip1.Location = new System.Drawing.Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new System.Drawing.Size(856, 153);
            toolStrip1.TabIndex = 31;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnOpen
            // 
            btnOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnOpen.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new System.Drawing.Size(57, 150);
            btnOpen.Text = "open";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new System.Drawing.Size(6, 153);
            // 
            // btnSettings
            // 
            btnSettings.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnSettings.Image = (System.Drawing.Image)resources.GetObject("btnSettings.Image");
            btnSettings.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new System.Drawing.Size(64, 150);
            btnSettings.Text = "settings";
            // 
            // toolStripSeparator8
            // 
            toolStripSeparator8.Name = "toolStripSeparator8";
            toolStripSeparator8.Size = new System.Drawing.Size(6, 153);
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new System.Drawing.Size(73, 150);
            toolStripLabel1.Text = "sel mode:";
            // 
            // cmbSelMode
            // 
            cmbSelMode.AutoSize = false;
            cmbSelMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbSelMode.Name = "cmbSelMode";
            cmbSelMode.Size = new System.Drawing.Size(80, 28);
            cmbSelMode.ToolTipText = "Selection mode";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new System.Drawing.Size(6, 153);
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new System.Drawing.Size(43, 150);
            toolStripLabel2.Text = "snap:";
            // 
            // cmbSnap
            // 
            cmbSnap.Name = "cmbSnap";
            cmbSnap.Size = new System.Drawing.Size(75, 153);
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new System.Drawing.Size(6, 153);
            // 
            // btnTest
            // 
            btnTest.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnTest.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnTest.Name = "btnTest";
            btnTest.Size = new System.Drawing.Size(53, 150);
            btnTest.Text = "TODO";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new System.Drawing.Size(6, 153);
            // 
            // btnCaps
            // 
            btnCaps.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            btnCaps.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnCaps.Name = "btnCaps";
            btnCaps.Size = new System.Drawing.Size(40, 24);
            btnCaps.Text = "caps";
            // 
            // sldGain
            // 
            sldGain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            sldGain.DrawColor = System.Drawing.Color.White;
            sldGain.Label = "";
            sldGain.Location = new System.Drawing.Point(135, 44);
            sldGain.Maximum = 10D;
            sldGain.Minimum = 0D;
            sldGain.Name = "sldGain";
            sldGain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            sldGain.Resolution = 0.1D;
            sldGain.Size = new System.Drawing.Size(96, 48);
            sldGain.TabIndex = 33;
            // 
            // chkPlay
            // 
            chkPlay.Appearance = System.Windows.Forms.Appearance.Button;
            chkPlay.BackColor = System.Drawing.SystemColors.Control;
            chkPlay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            chkPlay.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            chkPlay.Location = new System.Drawing.Point(6, 44);
            chkPlay.Name = "chkPlay";
            chkPlay.Size = new System.Drawing.Size(57, 48);
            chkPlay.TabIndex = 36;
            chkPlay.Text = "play";
            chkPlay.UseVisualStyleBackColor = false;
            // 
            // btnRewind
            // 
            btnRewind.BackColor = System.Drawing.SystemColors.Control;
            btnRewind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRewind.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            btnRewind.Location = new System.Drawing.Point(69, 45);
            btnRewind.Name = "btnRewind";
            btnRewind.Size = new System.Drawing.Size(57, 48);
            btnRewind.TabIndex = 37;
            btnRewind.Text = "rew";
            btnRewind.UseVisualStyleBackColor = false;
            // 
            // cc1
            // 
            cc1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cc1.DrawColor = System.Drawing.Color.White;
            cc1.Location = new System.Drawing.Point(257, 48);
            cc1.Name = "cc1";
            cc1.SelectedColor = System.Drawing.Color.LightPink;
            cc1.Size = new System.Drawing.Size(282, 67);
            cc1.TabIndex = 38;
            // 
            // cc2
            // 
            cc2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            cc2.DrawColor = System.Drawing.Color.White;
            cc2.Location = new System.Drawing.Point(551, 46);
            cc2.Name = "cc2";
            cc2.SelectedColor = System.Drawing.Color.LightPink;
            cc2.Size = new System.Drawing.Size(286, 69);
            cc2.TabIndex = 39;
            // 
            // TestHost
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(856, 778);
            Controls.Add(cc2);
            Controls.Add(cc1);
            Controls.Add(btnRewind);
            Controls.Add(chkPlay);
            Controls.Add(tvInfo);
            Controls.Add(sldGain);
            Controls.Add(wv2);
            Controls.Add(toolStrip1);
            Controls.Add(wv1);
            Controls.Add(timeBar);
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            Name = "TestHost";
            Text = "TestHost";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private TimeBar timeBar;
        private WaveViewer wv1;
        private WaveViewer wv2;
        private NBagOfUis.TextViewer tvInfo;
        private NBagOfUis.Slider sldGain;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripDropDownButton btnOpen;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton btnTest;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.CheckBox chkPlay;
        private System.Windows.Forms.ToolStripComboBox cmbSelMode;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.Button btnRewind;
        private System.Windows.Forms.ToolStripButton btnCaps;
        private ChannelControl cc1;
        private ChannelControl cc2;
        private System.Windows.Forms.ToolStripButton btnSettings;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripComboBox cmbSnap;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}