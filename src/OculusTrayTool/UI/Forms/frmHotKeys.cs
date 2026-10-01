using System;
using System.Collections.Generic;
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
public class frmHotKeys : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ListView1")]
	private ListView _ListView1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader1")]
	private ColumnHeader _ColumnHeader1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader3")]
	private ColumnHeader _ColumnHeader3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboFunction")]
	private ComboBox _ComboFunction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ContextMenuStrip1")]
	private ContextMenuStrip _ContextMenuStrip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("DeleteHotKeyToolStripMenuItem")]
	private ToolStripMenuItem _DeleteHotKeyToolStripMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	public List<string> KeyList;

	public List<string> FunctionList;

	public Dictionary<int, string> HotKeyList;

	private bool isCapture;

	internal virtual ListView ListView1
	{
		[CompilerGenerated]
		get
		{
			return _ListView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = ListView1_MouseMove;
			MouseEventHandler value3 = ListView1_MouseDown;
			ListView listView = _ListView1;
			if (listView != null)
			{
				listView.MouseMove -= value2;
				listView.MouseDown -= value3;
			}
			_ListView1 = value;
			listView = _ListView1;
			if (listView != null)
			{
				listView.MouseMove += value2;
				listView.MouseDown += value3;
			}
		}
	}

	internal virtual ColumnHeader ColumnHeader1
	{
		[CompilerGenerated]
		get
		{
			return _ColumnHeader1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColumnHeader1 = value;
		}
	}

	internal virtual ColumnHeader ColumnHeader3
	{
		[CompilerGenerated]
		get
		{
			return _ColumnHeader3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColumnHeader3 = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox3 = value;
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

	internal virtual ComboBox ComboFunction
	{
		[CompilerGenerated]
		get
		{
			return _ComboFunction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			KeyPressEventHandler value2 = ComboFunction_KeyPress;
			ComboBox comboBox = _ComboFunction;
			if (comboBox != null)
			{
				comboBox.KeyPress -= value2;
			}
			_ComboFunction = value;
			comboBox = _ComboFunction;
			if (comboBox != null)
			{
				comboBox.KeyPress += value2;
			}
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

	internal virtual ContextMenuStrip ContextMenuStrip1
	{
		[CompilerGenerated]
		get
		{
			return _ContextMenuStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			CancelEventHandler value2 = ContextMenuStrip1_Opening;
			ContextMenuStrip contextMenuStrip = _ContextMenuStrip1;
			if (contextMenuStrip != null)
			{
				contextMenuStrip.Opening -= value2;
			}
			_ContextMenuStrip1 = value;
			contextMenuStrip = _ContextMenuStrip1;
			if (contextMenuStrip != null)
			{
				contextMenuStrip.Opening += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem DeleteHotKeyToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _DeleteHotKeyToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = DeleteHotKeyToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _DeleteHotKeyToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_DeleteHotKeyToolStripMenuItem = value;
			toolStripMenuItem = _DeleteHotKeyToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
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

	internal virtual Button Button3
	{
		[CompilerGenerated]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button3_Click;
			Button button = _Button3;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Button3 = value;
			button = _Button3;
			if (button != null)
			{
				button.Click += value2;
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

	internal virtual Button Button4
	{
		[CompilerGenerated]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button4_Click;
			Button button = _Button4;
			if (button != null)
			{
				button.Click -= value2;
			}
			_Button4 = value;
			button = _Button4;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	public frmHotKeys()
	{
		KeyDown += frmHotKeys_KeyDown;
		KeyList = new List<string>();
		FunctionList = new List<string>();
		HotKeyList = new Dictionary<int, string>();
		isCapture = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmHotKeys));
		this._ListView1 = new System.Windows.Forms.ListView();
		this._ColumnHeader1 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader3 = new System.Windows.Forms.ColumnHeader();
		this._ContextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this._DeleteHotKeyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._GroupBox3 = new System.Windows.Forms.GroupBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._Button3 = new System.Windows.Forms.Button();
		this._Button2 = new System.Windows.Forms.Button();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._ComboFunction = new System.Windows.Forms.ComboBox();
		this._Button1 = new System.Windows.Forms.Button();
		this._CheckBox1 = new System.Windows.Forms.CheckBox();
		this._ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this._Button4 = new System.Windows.Forms.Button();
		this._ContextMenuStrip1.SuspendLayout();
		this._GroupBox3.SuspendLayout();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this._ListView1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._ListView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this._ColumnHeader1, this._ColumnHeader3 });
		this._ListView1.ContextMenuStrip = this._ContextMenuStrip1;
		this._ListView1.FullRowSelect = true;
		this._ListView1.GridLines = true;
		this._ListView1.HideSelection = false;
		this._ListView1.Location = new System.Drawing.Point(13, 154);
		this._ListView1.MultiSelect = false;
		this._ListView1.Name = "ListView1";
		this._ListView1.Size = new System.Drawing.Size(294, 166);
		this._ListView1.Sorting = System.Windows.Forms.SortOrder.Ascending;
		this._ListView1.TabIndex = 12;
		this._ListView1.UseCompatibleStateImageBehavior = false;
		this._ListView1.View = System.Windows.Forms.View.Details;
		this._ColumnHeader1.Text = "Function";
		this._ColumnHeader1.Width = 121;
		this._ColumnHeader3.Text = "Key";
		this._ContextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this._DeleteHotKeyToolStripMenuItem });
		this._ContextMenuStrip1.Name = "ContextMenuStrip1";
		this._ContextMenuStrip1.Size = new System.Drawing.Size(150, 26);
		this._DeleteHotKeyToolStripMenuItem.Name = "DeleteHotKeyToolStripMenuItem";
		this._DeleteHotKeyToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
		this._DeleteHotKeyToolStripMenuItem.Text = "Delete HotKey";
		this._GroupBox3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._GroupBox3.Controls.Add(this._Label1);
		this._GroupBox3.Controls.Add(this._Button3);
		this._GroupBox3.ForeColor = System.Drawing.Color.DodgerBlue;
		this._GroupBox3.Location = new System.Drawing.Point(12, 70);
		this._GroupBox3.Name = "GroupBox3";
		this._GroupBox3.Size = new System.Drawing.Size(294, 49);
		this._GroupBox3.TabIndex = 11;
		this._GroupBox3.TabStop = false;
		this._GroupBox3.Text = "Press 'Capture' then a key to bind";
		this._Label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._Label1.Location = new System.Drawing.Point(6, 24);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(221, 18);
		this._Label1.TabIndex = 14;
		this._Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._Button3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button3.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button3.Location = new System.Drawing.Point(233, 19);
		this._Button3.Name = "Button3";
		this._Button3.Size = new System.Drawing.Size(55, 23);
		this._Button3.TabIndex = 16;
		this._Button3.Text = "Capture";
		this._Button3.UseVisualStyleBackColor = true;
		this._Button2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._Button2.Enabled = false;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button2.Location = new System.Drawing.Point(268, 125);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(38, 23);
		this._Button2.TabIndex = 15;
		this._Button2.Text = "Add";
		this._ToolTip1.SetToolTip(this._Button2, "Add selected Function and Key binding");
		this._Button2.UseVisualStyleBackColor = true;
		this._GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._GroupBox1.Controls.Add(this._ComboFunction);
		this._GroupBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._GroupBox1.Location = new System.Drawing.Point(12, 12);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(294, 52);
		this._GroupBox1.TabIndex = 9;
		this._GroupBox1.TabStop = false;
		this._GroupBox1.Text = "Select Function for the hotkey";
		this._ComboFunction.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._ComboFunction.FormattingEnabled = true;
		this._ComboFunction.Items.AddRange(new object[15]
		{
			"ASW 45", "ASW Auto", "ASW Off", "Close HUD", "Exit running VR app", "HUD Application Render", "HUD ASW Mode", "HUD Compositor Render", "HUD Latency", "HUD Performance",
			"HUD Pixel Density", "Next ASW Mode", "Next HUD", "Previous ASW Mode", "Previous HUD"
		});
		this._ComboFunction.Location = new System.Drawing.Point(6, 19);
		this._ComboFunction.Name = "ComboFunction";
		this._ComboFunction.Size = new System.Drawing.Size(276, 21);
		this._ComboFunction.Sorted = true;
		this._ComboFunction.TabIndex = 0;
		this._Button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(261, 326);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(45, 23);
		this._Button1.TabIndex = 8;
		this._Button1.Text = "OK";
		this._Button1.UseVisualStyleBackColor = true;
		this._CheckBox1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._CheckBox1.AutoSize = true;
		this._CheckBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._CheckBox1.Location = new System.Drawing.Point(11, 330);
		this._CheckBox1.Name = "CheckBox1";
		this._CheckBox1.Size = new System.Drawing.Size(187, 17);
		this._CheckBox1.TabIndex = 13;
		this._CheckBox1.Text = "Voice Confirmation for ASW Mode";
		this._CheckBox1.UseVisualStyleBackColor = true;
		this._Button4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this._Button4.Enabled = false;
		this._Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button4.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button4.Location = new System.Drawing.Point(12, 125);
		this._Button4.Name = "Button4";
		this._Button4.Size = new System.Drawing.Size(48, 23);
		this._Button4.TabIndex = 16;
		this._Button4.Text = "Delete";
		this._ToolTip1.SetToolTip(this._Button4, "Add selected Function and Key binding");
		this._Button4.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(319, 361);
		base.Controls.Add(this._Button4);
		base.Controls.Add(this._Button2);
		base.Controls.Add(this._CheckBox1);
		base.Controls.Add(this._ListView1);
		base.Controls.Add(this._GroupBox3);
		base.Controls.Add(this._GroupBox1);
		base.Controls.Add(this._Button1);
		this.ForeColor = System.Drawing.Color.DodgerBlue;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(335, 400);
		base.Name = "frmHotKeys";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Configure Hot Keys";
		this._ContextMenuStrip1.ResumeLayout(false);
		this._GroupBox3.ResumeLayout(false);
		this._GroupBox1.ResumeLayout(false);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		string text = "";
		checked
		{
			int num = ListView1.Items.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				text = text + ListView1.Items[i].Text + "," + ListView1.Items[i].SubItems[1].Text + ";";
			}
			text = text.TrimEnd(';');
			MySettingsProperty.Settings.HotKeyCombos = text;
			MySettingsProperty.Settings.Save();
			GetConfig.GetHotKeys();
			Close();
		}
	}

	private void DeleteHotKeyToolStripMenuItem_Click(object sender, EventArgs e)
	{
		DeleteHotKey();
	}

	private void DeleteHotKey()
	{
		checked
		{
			if (ListView1.SelectedItems.Count > 0)
			{
				ListView1.Items.RemoveAt(ListView1.SelectedIndices[0]);
				KeyList.Clear();
				FunctionList.Clear();
				string text = "";
				int num = ListView1.Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					KeyList.Add(ListView1.Items[i].SubItems[1].Text);
					FunctionList.Add(ListView1.Items[i].Text);
					text = text + ListView1.Items[i].Text + "," + ListView1.Items[i].SubItems[1].Text + ";";
				}
				text = text.TrimEnd(';');
				MySettingsProperty.Settings.HotKeyCombos = text;
				MySettingsProperty.Settings.Save();
			}
		}
	}

	private void ListView1_MouseMove(object sender, MouseEventArgs e)
	{
		ListViewItem itemAt = ListView1.GetItemAt(e.X, e.Y);
		foreach (ListViewItem item in ListView1.Items)
		{
			if (itemAt != null)
			{
				itemAt.Selected = true;
			}
			else
			{
				item.Selected = false;
			}
		}
	}

	private void ContextMenuStrip1_Opening(object sender, CancelEventArgs e)
	{
		if (ListView1.SelectedItems.Count > 0)
		{
			ContextMenuStrip1.Enabled = true;
		}
		else
		{
			ContextMenuStrip1.Enabled = false;
		}
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		if (CheckBox1.Checked)
		{
			MySettingsProperty.Settings.HotKeyVoiceConfirmation = true;
		}
		else
		{
			MySettingsProperty.Settings.HotKeyVoiceConfirmation = false;
		}
		MySettingsProperty.Settings.Save();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(ComboFunction.Text, "", TextCompare: false) == 0)
		{
			return;
		}
		if (!FunctionList.Contains(ComboFunction.Text))
		{
			if (!KeyList.Contains(Label1.Text))
			{
				KeyList.Add(Label1.Text);
				FunctionList.Add(ComboFunction.Text);
				ListViewItem listViewItem = new ListViewItem();
				listViewItem = ListView1.Items.Add(ComboFunction.Text);
				listViewItem.SubItems.Add(Label1.Text);
			}
			else
			{
				Interaction.MsgBox("The selected key is already bound. You can right-click a keybinding in the list to remove it.", MsgBoxStyle.Exclamation, "Error");
			}
		}
		else
		{
			Interaction.MsgBox("The selected function is already bound. You can right-click a keybinding in the list to remove it.", MsgBoxStyle.Exclamation, "Error");
		}
		isCapture = false;
		Label1.Text = "";
		ComboFunction.Text = "";
		Button3.Enabled = true;
	}

	private void frmHotKeys_KeyDown(object sender, KeyEventArgs e)
	{
		if (isCapture)
		{
			Label1.Text = e.KeyCode.ToString().ToUpper();
			Button3.Enabled = true;
			Button2.Enabled = true;
			isCapture = false;
		}
	}

	private void ComboFunction_KeyPress(object sender, KeyPressEventArgs e)
	{
		e.Handled = true;
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		isCapture = true;
		Button3.Enabled = false;
		Button2.Enabled = false;
		Label1.Text = "Press any key to bind";
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		DeleteHotKey();
		Button4.Enabled = false;
	}

	private void ListView1_MouseDown(object sender, MouseEventArgs e)
	{
		if (ListView1.SelectedItems.Count > 0)
		{
			Button4.Enabled = true;
		}
		else
		{
			Button4.Enabled = false;
		}
	}
}
