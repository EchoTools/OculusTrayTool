using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using OculusTrayTool.My;
using OculusTrayTool.My.Resources;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmHomeTrayToast : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Timer2")]
	private Timer _Timer2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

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
			EventHandler value2 = Label2_Click;
			Label label = _Label2;
			if (label != null)
			{
				label.Click -= value2;
			}
			_Label2 = value;
			label = _Label2;
			if (label != null)
			{
				label.Click += value2;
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
			EventHandler value2 = Label1_Click;
			Label label = _Label1;
			if (label != null)
			{
				label.Click -= value2;
			}
			_Label1 = value;
			label = _Label1;
			if (label != null)
			{
				label.Click += value2;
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

	internal virtual Timer Timer1
	{
		[CompilerGenerated]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Timer1_Tick;
			Timer timer = _Timer1;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_Timer1 = value;
			timer = _Timer1;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual Timer Timer2
	{
		[CompilerGenerated]
		get
		{
			return _Timer2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Timer2_Tick;
			Timer timer = _Timer2;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_Timer2 = value;
			timer = _Timer2;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[CompilerGenerated]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolTip1 = value;
		}
	}

	public frmHomeTrayToast()
	{
		Load += HomeTrayToast_Load;
		Click += HomeTrayToast_Click;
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
		this.components = new System.ComponentModel.Container();
		this._Label2 = new System.Windows.Forms.Label();
		this._Label1 = new System.Windows.Forms.Label();
		this._PictureBox1 = new System.Windows.Forms.PictureBox();
		this._Timer1 = new System.Windows.Forms.Timer(this.components);
		this._Timer2 = new System.Windows.Forms.Timer(this.components);
		this._ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		((System.ComponentModel.ISupportInitialize)this._PictureBox1).BeginInit();
		base.SuspendLayout();
		this._Label2.AutoSize = true;
		this._Label2.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label2.ForeColor = System.Drawing.Color.DarkGray;
		this._Label2.Location = new System.Drawing.Point(53, 30);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(173, 17);
		this._Label2.TabIndex = 8;
		this._Label2.Text = "Home is minimized to tray";
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.White;
		this._Label1.Location = new System.Drawing.Point(53, 13);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(111, 17);
		this._Label1.TabIndex = 7;
		this._Label1.Text = "Oculus Tray Tool";
		this._PictureBox1.Image = OculusTrayTool.My.Resources.Resources.App_Blue_32;
		this._PictureBox1.Location = new System.Drawing.Point(15, 18);
		this._PictureBox1.Name = "PictureBox1";
		this._PictureBox1.Size = new System.Drawing.Size(32, 29);
		this._PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this._PictureBox1.TabIndex = 6;
		this._PictureBox1.TabStop = false;
		this._Timer1.Interval = 50;
		this._Timer2.Interval = 2500;
		this._ToolTip1.AutomaticDelay = 50;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = System.Drawing.Color.Black;
		base.ClientSize = new System.Drawing.Size(259, 63);
		base.ControlBox = false;
		base.Controls.Add(this._Label2);
		base.Controls.Add(this._Label1);
		base.Controls.Add(this._PictureBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "frmHomeTrayToast";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		this.Text = "HomeTrayToast";
		((System.ComponentModel.ISupportInitialize)this._PictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		Opacity -= 0.06;
		if (Opacity == 0.0)
		{
			Close();
			Dispose();
		}
	}

	private void Timer2_Tick(object sender, EventArgs e)
	{
		Timer2.Stop();
		Timer1.Start();
	}

	private void PictureBox1_Click(object sender, EventArgs e)
	{
		CloseMe();
	}

	private void Label1_Click(object sender, EventArgs e)
	{
		CloseMe();
	}

	private void Label2_Click(object sender, EventArgs e)
	{
		CloseMe();
	}

	private void HomeTrayToast_Load(object sender, EventArgs e)
	{
		Location = checked(new Point(Screen.PrimaryScreen.WorkingArea.Width - Width, Screen.PrimaryScreen.WorkingArea.Height - Height));
		Timer2.Start();
		Application.DoEvents();
	}

	private void HomeTrayToast_Click(object sender, EventArgs e)
	{
		CloseMe();
	}

	private void CloseMe()
	{
		MySettingsProperty.Settings.ShowHomeToast = false;
		MySettingsProperty.Settings.Save();
		Log.WriteToLog("The notification toast that Oculus Home is minimized to the System Tray has been disabled.");
		Log.WriteToLog("To re-enable, set the property 'ShowHomeToast' to 'True' in the user.config file.");
		FrmMain.fmain.AddToListboxAndScroll("The notification toast that Oculus Home is minimized to the System Tray has been disabled.");
		FrmMain.fmain.AddToListboxAndScroll("To re-enable, set the property 'ShowHomeToast' to 'True' in the user.config file.");
		Close();
		Dispose();
	}
}
