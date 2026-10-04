using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using OculusTrayTool.My;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmHomeless : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboMusic")]
	private ComboBox _ComboMusic;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("NumericVolume")]
	private NumericUpDown _NumericVolume;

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
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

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
	[AccessedThroughProperty("ColorDialog1")]
	private ColorDialog _ColorDialog1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("BtnColor")]
	private Button _BtnColor;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("BtnBrowseMusic")]
	private Button _BtnBrowseMusic;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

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

	internal virtual ComboBox ComboMusic
	{
		[CompilerGenerated]
		get
		{
			return _ComboMusic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ComboMusic_SelectedIndexChanged;
			ComboBox comboBox = _ComboMusic;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_ComboMusic = value;
			comboBox = _ComboMusic;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual NumericUpDown NumericVolume
	{
		[CompilerGenerated]
		get
		{
			return _NumericVolume;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_NumericVolume = value;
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

	internal virtual ColorDialog ColorDialog1
	{
		[CompilerGenerated]
		get
		{
			return _ColorDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColorDialog1 = value;
		}
	}

	internal virtual Button BtnColor
	{
		[CompilerGenerated]
		get
		{
			return _BtnColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button3_Click;
			Button button = _BtnColor;
			if (button != null)
			{
				button.Click -= value2;
			}
			_BtnColor = value;
			button = _BtnColor;
			if (button != null)
			{
				button.Click += value2;
			}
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

	internal virtual Button BtnBrowseMusic
	{
		[CompilerGenerated]
		get
		{
			return _BtnBrowseMusic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = BtnBrowseMusic_Click;
			Button button = _BtnBrowseMusic;
			if (button != null)
			{
				button.Click -= value2;
			}
			_BtnBrowseMusic = value;
			button = _BtnBrowseMusic;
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

	public frmHomeless()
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
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._BtnBrowseMusic = new System.Windows.Forms.Button();
		this._TextBox1 = new System.Windows.Forms.TextBox();
		this._BtnColor = new System.Windows.Forms.Button();
		this._ComboMusic = new System.Windows.Forms.ComboBox();
		this._NumericVolume = new System.Windows.Forms.NumericUpDown();
		this._Label3 = new System.Windows.Forms.Label();
		this._Label2 = new System.Windows.Forms.Label();
		this._Label1 = new System.Windows.Forms.Label();
		this._Button1 = new System.Windows.Forms.Button();
		this._Button2 = new System.Windows.Forms.Button();
		this._ColorDialog1 = new System.Windows.Forms.ColorDialog();
		this._CheckBox1 = new System.Windows.Forms.CheckBox();
		this._GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._NumericVolume).BeginInit();
		base.SuspendLayout();
		this._GroupBox1.Controls.Add(this._CheckBox1);
		this._GroupBox1.Controls.Add(this._BtnBrowseMusic);
		this._GroupBox1.Controls.Add(this._TextBox1);
		this._GroupBox1.Controls.Add(this._BtnColor);
		this._GroupBox1.Controls.Add(this._ComboMusic);
		this._GroupBox1.Controls.Add(this._NumericVolume);
		this._GroupBox1.Controls.Add(this._Label3);
		this._GroupBox1.Controls.Add(this._Label2);
		this._GroupBox1.Controls.Add(this._Label1);
		this._GroupBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._GroupBox1.Location = new System.Drawing.Point(12, 12);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(348, 133);
		this._GroupBox1.TabIndex = 0;
		this._GroupBox1.TabStop = false;
		this._BtnBrowseMusic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BtnBrowseMusic.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._BtnBrowseMusic.Location = new System.Drawing.Point(258, 44);
		this._BtnBrowseMusic.Name = "BtnBrowseMusic";
		this._BtnBrowseMusic.Size = new System.Drawing.Size(71, 23);
		this._BtnBrowseMusic.TabIndex = 8;
		this._BtnBrowseMusic.Text = "Add More";
		this._BtnBrowseMusic.UseVisualStyleBackColor = true;
		this._TextBox1.Location = new System.Drawing.Point(131, 17);
		this._TextBox1.Name = "TextBox1";
		this._TextBox1.ReadOnly = true;
		this._TextBox1.Size = new System.Drawing.Size(121, 20);
		this._TextBox1.TabIndex = 7;
		this._BtnColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._BtnColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._BtnColor.Location = new System.Drawing.Point(258, 15);
		this._BtnColor.Name = "BtnColor";
		this._BtnColor.Size = new System.Drawing.Size(71, 23);
		this._BtnColor.TabIndex = 6;
		this._BtnColor.Text = "Pick color";
		this._BtnColor.UseVisualStyleBackColor = true;
		this._ComboMusic.BackColor = System.Drawing.Color.AliceBlue;
		this._ComboMusic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboMusic.DropDownWidth = 200;
		this._ComboMusic.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboMusic.FormattingEnabled = true;
		this._ComboMusic.Items.AddRange(new object[1] { "None" });
		this._ComboMusic.Location = new System.Drawing.Point(131, 46);
		this._ComboMusic.Name = "ComboMusic";
		this._ComboMusic.Size = new System.Drawing.Size(121, 21);
		this._ComboMusic.Sorted = true;
		this._ComboMusic.TabIndex = 4;
		this._NumericVolume.Location = new System.Drawing.Point(132, 79);
		this._NumericVolume.Name = "NumericVolume";
		this._NumericVolume.Size = new System.Drawing.Size(120, 20);
		this._NumericVolume.TabIndex = 3;
		this._Label3.AutoSize = true;
		this._Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label3.Location = new System.Drawing.Point(16, 81);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(103, 15);
		this._Label3.TabIndex = 2;
		this._Label3.Text = "Music volume %: ";
		this._Label2.AutoSize = true;
		this._Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label2.Location = new System.Drawing.Point(15, 49);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(112, 15);
		this._Label2.TabIndex = 1;
		this._Label2.Text = "Background music:";
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.Location = new System.Drawing.Point(16, 20);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(109, 15);
		this._Label1.TabIndex = 0;
		this._Label1.Text = "Background color: ";
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(12, 151);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(55, 25);
		this._Button1.TabIndex = 1;
		this._Button1.Text = "Cancel";
		this._Button1.UseVisualStyleBackColor = true;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Button2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button2.Location = new System.Drawing.Point(305, 151);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(55, 25);
		this._Button2.TabIndex = 2;
		this._Button2.Text = "OK";
		this._Button2.UseVisualStyleBackColor = true;
		this._ColorDialog1.FullOpen = true;
		this._CheckBox1.AutoSize = true;
		this._CheckBox1.Location = new System.Drawing.Point(16, 105);
		this._CheckBox1.Name = "CheckBox1";
		this._CheckBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this._CheckBox1.Size = new System.Drawing.Size(130, 17);
		this._CheckBox1.TabIndex = 9;
		this._CheckBox1.Text = "   :Automatically patch";
		this._CheckBox1.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(368, 183);
		base.ControlBox = false;
		base.Controls.Add(this._Button2);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._GroupBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Name = "frmHomeless";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Configure Oculus Homeless";
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._NumericVolume).EndInit();
		base.ResumeLayout(false);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		if (ColorDialog1.ShowDialog(this) == DialogResult.OK)
		{
			TextBox1.BackColor = ColorDialog1.Color;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			Color backColor = TextBox1.BackColor;
			float num = (float)Math.Round((double)(int)backColor.R / 255.0, 2);
			float num2 = (float)Math.Round((double)(int)backColor.G / 255.0, 2);
			float num3 = (float)Math.Round((double)(int)backColor.B / 255.0, 2);
			string text = num.ToString().Replace(",", ".") + " " + num2.ToString().Replace(",", ".") + " " + num3.ToString().Replace(",", ".");
			StreamWriter streamWriter = new StreamWriter(MyProject.Forms.FrmMain.OculusPath + "Support\\oculus-worlds\\Home2\\Binaries\\Win64\\background_color.txt");
			streamWriter.WriteLine(text);
			streamWriter.Close();
			Log.WriteToLog("Homeless background color set to " + text);
			if (Operators.CompareString(ComboMusic.Text, "None", TextCompare: false) != 0)
			{
				if (File.Exists(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\OculusTrayTool\\Music\\" + ComboMusic.Text))
				{
					StreamWriter streamWriter2 = new StreamWriter(MyProject.Forms.FrmMain.OculusPath + "Support\\oculus-worlds\\Home2\\Binaries\\Win64\\background_music.txt");
					streamWriter2.WriteLine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData).ToString().Replace("\\", "\\\\") + "\\\\OculusTrayTool\\\\Music\\\\" + ComboMusic.Text + "," + Conversions.ToString(decimal.Multiply(NumericVolume.Value, 10m)));
					streamWriter2.Close();
					Log.WriteToLog("Homeless background music set to " + ComboMusic.Text);
					Log.WriteToLog("Homeless background volume set to " + Conversions.ToString(NumericVolume.Value) + "%");
				}
			}
			else if (File.Exists(MyProject.Forms.FrmMain.OculusPath + "Support\\oculus-worlds\\Home2\\Binaries\\Win64\\background_music.txt"))
			{
				File.Delete(MyProject.Forms.FrmMain.OculusPath + "Support\\oculus-worlds\\Home2\\Binaries\\Win64\\background_music.txt");
				Log.WriteToLog("Homeless background music disabled");
			}
			MySettingsProperty.Settings.HomlessColor = text;
			MySettingsProperty.Settings.HomelessVolume = Convert.ToInt32(decimal.Multiply(NumericVolume.Value, 10m));
			MySettingsProperty.Settings.Save();
			Process[] processesByName = Process.GetProcessesByName("OculusClient");
			if (processesByName.Length > 0)
			{
				Process[] processesByName2 = Process.GetProcessesByName("Home2-Win64-Shipping");
				if (processesByName2.Length > 0)
				{
					Log.WriteToLog("Killing Home2-Win64-Shipping.exe");
					Process[] array = processesByName2;
					foreach (Process process in array)
					{
						process.Kill();
						process.WaitForExit();
					}
				}
				Thread.Sleep(1000);
				Process[] processesByName3 = Process.GetProcessesByName("Home2-Win64-Shipping");
				if (processesByName3.Length == 0)
				{
					Log.WriteToLog("Restarting Home2-Win64-Shipping.exe");
					Process.Start(MyProject.Forms.FrmMain.OculusPath + "Support\\oculus-worlds\\Home2\\Binaries\\Win64\\Home2-Win64-Shipping.exe");
				}
			}
			Cursor = Cursors.Default;
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("Could save settings: " + ex2.Message);
			Interaction.MsgBox("Could save settings: " + ex2.Message, MsgBoxStyle.Critical, "Error saving settings");
			ProjectData.ClearProjectError();
		}
	}

	private void BtnBrowseMusic_Click(object sender, EventArgs e)
	{
		try
		{
			if (!Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\OculusTrayTool\\Music"))
			{
				Directory.CreateDirectory(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\OculusTrayTool\\Music");
				Log.WriteToLog("Created " + Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\OculusTrayTool\\Music");
			}
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Multiselect = true;
			openFileDialog.Filter = "MP3 Music (*.mp3)|*.mp3";
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			string text = ComboMusic.Text;
			string[] fileNames = openFileDialog.FileNames;
			foreach (string text2 in fileNames)
			{
				File.Copy(text2, Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\OculusTrayTool\\Music\\" + Path.GetFileName(text2).Replace(" ", ""));
				Log.WriteToLog("Copied " + text2 + " to " + Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\OculusTrayTool\\Music");
			}
			if (Directory.Exists(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\OculusTrayTool\\Music"))
			{
				ComboMusic.Items.Clear();
				string[] files = Directory.GetFiles(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\OculusTrayTool\\Music", "*.mp3");
				string[] array = files;
				foreach (string path in array)
				{
					ComboMusic.Items.Add(Path.GetFileName(path));
				}
			}
			ComboMusic.Items.Add("None");
			ComboMusic.Text = text;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("Could not add music file: " + ex2.Message);
			Interaction.MsgBox("Could not add music file: " + ex2.Message, MsgBoxStyle.Critical, "Error adding music");
			ProjectData.ClearProjectError();
		}
	}

	private void ComboMusic_SelectedIndexChanged(object sender, EventArgs e)
	{
		MySettingsProperty.Settings.HomelessMusic = ComboMusic.Text;
		MySettingsProperty.Settings.Save();
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		if (CheckBox1.Checked)
		{
			MySettingsProperty.Settings.HomelessAutoPatch = true;
		}
		else
		{
			MySettingsProperty.Settings.HomelessAutoPatch = false;
		}
		MySettingsProperty.Settings.Save();
	}
}
