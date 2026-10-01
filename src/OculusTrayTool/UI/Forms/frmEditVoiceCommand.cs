using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using OculusTrayTool.My;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmEditVoiceCommand : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBoxPhrase")]
	private TextBox _TextBoxPhrase;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LabelAction")]
	private Label _LabelAction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboEnabled")]
	private ComboBox _ComboEnabled;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual TextBox TextBoxPhrase
	{
		[CompilerGenerated]
		get
		{
			return _TextBoxPhrase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBoxPhrase = value;
		}
	}

	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual Label LabelAction
	{
		[CompilerGenerated]
		get
		{
			return _LabelAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LabelAction = value;
		}
	}

	internal virtual ComboBox ComboEnabled
	{
		[CompilerGenerated]
		get
		{
			return _ComboEnabled;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ComboEnabled = value;
		}
	}

	internal virtual Label Label3
	{
		[CompilerGenerated]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button1_Click;
			Button button = _Button1;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Button1 = value;
			button = _Button1;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button Button2
	{
		[CompilerGenerated]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button2_Click;
			Button button = _Button2;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Button2 = value;
			button = _Button2;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public frmEditVoiceCommand()
	{
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this._Label1 = new System.Windows.Forms.Label();
		this._TextBoxPhrase = new System.Windows.Forms.TextBox();
		this._Label2 = new System.Windows.Forms.Label();
		this._LabelAction = new System.Windows.Forms.Label();
		this._ComboEnabled = new System.Windows.Forms.ComboBox();
		this._Label3 = new System.Windows.Forms.Label();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._Button1 = new System.Windows.Forms.Button();
		this._Button2 = new System.Windows.Forms.Button();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this._Label1.AutoSize = true;
		this._Label1.Location = new System.Drawing.Point(15, 30);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(40, 13);
		this._Label1.TabIndex = 0;
		this._Label1.Text = "Action:";
		this._TextBoxPhrase.Location = new System.Drawing.Point(64, 53);
		this._TextBoxPhrase.Name = "TextBoxPhrase";
		this._TextBoxPhrase.Size = new System.Drawing.Size(249, 20);
		this._TextBoxPhrase.TabIndex = 3;
		this._Label2.AutoSize = true;
		this._Label2.Location = new System.Drawing.Point(15, 56);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(43, 13);
		this._Label2.TabIndex = 2;
		this._Label2.Text = "Phrase:";
		this._LabelAction.AutoSize = true;
		this._LabelAction.ForeColor = System.Drawing.Color.Black;
		this._LabelAction.Location = new System.Drawing.Point(61, 30);
		this._LabelAction.Name = "LabelAction";
		this._LabelAction.Size = new System.Drawing.Size(37, 13);
		this._LabelAction.TabIndex = 4;
		this._LabelAction.Text = "Action";
		this._ComboEnabled.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboEnabled.FormattingEnabled = true;
		this._ComboEnabled.Items.AddRange(new object[2] { "True", "False" });
		this._ComboEnabled.Location = new System.Drawing.Point(64, 79);
		this._ComboEnabled.Name = "ComboEnabled";
		this._ComboEnabled.Size = new System.Drawing.Size(121, 21);
		this._ComboEnabled.TabIndex = 5;
		this._Label3.AutoSize = true;
		this._Label3.Location = new System.Drawing.Point(15, 82);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(49, 13);
		this._Label3.TabIndex = 6;
		this._Label3.Text = "Enabled:";
		this._GroupBox1.Controls.Add(this._TextBoxPhrase);
		this._GroupBox1.Controls.Add(this._Label3);
		this._GroupBox1.Controls.Add(this._Label1);
		this._GroupBox1.Controls.Add(this._ComboEnabled);
		this._GroupBox1.Controls.Add(this._Label2);
		this._GroupBox1.Controls.Add(this._LabelAction);
		this._GroupBox1.Location = new System.Drawing.Point(12, 12);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(334, 132);
		this._GroupBox1.TabIndex = 7;
		this._GroupBox1.TabStop = false;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.Location = new System.Drawing.Point(271, 150);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(75, 23);
		this._Button1.TabIndex = 8;
		this._Button1.Text = "Save";
		this._Button1.UseVisualStyleBackColor = true;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.Location = new System.Drawing.Point(12, 150);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(75, 23);
		this._Button2.TabIndex = 9;
		this._Button2.Text = "Cancel";
		this._Button2.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(356, 179);
		base.ControlBox = false;
		base.Controls.Add(this._Button2);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._GroupBox1);
		this.ForeColor = System.Drawing.Color.DodgerBlue;
		base.Name = "frmEditVoiceCommand";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Edit Voice Command";
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		base.ResumeLayout(false);
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (TextBoxPhrase.Text.EndsWith(";"))
		{
			TextBoxPhrase.Text = TextBoxPhrase.Text.TrimEnd(';');
		}
		TextBoxPhrase.Text = TextBoxPhrase.Text.Replace(";;", ";");
		if (Operators.CompareString(LabelAction.Text, "Enable Voice Control", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.StartVoice = TextBoxPhrase.Text;
		}
		if (Operators.CompareString(LabelAction.Text, "Disable Voice Control", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.StopVoice = TextBoxPhrase.Text;
		}
		if (Operators.CompareString(LabelAction.Text, "Set Pixel Density", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.SetPD = TextBoxPhrase.Text;
			MySettingsProperty.Settings.SetPDEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Disable ASW", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.DisableASW = TextBoxPhrase.Text;
			MySettingsProperty.Settings.DisableASWEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Enable ASW", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.EnableASW = TextBoxPhrase.Text;
			MySettingsProperty.Settings.EnableASWEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "45 fps, ASW On", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.LockASWOn = TextBoxPhrase.Text;
			MySettingsProperty.Settings.LockASWOnEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Show ASW Status", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.ShowASW = TextBoxPhrase.Text;
			MySettingsProperty.Settings.ShowASWEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Show Pixel Density", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.ShowPD = TextBoxPhrase.Text;
			MySettingsProperty.Settings.ShowPDEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Show Performance", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.ShowPerf = TextBoxPhrase.Text;
			MySettingsProperty.Settings.ShowPerfEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Show Latency Timing", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.ShowLatency = TextBoxPhrase.Text;
			MySettingsProperty.Settings.ShowLatencyEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Show Application Render Timing", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.ShowApplicationRender = TextBoxPhrase.Text;
			MySettingsProperty.Settings.ShowApplicationRenderEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Show Compositor Render Timing", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.ShowCompositorRender = TextBoxPhrase.Text;
			MySettingsProperty.Settings.ShowCompositorRenderEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Show Version Info", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.ShowVersion = TextBoxPhrase.Text;
			MySettingsProperty.Settings.ShowVersionEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Close Overlay", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.Close = TextBoxPhrase.Text;
			MySettingsProperty.Settings.CloseEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		if (Operators.CompareString(LabelAction.Text, "Launch SteamVR", TextCompare: false) == 0)
		{
			MySettingsProperty.Settings.LaunchSteam = TextBoxPhrase.Text;
			MySettingsProperty.Settings.LaunchSteamEnabled = Conversions.ToBoolean(ComboEnabled.Text);
		}
		MySettingsProperty.Settings.Save();
		MyProject.Forms.FrmMain.LoadVoiceSettings();
		MyProject.Forms.frmVoiceSettings.VoicechangeMade = true;
		Close();
	}
}
