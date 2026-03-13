using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using Hermes2;

namespace Hermes2.Apollo
{
 public static class ApolloConnect
 {
  public static bool authenticated
  {
   get
   {
    return session != null && session.token.expiration > DateTime.UtcNow;
   }
  }

  public static string? baseURL;
  public static UserSession? session;
  public static Thread? runningCheckThread;
  public static bool runThread = false;
  public static Dictionary<string, Incident> currentPages = new Dictionary<string, Incident>();

  private static List<cacheObject> alreadyPaged = new List<cacheObject>();
  private class cacheObject
  {
   public string unit { get; set; }
   public int incident { get; set; }
   public cacheObject(string unit, int incident)
   {
    this.unit = unit;
    this.incident = incident;
   }
  }

  public static Dictionary<char, string> phoenetics = new Dictionary<char, string>()
  {
   ['a'] = "Alpha",
   ['b'] = "Bravo",
   ['c'] = "Charlie",
   ['d'] = "Delta",
   ['e'] = "Echo",
   ['f'] = "Foxtrot",
   ['g'] = "Gulf",
   ['h'] = "Hotel",
   ['i'] = "India",
   ['j'] = "Juliet",
   ['k'] = "Kilo",
   ['l'] = "Lima",
   ['m'] = "Mike",
   ['n'] = "November",
   ['o'] = "Oscar",
   ['p'] = "Papa",
   ['q'] = "Quebec",
   ['r'] = "Romeo",
   ['s'] = "Sierra",
   ['t'] = "Tango",
   ['u'] = "Uniform",
   ['v'] = "Victor",
   ['w'] = "Whiskey",
   ['x'] = "X-Ray",
   ['y'] = "Yankee",
   ['z'] = "Zulu",

   ['1'] = "One",
   ['2'] = "Two",
   ['3'] = "Three",
   ['4'] = "Four",
   ['5'] = "Five",
   ['6'] = "Six",
   ['7'] = "Seven",
   ['8'] = "Eight",
   ['9'] = "Nine",
   ['0'] = "Zero"
  };

  public static string getUnitString(string u)
  {
   string ret = "";
   u = u.ToLower();
   foreach (char c in u)
   {
    if (phoenetics.ContainsKey(c)) {
     ret += phoenetics[c] + " ";
    }
   }
   return ret.Trim();
  }
  public async static Task login()
  {
   killThread();
   baseURL = "https://"+GlobalConfiguration.webURL;
   UpdateStatus($"Attempting to authenticate as {GlobalConfiguration.webUsername}@{GlobalConfiguration.webURL}");

   Token t = new Token(GlobalConfiguration.webUsername, GlobalConfiguration.webPassword);

   HttpResponseMessage resp = await Program.httpClient.PostAsJsonAsync<Token>($"{baseURL}/API/Sys/Unit/Login", t);
   if (!resp.IsSuccessStatusCode)
   {
    UpdateStatus($"Failed to authenticate as {GlobalConfiguration.webUsername}@{GlobalConfiguration.webURL}");

    return;
   }

   UserLoginResponse? ulr = await resp.Content.ReadFromJsonAsync<UserLoginResponse>();

   if (ulr == null)
   {
    UpdateStatus($"Failed to authenticate as {GlobalConfiguration.webUsername}@{GlobalConfiguration.webURL}");

    return;
   }

   if (ulr.successful == false)
   {
    UpdateStatus($"Failed to authenticate as {GlobalConfiguration.webUsername}@{GlobalConfiguration.webURL}");

    return;
   }

   session = ulr.session;

   UpdateStatus($"Authenticated as {GlobalConfiguration.webUsername}@{GlobalConfiguration.webURL}");
  }

  public static void killThread()
  {
   if (runningCheckThread != null && runThread)
   {
    runThread = false;
    while (runningCheckThread != null)
     Thread.Yield();
   }
  }

  public static void startThread()
  {
   killThread();
   runningCheckThread = new Thread(threadMe);
   runThread = true;
   runningCheckThread.Start();
  }

  private static async Task<Dictionary<string,Incident>> getActivePages()
  {
   if (!runThread)
    return new Dictionary<string, Incident>();

   if (runningCheckThread == null)
    return new Dictionary<string, Incident>();

   if (!authenticated)
    return new Dictionary<string, Incident>();

   if (session == null)
    return new Dictionary<string, Incident>();

   try
   {
    HttpResponseMessage resp = await Program.httpClient.PostAsJsonAsync<UserSession>($"{baseURL}/API/Incidents/Incidents/get/paging/all/", session);
    return await resp.Content.ReadFromJsonAsync<Dictionary<string,Incident>>() ?? new Dictionary<string, Incident>();
   }
   catch (Exception e)
   {

   }

   return new Dictionary<string, Incident>();
  }

  public static async void threadMe()
  {
   while(runThread)
   {
    Dictionary<string, Incident> newPages = await getActivePages();

    foreach (cacheObject co in alreadyPaged)
    {
     if (newPages.ContainsKey(co.unit) && newPages[co.unit].incident_id == co.incident)
      newPages.Remove(co.unit);
    }

    foreach (KeyValuePair<string,Incident> kvp in newPages)
    {
     currentPages[kvp.Key] = kvp.Value;
     alreadyPaged.Add(new cacheObject(kvp.Key, kvp.Value.incident_id));
    }

    Thread.Sleep(7000);
   }
   runningCheckThread = null;
  }

  private static void UpdateStatus(string text)
  {
   Program.mainForm.apolloResponse.Text = text;
  }

 }
}
