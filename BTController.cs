using InTheHand.Net;
using InTheHand.Net.Bluetooth;
using InTheHand.Net.Sockets;
using NAudio.Gui;
using NAudio.Wave;
using NAudio.Wave.Compression;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.AudioFormat;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.DataFormats;

namespace Hermes2
{
 public class BTController
 {
  private string myDevice;
  private SpeechSynthesizer synth;
  private int currentSelection = 0;

  public static SpeechAudioFormatInfo format = new SpeechAudioFormatInfo(
    44100,
    AudioBitsPerSample.Sixteen,
    AudioChannel.Stereo
    );

  private static BufferedWaveStream? pcmStream;

  public BTController(string device) 
  { 
   myDevice = device;
   pcmStream = new BufferedWaveStream(GlobalConfiguration.radioToDispatcher.bwp);
   synth = new SpeechSynthesizer();
   synth.SelectVoice(GlobalConfiguration.speechPerson);
   Thread t = new Thread(start);
   t.Start();
  }

  private List<string> tones = new List<string>
  {
   "Job",
   "Announcement",
   "Panic",
   "Priority",
  };
  private AudioLooper looper;
  private void dropTone()
  {
   if (GlobalConfiguration.transmitting)
    return;
   GlobalConfiguration.transmitting = true;
   Program.mainForm.setActivity(HermesEnums.ActivityStatus.tx);
   if (looper != null)
   {
    looper.Dispose();
   }
   looper = new AudioLooper($"C:/Tones/{tones[currentSelection]}.wav", GlobalConfiguration.dispatcherToRadio.bwp);
   looper.StartLoop();
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.pressPTT();
  }

  private void stopTone()
  {
   GlobalConfiguration.transmitting = false;
   Program.mainForm.setActivity(HermesEnums.ActivityStatus.rx);
   if (looper != null)
   {
    looper.Dispose();
   }
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.releasePTT();
  }

  private void nextTone()
  {
   currentSelection++;
   currentSelection = currentSelection % tones.Count;
   synth.Speak(tones[currentSelection]);
  }

  private void PTT()
  {
   if (GlobalConfiguration.transmitting)
    return;
   GlobalConfiguration.transmitting = true;
   Program.mainForm.setActivity(HermesEnums.ActivityStatus.tx);
   GlobalConfiguration.dispatcherToRadio.pause = false;
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.pressPTT();
  }

  private void stopPTT()
  {
   GlobalConfiguration.transmitting = false;
   Program.mainForm.setActivity(HermesEnums.ActivityStatus.rx);
   GlobalConfiguration.dispatcherToRadio.pause = true;
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.releasePTT();
  }
  private void start()
  {
   try
   {
    BluetoothClient btC = new BluetoothClient();
    BluetoothAddress btA = btC.PairedDevices.FirstOrDefault(dev => dev.DeviceName == myDevice).DeviceAddress;
    Guid serviceClass = BluetoothService.SerialPort;
    btC.Connect(btA, serviceClass);
    var stream = btC.GetStream();
    byte[] buffer = new byte[1024];

    while (true)
    {
     int bytesRead = stream.Read(buffer, 0, buffer.Length);
     string data = Encoding.ASCII.GetString(buffer, 0, bytesRead);
     string clean = new string(data.Where(c => !char.IsControl(c)).ToArray());
     switch (clean)
     {
      case "+PTT=P":
       PTT();
       break;
      case "+PTT=R":
       stopPTT();
       break;
      case "C:GP*":
       nextTone();
       break;
      case "C:GR*":
       //BlackButton?.Invoke(null, false);
       break;
      case "C:SP*":
       dropTone();
       break;
      case "C:SR*":
       stopTone();
       break;
      case "C:SOS*":
       //SOS?.Invoke(null, new EventArgs());
       break;
      case "C:VM*":
       //Console.WriteLine("Zone Up");
       break;
      case "C:VP*":
       //Console.WriteLine("Zone Down");
       break;

     }
    }
   }
   catch (Exception ex) { }
  }

  class BufferedWaveStream : Stream
  {
   private readonly BufferedWaveProvider _buffer;
   private readonly int _maxBufferedBytes;

   public BufferedWaveStream(BufferedWaveProvider buffer)
   {
    _buffer = buffer;
    _maxBufferedBytes = buffer.BufferLength / 2;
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
