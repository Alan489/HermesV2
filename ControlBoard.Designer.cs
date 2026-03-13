using System.Speech.Synthesis;
using static Hermes2.HermesEnums;

namespace Hermes2
{
 partial class Hermes
 {
  /// <summary>
  ///  Required designer variable.
  /// </summary>
  private System.ComponentModel.IContainer components = null;
  public static SynchronizationContext UISyncContext;

  /// <summary>
  ///  Clean up any resources being used.
  /// </summary>
  /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
  protected override void Dispose(bool disposing)
  {
   if (disposing && (components != null))
   {
    components.Dispose();
   }
   base.Dispose(disposing);
  }

  #region Windows Form Designer generated code

  /// <summary>
  ///  Required method for Designer support - do not modify
  ///  the contents of this method with the code editor.
  /// </summary>
  private void InitializeComponent()
  {
   activityLight = new Label();
   activityLabel = new Label();
   controlContainer = new Panel();
   button4 = new Button();
   button3 = new Button();
   button2 = new Button();
   jobAlertButton = new Button();
   talkTransmitButton = new Button();
   settingsPanel = new Panel();
   button6 = new Button();
   BTRefresh = new Button();
   label9 = new Label();
   BTDeviceList = new ListBox();
   speechSelector = new ListBox();
   apolloResponse = new Label();
   acceptPagingNo = new Button();
   acceptPagingYes = new Button();
   apolloLoginButton = new Button();
   label8 = new Label();
   apolloPass = new TextBox();
   label7 = new Label();
   apolloUser = new TextBox();
   apolloURL = new TextBox();
   label6 = new Label();
   restartCOM = new Button();
   button5 = new Button();
   label5 = new Label();
   comPortSelector = new ListBox();
   dispatcherOutputSelect = new ListBox();
   radioInputSelect = new ListBox();
   audioRestart = new Button();
   label1 = new Label();
   audioDeviceRefresh = new Button();
   radioOutputSelect = new ListBox();
   label4 = new Label();
   label2 = new Label();
   dispatcherInputSelect = new ListBox();
   label3 = new Label();
   settings = new Button();
   controlContainer.SuspendLayout();
   settingsPanel.SuspendLayout();
   SuspendLayout();
   // 
   // activityLight
   // 
   activityLight.Image = Properties.Resources.Inactive;
   activityLight.Location = new Point(18, 15);
   activityLight.Name = "activityLight";
   activityLight.Size = new Size(20, 20);
   activityLight.TabIndex = 0;
   activityLight.Click += activityLight_Click;
   // 
   // activityLabel
   // 
   activityLabel.AutoSize = true;
   activityLabel.Location = new Point(44, 13);
   activityLabel.Name = "activityLabel";
   activityLabel.Size = new Size(72, 25);
   activityLabel.TabIndex = 1;
   activityLabel.Text = "Inactive";
   activityLabel.Click += activityLabel_Click;
   // 
   // controlContainer
   // 
   controlContainer.AutoSize = true;
   controlContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
   controlContainer.BackColor = Color.Gray;
   controlContainer.Controls.Add(button4);
   controlContainer.Controls.Add(button3);
   controlContainer.Controls.Add(button2);
   controlContainer.Controls.Add(jobAlertButton);
   controlContainer.Controls.Add(talkTransmitButton);
   controlContainer.Controls.Add(settingsPanel);
   controlContainer.Controls.Add(settings);
   controlContainer.ForeColor = SystemColors.ActiveCaptionText;
   controlContainer.Location = new Point(150, 57);
   controlContainer.Name = "controlContainer";
   controlContainer.Padding = new Padding(15);
   controlContainer.Size = new Size(1261, 547);
   controlContainer.TabIndex = 2;
   controlContainer.MouseLeave += Hermes_MouseLeave;
   // 
   // button4
   // 
   button4.Location = new Point(6, 48);
   button4.Name = "button4";
   button4.Size = new Size(112, 34);
   button4.TabIndex = 16;
   button4.Text = "PRIORITY";
   button4.UseVisualStyleBackColor = true;
   button4.MouseDown += priorityButton_MouseDown;
   button4.MouseUp += alertButton_MouseUp;
   // 
   // button3
   // 
   button3.Location = new Point(436, 8);
   button3.Name = "button3";
   button3.Size = new Size(126, 34);
   button3.TabIndex = 15;
   button3.Text = "CLEAR AIR";
   button3.UseVisualStyleBackColor = true;
   button3.MouseDown += clearButton_MouseDown;
   button3.MouseUp += alertButton_MouseUp;
   // 
   // button2
   // 
   button2.Location = new Point(242, 8);
   button2.Name = "button2";
   button2.Size = new Size(188, 34);
   button2.TabIndex = 14;
   button2.Text = "ANNOUNCEMENT";
   button2.UseVisualStyleBackColor = true;
   button2.MouseDown += announcementButton_MouseDown;
   button2.MouseUp += alertButton_MouseUp;
   // 
   // jobAlertButton
   // 
   jobAlertButton.Location = new Point(124, 8);
   jobAlertButton.Name = "jobAlertButton";
   jobAlertButton.Size = new Size(112, 34);
   jobAlertButton.TabIndex = 13;
   jobAlertButton.Text = "JOB ALERT";
   jobAlertButton.UseVisualStyleBackColor = true;
   jobAlertButton.MouseDown += jobAlertButton_MouseDown;
   jobAlertButton.MouseUp += alertButton_MouseUp;
   // 
   // talkTransmitButton
   // 
   talkTransmitButton.Location = new Point(6, 8);
   talkTransmitButton.Name = "talkTransmitButton";
   talkTransmitButton.Size = new Size(112, 34);
   talkTransmitButton.TabIndex = 12;
   talkTransmitButton.Text = "TALK";
   talkTransmitButton.UseVisualStyleBackColor = true;
   talkTransmitButton.Click += talkTransmitButton_Click;
   talkTransmitButton.MouseDown += talkTransmitButton_MouseDown;
   talkTransmitButton.MouseUp += talkTransmitButton_MouseUp;
   // 
   // settingsPanel
   // 
   settingsPanel.Controls.Add(button6);
   settingsPanel.Controls.Add(BTRefresh);
   settingsPanel.Controls.Add(label9);
   settingsPanel.Controls.Add(BTDeviceList);
   settingsPanel.Controls.Add(speechSelector);
   settingsPanel.Controls.Add(apolloResponse);
   settingsPanel.Controls.Add(acceptPagingNo);
   settingsPanel.Controls.Add(acceptPagingYes);
   settingsPanel.Controls.Add(apolloLoginButton);
   settingsPanel.Controls.Add(label8);
   settingsPanel.Controls.Add(apolloPass);
   settingsPanel.Controls.Add(label7);
   settingsPanel.Controls.Add(apolloUser);
   settingsPanel.Controls.Add(apolloURL);
   settingsPanel.Controls.Add(label6);
   settingsPanel.Controls.Add(restartCOM);
   settingsPanel.Controls.Add(button5);
   settingsPanel.Controls.Add(label5);
   settingsPanel.Controls.Add(comPortSelector);
   settingsPanel.Controls.Add(dispatcherOutputSelect);
   settingsPanel.Controls.Add(radioInputSelect);
   settingsPanel.Controls.Add(audioRestart);
   settingsPanel.Controls.Add(label1);
   settingsPanel.Controls.Add(audioDeviceRefresh);
   settingsPanel.Controls.Add(radioOutputSelect);
   settingsPanel.Controls.Add(label4);
   settingsPanel.Controls.Add(label2);
   settingsPanel.Controls.Add(dispatcherInputSelect);
   settingsPanel.Controls.Add(label3);
   settingsPanel.Location = new Point(112, 105);
   settingsPanel.Name = "settingsPanel";
   settingsPanel.Size = new Size(1131, 424);
   settingsPanel.TabIndex = 11;
   settingsPanel.Visible = false;
   settingsPanel.Paint += settingsPanel_Paint;
   // 
   // button6
   // 
   button6.Location = new Point(130, 365);
   button6.Name = "button6";
   button6.Size = new Size(106, 34);
   button6.TabIndex = 28;
   button6.Text = "Connect";
   button6.UseVisualStyleBackColor = true;
   button6.Click += button6_Click;
   // 
   // BTRefresh
   // 
   BTRefresh.Location = new Point(13, 365);
   BTRefresh.Name = "BTRefresh";
   BTRefresh.Size = new Size(106, 34);
   BTRefresh.TabIndex = 17;
   BTRefresh.Text = "Refresh";
   BTRefresh.UseVisualStyleBackColor = true;
   BTRefresh.Click += BTRefresh_Click;
   // 
   // label9
   // 
   label9.AutoSize = true;
   label9.Location = new Point(387, 334);
   label9.Name = "label9";
   label9.Size = new Size(87, 25);
   label9.TabIndex = 27;
   label9.Text = "BT Device";
   // 
   // BTDeviceList
   // 
   BTDeviceList.Location = new Point(13, 330);
   BTDeviceList.Name = "BTDeviceList";
   BTDeviceList.Size = new Size(367, 29);
   BTDeviceList.TabIndex = 26;
   // 
   // speechSelector
   // 
   speechSelector.Location = new Point(545, 195);
   speechSelector.Name = "speechSelector";
   speechSelector.Size = new Size(367, 29);
   speechSelector.TabIndex = 25;
   speechSelector.SelectedIndexChanged += speechSelector_SelectedIndexChanged;
   // 
   // apolloResponse
   // 
   apolloResponse.AutoSize = true;
   apolloResponse.Location = new Point(545, 156);
   apolloResponse.Name = "apolloResponse";
   apolloResponse.Size = new Size(129, 25);
   apolloResponse.TabIndex = 24;
   apolloResponse.Text = "Waiting entry...";
   apolloResponse.Click += label9_Click;
   // 
   // acceptPagingNo
   // 
   acceptPagingNo.Location = new Point(841, 115);
   acceptPagingNo.Name = "acceptPagingNo";
   acceptPagingNo.Size = new Size(170, 34);
   acceptPagingNo.TabIndex = 23;
   acceptPagingNo.Text = "Reject Pages";
   acceptPagingNo.UseVisualStyleBackColor = true;
   acceptPagingNo.Click += acceptPagingNo_Click;
   // 
   // acceptPagingYes
   // 
   acceptPagingYes.Location = new Point(662, 115);
   acceptPagingYes.Name = "acceptPagingYes";
   acceptPagingYes.Size = new Size(170, 34);
   acceptPagingYes.TabIndex = 22;
   acceptPagingYes.Text = "Accept Pages";
   acceptPagingYes.UseVisualStyleBackColor = true;
   acceptPagingYes.Click += acceptPagingYes_Click;
   // 
   // apolloLoginButton
   // 
   apolloLoginButton.Location = new Point(544, 115);
   apolloLoginButton.Name = "apolloLoginButton";
   apolloLoginButton.Size = new Size(112, 34);
   apolloLoginButton.TabIndex = 21;
   apolloLoginButton.Text = "Log in";
   apolloLoginButton.UseVisualStyleBackColor = true;
   apolloLoginButton.Click += apolloLoginButton_Click;
   // 
   // label8
   // 
   label8.AutoSize = true;
   label8.Location = new Point(918, 84);
   label8.Name = "label8";
   label8.Size = new Size(104, 25);
   label8.TabIndex = 20;
   label8.Text = "Apollo Pass";
   // 
   // apolloPass
   // 
   apolloPass.Location = new Point(544, 78);
   apolloPass.Name = "apolloPass";
   apolloPass.PasswordChar = '*';
   apolloPass.Size = new Size(368, 31);
   apolloPass.TabIndex = 19;
   // 
   // label7
   // 
   label7.AutoSize = true;
   label7.Location = new Point(918, 47);
   label7.Name = "label7";
   label7.Size = new Size(105, 25);
   label7.TabIndex = 18;
   label7.Text = "Apollo User";
   // 
   // apolloUser
   // 
   apolloUser.Location = new Point(544, 41);
   apolloUser.Name = "apolloUser";
   apolloUser.Size = new Size(368, 31);
   apolloUser.TabIndex = 17;
   // 
   // apolloURL
   // 
   apolloURL.Location = new Point(544, 4);
   apolloURL.Name = "apolloURL";
   apolloURL.Size = new Size(368, 31);
   apolloURL.TabIndex = 16;
   // 
   // label6
   // 
   label6.AutoSize = true;
   label6.Location = new Point(918, 10);
   label6.Name = "label6";
   label6.Size = new Size(163, 25);
   label6.TabIndex = 15;
   label6.Text = "Apollo System URL";
   label6.Click += label6_Click;
   // 
   // restartCOM
   // 
   restartCOM.Location = new Point(228, 244);
   restartCOM.Name = "restartCOM";
   restartCOM.Size = new Size(152, 34);
   restartCOM.TabIndex = 13;
   restartCOM.Text = "Restart COM";
   restartCOM.UseVisualStyleBackColor = true;
   restartCOM.Click += restartCOM_Click;
   // 
   // button5
   // 
   button5.Location = new Point(13, 244);
   button5.Name = "button5";
   button5.Size = new Size(209, 34);
   button5.TabIndex = 12;
   button5.Text = "Refresh COM Devices";
   button5.UseVisualStyleBackColor = true;
   button5.Click += button5_Click;
   // 
   // label5
   // 
   label5.AutoSize = true;
   label5.Location = new Point(386, 213);
   label5.Name = "label5";
   label5.Size = new Size(92, 25);
   label5.TabIndex = 11;
   label5.Text = "COM port";
   // 
   // comPortSelector
   // 
   comPortSelector.Location = new Point(13, 209);
   comPortSelector.Name = "comPortSelector";
   comPortSelector.Size = new Size(367, 29);
   comPortSelector.TabIndex = 10;
   // 
   // dispatcherOutputSelect
   // 
   dispatcherOutputSelect.Location = new Point(13, 116);
   dispatcherOutputSelect.Name = "dispatcherOutputSelect";
   dispatcherOutputSelect.Size = new Size(367, 29);
   dispatcherOutputSelect.TabIndex = 6;
   dispatcherOutputSelect.SelectedIndexChanged += dispatcherOutputSelect_SelectedIndexChanged;
   dispatcherOutputSelect.MouseLeave += Hermes_MouseLeave;
   // 
   // radioInputSelect
   // 
   radioInputSelect.Location = new Point(13, 4);
   radioInputSelect.Name = "radioInputSelect";
   radioInputSelect.Size = new Size(367, 29);
   radioInputSelect.TabIndex = 0;
   radioInputSelect.SelectedIndexChanged += radioInputSelect_SelectedIndexChanged;
   radioInputSelect.MouseLeave += Hermes_MouseLeave;
   // 
   // audioRestart
   // 
   audioRestart.Location = new Point(228, 151);
   audioRestart.Name = "audioRestart";
   audioRestart.Size = new Size(152, 34);
   audioRestart.TabIndex = 9;
   audioRestart.Text = "Restart Audio";
   audioRestart.UseVisualStyleBackColor = true;
   audioRestart.Click += audioRestart_Click;
   audioRestart.MouseLeave += Hermes_MouseLeave;
   // 
   // label1
   // 
   label1.AutoSize = true;
   label1.Location = new Point(386, 4);
   label1.Name = "label1";
   label1.Size = new Size(78, 25);
   label1.TabIndex = 1;
   label1.Text = "Radio In";
   // 
   // audioDeviceRefresh
   // 
   audioDeviceRefresh.Location = new Point(13, 151);
   audioDeviceRefresh.Name = "audioDeviceRefresh";
   audioDeviceRefresh.Size = new Size(209, 34);
   audioDeviceRefresh.TabIndex = 8;
   audioDeviceRefresh.Text = "Refresh Audio Devices";
   audioDeviceRefresh.UseVisualStyleBackColor = true;
   audioDeviceRefresh.Click += refreshAudioDevices_Click;
   audioDeviceRefresh.MouseLeave += Hermes_MouseLeave;
   // 
   // radioOutputSelect
   // 
   radioOutputSelect.Location = new Point(13, 40);
   radioOutputSelect.Name = "radioOutputSelect";
   radioOutputSelect.Size = new Size(367, 29);
   radioOutputSelect.TabIndex = 2;
   radioOutputSelect.SelectedIndexChanged += radioOutputSelect_SelectedIndexChanged;
   radioOutputSelect.MouseLeave += Hermes_MouseLeave;
   // 
   // label4
   // 
   label4.AutoSize = true;
   label4.Location = new Point(386, 116);
   label4.Name = "label4";
   label4.Size = new Size(131, 25);
   label4.TabIndex = 7;
   label4.Text = "Dispatcher Out";
   // 
   // label2
   // 
   label2.AutoSize = true;
   label2.Location = new Point(386, 40);
   label2.Name = "label2";
   label2.Size = new Size(93, 25);
   label2.TabIndex = 3;
   label2.Text = "Radio Out";
   // 
   // dispatcherInputSelect
   // 
   dispatcherInputSelect.Location = new Point(13, 81);
   dispatcherInputSelect.Name = "dispatcherInputSelect";
   dispatcherInputSelect.Size = new Size(367, 29);
   dispatcherInputSelect.TabIndex = 4;
   dispatcherInputSelect.SelectedIndexChanged += dispatcherInputSelect_SelectedIndexChanged;
   dispatcherInputSelect.MouseLeave += Hermes_MouseLeave;
   // 
   // label3
   // 
   label3.AutoSize = true;
   label3.Location = new Point(386, 81);
   label3.Name = "label3";
   label3.Size = new Size(116, 25);
   label3.TabIndex = 5;
   label3.Text = "Dispatcher In";
   // 
   // settings
   // 
   settings.Location = new Point(456, 48);
   settings.Name = "settings";
   settings.Size = new Size(106, 34);
   settings.TabIndex = 10;
   settings.Text = "Settings";
   settings.UseVisualStyleBackColor = true;
   settings.Click += settings_Click;
   settings.MouseLeave += Hermes_MouseLeave;
   // 
   // Hermes
   // 
   AutoScaleDimensions = new SizeF(10F, 25F);
   AutoScaleMode = AutoScaleMode.Font;
   AutoSize = true;
   AutoSizeMode = AutoSizeMode.GrowAndShrink;
   BackColor = Color.FromArgb(64, 64, 64);
   ClientSize = new Size(2274, 1019);
   Controls.Add(controlContainer);
   Controls.Add(activityLabel);
   Controls.Add(activityLight);
   Cursor = Cursors.Cross;
   ForeColor = SystemColors.ButtonFace;
   FormBorderStyle = FormBorderStyle.None;
   MinimumSize = new Size(50, 40);
   Name = "Hermes";
   Padding = new Padding(15);
   StartPosition = FormStartPosition.Manual;
   Text = "Hermes";
   TopMost = true;
   Deactivate += Hermes_Deactivate;
   Enter += Hermes_Enter;
   Leave += Hermes_Leave;
   MouseEnter += Hermes_MouseEnter;
   MouseLeave += Hermes_MouseLeave;
   controlContainer.ResumeLayout(false);
   settingsPanel.ResumeLayout(false);
   settingsPanel.PerformLayout();
   ResumeLayout(false);
   PerformLayout();
  }

  public void setActivity(ActivityStatus status)
  {
   switch (status)
   {
    case ActivityStatus.inactive:
     activityLight.Image = Properties.Resources.Inactive;
     activityLabel.Text = "Inactive";
     break;
    case ActivityStatus.tx:
     activityLight.Image = Properties.Resources.TX;
     activityLabel.Text = "Transmitting";
     break;
    case ActivityStatus.rx:
     activityLight.Image = Properties.Resources.RX;
     activityLabel.Text = "Receiving";
     break;
   }
  }

  #endregion

  private Label activityLight;
  private Label activityLabel;
  private Panel controlContainer;
  private ListBox radioInputSelect;
  private Label label2;
  private ListBox radioOutputSelect;
  private Label label1;
  private Label label3;
  private ListBox dispatcherInputSelect;
  private Label label4;
  private ListBox dispatcherOutputSelect;
  private Button audioRestart;
  private Button audioDeviceRefresh;
  private Panel settingsPanel;
  private Button settings;
  private Button talkTransmitButton;
  private Button button4;
  private Button button3;
  private Button button2;
  private Button jobAlertButton;
  private Button restartCOM;
  private Button button5;
  private Label label5;
  private ListBox comPortSelector;
  private Label label6;
  private TextBox apolloURL;
  private Label label8;
  private TextBox apolloPass;
  private Label label7;
  private TextBox apolloUser;
  public Label apolloResponse;
  private Button acceptPagingNo;
  private Button acceptPagingYes;
  private Button apolloLoginButton;
  private ListBox speechSelector;
  private ListBox BTDeviceList;
  private Label label9;
  private Button button6;
  private Button BTRefresh;
 }
}
