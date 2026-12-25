using Ephemera.NBagOfTricks;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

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

        tsfad1.VolumeChanged += (_, __) => tsmet1.AddValue(tsfad1.Volume);

        // sl1 0 -> 100
        //slider1.ValueChanged += (_, __) => meterLinear.AddValue(slider1.Value);
        // sl2 2 -> 19

        //slider2.ValueChanged += (_, __) => meterDots.AddValue(slider2.Value);

        //toolStripSlider1.ValueChanged += (_, __) => Tell($"toolStripSlider1:{toolStripSlider1.Value}");

        //pan1.ValueChanged += (_, __) => toolStripMeter1.AddValue(pan1.Value * 50.0 + 50.0);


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
        Test1();


        fad2.VolumeChanged += (object? sender, EventArgs e) =>
        {
            met2.AddValue(fad2.Volume);
        };

        fad1.VolumeChanged += (object? sender, EventArgs e) =>
        {
            met1.AddValue(fad1.Volume);
        };

        base.OnLoad(e);
    }


    readonly float MinDb = -60f;
    readonly float MaxDb = +12f;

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
            var val = DbToVol(i);
            Tell($"db:{i} -> val:{val}");
        }
        //db:-60 -> val:0.001
        //db:-55 -> val:0.0017782794100389228
        //db:-50 -> val:0.0031622776601683794
        //db:-45 -> val:0.005623413251903491
        //db:-40 -> val:0.01
        //db:-35 -> val:0.01778279410038923
        //db:-30 -> val:0.03162277660168379
        //db:-25 -> val:0.05623413251903491
        //db:-20 -> val:0.1
        //db:-15 -> val:0.1778279410038923
        //db:-10 -> val:0.31622776601683794
        //db:-5  -> val:0.5623413251903491
        //db:0   -> val:1
        //db:5   -> val:1.7782794100389228
        //db:10  -> val:3.1622776601683795

        // by 3:
        //db:-60 -> val:0.0010000000474974513
        //db:-57 -> val:0.0014125375309959054
        //db:-54 -> val:0.00199526222422719
        //db:-51 -> val:0.0028183830436319113
        //db:-48 -> val:0.003981071524322033
        //db:-45 -> val:0.005623413249850273
        //db:-42 -> val:0.007943281903862953
        //db:-39 -> val:0.011220184154808521
        //db:-36 -> val:0.015848932787775993
        //db:-33 -> val:0.02238721214234829
        //db:-30 -> val:0.03162277489900589
        //db:-27 -> val:0.04466835781931877
        //db:-24 -> val:0.06309573352336884
        //db:-21 -> val:0.08912509679794312
        //db:-18 -> val:0.1258925348520279
        //db:-15 -> val:0.17782793939113617
        //db:-12 -> val:0.25118863582611084
        //db:-9  -> val:0.3548133969306946
        //db:-6  -> val:0.5011872053146362
        //db:-3  -> val:0.7079457640647888
        //db:0   -> val:1
        //db:3   -> val:1.4125375747680664
        //db:6   -> val:1.9952622652053833
        //db:9   -> val:2.818382978439331
        //db:12  -> val:3.981071710586548

        //float[] vals = [0.01, 0.05, 0.1, 0.5, 1.0, 1.5, 2.0, 2.5, 3.0, 4.0];
        //foreach(var val in vals)
        //{
        //    var db = VolToDb(val);
        //    Tell($"val:{val} -> db:{db}");
        //}
        //val:0.01 -> db:-40
        //val:0.05 -> db:-26.020599913279625
        //val:0.1 -> db:-20
        //val:0.5 -> db:-6.020599913279624
        //val:1 -> db:0
        //val:1.5 -> db:3.5218251811136247
        //val:2 -> db:6.020599913279624
        //val:2.5 -> db:7.958800173440752
        //val:3 -> db:9.542425094393248
        //val:4 -> db:12.041199826559248
    }

    float DbToVol(float db)
    {
        var gain = (float)Math.Pow(10.0, db / 20.0);
        return gain;
    }

    float VolToDb(float gain)
    {
        // 2^e = 8 -> e = log2(8) = 3
        // 10^e = 1000 -> e = log10(1000) = 3
        var db = (float)Math.Log10(gain) * 20.0f;
        return db;
    }

    float PosToDb(float pos)
    {
        // pos is 0 -> 100
        // 0 -> -60  100 -> +12  50 -> 0db
        // 1/4 -> -30  3/4 -> 6.5

        // linear Volume = (float) x / Width;

        var range = MaxDb - MinDb;
        float dbVolume = pos / Width * range + MinDb;
       // float dbVolume = (1 - (100 - pos) / Width) * MinDb;

        var db = (float)Math.Pow(10, dbVolume / 20.0f);

        return db;
    }

    /// <summary>
    /// Hey!!
    /// </summary>
    /// <param name="msg"></param>
    void Tell(string msg)
    {
        tvInfo.Append(msg);
    }
}
