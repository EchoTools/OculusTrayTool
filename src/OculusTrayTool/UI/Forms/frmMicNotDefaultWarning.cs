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
public class frmMicNotDefaultWarning : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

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

	internal virtual CheckBox CheckBox1
	{
		[CompilerGenerated]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CheckBox1_CheckedChanged;
			CheckBox checkBox = _CheckBox1;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_CheckBox1 = value;
			checkBox = _CheckBox1;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	public frmMicNotDefaultWarning()
	{
		Load += frmMicNotDefaultWarning_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmMicNotDefaultWarning));
		this._Label1 = new System.Windows.Forms.Label();
		this._Button1 = new System.Windows.Forms.Button();
		this._CheckBox1 = new System.Windows.Forms.CheckBox();
		base.SuspendLayout();
		this._Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.Location = new System.Drawing.Point(12, 9);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(380, 71);
		this._Label1.TabIndex = 0;
		this._Label1.Text = resources.GetString("Label1.Text");
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.Location = new System.Drawing.Point(334, 83);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(58, 23);
		this._Button1.TabIndex = 1;
		this._Button1.Text = "Close";
		this._Button1.UseVisualStyleBackColor = true;
		this._CheckBox1.AutoSize = true;
		this._CheckBox1.Location = new System.Drawing.Point(15, 87);
		this._CheckBox1.Name = "CheckBox1";
		this._CheckBox1.Size = new System.Drawing.Size(127, 17);
		this._CheckBox1.TabIndex = 2;
		this._CheckBox1.Text = "Don't show this again";
		this._CheckBox1.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(404, 118);
		base.ControlBox = false;
		base.Controls.Add(this._CheckBox1);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._Label1);
		this.ForeColor = System.Drawing.Color.DodgerBlue;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Name = "frmMicNotDefaultWarning";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Oculus Tray Tool";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		if (CheckBox1.Checked)
		{
			MySettingsProperty.Settings.ShowMicNotDefaultWarning = false;
		}
		else
		{
			MySettingsProperty.Settings.ShowMicNotDefaultWarning = true;
		}
		MySettingsProperty.Settings.Save();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmMicNotDefaultWarning_Load(object sender, EventArgs e)
	{
		BringToFront();
	}
}
