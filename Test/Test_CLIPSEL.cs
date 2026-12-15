using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Ephemera.NBagOfTricks.PNUT;
using Ephemera.NBagOfTricks;


namespace Ephemera.AudioLib.Test
{
    public class CLIPSEL_BASIC : TestSuite
    {
        public override void RunSuite()
        {
            ClipSelection sel = new(0);
            Assert(sel.Valid == false);

            sel = new(1000);
            Assert(sel.Valid == false);

            sel.Start = 333;
            Assert(sel.Valid == true);
            Assert(sel.Start == 333);
            Assert(sel.End == sel.Start + ClipSelection.MIN_SEL);
            Assert(sel.Length == ClipSelection.MIN_SEL);

            sel.End = 444;
            Assert(sel.Valid == true);
            Assert(sel.Start == 333);
            Assert(sel.End == 444);
            Assert(sel.Length == 111);

            sel.End = 222;
            Assert(sel.Valid == true);
            Assert(sel.Start == 222);
            Assert(sel.End == 222);
            Assert(sel.Length == 0);

            sel.Start = 555;
            Assert(sel.Valid == true);
            Assert(sel.Start == 555);
            Assert(sel.End == sel.Start + ClipSelection.MIN_SEL);
            Assert(sel.Length == ClipSelection.MIN_SEL);

            sel.FixedSel = true;
            sel.Reset();
            Assert(sel.Valid == false);
            sel.Start = 399;
            sel.End = 430;
            Assert(sel.Valid == true);
            sel.Start = 600;
            Assert(sel.Start == 600);
            Assert(sel.End == 631);
            Assert(sel.Length == 31);

            Info("Done!!!");
        }
    }
}
