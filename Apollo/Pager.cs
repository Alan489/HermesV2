using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.AudioFormat;
using System.Speech.Synthesis;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Hermes2.Apollo
{
 public static class Pager
 {

  public static Thread thread { get; set; }

  public static bool currentlyPaging = false;

  public static SpeechAudioFormatInfo format = new SpeechAudioFormatInfo(
    44100,
    AudioBitsPerSample.Sixteen,
    AudioChannel.Stereo
    );

  private static BufferedWaveStream? pcmStream;

  public static SpeechSynthesizer synthesizer { get; set; }

  public static async void PageRunner()
  {
   while (true)
   {
    if (!ApolloConnect.runThread || ApolloConnect.currentPages.Count == 0)
    {
     Thread.Sleep(1000);
     continue;
    }

    if (GlobalConfiguration.dispatcherToRadio == null)
    {
     Thread.Sleep(1000);
     continue;
    }
    

    if (pcmStream == null)
    {
     pcmStream = new BufferedWaveStream(GlobalConfiguration.dispatcherToRadio.bwp);
    }

    currentlyPaging = true;

    KeyValuePair<string, Incident> p0 = ApolloConnect.currentPages.FirstOrDefault();
    List<string> units = new List<string>();

    string pagingUnits = "";

    foreach (KeyValuePair<string, Incident> kvp in ApolloConnect.currentPages)
    {
     if (kvp.Value.incident_id == p0.Value.incident_id)
     {
      units.Add(kvp.Key);
     }
    }
    pagingUnits = "";

    bool giveComma = false;
    foreach (string unit in units)
    {
     if (giveComma)
      pagingUnits += ", ";
     else
      giveComma = true;
     pagingUnits += ApolloConnect.getUnitString(unit.ToLower());


     ApolloConnect.currentPages.Remove(unit);
    }

    string speakString;

    if (pagingUnits.Contains(","))
     speakString = "Attention the following units for assignment... ";
    else
     speakString = "Attention the following unit for assignment... ";

    speakString += $"{pagingUnits}. Respond to {ParseAddress(p0.Value.location.Replace(", USA", ""))}. ";
    
    if (!string.IsNullOrEmpty(p0.Value.unit_number))
     speakString += $"{ParseUnitNum(p0.Value.unit_number)}. ";

    if (!string.IsNullOrEmpty(p0.Value.call_details))
     speakString += $"{p0.Value.call_details}. ";
    else
     speakString += $"Refer to Em Dee Tee for more details. ";

    speakString += $"Time now: {DateTime.Now.ToString("HH:mm")}";

    speakString = speakString.ToLower();

    speakString = speakString.Replace(" st.", " street.");
    speakString = speakString.Replace(" st,", " street,");
    speakString = speakString.Replace(" st ", " street ");
    speakString = speakString.Replace(" apt.", " apartment.");
    speakString = speakString.Replace(" apt,", " apartment,");
    speakString = speakString.Replace(" apt ", " apartment ");
    speakString = speakString.Replace(" ave.", " avenue.");
    speakString = speakString.Replace(" ave,", " avenue,");
    speakString = speakString.Replace(" ave ", " avenue ");
    speakString = speakString.Replace(" dr.", " drive.");
    speakString = speakString.Replace(" dr,", " drive,");
    speakString = speakString.Replace(" dr ", " drive ");



    Console.WriteLine(speakString);

    
    synthesizer = new SpeechSynthesizer();
    synthesizer.SelectVoice(GlobalConfiguration.speechPerson);
    synthesizer.SetOutputToAudioStream(pcmStream, format);

    while (GlobalConfiguration.transmitting)
     Thread.Yield();

    GlobalConfiguration.transmitting = true;
    Program.mainForm.setActivity(HermesEnums.ActivityStatus.tx);

    AudioLooper looper = new AudioLooper("C:/Tones/Job.wav", GlobalConfiguration.dispatcherToRadio.bwp);
    looper.StartLoop();
    if (GlobalConfiguration.comControl != null)
     GlobalConfiguration.comControl.pressPTT();

    Thread.Sleep(1500);

    looper.Dispose();

    Thread.Sleep(500);

    synthesizer.Speak(speakString);

    while (synthesizer.State != SynthesizerState.Ready || GlobalConfiguration.dispatcherToRadio.bwp.BufferedBytes > 0)
    {
     Thread.Yield();
    }

    if (GlobalConfiguration.comControl != null)
     GlobalConfiguration.comControl.releasePTT();

    GlobalConfiguration.transmitting = false;
    Program.mainForm.setActivity(HermesEnums.ActivityStatus.rx);

    Console.WriteLine("Done.");
     Thread.Sleep(1000);

    currentlyPaging = false;
   }
  }

  public static string ParseUnitNum(string u)
  {
   string s = "";
   Regex reg = new Regex("\\b(?=[A-Za-z0-9]*\\d)[A-Za-z0-9]+\\b");

   MatchCollection ms = reg.Matches(u);

   if (ms.Count == 0) return u;

   foreach (Match m in ms)
   {
    u = u.Replace(m.Value, ApolloConnect.getUnitString(m.Value));
   }

   return u;
  }

  public static string ParseAddress(string u)
  {
   string s = "";
   Regex reg = new Regex(",\\sNJ\\s\\d{5}\\b");

   MatchCollection ms = reg.Matches(u);

   if (ms.Count == 0) return u;

   foreach (Match m in ms)
   {
    u = u.Replace(m.Value, "");
   }

   return u;
  }

  class BufferedWaveStream : Stream
  {
   private readonly BufferedWaveProvider _buffer;
   private readonly int _maxBufferedBytes;

   public BufferedWaveStream(BufferedWaveProvider buffer)
   {
    _buffer = buffer;
    _maxBufferedBytes = buffer.BufferLength/2;
   }

   public override void Write(byte[] buffer, int offset, int count)
   {
    while (_buffer.BufferedBytes > _maxBufferedBytes)
    {
     Thread.Sleep(5); // yield to audio thread
    }
    _buffer.AddSamples(buffer, offset, count);
   }

   // Required overrides
   public override bool CanWrite => true;
   public override bool CanRead => false;
   public override bool CanSeek => false;
   public override long Length => 0;
   public override long Position { get => 0; set { } }

   public override void Flush() { }
   public override int Read(byte[] buffer, int offset, int count) => 0;
   public override long Seek(long offset, SeekOrigin origin) => 0;
   public override void SetLength(long value) { }
  }


 }
}
