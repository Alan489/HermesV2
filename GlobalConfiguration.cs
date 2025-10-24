using NAudio.CoreAudioApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hermes2
{
 public static class GlobalConfiguration
 {
  public static MMDevice radioIn {  get; set; }
  public static MMDevice radioOut { get; set; }
  public static MMDevice dispatcherIn { get; set; }
  public static MMDevice dispatcherOut { get; set; }

  public static string comPort { get; set; }

  public static AudioPatcher radioToDispatcher { get; set; }
  public static AudioPatcher dispatcherToRadio { get; set; }

 }
}
