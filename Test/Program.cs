using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Ephemera.NBagOfTricks.PNUT;

namespace Ephemera.AudioLib.Test;

class Program
{
    static void Main(string[] _)
    {
        // Test host for debugging UI components.
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (sender, e) => { HandleException(e.Exception, "UI Thread Exception"); };
        AppDomain.CurrentDomain.UnhandledException += (sender, e) => { HandleException((Exception)e.ExceptionObject, "Background Thread Exception"); };

        //Application.Run(new TestHost());
        Application.Run(new TestControls());

        //// Run tests from cli.
        //TestRunner runner = new(OutputFormat.Readable);
        //var torun = new[] { "CLIPSEL", "TRANSLATE" };
        //runner.RunSuites(torun);
        ////runner.Context.OutputLines.ForEach(l => Console.WriteLine(l));
    }

    static void HandleException(Exception ex, string type)
    {
        MessageBox.Show(ex.ToString(), type);
        Environment.Exit(1);
    }

}
