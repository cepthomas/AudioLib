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

        // -1 -> 1
        pan1.ValueChanged += (_, __) => met1.AddValue(pan1.Value * 50.0f + 50.0f);

        fad2.VolumeChanged += (object? sender, EventArgs e) => { met2.AddValue(fad2.Volume); };

        fad1.VolumeChanged += (object? sender, EventArgs e) => { met1.AddValue(fad1.Volume); };

        tsfad1.VolumeChanged += (_, __) => tsmet1.AddValue(tsfad1.Volume);

        ///// Go-go-go. 0.1 second is a good update period for metering.
        timer1.Interval = 100;
        timer1.Tick += (_, _) =>
        {
            //toolStripProgressBarEx1.Value = toolStripProgressBarEx1.Value % toolStripProgressBarEx1.Maximum + 1;
            //toolStripProgressBar1.Value = toolStripProgressBar1.Value % toolStripProgressBar1.Maximum + 1;
        };
        timer1.Enabled = true;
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
        //db:-60 -> vol:0.001
        //db:-55 -> vol:0.0017782794100389228
        //db:-50 -> vol:0.0031622776601683794
        //db:-45 -> vol:0.005623413251903491
        //db:-40 -> vol:0.01
        //db:-35 -> vol:0.01778279410038923
        //db:-30 -> vol:0.03162277660168379
        //db:-25 -> vol:0.05623413251903491
        //db:-20 -> vol:0.1
        //db:-15 -> vol:0.1778279410038923
        //db:-10 -> vol:0.31622776601683794
        //db:-5  -> vol:0.5623413251903491
        //db:0   -> vol:1
        //db:5   -> vol:1.7782794100389228
        //db:10  -> vol:3.1622776601683795

        // by 3:
        //db:-60 -> vol:0.0010000000474974513
        //db:-57 -> vol:0.0014125375309959054
        //db:-54 -> vol:0.00199526222422719
        //db:-51 -> vol:0.0028183830436319113
        //db:-48 -> vol:0.003981071524322033
        //db:-45 -> vol:0.005623413249850273
        //db:-42 -> vol:0.007943281903862953
        //db:-39 -> vol:0.011220184154808521
        //db:-36 -> vol:0.015848932787775993
        //db:-33 -> vol:0.02238721214234829
        //db:-30 -> vol:0.03162277489900589
        //db:-27 -> vol:0.04466835781931877
        //db:-24 -> vol:0.06309573352336884
        //db:-21 -> vol:0.08912509679794312
        //db:-18 -> vol:0.1258925348520279
        //db:-15 -> vol:0.17782793939113617
        //db:-12 -> vol:0.25118863582611084
        //db:-9  -> vol:0.3548133969306946
        //db:-6  -> vol:0.5011872053146362
        //db:-3  -> vol:0.7079457640647888
        //db:0   -> vol:1
        //db:3   -> vol:1.4125375747680664
        //db:6   -> vol:1.9952622652053833
        //db:9   -> vol:2.818382978439331
        //db:12  -> vol:3.981071710586548

        //float[] vols = [0.01, 0.05, 0.1, 0.5, 1.0, 1.5, 2.0, 2.5, 3.0, 4.0];
        //foreach(var vol in vols)
        //{
        //    var db = VolumeOps.VolumeToDb(vol);
        //    Tell($"vol:{vol} -> db:{db}");
        //}
        //vol:0.01 -> db:-40
        //vol:0.05 -> db:-26.020599913279625
        //vol:0.1 -> db:-20
        //vol:0.5 -> db:-6.020599913279624
        //vol:1 -> db:0
        //vol:1.5 -> db:3.5218251811136247
        //vol:2 -> db:6.020599913279624
        //vol:2.5 -> db:7.958800173440752
        //vol:3 -> db:9.542425094393248
        //vol:4 -> db:12.041199826559248
    }

    void Test2()
    {
        var res1 = VolumeOps.BuildTable(Taper.Log, 200);
        var sres1 = string.Join(",", res1.points.Select(p => p.Volume.ToString()).ToList());
        File.WriteAllText("log.csv", sres1);

        var res2 = VolumeOps.BuildTable(Taper.Linear, 200);
        var sres2 = string.Join(",", res2.points.Select(p => p.Volume.ToString()).ToList());
        File.WriteAllText("linear.csv", sres2);
    }


    /// <summary>
    /// Hey!!
    /// </summary>
    /// <param name="msg"></param>
    void Tell(string msg)
    {
        tvInfo.Append(msg);
    }


    ////////////////////////// new stuff /////////////////////

    //public record struct BandX(int Value, float Volume, string Label);
    ////{ public override string ToString() { return $"{Name}"; } }
    //readonly BandX[] LinTableX =
    //[
    //    new (0,   0.0f, "---"),
    //    new (20,  0.2f, "---"),
    //    new (40,  0.4f, "---"),
    //    new (60,  0.6f, "---"),
    //    new (80,  0.8f, "---"),
    //    new (100, 1.0f, "---"),
    //    new (120, 1.2f, "---"),
    //    new (140, 1.4f, "---"),
    //    new (160, 1.6f, "---"),
    //];
    //readonly BandX[] DbTableX =
    //[
    //    new(int.MinValue, 0.0f, "-∞"),
    //    new(-40, 0.01f,   "-40"),
    //    new(-30, 0.0316f, "-30"),
    //    new(-20, 0.1f,    "-20"),
    //    new(-10, 0.316f,  "-10"),
    //    new( -5, 0.562f,  "-5"),
    //    new(  0, 1.0f,    "-0-"),
    //    new( +5, 1.778f,  "+5"),
    //    new(+10, 3.16f,   "+10"),
    //];

}
