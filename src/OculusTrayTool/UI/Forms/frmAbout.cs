using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace OculusTrayTool;

public class frmAbout : Form
{
	private IContainer components;

	[AccessedThroughProperty("LinkLabel1")]
	private LinkLabel _LinkLabel1;

	[AccessedThroughProperty("LinkLabelSourceCode")]
	private LinkLabel _LinkLabelSourceCode;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	private Resizer rs;

	internal virtual LinkLabel LinkLabel1
	{
		get
		{
			return _LinkLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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

	internal virtual LinkLabel LinkLabelSourceCode
	{
		get
		{
			return _LinkLabelSourceCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabelSourceCode_LinkClicked;
			LinkLabel linkLabel = _LinkLabelSourceCode;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked -= value2;
			}
			_LinkLabelSourceCode = value;
			linkLabel = _LinkLabelSourceCode;
			if (linkLabel != null)
			{
				linkLabel.LinkClicked += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox1
	{
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual Label Label1
	{
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual Label Label4
	{
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual Label Label2
	{
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		set
		{
			_Label2 = value;
		}
	}

	public frmAbout()
	{
		Load += readme_Load;
		rs = new Resizer();
		InitializeComponent();
	}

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

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmAbout));
		this.LinkLabel1 = new System.Windows.Forms.LinkLabel();
		this.LinkLabelSourceCode = new System.Windows.Forms.LinkLabel();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this._LinkLabel1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._LinkLabel1.AutoSize = true;
		this._LinkLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LinkLabel1.Location = new System.Drawing.Point(209, 83);
		this._LinkLabel1.Name = "LinkLabel1";
		this._LinkLabel1.Size = new System.Drawing.Size(102, 15);
		this._LinkLabel1.TabIndex = 0;
		this._LinkLabel1.TabStop = true;
		this._LinkLabel1.Text = "Open User Guide";
		this._LinkLabelSourceCode.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._LinkLabelSourceCode.AutoSize = true;
		this._LinkLabelSourceCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LinkLabelSourceCode.Location = new System.Drawing.Point(16, 83);
		this._LinkLabelSourceCode.Name = "LinkLabelSourceCode";
		this._LinkLabelSourceCode.Size = new System.Drawing.Size(134, 15);
		this._LinkLabelSourceCode.TabIndex = 4;
		this._LinkLabelSourceCode.TabStop = true;
		this._LinkLabelSourceCode.Text = "Source code on GitHub";
		this._GroupBox1.Controls.Add(this._Label4);
		this._GroupBox1.Controls.Add(this._Label2);
		this._GroupBox1.Controls.Add(this._Label1);
		this._GroupBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._GroupBox1.Location = new System.Drawing.Point(13, 4);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(305, 68);
		this._GroupBox1.TabIndex = 3;
		this._GroupBox1.TabStop = false;
		this._Label4.ForeColor = System.Drawing.Color.Crimson;
		this._Label4.Location = new System.Drawing.Point(105, 20);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(100, 15);
		this._Label4.TabIndex = 3;
		this._Label4.Text = "Label4";
		this._Label2.ForeColor = System.Drawing.Color.Crimson;
		this._Label2.Location = new System.Drawing.Point(7, 42);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(292, 15);
		this._Label2.TabIndex = 1;
		this._Label2.Text = "Made by ApollyonVR, now maintained by Germ";
		this._Label1.Location = new System.Drawing.Point(7, 20);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(100, 13);
		this._Label1.TabIndex = 0;
		this._Label1.Text = "Oculus Tray Tool";
		base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(330, 113);
		base.Controls.Add(this._GroupBox1);
		base.Controls.Add(this._LinkLabel1);
		base.Controls.Add(this._LinkLabelSourceCode);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmAbout";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "About";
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
		LinkLabel1.Focus();
	}

	private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		if (File.Exists(Application.StartupPath + "\\User Guide.pdf"))
		{
			Process.Start(Application.StartupPath + "\\User Guide.pdf");
		}
	}

	private void LinkLabelSourceCode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start("https://github.com/" + CheckUpdate.Repository);
	}
}
