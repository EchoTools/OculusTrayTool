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
public class frmStartupType : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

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

	internal virtual RadioButton RadioButton1
	{
		[CompilerGenerated]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_RadioButton1 = value;
		}
	}

	internal virtual RadioButton RadioButton2
	{
		[CompilerGenerated]
		get
		{
			return _RadioButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_RadioButton2 = value;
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

	public frmStartupType()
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
		this._RadioButton1 = new System.Windows.Forms.RadioButton();
		this._RadioButton2 = new System.Windows.Forms.RadioButton();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._Button1 = new System.Windows.Forms.Button();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this._Label1.AutoSize = true;
		this._Label1.Location = new System.Drawing.Point(6, 17);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(395, 15);
		this._Label1.TabIndex = 0;
		this._Label1.Text = "Select the method for launching Oculus Tray Tool when Windows starts.";
		this._RadioButton1.AutoSize = true;
		this._RadioButton1.Location = new System.Drawing.Point(46, 58);
		this._RadioButton1.Name = "RadioButton1";
		this._RadioButton1.Size = new System.Drawing.Size(283, 19);
		this._RadioButton1.TabIndex = 0;
		this._RadioButton1.TabStop = true;
		this._RadioButton1.Text = "Regular startup (UAC should prompt if enabled)";
		this._RadioButton1.UseVisualStyleBackColor = true;
		this._RadioButton2.AutoSize = true;
		this._RadioButton2.Location = new System.Drawing.Point(46, 83);
		this._RadioButton2.Name = "RadioButton2";
		this._RadioButton2.Size = new System.Drawing.Size(339, 19);
		this._RadioButton2.TabIndex = 1;
		this._RadioButton2.TabStop = true;
		this._RadioButton2.Text = "Scheduled Task (UAC should not prompt, even if enabled)";
		this._RadioButton2.UseVisualStyleBackColor = true;
		this._GroupBox1.Controls.Add(this._Label1);
		this._GroupBox1.Controls.Add(this._RadioButton2);
		this._GroupBox1.Controls.Add(this._RadioButton1);
		this._GroupBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._GroupBox1.Location = new System.Drawing.Point(12, 12);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(414, 123);
		this._GroupBox1.TabIndex = 2;
		this._GroupBox1.TabStop = false;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(351, 141);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(75, 23);
		this._Button1.TabIndex = 3;
		this._Button1.Text = "OK";
		this._Button1.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(440, 172);
		base.ControlBox = false;
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._GroupBox1);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.Name = "StartupType";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Select Startup Method";
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		base.ResumeLayout(false);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (RadioButton1.Checked && MyProject.Computer.Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true).GetValue(Application.ProductName) == null)
		{
			try
			{
				MyProject.Computer.Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", writable: true).SetValue(Application.ProductName, Application.StartupPath + "\\OculusTrayTool.exe");
				MySettingsProperty.Settings.StartWithWindows = true;
				MySettingsProperty.Settings.Save();
				Log.WriteToLog("Enabled 'Start with Windows', startup type' Regular'");
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Log.WriteToLog("Could not enable 'Start with Windows', startup type' Regular': " + ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
		if (RadioButton2.Checked)
		{
			CreateTask.CreateScheduledTask(everyone: true);
		}
		Close();
	}
}
