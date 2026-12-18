using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Ephemera.NBagOfTricks.PNUT;
using Ephemera.NBagOfTricks;
using System.Windows.Forms;


namespace Ephemera.AudioLib.Test
{
    public class TRANSLATE_SAMPLE : TestSuite
    {
        public override void RunSuite()
        {
            // Sample <-> sample.
            var conv = Translator.Create(WaveSelectionMode.Sample);

            int sout = conv.Snap(1234567, SnapType.None);
            AssertEqual(sout, 1234567);

            sout = conv.Snap(1234367, SnapType.Fine); // round down
            AssertEqual(sout, 1234000);

            sout = conv.Snap(1234567, SnapType.Fine); // round up
            AssertEqual(sout, 1235000);

            sout = conv.Snap(1234567, SnapType.Coarse); // round down
            AssertEqual(sout, 1230000);

            sout = conv.Snap(1235567, SnapType.Coarse); // round up
            AssertEqual(sout, 1240000);
        }
    }

    public class TRANSLATE_TIME : TestSuite
    {
        public override void RunSuite()
        {
            ///// AudioTime <-> sample.
            var conv = Translator.Create(WaveSelectionMode.Time);

            int sample1 = 25354545;
            int sample2 = 1904788;
            int errmax = 25; // Roundtrip conversion error max.

            AssertEqual(conv.Format(sample1), "09:34.933");
            int sout = conv.Parse("9.34.933");
            int err = Math.Abs(sample1 - sout);
            AssertLess(err, errmax);

            AssertEqual(conv.Format(sample2), "00:43.192");
            sout = conv.Parse("00.43.192");
            err = Math.Abs(sample2 - sout);
            Assert(err < errmax);

            ///// Snap.
            sout = conv.Snap(sample1, SnapType.Fine); // round down
            AssertEqual(conv.Format(sout), "09:34.900");

            sout = conv.Snap(sample2, SnapType.Fine); // round up
            AssertEqual(conv.Format(sout), "00:43.200");

            sout = conv.Snap(sample1, SnapType.Coarse); // round up
            AssertEqual(conv.Format(sout), "09:35.000");

            sout = conv.Snap(sample2, SnapType.Coarse); // round down
            AssertEqual(conv.Format(sout), "00:43.000");

            ///// Parsing.
            // Good ones.
            sout = conv.Parse("8:47.123");
            AssertEqual(sout, 23246124);
            sout = conv.Parse("7:47.123");
            AssertEqual(sout, 20600124);
            sout = conv.Parse("1:2"); // TODO2 is this valid?
            AssertEqual(sout, 2734200);

            // Bad ones.
            sout = conv.Parse("1 2");
            AssertEqual(sout, -1);
            sout = conv.Parse("1:2.9999");
            AssertEqual(sout, -1);
            sout = conv.Parse("dsdsd");
            AssertEqual(sout, -1);
        }
    }

    public class TRANSLATE_BAR : TestSuite
    {
        public override void RunSuite()
        {
            ///// Bar <-> sample.
            int sample1 = 80136934; //80126934 579.3.0
            int sample2 = 9055612;
            int errmax = 2200; // Roundtrip conversion error max - based on 1/2 oneSubbeat below.

            var conv = Translator.Create(WaveSelectionMode.Bar);
            conv.BPM = 76.58f;
            var oneSubbeat = conv.Parse("0.0.1");
            Info($"oneSubbeat samples ({conv.BPM}): {oneSubbeat}"); // max error: 4319

            AssertEqual(conv.Format(sample1), "579.3.2");
            int sout = conv.Parse("579.3.2");
            int err = Math.Abs(sample1 - sout);
            AssertLess(err, errmax);

            conv.BPM = 117.02f;

            AssertEqual(conv.Format(sample2), "100.0.3");
            sout = conv.Parse("100.0.3");
            err = Math.Abs(sample2 - sout);
            AssertLess(err, errmax);

            ///// Snap.
            sout = conv.Parse("421.2.5"); // sample=38137154  subbeat=13493
            var aaa = conv.Format(sout); //421.2.4
            sout = conv.Snap(sout, SnapType.Fine); // round beat down
            AssertEqual(conv.Format(sout), "421.2.0");

            sout = conv.Parse("421.2.51");
            sout = conv.Snap(sout, SnapType.Fine); // round beat up
            AssertEqual(conv.Format(sout), "421.3.00");

            sout = conv.Parse("421.3.7");
            sout = conv.Snap(sout, SnapType.Fine); // round beat up
            AssertEqual(conv.Format(sout), "422.0.00");

            sout = conv.Parse("421.3.6");
            sout = conv.Snap(sout, SnapType.Coarse); // round bar up
            AssertEqual(conv.Format(sout), "422.0.00");

            sout = conv.Parse("421.1.4");
            sout = conv.Snap(sout, SnapType.Coarse); // round bar down
            AssertEqual(conv.Format(sout), "421.0.00");

            ///// Parsing.
            // Good one.
            sout = conv.Parse("32.2.7");
            AssertEqual(conv.Format(sout), "32.2.7");

            // Bad ones.
            sout = conv.Parse("1:2");
            AssertEqual(sout, -1);

            sout = conv.Parse("1.2");
            AssertEqual(sout, -1);

            sout = conv.Parse("1.2.9999");
            AssertEqual(sout, -1);

            sout = conv.Parse("dsdsd");
            AssertEqual(sout, -1);

            //! (C:\Dev\Libs\AudioLib\Test\Test_TRANSLATE.cs:120) TRANSLATE_BAR.5 [421.1.7] should be [421.2.0]
            //! (C:\Dev\Libs\AudioLib\Test\Test_TRANSLATE.cs:124) TRANSLATE_BAR.6 [0.0.0] should be [421.3.00]
            //! (C:\Dev\Libs\AudioLib\Test\Test_TRANSLATE.cs:128) TRANSLATE_BAR.7 [421.3.7] should be [422.0.00]
            //! (C:\Dev\Libs\AudioLib\Test\Test_TRANSLATE.cs:132) TRANSLATE_BAR.8 [421.3.7] should be [422.0.00]
            //! (C:\Dev\Libs\AudioLib\Test\Test_TRANSLATE.cs:136) TRANSLATE_BAR.9 [420.3.7] should be [421.0.00]
            //! (C:\Dev\Libs\AudioLib\Test\Test_TRANSLATE.cs:141) TRANSLATE_BAR.10 [32.2.6] should be [32.2.7]
            //! (C:\Dev\Libs\AudioLib\Test\Test_TRANSLATE.cs:148) TRANSLATE_BAR.12 [135669] should be [-1]

        }
    }
}
