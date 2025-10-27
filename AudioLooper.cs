using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hermes2
{
 public class AudioLooper
 {
  private readonly string _filePath;
  private readonly BufferedWaveProvider _targetBuffer;
  private Thread? _loopThread;
  private volatile bool _shouldLoop;

  public AudioLooper(string filePath, BufferedWaveProvider targetBuffer)
  {
   _filePath = filePath;
   _targetBuffer = targetBuffer;
  }

  public void StartLoop()
  {
   if (_loopThread != null && _loopThread.IsAlive)
    return; // Already looping

   _shouldLoop = true;
   _loopThread = new Thread(LoopPlayback);
   _loopThread.IsBackground = true;
   _loopThread.Start();
  }

  public void StopLoop()
  {
   _shouldLoop = false;
   //_loopThread?.Join();
  }

  private void LoopPlayback()
  {
   while (_shouldLoop)
   {
    using var reader = new AudioFileReader(_filePath);

    // Resample to match buffer format
    using var resampler = new MediaFoundationResampler(reader, _targetBuffer.WaveFormat)
    {
     ResamplerQuality = 60 // max quality
    };

    var tempBuffer = new byte[4096];
    int bytesRead;

    while (_shouldLoop && (bytesRead = resampler.Read(tempBuffer, 0, tempBuffer.Length)) > 0)
    {
     _targetBuffer.AddSamples(tempBuffer, 0, bytesRead);
     while (_targetBuffer.BufferedBytes > _targetBuffer.BufferLength / 2 && _shouldLoop)
     {
      Thread.Sleep(10); // Let audio catch up
     }
    }

    Thread.Sleep(10);
   }
  }

  public void Dispose()
  {
   StopLoop();
   _targetBuffer.ClearBuffer();
  }
 }
}
