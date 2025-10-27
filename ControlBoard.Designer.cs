using static Hermes2.HermesEnums;

namespace Hermes2
{
 partial class Hermes
 {
  /// <summary>
  ///  Required designer variable.
  /// </summary>
  private System.ComponentModel.IContainer components = null;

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
   controlContainer.Location = new Point(154, 40);
   controlContainer.Name = "controlContainer";
   controlContainer.Padding = new Padding(15);
   controlContainer.Size = new Size(687, 333);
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
   talkTransmitButton.MouseDown += talkTransmitButton_MouseDown;
   talkTransmitButton.MouseUp += talkTransmitButton_MouseUp;
   // 
   // settingsPanel
   // 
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
   settingsPanel.Size = new Size(557, 210);
   settingsPanel.TabIndex = 11;
   settingsPanel.Visible = false;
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
   settings.Location = new Point(0, 105);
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
   ClientSize = new Size(2274, 450);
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
 }
}
