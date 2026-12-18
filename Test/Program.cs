using Ephemera.NBagOfTricks.PNUT;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace Ephemera.AudioLib.Test
{
    class Program
    {
        static void Main(string[] _)
        {
            //// Test host for debugging UI components.
            //Application.SetHighDpiMode(HighDpiMode.SystemAware);
            //Application.EnableVisualStyles();
            //Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new TestHost());

            // Run tests from cli.
            TestRunner runner = new(OutputFormat.Readable);
            var torun = new[] { "CLIPSEL", "TRANSLATE" };
            runner.RunSuites(torun);
            //runner.Context.OutputLines.ForEach(l => Console.WriteLine(l));
        }
    }
}
