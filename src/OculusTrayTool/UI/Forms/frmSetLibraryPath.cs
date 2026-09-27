using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using OculusTrayTool.My;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmSetLibraryPath : Form
{
	private IContainer components;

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
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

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

	internal virtual FolderBrowserDialog FolderBrowserDialog1
	{
		[CompilerGenerated]
		get
		{
			return _FolderBrowserDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_FolderBrowserDialog1 = value;
		}
	}

	public frmSetLibraryPath()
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmSetLibraryPath));
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._Button1 = new System.Windows.Forms.Button();
		this._FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this._GroupBox1.Controls.Add(this._Label1);
		this._GroupBox1.Location = new System.Drawing.Point(12, 12);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(394, 97);
		this._GroupBox1.TabIndex = 0;
		this._GroupBox1.TabStop = false;
		this._Label1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label1.Location = new System.Drawing.Point(6, 17);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(382, 77);
		this._Label1.TabIndex = 0;
		this._Label1.Text = resources.GetString("Label1.Text");
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(150, 124);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(127, 29);
		this._Button1.TabIndex = 1;
		this._Button1.Text = "Browse...";
		this._Button1.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(418, 165);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._GroupBox1);
		this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SetLibraryPath";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Set Library Path";
		this._GroupBox1.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (FolderBrowserDialog1.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		if (Directory.Exists(FolderBrowserDialog1.SelectedPath.TrimEnd('\\') + "\\Manifests"))
		{
			if (File.Exists(FolderBrowserDialog1.SelectedPath.TrimEnd('\\') + "\\Manifests\\oculus-home.json"))
			{
				Interaction.MsgBox("While this path contains a 'Manifests' folder, it is not the correct one. See if there's a subfolder called 'Software' to the folder you selected. If so please select that folder.", MsgBoxStyle.Exclamation, "Invalid Path");
				return;
			}
			MySettingsProperty.Settings.LibraryPath = FolderBrowserDialog1.SelectedPath.TrimEnd('\\');
			MySettingsProperty.Settings.Save();
			Close();
		}
		else
		{
			Interaction.MsgBox("Invalid Path: Folder does not contain 'Manifests'", MsgBoxStyle.Exclamation, "Invalid Path");
		}
	}
}
