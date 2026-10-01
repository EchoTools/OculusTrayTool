using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmAddCustomVoice : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBoxSpokenCommand")]
	private TextBox _TextBoxSpokenCommand;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBoxButtonCombo")]
	private TextBox _TextBoxButtonCombo;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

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
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBoxSeconds")]
	private TextBox _TextBoxSeconds;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	public int id;

	public string VoiceProfileName;

	public string VoiceProfileGameProfile;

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

	internal virtual TextBox TextBoxSpokenCommand
	{
		[CompilerGenerated]
		get
		{
			return _TextBoxSpokenCommand;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBoxSpokenCommand = value;
		}
	}

	internal virtual Label Label4
	{
		[CompilerGenerated]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual TextBox TextBoxButtonCombo
	{
		[CompilerGenerated]
		get
		{
			return _TextBoxButtonCombo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBoxButtonCombo = value;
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

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[CompilerGenerated]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_OpenFileDialog1 = value;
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

	internal virtual TextBox TextBoxSeconds
	{
		[CompilerGenerated]
		get
		{
			return _TextBoxSeconds;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			KeyPressEventHandler value2 = TextBoxSeconds_KeyPress;
			TextBox textBox = _TextBoxSeconds;
			if (textBox != null)
			{
				textBox.KeyPress -= value2;
			}
			_TextBoxSeconds = value;
			textBox = _TextBoxSeconds;
			if (textBox != null)
			{
				textBox.KeyPress += value2;
			}
		}
	}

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

	public frmAddCustomVoice()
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmAddCustomVoice));
		this._Label2 = new System.Windows.Forms.Label();
		this._TextBoxSpokenCommand = new System.Windows.Forms.TextBox();
		this._Label4 = new System.Windows.Forms.Label();
		this._TextBoxButtonCombo = new System.Windows.Forms.TextBox();
		this._Button2 = new System.Windows.Forms.Button();
		this._OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._Label3 = new System.Windows.Forms.Label();
		this._TextBoxSeconds = new System.Windows.Forms.TextBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._RadioButton2 = new System.Windows.Forms.RadioButton();
		this._RadioButton1 = new System.Windows.Forms.RadioButton();
		this._Button1 = new System.Windows.Forms.Button();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this._Label2.AutoSize = true;
		this._Label2.Location = new System.Drawing.Point(14, 91);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(63, 13);
		this._Label2.TabIndex = 0;
		this._Label2.Text = "When i say:";
		this._TextBoxSpokenCommand.Location = new System.Drawing.Point(128, 88);
		this._TextBoxSpokenCommand.Name = "TextBoxSpokenCommand";
		this._TextBoxSpokenCommand.Size = new System.Drawing.Size(226, 20);
		this._TextBoxSpokenCommand.TabIndex = 1;
		this._Label4.AutoSize = true;
		this._Label4.Location = new System.Drawing.Point(14, 126);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(108, 13);
		this._Label4.TabIndex = 14;
		this._Label4.Text = "Press Button/Combo:";
		this._TextBoxButtonCombo.Enabled = false;
		this._TextBoxButtonCombo.Location = new System.Drawing.Point(128, 123);
		this._TextBoxButtonCombo.Name = "TextBoxButtonCombo";
		this._TextBoxButtonCombo.Size = new System.Drawing.Size(226, 20);
		this._TextBoxButtonCombo.TabIndex = 15;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.Location = new System.Drawing.Point(330, 260);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(56, 23);
		this._Button2.TabIndex = 16;
		this._Button2.Text = "Save";
		this._Button2.UseVisualStyleBackColor = true;
		this._OpenFileDialog1.Filter = "Scripts|*.cmd;*.bat|Executables|*.exe";
		this._GroupBox1.Controls.Add(this._Label3);
		this._GroupBox1.Controls.Add(this._TextBoxSeconds);
		this._GroupBox1.Controls.Add(this._Label1);
		this._GroupBox1.Controls.Add(this._RadioButton2);
		this._GroupBox1.Controls.Add(this._RadioButton1);
		this._GroupBox1.Controls.Add(this._Label2);
		this._GroupBox1.Controls.Add(this._TextBoxButtonCombo);
		this._GroupBox1.Controls.Add(this._TextBoxSpokenCommand);
		this._GroupBox1.Controls.Add(this._Label4);
		this._GroupBox1.Location = new System.Drawing.Point(12, 12);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(373, 242);
		this._GroupBox1.TabIndex = 18;
		this._GroupBox1.TabStop = false;
		this._Label3.AutoSize = true;
		this._Label3.Location = new System.Drawing.Point(281, 176);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(47, 13);
		this._Label3.TabIndex = 24;
		this._Label3.Text = "seconds";
		this._TextBoxSeconds.Location = new System.Drawing.Point(198, 174);
		this._TextBoxSeconds.Name = "TextBoxSeconds";
		this._TextBoxSeconds.Size = new System.Drawing.Size(76, 20);
		this._TextBoxSeconds.TabIndex = 23;
		this._TextBoxSeconds.Text = "00,300";
		this._Label1.AutoSize = true;
		this._Label1.Location = new System.Drawing.Point(145, 177);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(47, 13);
		this._Label1.TabIndex = 22;
		this._Label1.Text = "Hold for ";
		this._RadioButton2.AutoSize = true;
		this._RadioButton2.Location = new System.Drawing.Point(128, 200);
		this._RadioButton2.Name = "RadioButton2";
		this._RadioButton2.Size = new System.Drawing.Size(83, 17);
		this._RadioButton2.TabIndex = 21;
		this._RadioButton2.TabStop = true;
		this._RadioButton2.Text = "Press Key(s)";
		this._RadioButton2.UseVisualStyleBackColor = true;
		this._RadioButton1.AutoSize = true;
		this._RadioButton1.Location = new System.Drawing.Point(128, 154);
		this._RadioButton1.Name = "RadioButton1";
		this._RadioButton1.Size = new System.Drawing.Size(146, 17);
		this._RadioButton1.TabIndex = 20;
		this._RadioButton1.TabStop = true;
		this._RadioButton1.Text = "Press and Release Key(s)";
		this._RadioButton1.UseVisualStyleBackColor = true;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.Location = new System.Drawing.Point(12, 260);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(56, 23);
		this._Button1.TabIndex = 19;
		this._Button1.Text = "Cancel";
		this._Button1.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(398, 295);
		base.ControlBox = false;
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._Button2);
		base.Controls.Add(this._GroupBox1);
		this.ForeColor = System.Drawing.Color.DodgerBlue;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.Name = "frmAddCustomVoice";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Command";
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		base.ResumeLayout(false);
	}

	private void Button2_Click(object sender, EventArgs e)
	{
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void TextBoxSeconds_KeyPress(object sender, KeyPressEventArgs e)
	{
		int num = 0;
		if (((Strings.Asc(e.KeyChar) != 8) & (Strings.Asc(e.KeyChar) != 127) & (Strings.Asc(e.KeyChar) != 44)) && ((Strings.Asc(e.KeyChar) < 48) | (Strings.Asc(e.KeyChar) > 57)))
		{
			e.Handled = true;
		}
	}
}
