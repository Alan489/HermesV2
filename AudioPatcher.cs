using Microsoft.VisualBasic;
using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace Hermes2
{
 public class AudioPatcher :IDisposable
 {
  private MMDevice IN;
  private MMDevice OUT;
  private bool DISPOSED = false;
  private bool PAUSED = true;
  public bool pause
  {
   get
   {
    return PAUSED;
   }
   set
   {
    if (DISPOSED) return;
    if (PAUSED == value) return;
    PAUSED = value;
    if (value)
    {
     wIN.StopRecording();
    }
    else
     wIN.StartRecording();

   }
  }
  private WasapiOut wOUT;
  private WasapiCapture wIN;
  public BufferedWaveProvider bwp;
  private static WaveFormat format = new WaveFormat(44100, 16, 2);

  public AudioPatcher(MMDevice i, MMDevice o)
  {
   IN = i;
   OUT = o;

   bwp = new BufferedWaveProvider(format);
   bwp.DiscardOnBufferOverflow = true;
   bwp.BufferDuration = TimeSpan.FromSeconds(15);

   wOUT = new WasapiOut(OUT, AudioClientShareMode.Shared, false, 10);
   wOUT.Init(bwp);

   wIN = new WasapiCapture(IN);
   wIN.WaveFormat = format;
   wIN.DataAvailable += (s, e) =>
   {
     bwp.AddSamples(e.Buffer, 0, e.BytesRecorded);
   };

   wOUT.Play();

  }

  public void waitForCatchUp()
  {
   while (bwp.BufferedBytes > 0)
   {
    Thread.Sleep(10);
   }
  }

  public void Dispose()
  {
   wOUT.Dispose();
   wIN.Dispose();
   bwp.ClearBuffer();
   PAUSED = true;
   DISPOSED = true;
  }
 }
}
