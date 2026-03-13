using Hermes2.Apollo;
using NAudio.CoreAudioApi;
using System.Runtime.InteropServices;
using static Hermes2.HermesEnums;

namespace Hermes2
{
 internal static class Program
 {
  /// <summary>
  ///  The main entry point for the application.
  /// </summary>
  /// 

  public static Hermes mainForm;
  public static HttpClient httpClient;
  

#if DEBUG
  [DllImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
#endif
  static extern bool AllocConsole();

  [STAThread]
  static void Main()
  {
   // To customize application configuration such as set high DPI settings or default font,
   // see https://aka.ms/applicationconfiguration.
   ApplicationConfiguration.Initialize();
   mainForm = new Hermes();
   //Thread t = new Thread(testThread);
   //t.Start();

#if DEBUG
   AllocConsole();
#endif

   Pager.thread = new Thread(Pager.PageRunner);
   Pager.thread.Start();
   httpClient = new HttpClient();

   Application.Run(mainForm);
  }

  public static void testThread()
  {
   while (true)
   {
    mainForm.setActivity(ActivityStatus.inactive);
    Thread.Sleep(1000);
    mainForm.setActivity(ActivityStatus.rx);
    Thread.Sleep(1000);
    mainForm.setActivity(ActivityStatus.tx);
    Thread.Sleep(1000);
   }
  }
 }
}