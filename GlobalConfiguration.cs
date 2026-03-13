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

  public static ComControl comControl {  get; set; }

  public static string webURL { get; set; }
  public static string webUsername { get; set; }
  public static string webPassword { get; set; }
  public static bool doVoiceAnnouncements { get; set; } = false;

  public static string speechPerson { get; set; }

  public static bool transmitting { get; set; } = false;

 }
}
