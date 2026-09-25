using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmProperties : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RichTextBox1")]
	private RichTextBox _RichTextBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LabelProperties")]
	private Label _LabelProperties;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LabelProperties2")]
	private Label _LabelProperties2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	public string fname;

	internal virtual RichTextBox RichTextBox1
	{
		[CompilerGenerated]
		get
		{
			return _RichTextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_RichTextBox1 = value;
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

	internal virtual Label LabelProperties
	{
		[CompilerGenerated]
		get
		{
			return _LabelProperties;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LabelProperties = value;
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
			_CheckBox1 = value;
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

	internal virtual Label LabelProperties2
	{
		[CompilerGenerated]
		get
		{
			return _LabelProperties2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LabelProperties2 = value;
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

	public frmProperties()
	{
		Load += Properties_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmProperties));
		this._RichTextBox1 = new System.Windows.Forms.RichTextBox();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._LabelProperties = new System.Windows.Forms.Label();
		this._Button1 = new System.Windows.Forms.Button();
		this._CheckBox1 = new System.Windows.Forms.CheckBox();
		this._Button2 = new System.Windows.Forms.Button();
		this._LabelProperties2 = new System.Windows.Forms.Label();
		this._TextBox1 = new System.Windows.Forms.TextBox();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this._RichTextBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._RichTextBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._RichTextBox1.Location = new System.Drawing.Point(12, 124);
		this._RichTextBox1.Name = "RichTextBox1";
		this._RichTextBox1.Size = new System.Drawing.Size(660, 360);
		this._RichTextBox1.TabIndex = 0;
		this._RichTextBox1.Text = "";
		this._GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._GroupBox1.Controls.Add(this._LabelProperties);
		this._GroupBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._GroupBox1.Location = new System.Drawing.Point(12, 12);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(660, 87);
		this._GroupBox1.TabIndex = 1;
		this._GroupBox1.TabStop = false;
		this._LabelProperties.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._LabelProperties.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LabelProperties.Location = new System.Drawing.Point(6, 12);
		this._LabelProperties.Name = "LabelProperties";
		this._LabelProperties.Size = new System.Drawing.Size(647, 72);
		this._LabelProperties.TabIndex = 0;
		this._LabelProperties.Text = resources.GetString("LabelProperties.Text");
		this._LabelProperties.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._Button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(597, 493);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(75, 25);
		this._Button1.TabIndex = 2;
		this._Button1.Text = "Verify file";
		this._Button1.UseVisualStyleBackColor = true;
		this._CheckBox1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._CheckBox1.AutoSize = true;
		this._CheckBox1.Checked = true;
		this._CheckBox1.CheckState = System.Windows.Forms.CheckState.Checked;
		this._CheckBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CheckBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._CheckBox1.Location = new System.Drawing.Point(452, 497);
		this._CheckBox1.Name = "CheckBox1";
		this._CheckBox1.Size = new System.Drawing.Size(143, 19);
		this._CheckBox1.TabIndex = 3;
		this._CheckBox1.Text = "Backup before saving";
		this._CheckBox1.UseVisualStyleBackColor = true;
		this._Button2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Button2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button2.Location = new System.Drawing.Point(12, 493);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(75, 25);
		this._Button2.TabIndex = 4;
		this._Button2.Text = "Close";
		this._Button2.UseVisualStyleBackColor = true;
		this._LabelProperties2.AutoSize = true;
		this._LabelProperties2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LabelProperties2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._LabelProperties2.Location = new System.Drawing.Point(12, 103);
		this._LabelProperties2.Name = "LabelProperties2";
		this._LabelProperties2.Size = new System.Drawing.Size(65, 15);
		this._LabelProperties2.TabIndex = 5;
		this._LabelProperties2.Text = "Filename: ";
		this._TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this._TextBox1.Location = new System.Drawing.Point(76, 105);
		this._TextBox1.Name = "TextBox1";
		this._TextBox1.Size = new System.Drawing.Size(626, 13);
		this._TextBox1.TabIndex = 7;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(684, 525);
		base.Controls.Add(this._TextBox1);
		base.Controls.Add(this._LabelProperties2);
		base.Controls.Add(this._Button2);
		base.Controls.Add(this._CheckBox1);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._GroupBox1);
		base.Controls.Add(this._RichTextBox1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(700, 564);
		base.Name = "Properties";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "App Properties";
		this._GroupBox1.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void FormatText(string searchstring, FontStyle style)
	{
		for (int num = RichTextBox1.Find(searchstring, 0, RichTextBoxFinds.MatchCase); num != -1; num = RichTextBox1.Find(searchstring, checked(num + searchstring.Length), RichTextBoxFinds.MatchCase))
		{
			RichTextBox1.Select(num, searchstring.Length);
			RichTextBox1.SelectionFont = new Font(RichTextBox1.Font, style);
			RichTextBox1.SelectionColor = Color.DodgerBlue;
		}
		RichTextBox1.Select(0, 0);
	}

	private void Properties_Load(object sender, EventArgs e)
	{
		FormatText("displayName", FontStyle.Bold);
		FormatText("launchFile", FontStyle.Bold);
		FormatText("launchParameters", FontStyle.Bold);
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void Button1_Click(object sender, EventArgs e)
	{
		if (CheckBox1.Checked)
		{
			string text = ".BKP_" + DateTime.Now.ToString("yyyyMMddHHmmss");
			FileSystem.FileCopy(fname, fname + text);
			Log.WriteToLog("Backup made: " + fname + " -> " + fname + text);
		}
		if (IsValidJson(RichTextBox1.Text) && Interaction.MsgBox("JSON formatting looks OK, do you want to save this file?", MsgBoxStyle.YesNo | MsgBoxStyle.Question) == MsgBoxResult.Yes)
		{
			StreamWriter streamWriter = new StreamWriter(fname);
			streamWriter.Write(RichTextBox1.Text);
			streamWriter.Close();
			Log.WriteToLog(fname + " was edited");
		}
	}

	private static bool IsValidJson(string strInput)
	{
		strInput = strInput.Trim();
		bool result;
		if ((strInput.StartsWith("{") && strInput.EndsWith("}")) || (strInput.StartsWith("[") && strInput.EndsWith("]")))
		{
			try
			{
				JToken jToken = JToken.Parse(strInput);
				result = true;
			}
			catch (JsonReaderException ex)
			{
				ProjectData.SetProjectError(ex);
				JsonReaderException ex2 = ex;
				Interaction.MsgBox(ex2.Message, MsgBoxStyle.Exclamation, "JSON validation failed");
				result = false;
				ProjectData.ClearProjectError();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Interaction.MsgBox(ex4.ToString(), MsgBoxStyle.Exclamation, "JSON validation failed");
				result = false;
				ProjectData.ClearProjectError();
			}
		}
		else
		{
			result = false;
		}
		return result;
	}
}
