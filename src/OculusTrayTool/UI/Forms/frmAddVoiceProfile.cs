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
public class frmAddVoiceProfile : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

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

	internal virtual TextBox TextBox1
	{
		[CompilerGenerated]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBox1 = value;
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

	internal virtual ComboBox ComboBox1
	{
		[CompilerGenerated]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ComboBox1 = value;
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

	public frmAddVoiceProfile()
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
		this._TextBox1 = new System.Windows.Forms.TextBox();
		this._Label2 = new System.Windows.Forms.Label();
		this._ComboBox1 = new System.Windows.Forms.ComboBox();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._Button1 = new System.Windows.Forms.Button();
		this._Button2 = new System.Windows.Forms.Button();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this._Label1.AutoSize = true;
		this._Label1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label1.Location = new System.Drawing.Point(10, 22);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(70, 13);
		this._Label1.TabIndex = 0;
		this._Label1.Text = "Profile Name:";
		this._TextBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._TextBox1.Location = new System.Drawing.Point(131, 19);
		this._TextBox1.Name = "TextBox1";
		this._TextBox1.Size = new System.Drawing.Size(217, 20);
		this._TextBox1.TabIndex = 1;
		this._Label2.AutoSize = true;
		this._Label2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label2.Location = new System.Drawing.Point(10, 55);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(119, 13);
		this._Label2.TabIndex = 2;
		this._Label2.Text = "Load with Game Profile:";
		this._ComboBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._ComboBox1.FormattingEnabled = true;
		this._ComboBox1.Location = new System.Drawing.Point(131, 52);
		this._ComboBox1.Name = "ComboBox1";
		this._ComboBox1.Size = new System.Drawing.Size(217, 21);
		this._ComboBox1.TabIndex = 3;
		this._GroupBox1.Controls.Add(this._ComboBox1);
		this._GroupBox1.Controls.Add(this._Label1);
		this._GroupBox1.Controls.Add(this._Label2);
		this._GroupBox1.Controls.Add(this._TextBox1);
		this._GroupBox1.Location = new System.Drawing.Point(12, 12);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(363, 94);
		this._GroupBox1.TabIndex = 4;
		this._GroupBox1.TabStop = false;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(12, 112);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(75, 23);
		this._Button1.TabIndex = 5;
		this._Button1.Text = "Cancel";
		this._Button1.UseVisualStyleBackColor = true;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button2.Location = new System.Drawing.Point(300, 112);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(75, 23);
		this._Button2.TabIndex = 6;
		this._Button2.Text = "Save";
		this._Button2.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(387, 146);
		base.ControlBox = false;
		base.Controls.Add(this._Button2);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._GroupBox1);
		base.Name = "frmAddVoiceProfile";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Profile";
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		base.ResumeLayout(false);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAddCustomVoice.VoiceProfileName = TextBox1.Text;
		MyProject.Forms.frmAddCustomVoice.VoiceProfileGameProfile = ComboBox1.Text;
		MyProject.Forms.frmAddCustomVoice.ShowDialog();
		Close();
	}
}
