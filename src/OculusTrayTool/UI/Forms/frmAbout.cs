using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using OculusTrayTool.My;
using OculusTrayTool.My.Resources;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmAbout : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LinkLabel1")]
	private LinkLabel _LinkLabel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LinkLabel2")]
	private LinkLabel _LinkLabel2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	private Resizer rs;

	internal virtual LinkLabel LinkLabel1
	{
		[CompilerGenerated]
		get
		{
			return _LinkLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel1_LinkClicked;
			LinkLabel linkLabel = _LinkLabel1;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked -= value2;
			}
			_LinkLabel1 = value;
			linkLabel = _LinkLabel1;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked += value2;
			}
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = PictureBox1_Click;
			PictureBox pictureBox = _PictureBox1;
			if (pictureBox != null)
			{
				pictureBox.Click -= value2;
			}
			_PictureBox1 = value;
			pictureBox = _PictureBox1;
			if (pictureBox != null)
			{
				pictureBox.Click += value2;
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

	internal virtual Label Label5
	{
		[CompilerGenerated]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label5 = value;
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

	internal virtual Label Label6
	{
		[CompilerGenerated]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual LinkLabel LinkLabel2
	{
		[CompilerGenerated]
		get
		{
			return _LinkLabel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel2_LinkClicked;
			LinkLabel linkLabel = _LinkLabel2;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked -= value2;
			}
			_LinkLabel2 = value;
			linkLabel = _LinkLabel2;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked += value2;
			}
		}
	}

	internal virtual Label Label7
	{
		[CompilerGenerated]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label7 = value;
		}
	}

	public frmAbout()
	{
		Load += readme_Load;
		rs = new Resizer();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmAbout));
		this._LinkLabel1 = new System.Windows.Forms.LinkLabel();
		this._PictureBox1 = new System.Windows.Forms.PictureBox();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._LinkLabel2 = new System.Windows.Forms.LinkLabel();
		this._Label7 = new System.Windows.Forms.Label();
		this._Label6 = new System.Windows.Forms.Label();
		this._Label5 = new System.Windows.Forms.Label();
		this._Label4 = new System.Windows.Forms.Label();
		this._Label3 = new System.Windows.Forms.Label();
		this._Label2 = new System.Windows.Forms.Label();
		this._Label1 = new System.Windows.Forms.Label();
		((System.ComponentModel.ISupportInitialize)this._PictureBox1).BeginInit();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this._LinkLabel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._LinkLabel1.AutoSize = true;
		this._LinkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LinkLabel1.Location = new System.Drawing.Point(209, 128);
		this._LinkLabel1.Name = "LinkLabel1";
		this._LinkLabel1.Size = new System.Drawing.Size(102, 15);
		this._LinkLabel1.TabIndex = 0;
		this._LinkLabel1.TabStop = true;
		this._LinkLabel1.Text = "Open User Guide";
		this._PictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
		this._PictureBox1.Image = OculusTrayTool.My.Resources.Resources.paypal;
		this._PictureBox1.Location = new System.Drawing.Point(13, 123);
		this._PictureBox1.Name = "PictureBox1";
		this._PictureBox1.Size = new System.Drawing.Size(88, 27);
		this._PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this._PictureBox1.TabIndex = 2;
		this._PictureBox1.TabStop = false;
		this._GroupBox1.Controls.Add(this._LinkLabel2);
		this._GroupBox1.Controls.Add(this._Label7);
		this._GroupBox1.Controls.Add(this._Label6);
		this._GroupBox1.Controls.Add(this._Label5);
		this._GroupBox1.Controls.Add(this._Label4);
		this._GroupBox1.Controls.Add(this._Label3);
		this._GroupBox1.Controls.Add(this._Label2);
		this._GroupBox1.Controls.Add(this._Label1);
		this._GroupBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._GroupBox1.Location = new System.Drawing.Point(13, 4);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(305, 113);
		this._GroupBox1.TabIndex = 3;
		this._GroupBox1.TabStop = false;
		this._LinkLabel2.AutoSize = true;
		this._LinkLabel2.Location = new System.Drawing.Point(108, 87);
		this._LinkLabel2.Name = "LinkLabel2";
		this._LinkLabel2.Size = new System.Drawing.Size(114, 13);
		this._LinkLabel2.TabIndex = 7;
		this._LinkLabel2.TabStop = true;
		this._LinkLabel2.Text = "https://apollyonvr.com";
		this._Label7.Location = new System.Drawing.Point(7, 87);
		this._Label7.Name = "Label7";
		this._Label7.Size = new System.Drawing.Size(55, 13);
		this._Label7.TabIndex = 6;
		this._Label7.Text = "Website: ";
		this._Label6.ForeColor = System.Drawing.Color.Crimson;
		this._Label6.Location = new System.Drawing.Point(103, 65);
		this._Label6.Name = "Label6";
		this._Label6.Size = new System.Drawing.Size(143, 15);
		this._Label6.TabIndex = 5;
		this._Label6.Text = " ApollyonVR@gmail.com";
		this._Label5.ForeColor = System.Drawing.Color.Crimson;
		this._Label5.Location = new System.Drawing.Point(103, 42);
		this._Label5.Name = "Label5";
		this._Label5.Size = new System.Drawing.Size(100, 15);
		this._Label5.TabIndex = 4;
		this._Label5.Text = " ApollyonVR";
		this._Label4.ForeColor = System.Drawing.Color.Crimson;
		this._Label4.Location = new System.Drawing.Point(105, 20);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(100, 15);
		this._Label4.TabIndex = 3;
		this._Label4.Text = "Label4";
		this._Label3.Location = new System.Drawing.Point(7, 65);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(39, 13);
		this._Label3.TabIndex = 2;
		this._Label3.Text = "Email: ";
		this._Label2.Location = new System.Drawing.Point(7, 42);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(69, 13);
		this._Label2.TabIndex = 1;
		this._Label2.Text = "Created by: ";
		this._Label1.Location = new System.Drawing.Point(7, 20);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(100, 13);
		this._Label1.TabIndex = 0;
		this._Label1.Text = "Oculus Tray Tool";
		base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(330, 158);
		base.Controls.Add(this._GroupBox1);
		base.Controls.Add(this._LinkLabel1);
		base.Controls.Add(this._PictureBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmAbout";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "About";
		((System.ComponentModel.ISupportInitialize)this._PictureBox1).EndInit();
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	[DllImport("user32.dll")]
	private static extern bool HideCaret(IntPtr hWnd);

	private void RichTextBox1_KeyPress(object sender, KeyPressEventArgs e)
	{
		e.Handled = true;
	}

	private void readme_Load(object sender, EventArgs e)
	{
		PictureBox1.Focus();
	}

	private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		if (File.Exists(Application.StartupPath + "\\User Guide.pdf"))
		{
			Process.Start(Application.StartupPath + "\\User Guide.pdf");
		}
	}

	private void PictureBox1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmDonate.ShowDialog();
		Close();
	}

	private void LinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start("https://apollyonvr.com");
	}
}
