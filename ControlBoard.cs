using Hermes2.Apollo;
using InTheHand.Net.Sockets;
using NAudio.CoreAudioApi;
using System.IO.Ports;
using System.Speech.Synthesis;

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

   foreach (InstalledVoice speech in (new SpeechSynthesizer()).GetInstalledVoices())
   {
    speechSelector.Items.Add(speech.VoiceInfo.Name);
   }

   refreshComDevices();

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


   GlobalConfiguration.radioIn = device;

  }

  private void radioOutputSelect_SelectedIndexChanged(object sender, EventArgs e)
  {


   var enumeratorOut = new MMDeviceEnumerator();
   MMDeviceCollection inputDevices = enumeratorOut.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);

   MMDevice? device = inputDevices.FirstOrDefault(pred => pred.FriendlyName == (radioOutputSelect.SelectedItem ?? "").ToString());

   if (device == null)
    return;


   GlobalConfiguration.radioOut = device;

  }

  private void dispatcherInputSelect_SelectedIndexChanged(object sender, EventArgs e)
  {


   var enumeratorIn = new MMDeviceEnumerator();
   MMDeviceCollection inputDevices = enumeratorIn.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active);

   MMDevice? device = inputDevices.FirstOrDefault(pred => pred.FriendlyName == (dispatcherInputSelect.SelectedItem ?? "").ToString());

   if (device == null)
    return;

   GlobalConfiguration.dispatcherIn = device;


  }

  private void dispatcherOutputSelect_SelectedIndexChanged(object sender, EventArgs e)
  {

   var enumeratorOut = new MMDeviceEnumerator();
   MMDeviceCollection inputDevices = enumeratorOut.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active);

   MMDevice? device = inputDevices.FirstOrDefault(pred => pred.FriendlyName == (dispatcherOutputSelect.SelectedItem ?? "").ToString());

   if (device == null)
    return;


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
   if (GlobalConfiguration.transmitting)
    return;
   GlobalConfiguration.transmitting = true;
   setActivity(HermesEnums.ActivityStatus.tx);
   GlobalConfiguration.dispatcherToRadio.pause = false;
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.pressPTT();
  }

  private void talkTransmitButton_MouseUp(object sender, MouseEventArgs e)
  {
   GlobalConfiguration.transmitting = false;
   setActivity(HermesEnums.ActivityStatus.rx);
   GlobalConfiguration.dispatcherToRadio.pause = true;
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.releasePTT();
  }

  private AudioLooper? looper;

  private void jobAlertButton_MouseDown(object sender, MouseEventArgs e)
  {
   if (GlobalConfiguration.transmitting)
    return;
   GlobalConfiguration.transmitting = true;
   setActivity(HermesEnums.ActivityStatus.tx);
   if (looper != null)
   {
    looper.Dispose();
   }
   looper = new AudioLooper("C:/Tones/Job.wav", GlobalConfiguration.dispatcherToRadio.bwp);
   looper.StartLoop();
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.pressPTT();
  }

  private void alertButton_MouseUp(object sender, MouseEventArgs e)
  {
   GlobalConfiguration.transmitting = false;
   setActivity(HermesEnums.ActivityStatus.rx);
   if (looper != null)
   {
    looper.Dispose();
   }
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.releasePTT();
  }

  private void announcementButton_MouseDown(object sender, MouseEventArgs e)
  {
   if (GlobalConfiguration.transmitting)
    return;
   GlobalConfiguration.transmitting = true;
   setActivity(HermesEnums.ActivityStatus.tx);
   if (looper != null)
   {
    looper.Dispose();
   }
   looper = new AudioLooper("C:/Tones/Announcement.wav", GlobalConfiguration.dispatcherToRadio.bwp);
   looper.StartLoop();
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.pressPTT();
  }


  private void clearButton_MouseDown(object sender, MouseEventArgs e)
  {
   if (GlobalConfiguration.transmitting)
    return;
   GlobalConfiguration.transmitting = true;
   setActivity(HermesEnums.ActivityStatus.tx);
   if (looper != null)
   {
    looper.Dispose();
   }
   looper = new AudioLooper("C:/Tones/Panic.wav", GlobalConfiguration.dispatcherToRadio.bwp);
   looper.StartLoop();
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.pressPTT();
  }

  private void priorityButton_MouseDown(object sender, MouseEventArgs e)
  {
   if (GlobalConfiguration.transmitting)
    return;
   GlobalConfiguration.transmitting = true;
   setActivity(HermesEnums.ActivityStatus.tx);
   if (looper != null)
   {
    looper.Dispose();
   }
   looper = new AudioLooper("C:/Tones/Priority.wav", GlobalConfiguration.dispatcherToRadio.bwp);
   looper.StartLoop();
   if (GlobalConfiguration.comControl != null)
    GlobalConfiguration.comControl.pressPTT();
  }

  private void button5_Click(object sender, EventArgs e)
  {
   refreshComDevices();
  }

  private void refreshComDevices()
  {
   comPortSelector.Items.Clear();
   List<string> ports = SerialPort.GetPortNames().ToList();
   ports.Sort();
   foreach (string s in ports)
    comPortSelector.Items.Add(s);
  }

  private void restartCOM_Click(object sender, EventArgs e)
  {
   try
   {
    if (GlobalConfiguration.comControl != null)
     GlobalConfiguration.comControl.Dispose();
   }
   catch (Exception ex)
   {
   }

   try
   {
    GlobalConfiguration.comControl = new ComControl((comPortSelector.SelectedItem ?? "").ToString() ?? "");
   }
   catch (Exception ex)
   {
   }

  }

  private void settingsPanel_Paint(object sender, PaintEventArgs e)
  {

  }

  private void label6_Click(object sender, EventArgs e)
  {

  }

  private void label9_Click(object sender, EventArgs e)
  {

  }

  private void apolloLoginButton_Click(object sender, EventArgs e)
  {
   GlobalConfiguration.webURL = apolloURL.Text;
   GlobalConfiguration.webUsername = apolloUser.Text;
   GlobalConfiguration.webPassword = apolloPass.Text;
   Task.Run(ApolloConnect.login);
  }

  private void acceptPagingYes_Click(object sender, EventArgs e)
  {
   ApolloConnect.startThread();
  }

  private void acceptPagingNo_Click(object sender, EventArgs e)
  {
   ApolloConnect.killThread();
  }

  private void talkTransmitButton_Click(object sender, EventArgs e)
  {

  }

  private void speechSelector_SelectedIndexChanged(object sender, EventArgs e)
  {
   GlobalConfiguration.speechPerson = speechSelector.SelectedItem.ToString();
  }

  private void BTRefresh_Click(object sender, EventArgs e)
  {
   BluetoothClient btClient = new BluetoothClient();
   BTDeviceList.Items.Clear();
   foreach (BluetoothDeviceInfo btInfo in btClient.PairedDevices)
   {
    if (btInfo.Connected)
    {
     BTDeviceList.Items.Add(btInfo.DeviceName);
    }
   }
  }

  private void button6_Click(object sender, EventArgs e)
  {
   new BTController(BTDeviceList.SelectedItem.ToString());
  }
 }
}
