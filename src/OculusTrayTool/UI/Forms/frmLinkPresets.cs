using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using OculusTrayTool.My;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmLinkPresets : Form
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
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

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

	public frmLinkPresets()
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
		this._Button1 = new System.Windows.Forms.Button();
		this._Button2 = new System.Windows.Forms.Button();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		base.SuspendLayout();
		this._Label1.AutoSize = true;
		this._Label1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label1.Location = new System.Drawing.Point(12, 28);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(47, 15);
		this._Label1.TabIndex = 0;
		this._Label1.Text = "Name: ";
		this._TextBox1.Location = new System.Drawing.Point(65, 25);
		this._TextBox1.Name = "TextBox1";
		this._TextBox1.Size = new System.Drawing.Size(228, 21);
		this._TextBox1.TabIndex = 1;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(12, 83);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(75, 23);
		this._Button1.TabIndex = 2;
		this._Button1.Text = "Cancel";
		this._Button1.UseVisualStyleBackColor = true;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button2.Location = new System.Drawing.Point(218, 83);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(75, 23);
		this._Button2.TabIndex = 3;
		this._Button2.Text = "OK";
		this._Button2.UseVisualStyleBackColor = true;
		this._GroupBox1.Location = new System.Drawing.Point(5, 67);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(299, 10);
		this._GroupBox1.TabIndex = 4;
		this._GroupBox1.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(310, 118);
		base.ControlBox = false;
		base.Controls.Add(this._GroupBox1);
		base.Controls.Add(this._Button2);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._TextBox1);
		base.Controls.Add(this._Label1);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		base.Name = "frmLinkPresets";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Add Preset";
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		int num = FrmMain.fmain.ComboBox4.FindString(TextBox1.Text);
		if (num >= 0)
		{
			Interaction.MsgBox("A Preset with this name already exists", MsgBoxStyle.Critical, "Preset exists");
			TextBox1.Text = "";
		}
		else
		{
			FrmMain.fmain.ComboBox4.Items.Add(TextBox1.Text);
			FrmMain.fmain.ComboBox4.SelectedIndex = checked(FrmMain.fmain.ComboBox4.Items.Count - 1);
			MyProject.Forms.FrmMain.isCopy = false;
		}
		Close();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.FrmMain.isCopy = false;
		Close();
	}
}
