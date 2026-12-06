using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Design;
using System.Windows.Forms;
using NAudio.Wave;
using Ephemera.NBagOfTricks;
using NAudio.CoreAudioApi;
using System.Linq;


namespace Ephemera.AudioLib;

/// <summary>Select one from available output devices.</summary>
public class WaveOutputDeviceTypeEditor : UITypeEditor
{
    public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value)
    {
        if (provider.GetService(typeof(IWindowsFormsEditorService)) is not IWindowsFormsEditorService _service || context is null || context.Instance is null) { return null; }

        var lb = new ListBox() { Width = 100 };

        List<string> opts = [];
        foreach (var dev in new MMDeviceEnumerator().EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active | DeviceState.Unplugged))
        {
            opts.Add(dev.FriendlyName);
        }

        opts.ForEach(v => lb.Items.Add(v));
        lb.Click += (_, __) => _service.CloseDropDown();
        _service.DropDownControl(lb);

        return lb.SelectedItem is null ? value : lb.SelectedItem; //???
    }

    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext? context) { return UITypeEditorEditStyle.DropDown; }
}


/// <summary>Select one from available values.</summary>
public class LatencyTypeEditor : UITypeEditor
{
    public override object? EditValue(ITypeDescriptorContext? context, IServiceProvider provider, object? value)
    {
        if (provider.GetService(typeof(IWindowsFormsEditorService)) is not IWindowsFormsEditorService _service || context is null || context.Instance is null) { return null; }

        var lb = new ListBox() { Width = 30 };
        List<int> opts = [ 25, 50, 100, 150, 200, 300, 400, 500 ];

        opts.ForEach(v => lb.Items.Add(v.ToString()));
        lb.Click += (_, __) => _service.CloseDropDown();
        _service.DropDownControl(lb);

        return lb.SelectedItem is null ? value : int.Parse((string)lb.SelectedItem);
    }

    public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext? context) { return UITypeEditorEditStyle.DropDown; }
}
