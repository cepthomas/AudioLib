using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Ephemera.NBagOfTricks;

namespace Ephemera.AudioLib.Test;

public partial class TestControls : Form
{
    public TestControls()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        InitializeComponent();

        // Text viewer.
        tvInfo.BackColor = Color.Wheat;
        tvInfo.Prompt = ">";

        // Init controls.
        var sdir = MiscUtils.GetSourcePath();
        var bmp = (Bitmap)Image.FromFile(Path.Join(sdir, "pic1.png"));
        btnYo.Image = bmp;
        tsBtn.Image = bmp;

        tsfad1.BorderStyle = BorderStyle.FixedSingle;
        tsfad1.DrawColor = Color.Yellow;
        tsfad1.Shape = Fader.FaderShape.Log;
        tsfad1.VolumeChanged += (_, __) => tsmet1.AddValue(tsfad1.Volume);

        tsmet1.BorderStyle = BorderStyle.FixedSingle;
        tsmet1.DrawColor = Color.LightSteelBlue;
        tsmet1.Shape = Meter.MeterShape.Linear;

        met1.BorderStyle = BorderStyle.FixedSingle;
        met1.DrawColor = Color.LightGreen;
        met1.Orientation = Orientation.Vertical;
        met1.Shape = Meter.MeterShape.Log;

        met2.BorderStyle = BorderStyle.FixedSingle;
        met2.DrawColor = Color.LimeGreen;
        met2.Orientation = Orientation.Horizontal;
        met2.Shape = Meter.MeterShape.Linear;

        fad1.Shape = Fader.FaderShape.Log;
        fad1.Orientation = Orientation.Vertical;
        fad1.BorderStyle = BorderStyle.FixedSingle;
        fad1.DrawColor = Color.Thistle;
        fad1.VolumeChanged += (sender, e) => { met1.AddValue(fad1.Volume); };

        fad2.Shape = Fader.FaderShape.Linear;
        fad2.Orientation = Orientation.Horizontal;
        fad2.BorderStyle = BorderStyle.FixedSingle;
        fad2.DrawColor = Color.LightSteelBlue;
        fad2.VolumeChanged += (sender, e) => { met2.AddValue(fad2.Volume); };

        // -1 -> 1
        pan1.BackColor = Color.MintCream;
        pan1.BorderStyle = BorderStyle.FixedSingle;
        pan1.DrawColor = Color.Plum;
        pan1.ValueChanged += (_, __) => met1.AddValue(pan1.Value * 50.0f + 50.0f);

        ///// Go-go-go. 0.1 second is a good update period for metering.
        timer1.Interval = 100;
        timer1.Tick += (_, _) =>
        {
            //toolStripProgressBarEx1.Value = toolStripProgressBarEx1.Value % toolStripProgressBarEx1.Maximum + 1;
            //toolStripProgressBar1.Value = toolStripProgressBar1.Value % toolStripProgressBar1.Maximum + 1;
        };
        timer1.Enabled = true;

        Location = new(600, 200);
    }

    protected override void OnLoad(EventArgs e)
    {
        //Test1();
        Test2();

        base.OnLoad(e);
    }

    void Test1()
    {
        for (int i = -60; i <= 10; i += 5)
        {
            var vol = VolumeOps.DbToVolume(i);
            Tell($"db:{i} -> vol:{vol}");
        }

        float[] vols = [0.01f, 0.05f, 0.1f, 0.5f, 1.0f, 1.5f, 2.0f, 2.5f, 3.0f, 4.0f];
        foreach(var vol in vols)
        {
           var db = VolumeOps.VolumeToDb(vol);
           Tell($"vol:{vol} -> db:{db}");
        }
    }

    void Test2()
    {
        var nn = tsfad1.Name;

        // fad1.Taper = Taper.Log;
        var res1 = fad1.Dump();
        File.WriteAllLines("res1.txt", res1);

        var res2 = fad2.Dump();
        File.WriteAllLines("res2.txt", res2);
    }

    /// <summary>Hey!!</summary>
    /// <param name="msg"></param>
    void Tell(string msg)
    {
        tvInfo.Append(msg);
    }
}
