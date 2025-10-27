using NAudio.CoreAudioApi;

namespace Hermes2
{
 public partial class Hermes : Form
 {
  public KeyboardHook hook = new KeyboardHook();

  public Hermes()
  {
   InitializeComponent();
   //hook.KeyPressed +=
   //         new EventHandler<KeyPressedEventArgs>(hook_KeyPressed);

   //// register the control + alt + F12 combination as hot key.
   //hook.RegisterHotKey(Hermes2.ModifierKeys.Win | Hermes2.ModifierKeys.Alt,
   //    Keys.F12);

   var enumeratorOut = new MMDeviceEnumerator();
   MMDeviceCollection outputDevices = enumeratorOut.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);

   foreach (var device in outputDevices)
   {
    radioOutputSelect.Items.Add(device.FriendlyName);
    dispatcherOutputSelect.Items.Add(device.FriendlyName);
   }

   var enumeratorIn = new MMDeviceEnumerator();
   MMDeviceCollection inputDevices = enumeratorIn.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);

   foreach (var device in inputDevices)
   {
    radioInputSelect.Items.Add(device.FriendlyName);
    dispatcherInputSelect.Items.Add(device.FriendlyName);
   }

  }

  void hook_KeyPressed(object? sender, KeyPressedEventArgs e)
  {
   //setActivity(HermesEnums.ActivityStatus.tx);

  }

  private void Hermes_Deactivate(object sender, EventArgs e)
  {

  }

  private void Hermes_Enter(object sender, EventArgs e)
  {
  }

  private void Hermes_Leave(object sender, EventArgs e)
  {

  }

  private void Hermes_MouseEnter(object sender, EventArgs e)
  {
   //setActivity(HermesEnums.ActivityStatus.rx);
   controlContainer.Visible = true;
   Program.mainForm.Opacity = 1;
  }

  private void Hermes_MouseLeave(object sender, EventArgs e)
  {
   if (this.ClientRectangle.Contains(this.PointToClient(Control.MousePosition)))
    return;
   //setActivity(HermesEnums.ActivityStatus.inactive);
   settingsPanel.Visible = false;
   controlContainer.Visible = false;
   Program.mainForm.Opacity = .75;
  }

  private void activityLabel_Click(object sender, EventArgs e)
  {

  }

  private void radioInputSelect_SelectedIndexChanged(object sender, EventArgs e)
  {

   var enumeratorIn = new MMDeviceEnumerator();
   MMDeviceCollection inputDevices = enumeratorIn.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);

   MMDevice? device = inputDevices.FirstOrDefault(pred => pred.FriendlyName == (radioInputSelect.SelectedItem ?? "").ToString());

   if (device == null)
    return;

   Console.WriteLine("radioInputSelect " + radioInputSelect.SelectedItem);
   GlobalConfiguration.radioIn = device;

  }

  private void radioOutputSelect_SelectedIndexChanged(object sender, EventArgs e)
  {


   var enumeratorOut = new MMDeviceEnumerator();
   MMDeviceCollection inputDevices = enumeratorOut.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);

   MMDevice? device = inputDevices.FirstOrDefault(pred => pred.FriendlyName == (radioOutputSelect.SelectedItem ?? "").ToString());

   if (device == null)
    return;

   Console.WriteLine("radioOutputSelect " + radioOutputSelect.SelectedItem);
   GlobalConfiguration.radioOut = device;

  }

  private void dispatcherInputSelect_SelectedIndexChanged(object sender, EventArgs e)
  {


   var enumeratorIn = new MMDeviceEnumerator();
   MMDeviceCollection inputDevices = enumeratorIn.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);

   MMDevice? device = inputDevices.FirstOrDefault(pred => pred.FriendlyName == (dispatcherInputSelect.SelectedItem ?? "").ToString());

   if (device == null)
    return;

   Console.WriteLine("dispatcherInputSelect " + dispatcherInputSelect.SelectedItem);
   GlobalConfiguration.dispatcherIn = device;


  }

  private void dispatcherOutputSelect_SelectedIndexChanged(object sender, EventArgs e)
  {

   var enumeratorOut = new MMDeviceEnumerator();
   MMDeviceCollection inputDevices = enumeratorOut.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);

   MMDevice? device = inputDevices.FirstOrDefault(pred => pred.FriendlyName == (dispatcherOutputSelect.SelectedItem ?? "").ToString());

   if (device == null)
    return;

   Console.WriteLine("dispatcherOutputSelect " + dispatcherOutputSelect.SelectedItem);
   GlobalConfiguration.dispatcherOut = device;

  }

  private void refreshAudioDevices_Click(object sender, EventArgs e)
  {
   radioInputSelect.Items.Clear();
   radioOutputSelect.Items.Clear();

   dispatcherInputSelect.Items.Clear();
   dispatcherOutputSelect.Items.Clear();


   var enumeratorOut = new MMDeviceEnumerator();
   MMDeviceCollection outputDevices = enumeratorOut.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);

   foreach (var device in outputDevices)
   {
    radioOutputSelect.Items.Add(device.FriendlyName);
    dispatcherOutputSelect.Items.Add(device.FriendlyName);
   }

   var enumeratorIn = new MMDeviceEnumerator();
   MMDeviceCollection inputDevices = enumeratorIn.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);

   foreach (var device in inputDevices)
   {
    radioInputSelect.Items.Add(device.FriendlyName);
    dispatcherInputSelect.Items.Add(device.FriendlyName);
   }
  }

  private void audioRestart_Click(object sender, EventArgs e)
  {
   if (GlobalConfiguration.dispatcherToRadio != null)
    GlobalConfiguration.dispatcherToRadio.Dispose();
   if (GlobalConfiguration.radioToDispatcher != null)
    GlobalConfiguration.radioToDispatcher.Dispose();

   GlobalConfiguration.dispatcherToRadio = new AudioPatcher(GlobalConfiguration.dispatcherIn, GlobalConfiguration.radioOut);
   GlobalConfiguration.radioToDispatcher = new AudioPatcher(GlobalConfiguration.radioIn, GlobalConfiguration.dispatcherOut);

   GlobalConfiguration.radioToDispatcher.pause = false;
   setActivity(HermesEnums.ActivityStatus.rx);

  }

  private void settings_Click(object sender, EventArgs e)
  {
   settingsPanel.Visible = !settingsPanel.Visible;
  }

  private void activityLight_Click(object sender, EventArgs e)
  {

  }

  private void talkTransmitButton_MouseDown(object sender, MouseEventArgs e)
  {
   setActivity(HermesEnums.ActivityStatus.tx);
   GlobalConfiguration.dispatcherToRadio.pause = false;
   Console.WriteLine("Unpausing.");
  }

  private void talkTransmitButton_MouseUp(object sender, MouseEventArgs e)
  {
   setActivity(HermesEnums.ActivityStatus.rx);
   GlobalConfiguration.dispatcherToRadio.pause = true;
  }

  private AudioLooper? looper;

  private void jobAlertButton_MouseDown(object sender, MouseEventArgs e)
  {
   setActivity(HermesEnums.ActivityStatus.tx);
   if (looper != null)
   {
    looper.Dispose();
   }
   looper = new AudioLooper("C:/Tones/Job.wav", GlobalConfiguration.dispatcherToRadio.bwp);
   looper.StartLoop();
  }

  private void alertButton_MouseUp(object sender, MouseEventArgs e)
  {
   setActivity(HermesEnums.ActivityStatus.rx);
   if (looper != null)
   {
    looper.Dispose();
   }
  }

  private void announcementButton_MouseDown(object sender, MouseEventArgs e)
  {
   setActivity(HermesEnums.ActivityStatus.tx);
   if (looper != null)
   {
    looper.Dispose();
   }
   looper = new AudioLooper("C:/Tones/Announcement.wav", GlobalConfiguration.dispatcherToRadio.bwp);
   looper.StartLoop();
  }


  private void clearButton_MouseDown(object sender, MouseEventArgs e)
  {
   setActivity(HermesEnums.ActivityStatus.tx);
   if (looper != null)
   {
    looper.Dispose();
   }
   looper = new AudioLooper("C:/Tones/Panic.wav", GlobalConfiguration.dispatcherToRadio.bwp);
   looper.StartLoop();
  }

  private void priorityButton_MouseDown(object sender, MouseEventArgs e)
  {
   setActivity(HermesEnums.ActivityStatus.tx);
   if (looper != null)
   {
    looper.Dispose();
   }
   looper = new AudioLooper("C:/Tones/Priority.wav", GlobalConfiguration.dispatcherToRadio.bwp);
   looper.StartLoop();
  }


 }
}
