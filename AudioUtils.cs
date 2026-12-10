using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using Ephemera.NBagOfTricks;
using NAudio.CoreAudioApi;

namespace Ephemera.AudioLib;


public class AudioUtils
{
    /// <summary>
    /// Make in-memory buffer from the provider contents. Mono only.
    /// </summary>
    /// <param name="prov">The provider.</param>
    /// <returns>Values.</returns>
    public static float[] ReadAll(ISampleProvider prov)
    {
        if (prov.WaveFormat.Channels != 1) { throw new AudioLibException($"Only mono supported"); }

        // Accumulate chunks from provider.
        var buffs = new List<(float[] d, int n)>();
        int totalRead = 0;
        do
        {
            var buff = new float[AudioLibConfig.ReadBuffSize];
            int numRead = prov.Read(buff.AsSpan(0, buff.Length));
            if (numRead == 0) break;
            // else
            totalRead += numRead;
            buffs.Add((buff, numRead));
        }
        while (true);

        // Concat and store all.
        var vals = new float[totalRead];
        int ind = 0;
        buffs.ForEach(buff =>
        {
            var src = buff.d.AsSpan(0, buff.n);
            var dest = vals.AsSpan(ind, buff.n);
            src.CopyTo(dest);
            ind += src.Length;
        });

        return vals;
    }

    /// <summary>
    /// Get wave peak values for UI display. Borrowed from NAudio's IPeakProvider.
    /// </summary>
    /// <param name="vals">Generate peaks from this.</param>
    /// <param name="startIndex">Where to start in source.</param>
    /// <param name="samplesPerPixel">UI resolution.</param>
    /// <param name="totalPixels">Where to stop.</param>
    /// <returns></returns>
    public static List<(float max, float min)> GetPeaks(float[] vals, int startIndex, int samplesPerPixel, int totalPixels)
    {
        if (samplesPerPixel == 0) { throw new ArgumentException($"samplesPerPixel must be > 0"); }



        // // Create reader.  TODO2 => https://github.com/naudio/NAudio.WaveFormRenderer/tree/master
        // var sampleChannel = new SampleChannel(_afr, false);
        // sampleChannel.PreVolumeMeter += SampleChannel_PreVolumeMeter;

        // var postVolumeMeter = new MeteringSampleProvider(sampleChannel);
        // //postVolumeMeter.StreamVolume += PostVolumeMeter_StreamVolume;

        // _waveOutSwapper.SetInput(postVolumeMeter);
        // _afr.Position = 0; // rewind




        List<(float max, float min)> scaledVals = [];
        int pixelCount = 0;

        if (samplesPerPixel > 0)
        {
            // Uses buckets with min/max. TODO2 also/opt average, rms, max/min.
            for (int srcIndex = startIndex;
                srcIndex < vals.Length && pixelCount < totalPixels;
                srcIndex += samplesPerPixel, pixelCount++)
            {
                // Get the vals with any gain.
                int numSamples = Math.Min(samplesPerPixel, vals.Length - srcIndex);

                if (numSamples > 0)
                {
                    float max = float.MinValue;
                    float min = float.MaxValue;

                    // Process the group.
                    for (int i = 0; i < numSamples; i++)
                    {
                        float val = vals[srcIndex + i];
                        min = Math.Min(val, min);
                        max = Math.Max(val, max);
                    }

                    scaledVals.Add((max, min));
                }
            }
        }

        return scaledVals;
    }

    /// <summary>
    /// Open a device by name. Throws if invalid.
    /// </summary>
    /// <param name="devName"></param>
    /// <returns>A valid device</returns>
    /// <exception cref="AudioLibException"></exception>
    public static MMDevice? OpenDevice(string devName)
    {
        var dev = new MMDeviceEnumerator().
            EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active | DeviceState.Unplugged).
            FirstOrDefault(dev => dev.FriendlyName == devName);
        if (dev is null) { throw new AudioLibException($"Invalid device: {devName}"); }
        else if (dev.State == DeviceState.Unplugged) { throw new AudioLibException($"Device not plugged in: {devName}"); }
        else if (dev.State == DeviceState.Active) { }

        return dev;
    }

    /// <summary>
    /// Export wave data to csv file. Mono or stereo.
    /// </summary>
    /// <param name="prov">Data source.</param>
    /// <param name="exportFileName"></param>
    public static void Export(ISampleProvider prov, string exportFileName)
    {
        List<string> ls = [];
        var vals = new float[AudioLibConfig.ReadBuffSize];
        bool done = false;
        int index = 0;

        if (prov.WaveFormat.Channels == 1) // mono
        {
            ls.Add($"Index,Val");
            while (!done)
            {
                var sread = prov.Read(vals.AsSpan(0, AudioLibConfig.ReadBuffSize));
                for (int i = 0; i < sread; i++)
                {
                    ls.Add($"{index++}, {vals[i]}");
                }
                done = sread != AudioLibConfig.ReadBuffSize;
            }
        }
        else // stereo
        {
            ls.Add($"Index,Left,Right");
            while (!done)
            {
                var sread = prov.Read(vals.AsSpan(0, AudioLibConfig.ReadBuffSize));
                for (int i = 0; i < sread; i += 2)
                {
                    ls.Add($"{index++}, {vals[i]}, {vals[i + 1]}");
                }
                done = sread != AudioLibConfig.ReadBuffSize;
            }
        }

        File.WriteAllLines(exportFileName, ls);
    }

    /// <summary>
    /// Resample a file to default rate.
    /// </summary>
    /// <param name="fn">The input filename. Output filename is the same with option appended.</param>
    /// <returns>True if converted.</returns>
    public static bool Resample(string fn)
    {
        bool converted = false;
        using var afr = new AudioFileReader(fn);

        if (afr.WaveFormat.SampleRate != AudioLibConfig.SampleRate)
        {
            var ext = Path.GetExtension(fn);
            var prov = new WdlResamplingSampleProvider(afr, AudioLibConfig.SampleRate);
            string newfn = fn.Replace(ext, $"_resampled.wav");
            WaveFileWriter.CreateWaveFile16(newfn, prov);

            converted = true;
        }
        // else already correct rate

        return converted;
    }

    /// <summary>
    /// Convert a file.
    /// </summary>
    /// <param name="fn">The input filename. Output file is the same with option appended.</param>
    /// <returns>True if converted.</returns>
    public static bool SplitStereo(string fn)
    {
        bool converted = false;
        using var afr = new AudioFileReader(fn);

        if (afr.WaveFormat.Channels == 2)
        {
            var ext = Path.GetExtension(fn);

            var prov = new StereoToMonoSampleProvider(afr) { LeftVolume = 1.0f, RightVolume = 0.0f };
            string newfn = fn.Replace(ext, $"_left.wav");
            WaveFileWriter.CreateWaveFile16(newfn, prov);

            prov = new StereoToMonoSampleProvider(afr) { LeftVolume = 0.0f, RightVolume = 1.0f };
            newfn = fn.Replace(ext, $"_right.wav");
            WaveFileWriter.CreateWaveFile16(newfn, prov);

            converted = true;
        }
        // else already correct rate

        return converted;
    }

    /// <summary>
    /// Convert a stereo file to mono.
    /// </summary>
    /// <param name="fn">The input filename. Output file is the same with option appended.</param>
    /// <returns>True if converted.</returns>
    public static bool ToMono(string fn)
    {
        bool converted = false;
        using var afr = new AudioFileReader(fn);

        if (afr.WaveFormat.Channels == 2)
        {
            var ext = Path.GetExtension(fn);
            var prov = new StereoToMonoSampleProvider(afr) { LeftVolume = 0.5f, RightVolume = 0.5f };
            string newfn = fn.Replace(ext, $"_mono.wav");
            WaveFileWriter.CreateWaveFile16(newfn, prov);

            converted = true;
        }
        // else leave mono as is.

        return converted;
    }

    ///// <summary>
    ///// Make a file reader. Takes care of resampling if needed.
    ///// </summary>
    ///// <param name="fn"></param>
    //public static AudioFileReader CreateFileReader(string fn) TODO2 remove?
    //{
    //    using var afr = new AudioFileReader(fn);
    //    // If sample rate doesn't match, create a resampled temp file. Display original filename.
    //    if (afr.WaveFormat.SampleRate != AudioLibConfig.SampleRate)
    //    {
    //        var sprov = new WdlResamplingSampleProvider(afr, AudioLibConfig.SampleRate);
    //        string tempfn = Path.Combine(Path.GetTempPath(), $"_resampled_{Path.GetFileName(fn)}");
    //        WaveFileWriter.CreateWaveFile16(tempfn, sprov);
    //        var provout = new AudioFileReader(tempfn);
    //        return provout;
    //    }
    //    else
    //    {
    //        return afr;
    //    }
    //}
}
