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
public class frmUpdateToast : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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
	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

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

	internal virtual PictureBox PictureBox2
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox2 = value;
		}
	}

	public frmUpdateToast()
	{
		Load += UpdateToast_Load;
		Click += UpdateToast_Click;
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
		this._Label1 = new System.Windows.Forms.Label();
		this._Label2 = new System.Windows.Forms.Label();
		this._Timer1 = new System.Windows.Forms.Timer(this.components);
		this._Timer2 = new System.Windows.Forms.Timer(this.components);
		this._PictureBox2 = new System.Windows.Forms.PictureBox();
		((System.ComponentModel.ISupportInitialize)this._PictureBox2).BeginInit();
		base.SuspendLayout();
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.White;
		this._Label1.Location = new System.Drawing.Point(53, 13);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(111, 17);
		this._Label1.TabIndex = 1;
		this._Label1.Text = "Oculus Tray Tool";
		this._Label2.AutoSize = true;
		this._Label2.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._Label2.ForeColor = System.Drawing.Color.DarkGray;
		this._Label2.Location = new System.Drawing.Point(53, 30);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(117, 17);
		this._Label2.TabIndex = 2;
		this._Label2.Text = "Update Available!";
		this._Timer1.Interval = 3000;
		this._Timer2.Interval = 50;
		this._PictureBox2.Image = OculusTrayTool.My.Resources.Resources.App_Blue_32;
		this._PictureBox2.Location = new System.Drawing.Point(15, 18);
		this._PictureBox2.Name = "PictureBox2";
		this._PictureBox2.Size = new System.Drawing.Size(32, 29);
		this._PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this._PictureBox2.TabIndex = 4;
		this._PictureBox2.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		this.AutoSize = true;
		this.BackColor = System.Drawing.Color.Black;
		base.ClientSize = new System.Drawing.Size(259, 63);
		base.ControlBox = false;
		base.Controls.Add(this._PictureBox2);
		base.Controls.Add(this._Label2);
		base.Controls.Add(this._Label1);
		this.DoubleBuffered = true;
		this.ForeColor = System.Drawing.Color.DodgerBlue;
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "UpdateToast";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "Loading";
		((System.ComponentModel.ISupportInitialize)this._PictureBox2).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void UpdateToast_Load(object sender, EventArgs e)
	{
		Location = checked(new Point(Screen.PrimaryScreen.WorkingArea.Width - Width, Screen.PrimaryScreen.WorkingArea.Height - Height));
		Timer1.Enabled = true;
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		Timer1.Enabled = false;
		Timer2.Enabled = true;
	}

	private void Timer2_Tick(object sender, EventArgs e)
	{
		Opacity -= 0.06;
		if (Opacity == 0.0 && Globals.dbg)
		{
			Log.WriteToLog("Timer expired");
		}
	}

	private void UpdateToast_Click(object sender, EventArgs e)
	{
		MyProject.Forms.FrmMain.DotNetBarTabcontrol1.SelectedIndex = 6;
		MyProject.Forms.FrmMain.WindowState = FormWindowState.Normal;
		Close();
		Dispose();
	}

	private void Label1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.FrmMain.DotNetBarTabcontrol1.SelectedIndex = 6;
		MyProject.Forms.FrmMain.WindowState = FormWindowState.Normal;
		Close();
		Dispose();
	}

	private void Label2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.FrmMain.DotNetBarTabcontrol1.SelectedIndex = 6;
		MyProject.Forms.FrmMain.WindowState = FormWindowState.Normal;
		Close();
		Dispose();
	}

	private void PictureBox1_Click(object sender, EventArgs e)
	{
		MyProject.Forms.FrmMain.DotNetBarTabcontrol1.SelectedIndex = 6;
		MyProject.Forms.FrmMain.WindowState = FormWindowState.Normal;
		Close();
		Dispose();
	}
}
