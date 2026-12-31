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
        tsfad1.DrawColor = Color.LightGoldenrodYellow;
        tsfad1.Taper = Taper.Log;
        tsfad1.VolumeChanged += (_, __) => tsmet1.AddValue(tsfad1.Volume);

        tsmet1.BorderStyle = BorderStyle.FixedSingle;
        tsmet1.DrawColor = Color.LightSteelBlue;
        tsmet1.Response = Response.Linear;

        met1.BorderStyle = BorderStyle.FixedSingle;
        met1.DrawColor = Color.LightGreen;
        met1.Orientation = Orientation.Vertical;
        met1.Response = Response.Log;

        met2.BorderStyle = BorderStyle.FixedSingle;
        met2.DrawColor = Color.LimeGreen;
        met2.Orientation = Orientation.Horizontal;
        met2.Response = Response.Linear;

        fad1.BorderStyle = BorderStyle.FixedSingle;
        fad1.DrawColor = Color.Thistle;
        fad1.Orientation = Orientation.Vertical;
        fad1.VolumeChanged += (sender, e) => { met1.AddValue(fad1.Volume); };

        fad2.BorderStyle = BorderStyle.FixedSingle;
        fad2.DrawColor = Color.LightSteelBlue;
        fad2.Orientation = Orientation.Horizontal;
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
        //               Linear        Log
        // vis range     0.0 -> 2.0    -60 -> +12  0.0 is mid

        // In Preferences->Editing Behaviour at the top there is a field called "shape", that lets
        // you change the way your volume faders behave around 0dB.
        // Set it to 1.0 and your fader will be strictly logarithmic.
        // The default setting (2.3) increases the resolution (dB/px) around 0 dB.
        // The response of an analogue desk is like this so that's why it's set at 2.3,
        // Most DAW's use log so set it to 1.0 for that

        // • +3 dB (amplification): ~2× power, ~1.41× voltage or current sqrt of 2
        // • −3 dB (attenuation / cutoff): ~0.5× power, ~0.71× voltage or current

        //               Linear        Log
        // vis range     0.0 -> 2.0     -60 -> +12  0.0 is mid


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
        // fad1.Taper = Taper.Log;
        var res1 = fad1.Dump();
        //File.WriteAllLines("res1.txt", res1);

        var res2 = fad1.Dump();
        //File.WriteAllLines("res2.txt", res2);
    }

    /// <summary>Hey!!</summary>
    /// <param name="msg"></param>
    void Tell(string msg)
    {
        tvInfo.Append(msg);
    }
}
