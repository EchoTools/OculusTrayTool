using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Timers;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;
using OculusTrayTool.My;
using OculusTrayTool.My.Resources;
using OculusTrayTool.MyNameSpace;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmProfiles : Form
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
	[AccessedThroughProperty("ColumnHeader2")]
	private ColumnHeader _ColumnHeader2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader3")]
	private ColumnHeader _ColumnHeader3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader4")]
	private ColumnHeader _ColumnHeader4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckVoiceConfirm")]
	private CheckBox _CheckVoiceConfirm;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ContextMenuStrip1")]
	private ContextMenuStrip _ContextMenuStrip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolStripMenuItem1")]
	private ToolStripMenuItem _ToolStripMenuItem1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolStripMenuItem2")]
	private ToolStripMenuItem _ToolStripMenuItem2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolStripMenuItem3")]
	private ToolStripMenuItem _ToolStripMenuItem3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolStripMenuItem4")]
	private ToolStripMenuItem _ToolStripMenuItem4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolStripMenuItem5")]
	private ToolStripMenuItem _ToolStripMenuItem5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolStripSeparator1")]
	private ToolStripSeparator _ToolStripSeparator1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolStripSeparator2")]
	private ToolStripSeparator _ToolStripSeparator2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LaunchAppToolStripMenuItem")]
	private ToolStripMenuItem _LaunchAppToolStripMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LaunchAppWithOptionsToolStripMenuItem")]
	private ToolStripMenuItem _LaunchAppWithOptionsToolStripMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolStripMenuItem6")]
	private ToolStripMenuItem _ToolStripMenuItem6;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolStripSeparator3")]
	private ToolStripSeparator _ToolStripSeparator3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RemoveAllSelectedProfilesToolStripMenuItem")]
	private ToolStripMenuItem _RemoveAllSelectedProfilesToolStripMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboResolution")]
	private ComboBox _ComboResolution;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label6")]
	private Label _Label6;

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
	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("DbLayoutPanel1")]
	private DBLayoutPanel _DbLayoutPanel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader5")]
	private ColumnHeader _ColumnHeader5;

	private Resizer rs;

	private int sortColumn;

	private string ProfileToFind;

	public int selectedItem;

	public Dictionary<string, string> GameList;

	private CheckBox cck;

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
			EventHandler value2 = ListView1_DoubleClick;
			MouseEventHandler value3 = ListView1_MouseMove;
			DrawListViewColumnHeaderEventHandler value4 = ListView1_DrawColumnHeader;
			DrawListViewItemEventHandler value5 = ListView1_DrawItem;
			DrawListViewSubItemEventHandler value6 = ListView1_DrawSubItem;
			EventHandler value7 = ListView1_MouseHover;
			EventHandler value8 = ListView1_Click;
			ListView listView = _ListView1;
			if (listView != null)
			{
				listView.DoubleClick -= value2;
				listView.MouseMove -= value3;
				listView.DrawColumnHeader -= value4;
				listView.DrawItem -= value5;
				listView.DrawSubItem -= value6;
				listView.MouseHover -= value7;
				listView.Click -= value8;
			}
			_ListView1 = value;
			listView = _ListView1;
			if (listView != null)
			{
				listView.DoubleClick += value2;
				listView.MouseMove += value3;
				listView.DrawColumnHeader += value4;
				listView.DrawItem += value5;
				listView.DrawSubItem += value6;
				listView.MouseHover += value7;
				listView.Click += value8;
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

	internal virtual ColumnHeader ColumnHeader2
	{
		[CompilerGenerated]
		get
		{
			return _ColumnHeader2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColumnHeader2 = value;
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

	internal virtual ColumnHeader ColumnHeader4
	{
		[CompilerGenerated]
		get
		{
			return _ColumnHeader4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColumnHeader4 = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox2 = value;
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

	internal virtual CheckBox CheckVoiceConfirm
	{
		[CompilerGenerated]
		get
		{
			return _CheckVoiceConfirm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CheckVoiceConfirm_CheckedChanged;
			CheckBox checkBox = _CheckVoiceConfirm;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_CheckVoiceConfirm = value;
			checkBox = _CheckVoiceConfirm;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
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
			EventHandler value3 = ContextMenuStrip1_MouseLeave;
			ContextMenuStrip contextMenuStrip = _ContextMenuStrip1;
			if (contextMenuStrip != null)
			{
				contextMenuStrip.Opening -= value2;
				contextMenuStrip.MouseLeave -= value3;
			}
			_ContextMenuStrip1 = value;
			contextMenuStrip = _ContextMenuStrip1;
			if (contextMenuStrip != null)
			{
				contextMenuStrip.Opening += value2;
				contextMenuStrip.MouseLeave += value3;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem1
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripMenuItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolStripMenuItem1 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem2
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripMenuItem2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolStripMenuItem2 = value;
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem3
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripMenuItem3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ToolStripMenuItem3_Click;
			ToolStripMenuItem toolStripMenuItem = _ToolStripMenuItem3;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_ToolStripMenuItem3 = value;
			toolStripMenuItem = _ToolStripMenuItem3;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem4
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripMenuItem4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ToolStripMenuItem4_Click;
			ToolStripMenuItem toolStripMenuItem = _ToolStripMenuItem4;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_ToolStripMenuItem4 = value;
			toolStripMenuItem = _ToolStripMenuItem4;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem ToolStripMenuItem5
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripMenuItem5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ToolStripMenuItem5_Click;
			ToolStripMenuItem toolStripMenuItem = _ToolStripMenuItem5;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_ToolStripMenuItem5 = value;
			toolStripMenuItem = _ToolStripMenuItem5;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator1
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripSeparator1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolStripSeparator1 = value;
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator2
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripSeparator2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolStripSeparator2 = value;
		}
	}

	internal virtual ToolStripMenuItem LaunchAppToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _LaunchAppToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = LaunchAppToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _LaunchAppToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_LaunchAppToolStripMenuItem = value;
			toolStripMenuItem = _LaunchAppToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem LaunchAppWithOptionsToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _LaunchAppWithOptionsToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = LaunchAppWithOptionsToolStripMenuItem_Click;
			ToolStripMenuItem toolStripMenuItem = _LaunchAppWithOptionsToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_LaunchAppWithOptionsToolStripMenuItem = value;
			toolStripMenuItem = _LaunchAppWithOptionsToolStripMenuItem;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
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

	internal virtual ToolStripMenuItem ToolStripMenuItem6
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripMenuItem6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ToolStripMenuItem6_Click;
			ToolStripMenuItem toolStripMenuItem = _ToolStripMenuItem6;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_ToolStripMenuItem6 = value;
			toolStripMenuItem = _ToolStripMenuItem6;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator ToolStripSeparator3
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripSeparator3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolStripSeparator3 = value;
		}
	}

	internal virtual ToolStripMenuItem RemoveAllSelectedProfilesToolStripMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _RemoveAllSelectedProfilesToolStripMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_RemoveAllSelectedProfilesToolStripMenuItem = value;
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

	internal virtual ComboBox ComboResolution
	{
		[CompilerGenerated]
		get
		{
			return _ComboResolution;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ComboResolution_SelectedIndexChanged;
			ComboBox comboBox = _ComboResolution;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
			}
			_ComboResolution = value;
			comboBox = _ComboResolution;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label11
	{
		[CompilerGenerated]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual Label Label10
	{
		[CompilerGenerated]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Label Label9
	{
		[CompilerGenerated]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual Label Label8
	{
		[CompilerGenerated]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label8 = value;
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

	internal virtual Label Label13
	{
		[CompilerGenerated]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual Label Label12
	{
		[CompilerGenerated]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual Label Label15
	{
		[CompilerGenerated]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label Label14
	{
		[CompilerGenerated]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual DBLayoutPanel DbLayoutPanel1
	{
		[CompilerGenerated]
		get
		{
			return _DbLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DbLayoutPanel1 = value;
		}
	}

	internal virtual Label Label29
	{
		[CompilerGenerated]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual Label Label16
	{
		[CompilerGenerated]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Label Label17
	{
		[CompilerGenerated]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual Label Label18
	{
		[CompilerGenerated]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual Label Label19
	{
		[CompilerGenerated]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual Label Label20
	{
		[CompilerGenerated]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual Label Label22
	{
		[CompilerGenerated]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual Label Label23
	{
		[CompilerGenerated]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual Label Label24
	{
		[CompilerGenerated]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual Label Label25
	{
		[CompilerGenerated]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual Label Label26
	{
		[CompilerGenerated]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual Label Label27
	{
		[CompilerGenerated]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual Label Label28
	{
		[CompilerGenerated]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual Label Label30
	{
		[CompilerGenerated]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label30 = value;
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

	internal virtual Label Label31
	{
		[CompilerGenerated]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual Label Label32
	{
		[CompilerGenerated]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label32 = value;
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

	internal virtual ColumnHeader ColumnHeader5
	{
		[CompilerGenerated]
		get
		{
			return _ColumnHeader5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ColumnHeader5 = value;
		}
	}

	public frmProfiles()
	{
		FormClosing += scan_FormClosing;
		Load += scan_Load;
		rs = new Resizer();
		sortColumn = -1;
		GameList = new Dictionary<string, string>();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmProfiles));
		this._ListView1 = new System.Windows.Forms.ListView();
		this._ColumnHeader1 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader2 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader3 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader4 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader5 = new System.Windows.Forms.ColumnHeader();
		this._ContextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
		this._ToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
		this._ToolStripMenuItem2 = new System.Windows.Forms.ToolStripMenuItem();
		this._ToolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this._LaunchAppToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._LaunchAppWithOptionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._ToolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this._ToolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
		this._ToolStripMenuItem4 = new System.Windows.Forms.ToolStripMenuItem();
		this._ToolStripMenuItem6 = new System.Windows.Forms.ToolStripMenuItem();
		this._ToolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
		this._ToolStripMenuItem5 = new System.Windows.Forms.ToolStripMenuItem();
		this._RemoveAllSelectedProfilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
		this._Button2 = new System.Windows.Forms.Button();
		this._ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this._GroupBox2 = new System.Windows.Forms.GroupBox();
		this._Label2 = new System.Windows.Forms.Label();
		this._CheckVoiceConfirm = new System.Windows.Forms.CheckBox();
		this._Button1 = new System.Windows.Forms.Button();
		this._Label1 = new System.Windows.Forms.Label();
		this._ComboResolution = new System.Windows.Forms.ComboBox();
		this._Button3 = new System.Windows.Forms.Button();
		this._DbLayoutPanel1 = new OculusTrayTool.MyNameSpace.DBLayoutPanel(this.components);
		this._Label3 = new System.Windows.Forms.Label();
		this._Label4 = new System.Windows.Forms.Label();
		this._Label5 = new System.Windows.Forms.Label();
		this._Label16 = new System.Windows.Forms.Label();
		this._Label17 = new System.Windows.Forms.Label();
		this._Label18 = new System.Windows.Forms.Label();
		this._Label19 = new System.Windows.Forms.Label();
		this._Label20 = new System.Windows.Forms.Label();
		this._Label22 = new System.Windows.Forms.Label();
		this._Label23 = new System.Windows.Forms.Label();
		this._Label24 = new System.Windows.Forms.Label();
		this._Label25 = new System.Windows.Forms.Label();
		this._Label26 = new System.Windows.Forms.Label();
		this._Label27 = new System.Windows.Forms.Label();
		this._Label28 = new System.Windows.Forms.Label();
		this._Label30 = new System.Windows.Forms.Label();
		this._Label29 = new System.Windows.Forms.Label();
		this._Label15 = new System.Windows.Forms.Label();
		this._Label14 = new System.Windows.Forms.Label();
		this._Label13 = new System.Windows.Forms.Label();
		this._Label12 = new System.Windows.Forms.Label();
		this._Label11 = new System.Windows.Forms.Label();
		this._Label10 = new System.Windows.Forms.Label();
		this._Label9 = new System.Windows.Forms.Label();
		this._Label8 = new System.Windows.Forms.Label();
		this._Label7 = new System.Windows.Forms.Label();
		this._Label6 = new System.Windows.Forms.Label();
		this._Label31 = new System.Windows.Forms.Label();
		this._Label32 = new System.Windows.Forms.Label();
		this._TextBox1 = new System.Windows.Forms.TextBox();
		this._ContextMenuStrip1.SuspendLayout();
		this._GroupBox2.SuspendLayout();
		this._DbLayoutPanel1.SuspendLayout();
		base.SuspendLayout();
		this._ListView1.CheckBoxes = true;
		this._ListView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[5] { this._ColumnHeader1, this._ColumnHeader2, this._ColumnHeader3, this._ColumnHeader4, this._ColumnHeader5 });
		this._ListView1.ContextMenuStrip = this._ContextMenuStrip1;
		this._ListView1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ListView1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._ListView1.FullRowSelect = true;
		this._ListView1.GridLines = true;
		this._ListView1.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
		this._ListView1.HideSelection = false;
		this._ListView1.Location = new System.Drawing.Point(13, 128);
		this._ListView1.MultiSelect = false;
		this._ListView1.Name = "ListView1";
		this._ListView1.OwnerDraw = true;
		this._ListView1.Size = new System.Drawing.Size(507, 379);
		this._ListView1.TabIndex = 1;
		this._ListView1.UseCompatibleStateImageBehavior = false;
		this._ListView1.View = System.Windows.Forms.View.Details;
		this._ColumnHeader1.Text = "   Game Name";
		this._ColumnHeader1.Width = 116;
		this._ColumnHeader2.Text = "Super Sampling";
		this._ColumnHeader2.Width = 164;
		this._ColumnHeader3.Text = "ASW Mode";
		this._ColumnHeader3.Width = 110;
		this._ColumnHeader4.Text = "CPU Priority";
		this._ColumnHeader4.Width = 113;
		this._ColumnHeader5.Text = "Enabled";
		this._ContextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[12]
		{
			this._ToolStripMenuItem1, this._ToolStripMenuItem2, this._ToolStripSeparator1, this._LaunchAppToolStripMenuItem, this._LaunchAppWithOptionsToolStripMenuItem, this._ToolStripSeparator2, this._ToolStripMenuItem3, this._ToolStripMenuItem4, this._ToolStripMenuItem6, this._ToolStripSeparator3,
			this._ToolStripMenuItem5, this._RemoveAllSelectedProfilesToolStripMenuItem
		});
		this._ContextMenuStrip1.Name = "ContextMenuStrip1";
		this._ContextMenuStrip1.Size = new System.Drawing.Size(242, 220);
		this._ToolStripMenuItem1.Name = "ToolStripMenuItem1";
		this._ToolStripMenuItem1.Size = new System.Drawing.Size(241, 22);
		this._ToolStripMenuItem1.Text = "Hide App in Profiles";
		this._ToolStripMenuItem1.Visible = false;
		this._ToolStripMenuItem2.Name = "ToolStripMenuItem2";
		this._ToolStripMenuItem2.Size = new System.Drawing.Size(241, 22);
		this._ToolStripMenuItem2.Text = "Hide App in Profiles and Library";
		this._ToolStripMenuItem2.Visible = false;
		this._ToolStripSeparator1.Name = "ToolStripSeparator1";
		this._ToolStripSeparator1.Size = new System.Drawing.Size(238, 6);
		this._LaunchAppToolStripMenuItem.Image = OculusTrayTool.My.Resources.Resources.Service_Start;
		this._LaunchAppToolStripMenuItem.Name = "LaunchAppToolStripMenuItem";
		this._LaunchAppToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
		this._LaunchAppToolStripMenuItem.Text = "Launch App";
		this._LaunchAppWithOptionsToolStripMenuItem.Name = "LaunchAppWithOptionsToolStripMenuItem";
		this._LaunchAppWithOptionsToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
		this._LaunchAppWithOptionsToolStripMenuItem.Text = "Launch App with options..";
		this._ToolStripSeparator2.Name = "ToolStripSeparator2";
		this._ToolStripSeparator2.Size = new System.Drawing.Size(238, 6);
		this._ToolStripMenuItem3.Image = OculusTrayTool.My.Resources.Resources.Icon_Edit;
		this._ToolStripMenuItem3.Name = "ToolStripMenuItem3";
		this._ToolStripMenuItem3.Size = new System.Drawing.Size(241, 22);
		this._ToolStripMenuItem3.Text = "Create New Profile...";
		this._ToolStripMenuItem4.Image = OculusTrayTool.My.Resources.Resources.Icon_Edit;
		this._ToolStripMenuItem4.Name = "ToolStripMenuItem4";
		this._ToolStripMenuItem4.Size = new System.Drawing.Size(241, 22);
		this._ToolStripMenuItem4.Text = "Edit highlighted profile...";
		this._ToolStripMenuItem6.Image = OculusTrayTool.My.Resources.Resources.Icon_Edit;
		this._ToolStripMenuItem6.Name = "ToolStripMenuItem6";
		this._ToolStripMenuItem6.Size = new System.Drawing.Size(241, 22);
		this._ToolStripMenuItem6.Text = "Edit all selected...";
		this._ToolStripSeparator3.Name = "ToolStripSeparator3";
		this._ToolStripSeparator3.Size = new System.Drawing.Size(238, 6);
		this._ToolStripMenuItem5.Image = OculusTrayTool.My.Resources.Resources.Icon_Delete;
		this._ToolStripMenuItem5.Name = "ToolStripMenuItem5";
		this._ToolStripMenuItem5.Size = new System.Drawing.Size(241, 22);
		this._ToolStripMenuItem5.Text = "Remove highlighted Profile";
		this._RemoveAllSelectedProfilesToolStripMenuItem.Image = OculusTrayTool.My.Resources.Resources.Icon_Delete;
		this._RemoveAllSelectedProfilesToolStripMenuItem.Name = "RemoveAllSelectedProfilesToolStripMenuItem";
		this._RemoveAllSelectedProfilesToolStripMenuItem.Size = new System.Drawing.Size(241, 22);
		this._RemoveAllSelectedProfilesToolStripMenuItem.Text = "Remove all selected Profiles";
		this._RemoveAllSelectedProfilesToolStripMenuItem.Visible = false;
		this._Button2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Button2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button2.Location = new System.Drawing.Point(856, 542);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(62, 25);
		this._Button2.TabIndex = 3;
		this._Button2.Text = "Close";
		this._Button2.UseVisualStyleBackColor = true;
		this._GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._GroupBox2.Controls.Add(this._Label2);
		this._GroupBox2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._GroupBox2.Location = new System.Drawing.Point(12, 12);
		this._GroupBox2.Name = "GroupBox2";
		this._GroupBox2.Size = new System.Drawing.Size(905, 79);
		this._GroupBox2.TabIndex = 10;
		this._GroupBox2.TabStop = false;
		this._Label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label2.Location = new System.Drawing.Point(12, 13);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(887, 60);
		this._Label2.TabIndex = 0;
		this._Label2.Text = "Double-click to edit, right-click for options.\r\n\r\nTip: You can select multiple profiles and use \"Edit all selected\" to change settings for all of them at once.\r\n";
		this._CheckVoiceConfirm.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._CheckVoiceConfirm.AutoSize = true;
		this._CheckVoiceConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CheckVoiceConfirm.ForeColor = System.Drawing.Color.DodgerBlue;
		this._CheckVoiceConfirm.Location = new System.Drawing.Point(12, 513);
		this._CheckVoiceConfirm.Name = "CheckVoiceConfirm";
		this._CheckVoiceConfirm.Size = new System.Drawing.Size(254, 19);
		this._CheckVoiceConfirm.TabIndex = 15;
		this._CheckVoiceConfirm.Text = "Audio confirmation when profile is applied";
		this._CheckVoiceConfirm.UseVisualStyleBackColor = true;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(12, 97);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(92, 25);
		this._Button1.TabIndex = 25;
		this._Button1.Text = "Create profile";
		this._Button1.UseVisualStyleBackColor = true;
		this._Label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label1.Location = new System.Drawing.Point(10, 542);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(112, 15);
		this._Label1.TabIndex = 26;
		this._Label1.Text = "Desktop resolution:";
		this._ComboResolution.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._ComboResolution.FormattingEnabled = true;
		this._ComboResolution.Location = new System.Drawing.Point(125, 541);
		this._ComboResolution.Name = "ComboResolution";
		this._ComboResolution.Size = new System.Drawing.Size(104, 21);
		this._ComboResolution.TabIndex = 27;
		this._Button3.Enabled = false;
		this._Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button3.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button3.Location = new System.Drawing.Point(110, 97);
		this._Button3.Name = "Button3";
		this._Button3.Size = new System.Drawing.Size(71, 25);
		this._Button3.TabIndex = 29;
		this._Button3.Text = "Edit profile";
		this._Button3.UseVisualStyleBackColor = true;
		this._DbLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
		this._DbLayoutPanel1.ColumnCount = 2;
		this._DbLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.14583f));
		this._DbLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.85417f));
		this._DbLayoutPanel1.Controls.Add(this._Label3, 0, 0);
		this._DbLayoutPanel1.Controls.Add(this._Label4, 0, 1);
		this._DbLayoutPanel1.Controls.Add(this._Label5, 0, 2);
		this._DbLayoutPanel1.Controls.Add(this._Label16, 1, 0);
		this._DbLayoutPanel1.Controls.Add(this._Label17, 1, 1);
		this._DbLayoutPanel1.Controls.Add(this._Label18, 1, 2);
		this._DbLayoutPanel1.Controls.Add(this._Label19, 1, 3);
		this._DbLayoutPanel1.Controls.Add(this._Label20, 1, 4);
		this._DbLayoutPanel1.Controls.Add(this._Label22, 1, 6);
		this._DbLayoutPanel1.Controls.Add(this._Label23, 1, 7);
		this._DbLayoutPanel1.Controls.Add(this._Label24, 1, 8);
		this._DbLayoutPanel1.Controls.Add(this._Label25, 1, 9);
		this._DbLayoutPanel1.Controls.Add(this._Label26, 1, 10);
		this._DbLayoutPanel1.Controls.Add(this._Label27, 1, 11);
		this._DbLayoutPanel1.Controls.Add(this._Label28, 1, 12);
		this._DbLayoutPanel1.Controls.Add(this._Label30, 1, 13);
		this._DbLayoutPanel1.Controls.Add(this._Label29, 0, 14);
		this._DbLayoutPanel1.Controls.Add(this._Label15, 0, 13);
		this._DbLayoutPanel1.Controls.Add(this._Label14, 0, 12);
		this._DbLayoutPanel1.Controls.Add(this._Label13, 0, 11);
		this._DbLayoutPanel1.Controls.Add(this._Label12, 0, 10);
		this._DbLayoutPanel1.Controls.Add(this._Label11, 0, 9);
		this._DbLayoutPanel1.Controls.Add(this._Label10, 0, 8);
		this._DbLayoutPanel1.Controls.Add(this._Label9, 0, 7);
		this._DbLayoutPanel1.Controls.Add(this._Label8, 0, 6);
		this._DbLayoutPanel1.Controls.Add(this._Label7, 0, 5);
		this._DbLayoutPanel1.Controls.Add(this._Label6, 0, 4);
		this._DbLayoutPanel1.Controls.Add(this._Label31, 1, 14);
		this._DbLayoutPanel1.Controls.Add(this._Label32, 0, 3);
		this._DbLayoutPanel1.Controls.Add(this._TextBox1, 1, 5);
		this._DbLayoutPanel1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._DbLayoutPanel1.Location = new System.Drawing.Point(526, 128);
		this._DbLayoutPanel1.Name = "DbLayoutPanel1";
		this._DbLayoutPanel1.RowCount = 15;
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.845564f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.297919f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.681271f));
		this._DbLayoutPanel1.Size = new System.Drawing.Size(391, 379);
		this._DbLayoutPanel1.TabIndex = 0;
		this._Label3.AutoSize = true;
		this._Label3.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label3.Location = new System.Drawing.Point(4, 1);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(153, 24);
		this._Label3.TabIndex = 0;
		this._Label3.Text = "Game name";
		this._Label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label4.AutoSize = true;
		this._Label4.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label4.Location = new System.Drawing.Point(4, 26);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(153, 24);
		this._Label4.TabIndex = 1;
		this._Label4.Text = "Super Sampling";
		this._Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label5.AutoSize = true;
		this._Label5.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label5.Location = new System.Drawing.Point(4, 51);
		this._Label5.Name = "Label5";
		this._Label5.Size = new System.Drawing.Size(153, 24);
		this._Label5.TabIndex = 2;
		this._Label5.Text = "ASW Mode";
		this._Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label16.AutoSize = true;
		this._Label16.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label16.Location = new System.Drawing.Point(164, 1);
		this._Label16.Name = "Label16";
		this._Label16.Size = new System.Drawing.Size(223, 24);
		this._Label16.TabIndex = 13;
		this._Label16.Text = "Label16";
		this._Label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label16.Visible = false;
		this._Label17.AutoSize = true;
		this._Label17.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label17.Location = new System.Drawing.Point(164, 26);
		this._Label17.Name = "Label17";
		this._Label17.Size = new System.Drawing.Size(223, 24);
		this._Label17.TabIndex = 14;
		this._Label17.Text = "Label17";
		this._Label17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label17.Visible = false;
		this._Label18.AutoSize = true;
		this._Label18.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label18.Location = new System.Drawing.Point(164, 51);
		this._Label18.Name = "Label18";
		this._Label18.Size = new System.Drawing.Size(223, 24);
		this._Label18.TabIndex = 15;
		this._Label18.Text = "Label18";
		this._Label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label18.Visible = false;
		this._Label19.AutoSize = true;
		this._Label19.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label19.Location = new System.Drawing.Point(164, 76);
		this._Label19.Name = "Label19";
		this._Label19.Size = new System.Drawing.Size(223, 24);
		this._Label19.TabIndex = 16;
		this._Label19.Text = "Label19";
		this._Label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label19.Visible = false;
		this._Label20.AutoSize = true;
		this._Label20.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label20.Location = new System.Drawing.Point(164, 101);
		this._Label20.Name = "Label20";
		this._Label20.Size = new System.Drawing.Size(223, 24);
		this._Label20.TabIndex = 17;
		this._Label20.Text = "Label20";
		this._Label20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label20.Visible = false;
		this._Label22.AutoSize = true;
		this._Label22.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label22.Location = new System.Drawing.Point(164, 151);
		this._Label22.Name = "Label22";
		this._Label22.Size = new System.Drawing.Size(223, 24);
		this._Label22.TabIndex = 19;
		this._Label22.Text = "Label22";
		this._Label22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label22.Visible = false;
		this._Label23.AutoSize = true;
		this._Label23.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label23.Location = new System.Drawing.Point(164, 176);
		this._Label23.Name = "Label23";
		this._Label23.Size = new System.Drawing.Size(223, 24);
		this._Label23.TabIndex = 20;
		this._Label23.Text = "Label23";
		this._Label23.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label23.Visible = false;
		this._Label24.AutoSize = true;
		this._Label24.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label24.Location = new System.Drawing.Point(164, 201);
		this._Label24.Name = "Label24";
		this._Label24.Size = new System.Drawing.Size(223, 24);
		this._Label24.TabIndex = 21;
		this._Label24.Text = "Label24";
		this._Label24.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label24.Visible = false;
		this._Label25.AutoSize = true;
		this._Label25.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label25.Location = new System.Drawing.Point(164, 226);
		this._Label25.Name = "Label25";
		this._Label25.Size = new System.Drawing.Size(223, 24);
		this._Label25.TabIndex = 22;
		this._Label25.Text = "Label25";
		this._Label25.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label25.Visible = false;
		this._Label26.AutoSize = true;
		this._Label26.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label26.Location = new System.Drawing.Point(164, 251);
		this._Label26.Name = "Label26";
		this._Label26.Size = new System.Drawing.Size(223, 24);
		this._Label26.TabIndex = 23;
		this._Label26.Text = "Label26";
		this._Label26.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label26.Visible = false;
		this._Label27.AutoSize = true;
		this._Label27.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label27.Location = new System.Drawing.Point(164, 276);
		this._Label27.Name = "Label27";
		this._Label27.Size = new System.Drawing.Size(223, 24);
		this._Label27.TabIndex = 24;
		this._Label27.Text = "Label27";
		this._Label27.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label27.Visible = false;
		this._Label28.AutoSize = true;
		this._Label28.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label28.Location = new System.Drawing.Point(164, 301);
		this._Label28.Name = "Label28";
		this._Label28.Size = new System.Drawing.Size(223, 22);
		this._Label28.TabIndex = 25;
		this._Label28.Text = "Label28";
		this._Label28.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label28.Visible = false;
		this._Label30.AutoSize = true;
		this._Label30.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label30.Location = new System.Drawing.Point(164, 324);
		this._Label30.Name = "Label30";
		this._Label30.Size = new System.Drawing.Size(223, 24);
		this._Label30.TabIndex = 27;
		this._Label30.Text = "Label30";
		this._Label30.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label30.Visible = false;
		this._Label29.AutoSize = true;
		this._Label29.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label29.Location = new System.Drawing.Point(4, 349);
		this._Label29.Name = "Label29";
		this._Label29.Size = new System.Drawing.Size(153, 29);
		this._Label29.TabIndex = 26;
		this._Label29.Text = "Enabled";
		this._Label29.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label15.AutoSize = true;
		this._Label15.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label15.Location = new System.Drawing.Point(4, 324);
		this._Label15.Name = "Label15";
		this._Label15.Size = new System.Drawing.Size(153, 24);
		this._Label15.TabIndex = 12;
		this._Label15.Text = "Offset MipMap Bias";
		this._Label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label14.AutoSize = true;
		this._Label14.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label14.Location = new System.Drawing.Point(4, 301);
		this._Label14.Name = "Label14";
		this._Label14.Size = new System.Drawing.Size(153, 22);
		this._Label14.TabIndex = 11;
		this._Label14.Text = "Force MipMap Generation";
		this._Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label13.AutoSize = true;
		this._Label13.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label13.Location = new System.Drawing.Point(4, 276);
		this._Label13.Name = "Label13";
		this._Label13.Size = new System.Drawing.Size(153, 24);
		this._Label13.TabIndex = 10;
		this._Label13.Text = "FoV";
		this._Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label12.AutoSize = true;
		this._Label12.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label12.Location = new System.Drawing.Point(4, 251);
		this._Label12.Name = "Label12";
		this._Label12.Size = new System.Drawing.Size(153, 24);
		this._Label12.TabIndex = 9;
		this._Label12.Text = "Comment";
		this._Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label11.AutoSize = true;
		this._Label11.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label11.Location = new System.Drawing.Point(4, 226);
		this._Label11.Name = "Label11";
		this._Label11.Size = new System.Drawing.Size(153, 24);
		this._Label11.TabIndex = 8;
		this._Label11.Text = "Adaptive GPU";
		this._Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label10.AutoSize = true;
		this._Label10.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label10.Location = new System.Drawing.Point(4, 201);
		this._Label10.Name = "Label10";
		this._Label10.Size = new System.Drawing.Size(153, 24);
		this._Label10.TabIndex = 7;
		this._Label10.Text = "Mirror";
		this._Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label9.AutoSize = true;
		this._Label9.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label9.Location = new System.Drawing.Point(4, 176);
		this._Label9.Name = "Label9";
		this._Label9.Size = new System.Drawing.Size(153, 24);
		this._Label9.TabIndex = 6;
		this._Label9.Text = "CPU Delay";
		this._Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label8.AutoSize = true;
		this._Label8.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label8.Location = new System.Drawing.Point(4, 151);
		this._Label8.Name = "Label8";
		this._Label8.Size = new System.Drawing.Size(153, 24);
		this._Label8.TabIndex = 5;
		this._Label8.Text = "ASW Delay";
		this._Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label7.AutoSize = true;
		this._Label7.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label7.Location = new System.Drawing.Point(4, 126);
		this._Label7.Name = "Label7";
		this._Label7.Size = new System.Drawing.Size(153, 24);
		this._Label7.TabIndex = 4;
		this._Label7.Text = "Path";
		this._Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label6.AutoSize = true;
		this._Label6.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label6.Location = new System.Drawing.Point(4, 101);
		this._Label6.Name = "Label6";
		this._Label6.Size = new System.Drawing.Size(153, 24);
		this._Label6.TabIndex = 3;
		this._Label6.Text = "CPU Priority";
		this._Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label31.AutoSize = true;
		this._Label31.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label31.Location = new System.Drawing.Point(164, 349);
		this._Label31.Name = "Label31";
		this._Label31.Size = new System.Drawing.Size(223, 29);
		this._Label31.TabIndex = 28;
		this._Label31.Text = "Label31";
		this._Label31.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._Label31.Visible = false;
		this._Label32.AutoSize = true;
		this._Label32.Dock = System.Windows.Forms.DockStyle.Fill;
		this._Label32.Location = new System.Drawing.Point(4, 76);
		this._Label32.Name = "Label32";
		this._Label32.Size = new System.Drawing.Size(153, 24);
		this._Label32.TabIndex = 29;
		this._Label32.Text = "Detection Method";
		this._Label32.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this._TextBox1.Dock = System.Windows.Forms.DockStyle.Fill;
		this._TextBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._TextBox1.Location = new System.Drawing.Point(164, 129);
		this._TextBox1.Name = "TextBox1";
		this._TextBox1.Size = new System.Drawing.Size(223, 13);
		this._TextBox1.TabIndex = 30;
		this._TextBox1.Visible = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
		base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(930, 574);
		base.Controls.Add(this._DbLayoutPanel1);
		base.Controls.Add(this._Button3);
		base.Controls.Add(this._ComboResolution);
		base.Controls.Add(this._Label1);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._CheckVoiceConfirm);
		base.Controls.Add(this._GroupBox2);
		base.Controls.Add(this._Button2);
		base.Controls.Add(this._ListView1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		this.MinimumSize = new System.Drawing.Size(946, 613);
		base.Name = "frmProfiles";
		base.ShowIcon = false;
		base.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Profiles";
		this._ContextMenuStrip1.ResumeLayout(false);
		this._GroupBox2.ResumeLayout(false);
		this._DbLayoutPanel1.ResumeLayout(false);
		this._DbLayoutPanel1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void scan_FormClosing(object sender, FormClosingEventArgs e)
	{
		MySettingsProperty.Settings.ScanDialogSize = Size;
		MySettingsProperty.Settings.ScanWindowLocation = Location;
		MySettingsProperty.Settings.Save();
		if (e.CloseReason == CloseReason.UserClosing)
		{
			Hide();
			e.Cancel = true;
		}
	}

	private void scan_Load(object sender, EventArgs e)
	{
		SetDoubleBuffered(ListView1);
		Size = MySettingsProperty.Settings.ScanDialogSize;
		rs.FindAllControls(this);
		rs.ResizeAllControls(this, MyProject.Forms.FrmMain.TrackBar1.Value);
		if (MySettingsProperty.Settings.ScanWindowLocation != default(Point))
		{
			if (Globals.dbg)
			{
				Log.WriteToLog("Setting Profiles GUI location to " + MySettingsProperty.Settings.ScanWindowLocation.ToString());
			}
			Location = MySettingsProperty.Settings.ScanWindowLocation;
		}
		else
		{
			CenterToScreen();
			MySettingsProperty.Settings.ScanWindowLocation = Location;
			MySettingsProperty.Settings.Save();
		}
		if ((Location.X < 0) | (Location.Y < 0))
		{
			if (Globals.dbg)
			{
				Log.WriteToLog("Profiles GUI location has negative number, adjusting");
			}
			CenterToScreen();
			MySettingsProperty.Settings.ScanWindowLocation = Location;
			MySettingsProperty.Settings.Save();
		}
		ListView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
		ListView1.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
		Show();
		ComboResolution.Focus();
	}

	private bool FindItem(ListView.ListViewItemCollection ItemList, int ColumnIndex, string SearchString)
	{
		foreach (ListViewItem Item in ItemList)
		{
			if (Operators.CompareString(Item.SubItems[ColumnIndex].Text, SearchString, TextCompare: false) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		MySettingsProperty.Settings.ProfilesWindowLocation = Location;
		MySettingsProperty.Settings.ProfilesWindowSize = Size;
		MySettingsProperty.Settings.Save();
		Hide();
	}

	public static void SetDoubleBuffered(Control control)
	{
		typeof(Control).InvokeMember("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.SetProperty, null, control, new object[1] { true });
	}

	private void DeleteProfile()
	{
		if (ListView1.SelectedItems.Count <= 0)
		{
			return;
		}
		foreach (ListViewItem selectedItem in ListView1.SelectedItems)
		{
			if (Interaction.MsgBox("Remove profile for '" + selectedItem.Text.Replace(" *", "") + "'?", MsgBoxStyle.YesNo | MsgBoxStyle.Question, "Confirm") == MsgBoxResult.Yes)
			{
				OTTDB.RemoveProfile(TextBox1.Text);
				ListView1.Items.Clear();
				OTTDB.GetProfiles();
				if (OTTDB.numWMI > 0)
				{
					MyProject.Forms.FrmMain.CreateWatcher();
				}
				if (OTTDB.numTimer > 0)
				{
					MyProject.Forms.FrmMain.pTimer.Start();
				}
			}
		}
		MyProject.Forms.frmCreateEditProfile.ComboBox1.Items.Clear();
		if (Directory.Exists(MyProject.Forms.FrmMain.OculusPath.TrimEnd('\\') + "\\CoreData\\Manifests"))
		{
			GetGames.GetThirdPartyApps(MyProject.Forms.FrmMain.OculusPath.TrimEnd('\\') + "\\CoreData\\Manifests");
		}
		if (Operators.CompareString(MySettingsProperty.Settings.LibraryPath, "", TextCompare: false) == 0)
		{
			return;
		}
		string[] array = Strings.Split(MySettingsProperty.Settings.LibraryPath, ",");
		foreach (string text in array)
		{
			if (Directory.Exists(text.TrimEnd('\\') + "\\Manifests"))
			{
				GetGames.GetFiles(text.TrimEnd('\\') + "\\Manifests");
			}
			if (Directory.Exists(text.TrimEnd('\\') + "\\CoreData\\Manifests"))
			{
				GetGames.GetThirdPartyApps(text.TrimEnd('\\') + "\\CoreData\\Manifests");
			}
		}
	}

	private void CheckVoiceConfirm_CheckedChanged(object sender, EventArgs e)
	{
		if (!GetConfig.IsReading)
		{
			if (CheckVoiceConfirm.Checked)
			{
				MySettingsProperty.Settings.VoiceConfirmProfile = true;
			}
			else
			{
				MySettingsProperty.Settings.VoiceConfirmProfile = false;
			}
			MySettingsProperty.Settings.Save();
		}
	}

	private void ContextMenuStrip1_Opening(object sender, CancelEventArgs e)
	{
		if ((ListView1.SelectedItems.Count > 0) | (ListView1.CheckedItems.Count <= 1))
		{
			ToolStripMenuItem1.Enabled = true;
			ToolStripMenuItem2.Enabled = true;
			ToolStripMenuItem3.Enabled = false;
			ToolStripMenuItem4.Enabled = true;
			ToolStripMenuItem5.Enabled = true;
			ToolStripMenuItem6.Enabled = false;
			LaunchAppToolStripMenuItem.Enabled = true;
			LaunchAppWithOptionsToolStripMenuItem.Enabled = true;
			RemoveAllSelectedProfilesToolStripMenuItem.Enabled = false;
		}
		else
		{
			ToolStripMenuItem1.Enabled = false;
			ToolStripMenuItem2.Enabled = false;
			ToolStripMenuItem3.Enabled = true;
			ToolStripMenuItem4.Enabled = false;
			ToolStripMenuItem5.Enabled = false;
			LaunchAppToolStripMenuItem.Enabled = false;
			LaunchAppWithOptionsToolStripMenuItem.Enabled = false;
			RemoveAllSelectedProfilesToolStripMenuItem.Enabled = false;
		}
		if (ListView1.CheckedItems.Count > 1)
		{
			ToolStripMenuItem1.Enabled = false;
			ToolStripMenuItem2.Enabled = false;
			ToolStripMenuItem3.Enabled = false;
			ToolStripMenuItem4.Enabled = false;
			ToolStripMenuItem5.Enabled = false;
			ToolStripMenuItem6.Enabled = true;
			LaunchAppToolStripMenuItem.Enabled = false;
			LaunchAppWithOptionsToolStripMenuItem.Enabled = false;
			RemoveAllSelectedProfilesToolStripMenuItem.Enabled = true;
		}
	}

	private void ListView1_DoubleClick(object sender, EventArgs e)
	{
		selectedItem = ListView1.SelectedItems[0].Index;
		foreach (ListViewItem checkedItem in ListView1.CheckedItems)
		{
			checkedItem.Checked = false;
		}
		ShowEdit();
	}

	private void ToolStripMenuItem3_Click(object sender, EventArgs e)
	{
		ShowCreate();
	}

	private void ShowEdit()
	{
		try
		{
			string[] array = Strings.Split(Conversions.ToString(ListView1.SelectedItems[0].Tag), ",");
			MyProject.Forms.frmCreateEditProfile.TextDisplayName.Text = array[0];
			MyProject.Forms.frmCreateEditProfile.ComboSS.Text = array[1];
			MyProject.Forms.frmCreateEditProfile.ComboASW.Text = array[2];
			MyProject.Forms.frmCreateEditProfile.ComboCPU.Text = array[4];
			MyProject.Forms.frmCreateEditProfile.ComboMethod.Text = array[3];
			MyProject.Forms.frmCreateEditProfile.pLaunchfile = Path.GetFileName(array[5]);
			MyProject.Forms.frmCreateEditProfile.pPath = array[5];
			MyProject.Forms.frmCreateEditProfile.TextBoxPath.Text = array[5];
			if (!File.Exists(array[5]))
			{
				MyProject.Forms.frmCreateEditProfile.TextBoxPath.BackColor = Color.LightCoral;
				ToolTip1.SetToolTip(MyProject.Forms.frmCreateEditProfile.TextBoxPath, "Path not found!");
			}
			else
			{
				MyProject.Forms.frmCreateEditProfile.TextBoxPath.BackColor = Color.White;
				ToolTip1.SetToolTip(MyProject.Forms.frmCreateEditProfile.TextBoxPath, "");
			}
			MyProject.Forms.frmCreateEditProfile.NumericUpDown1.Value = new decimal(Conversions.ToInteger(array[6]));
			MyProject.Forms.frmCreateEditProfile.NumericUpDown2.Value = new decimal(Conversions.ToInteger(array[7]));
			MyProject.Forms.frmCreateEditProfile.ComboMirror.Text = array[8];
			MyProject.Forms.frmCreateEditProfile.ComboAGPS.Text = array[9];
			MyProject.Forms.frmCreateEditProfile.TextBoxComment.Text = array[10];
			string[] array2 = Strings.Split(array[11]);
			MyProject.Forms.frmCreateEditProfile.NumericUpDown3.Value = new decimal(Conversions.ToDouble(array2[0]));
			MyProject.Forms.frmCreateEditProfile.NumericUpDown4.Value = new decimal(Conversions.ToDouble(array2[1]));
			MyProject.Forms.frmCreateEditProfile.ComboBox8.Text = array[12];
			MyProject.Forms.frmCreateEditProfile.ComboBox9.Text = array[13];
			MyProject.Forms.frmCreateEditProfile.ComboBoxEnabled.Text = array[14];
			MyProject.Forms.frmCreateEditProfile.TextDisplayName.Visible = true;
			MyProject.Forms.frmCreateEditProfile.ComboBox1.Visible = false;
			MyProject.Forms.frmCreateEditProfile.TopMost = true;
			MyProject.Forms.frmCreateEditProfile.isEdit = true;
			MyProject.Forms.frmCreateEditProfile.Button1.Enabled = true;
			MyProject.Forms.frmCreateEditProfile.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("ShowEdit: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowCreate()
	{
		try
		{
			MyProject.Forms.frmCreateEditProfile.ComboBox1.Items.Clear();
			MyProject.Forms.frmCreateEditProfile.TextDisplayName.Visible = false;
			MyProject.Forms.frmCreateEditProfile.ComboBox1.Visible = true;
			MyProject.Forms.frmCreateEditProfile.ComboBox1.DisplayMember = "Name";
			MyProject.Forms.frmCreateEditProfile.ComboBox1.ValueMember = "Info";
			MyProject.Forms.frmCreateEditProfile.ComboSS.Text = MyProject.Forms.FrmMain.ComboSSstart.Text;
			MyProject.Forms.frmCreateEditProfile.ComboASW.Text = MyProject.Forms.FrmMain.ComboBox1.Text;
			MyProject.Forms.frmCreateEditProfile.ComboCPU.SelectedIndex = 0;
			MyProject.Forms.frmCreateEditProfile.ComboMethod.SelectedIndex = 0;
			MyProject.Forms.frmCreateEditProfile.NumericUpDown1.Value = 5m;
			MyProject.Forms.frmCreateEditProfile.NumericUpDown2.Value = 5m;
			MyProject.Forms.frmCreateEditProfile.ComboMirror.SelectedIndex = 0;
			MyProject.Forms.frmCreateEditProfile.ComboAGPS.Text = MyProject.Forms.FrmMain.ComboBox5.Text;
			MyProject.Forms.frmCreateEditProfile.NumericUpDown3.Value = MyProject.Forms.FrmMain.NumericFOVh.Value;
			MyProject.Forms.frmCreateEditProfile.NumericUpDown4.Value = MyProject.Forms.FrmMain.NumericFOVv.Value;
			MyProject.Forms.frmCreateEditProfile.ComboBox8.Text = MyProject.Forms.FrmMain.ComboBox8.Text;
			MyProject.Forms.frmCreateEditProfile.ComboBox9.Text = MyProject.Forms.FrmMain.ComboBox9.Text;
			MyProject.Forms.frmCreateEditProfile.ComboBoxEnabled.Text = "Yes";
			foreach (KeyValuePair<string, string> game in GameList)
			{
				MyProject.Forms.frmCreateEditProfile.ComboBox1.Items.Add(new frmCreateEditProfile.GameItem(game.Key, game.Value));
			}
			if (MyProject.Forms.frmCreateEditProfile.ComboBox1.Items.Count > 0)
			{
				MyProject.Forms.frmCreateEditProfile.ComboBox1.Items.Add("- All Games & Apps -");
			}
			MyProject.Forms.frmCreateEditProfile.ShowDialog();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("ShowCreate: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ToolStripMenuItem4_Click(object sender, EventArgs e)
	{
		selectedItem = ListView1.SelectedItems[0].Index;
		ShowEdit();
	}

	private void ToolStripMenuItem5_Click(object sender, EventArgs e)
	{
		DeleteProfile();
	}

	private void ContextMenuStrip1_MouseLeave(object sender, EventArgs e)
	{
		ContextMenuStrip1.Close();
		ListView1.Focus();
	}

	private void ListView1_MouseMove(object sender, MouseEventArgs e)
	{
		if (ListView1.CheckedItems.Count != 0)
		{
			return;
		}
		ListViewItem itemAt = ListView1.GetItemAt(e.X, e.Y);
		foreach (ListViewItem item in ListView1.Items)
		{
			if (item != itemAt)
			{
				item.Selected = false;
			}
		}
		if (itemAt != null)
		{
			itemAt.Selected = true;
		}
	}

	private void LaunchAppToolStripMenuItem_Click(object sender, EventArgs e)
	{
		LaunchApp();
	}

	private void LaunchApp()
	{
		checked
		{
			try
			{
				string value = "";
				string text = "";
				string text2 = "";
				if (GetGames.manifesDictionary.TryGetValue(ListView1.SelectedItems[0].Text, out value))
				{
					if (File.Exists(value))
					{
						List<string> list = new List<string>();
						list = GetAppInfo(value, "");
						int num = list.Count - 1;
						for (int i = 0; i <= num; i++)
						{
							text = list[0];
							text2 = list[1];
						}
						if ((Operators.CompareString(text, "", TextCompare: false) != 0) & File.Exists(text))
						{
							MyProject.Forms.FrmMain.ManualStart = true;
							if (!MyProject.Forms.FrmMain.HomeIsRunning)
							{
								RunCommand.StartHome();
							}
							Thread.Sleep(3000);
							if (MyProject.Forms.frmLibrary.ManualStartProfiles.ContainsKey(text.ToLower()))
							{
								Log.WriteToLog("Applying profile for " + OTTDB.GetDisplayName(text));
								ApplyProfile(text.TrimStart().TrimEnd());
							}
							else
							{
								Log.WriteToLog("No profile found for '" + text + "'");
								FrmMain.fmain.AddToListboxAndScroll("No profile found for '" + text + "'");
							}
							if (Operators.CompareString(text2, "", TextCompare: false) != 0)
							{
								Log.WriteToLog("Launching " + ListView1.SelectedItems[0].Text + " (" + text.TrimStart().TrimEnd() + text2.TrimStart().TrimEnd() + ")");
							}
							else
							{
								Log.WriteToLog("Launching " + ListView1.SelectedItems[0].Text + " (" + text.TrimStart().TrimEnd() + ")");
							}
							Process.Start(text, text2);
						}
					}
				}
				else
				{
					text = TextBox1.Text;
					if (File.Exists(text))
					{
						MyProject.Forms.FrmMain.ManualStart = true;
						if (!MyProject.Forms.FrmMain.HomeIsRunning)
						{
							RunCommand.StartHome();
						}
						Thread.Sleep(3000);
						Log.WriteToLog("Applying profile for " + OTTDB.GetDisplayName(text));
						ApplyProfile(text.TrimStart().TrimEnd());
						Log.WriteToLog("Launching " + ListView1.SelectedItems[0].Text);
						Log.WriteToLog(" -> " + text.TrimStart().TrimEnd());
						Process.Start(text, text2);
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Log.WriteToLog("LaunchApp(): " + ex2.Message);
				Interaction.MsgBox("Could not launch app: " + ex2.Message);
				ProjectData.ClearProjectError();
			}
			if (Globals.dbg)
			{
				Log.WriteToLog("Adding backgroundworker AppWatchWorker");
			}
			BackgroundWorker backgroundWorker = new BackgroundWorker();
			backgroundWorker.DoWork += MyProject.Forms.FrmMain.AppWork;
			backgroundWorker.RunWorkerAsync();
			if (Globals.dbg)
			{
				Log.WriteToLog("Worker started");
			}
		}
	}

	private void ApplyProfile(string appName)
	{
		string value = "";
		checked
		{
			if (MyProject.Forms.frmLibrary.ManualStartProfiles.TryGetValue(appName.ToLower(), out value))
			{
				Thread thread = new Thread([SpecialName] () =>
				{
					RunCommand.Run_debug_tool(value);
				});
				thread.Start();
				string value2 = "";
				if (MyProject.Forms.FrmMain.profileAGPS.TryGetValue(appName.ToLower(), out value2))
				{
					if (Operators.CompareString(value2, "0", TextCompare: false) == 0)
					{
						Thread thread2 = new Thread([SpecialName] () =>
						{
							RunCommand.Run_debug_tool_agps("false");
						});
						thread2.Start();
					}
					else
					{
						Thread thread3 = new Thread([SpecialName] () =>
						{
							RunCommand.Run_debug_tool_agps("true");
						});
						thread3.Start();
					}
				}
				if (MySettingsProperty.Settings.VoiceConfirmProfile)
				{
					Thread thread4 = new Thread([SpecialName] () =>
					{
						MyProject.Computer.Audio.Play(Application.StartupPath + "\\Sounds\\gamelaunchdetected.wav");
					});
					thread4.Start();
				}
				MyProject.Forms.FrmMain.runningApp = appName;
				string displayName = OTTDB.GetDisplayName(appName);
				MyProject.Forms.FrmMain.runningapp_displayname = OTTDB.GetDisplayName(appName);
				Log.WriteToLog("Manual game launch detected: " + displayName + " (" + appName + ")");
				Log.WriteToLog(displayName + ": Super Sampling @ " + value);
				if (Globals.dbg)
				{
					Log.WriteToLog(MyProject.Forms.FrmMain.runningApp + ": Super Sampling @ " + value);
				}
				FrmMain.fmain.AddToListboxAndScroll(displayName + ": Super Sampling @ " + value);
				string value3 = "";
				if (MyProject.Forms.FrmMain.profileAswDelay.TryGetValue(MyProject.Forms.FrmMain.runningApp, out value3))
				{
					System.Timers.Timer timer = new System.Timers.Timer();
					timer.AutoReset = false;
					timer.Interval = Conversions.ToInteger(value3) * 1000;
					timer.Elapsed += MyProject.Forms.FrmMain.ApplyAswTick;
					timer.Start();
					Log.WriteToLog(MyProject.Forms.FrmMain.runningapp_displayname + ": Applying ASW setting in " + value3 + " seconds");
					FrmMain.fmain.AddToListboxAndScroll(MyProject.Forms.FrmMain.runningapp_displayname + ": Applying ASW setting in " + value3 + " seconds");
				}
				string value4 = "";
				if (MyProject.Forms.FrmMain.profileCpuDelay.TryGetValue(MyProject.Forms.FrmMain.runningApp, out value4))
				{
					System.Timers.Timer timer2 = new System.Timers.Timer();
					timer2.AutoReset = false;
					timer2.Interval = Conversions.ToInteger(value4) * 1000;
					timer2.Elapsed += MyProject.Forms.FrmMain.ApplyCpuPrioTick;
					timer2.Start();
					Log.WriteToLog(MyProject.Forms.FrmMain.runningapp_displayname + ": Applying CPU Priority in " + value4 + " seconds");
					FrmMain.fmain.AddToListboxAndScroll(MyProject.Forms.FrmMain.runningapp_displayname + ": Applying CPU Priority in " + value4 + " seconds");
				}
			}
			else
			{
				Log.WriteToLog("No profile found for '" + appName + "'");
			}
		}
	}

	private List<string> GetAppInfo(string jFile, string customParms)
	{
		List<string> list = new List<string>();
		string text = "";
		string text2 = "";
		string json = File.ReadAllText(jFile);
		JObject jObject = (JObject)JToken.Parse(json);
		string text3 = (string)jObject.SelectToken("canonicalName");
		string text4 = ((string)jObject.SelectToken("launchFile")).Replace("\\\\", "\\").Replace("/", "\\");
		text2 = ((Operators.CompareString(customParms, "", TextCompare: false) != 0) ? customParms : ((string)jObject.SelectToken("launchParameters")));
		text = text4.Replace("\\\\", "\\").Replace("/", "\\");
		string[] array = Strings.Split(MySettingsProperty.Settings.LibraryPath, ",");
		string[] array2 = array;
		foreach (string text5 in array2)
		{
			if (File.Exists(text5 + "\\Software\\" + text3 + "\\" + text4))
			{
				text = text5 + "\\Software\\" + text3 + "\\" + text4;
				break;
			}
		}
		list.Add(text);
		list.Add(text2);
		return list;
	}

	private void LaunchAppWithOptionsToolStripMenuItem_Click(object sender, EventArgs e)
	{
		string value = "";
		string text = "";
		string text2 = "";
		checked
		{
			if (GetGames.manifesDictionary.TryGetValue(ListView1.SelectedItems[0].Text, out value))
			{
				if (File.Exists(value))
				{
					List<string> list = new List<string>();
					list = GetAppInfo(value, "");
					int num = list.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						text = list[0];
						text2 = list[1];
					}
					MyProject.Forms.frmLaunchOptions.TextBox1.Text = text2;
					MyProject.Forms.frmLaunchOptions.ShowDialog();
					if (MyProject.Forms.frmLaunchOptions.optionsCanceled)
					{
						return;
					}
					if (Operators.CompareString(MyProject.Forms.frmLaunchOptions.TextBox1.Text, "", TextCompare: false) != 0)
					{
						text2 = text2 + " " + MyProject.Forms.frmLaunchOptions.TextBox1.Text;
					}
					if ((Operators.CompareString(text, "", TextCompare: false) != 0) & File.Exists(text))
					{
						MyProject.Forms.FrmMain.ManualStart = true;
						if (!MyProject.Forms.FrmMain.HomeIsRunning)
						{
							RunCommand.StartHome();
						}
						Thread.Sleep(3000);
						if (MyProject.Forms.frmLibrary.ManualStartProfiles.ContainsKey(text.ToLower()))
						{
							Log.WriteToLog("Applying profile for " + OTTDB.GetDisplayName(text));
							FrmMain.fmain.AddToListboxAndScroll("Applying profile for " + OTTDB.GetDisplayName(text));
							ApplyProfile(text.TrimStart().TrimEnd());
						}
						else
						{
							Log.WriteToLog("No profile found for '" + text + "'");
							FrmMain.fmain.AddToListboxAndScroll("No profile found for '" + text + "'");
						}
						FrmMain.fmain.AddToListboxAndScroll("Launching " + ListView1.SelectedItems[0].Text + " with params '" + text2.TrimStart().TrimEnd() + "'");
						if (Operators.CompareString(text2, "", TextCompare: false) != 0)
						{
							Log.WriteToLog("Launching " + ListView1.SelectedItems[0].Text + " (" + text.TrimStart().TrimEnd() + text2.TrimStart().TrimEnd() + ")");
						}
						else
						{
							Log.WriteToLog("Launching " + ListView1.SelectedItems[0].Text + " (" + text.TrimStart().TrimEnd() + ")");
						}
						Process.Start(text, text2);
					}
				}
			}
			else
			{
				text = TextBox1.Text;
				if (File.Exists(text))
				{
					MyProject.Forms.FrmMain.ManualStart = true;
					if (!MyProject.Forms.FrmMain.HomeIsRunning)
					{
						RunCommand.StartHome();
					}
					Thread.Sleep(3000);
					Log.WriteToLog("Applying profile for " + OTTDB.GetDisplayName(text));
					ApplyProfile(text.TrimStart().TrimEnd());
					Log.WriteToLog("Launching " + ListView1.SelectedItems[0].Text);
					Log.WriteToLog(" -> " + text.TrimStart().TrimEnd());
					Process.Start(text, text2);
				}
			}
			if (Globals.dbg)
			{
				Log.WriteToLog("Adding backgroundworker AppWatchWorker");
			}
			BackgroundWorker backgroundWorker = new BackgroundWorker();
			backgroundWorker.DoWork += MyProject.Forms.FrmMain.AppWork;
			backgroundWorker.RunWorkerAsync();
			if (Globals.dbg)
			{
				Log.WriteToLog("Worker started");
			}
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		ShowCreate();
	}

	private void ToolStripMenuItem6_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmEditAllSelected.NumericUpDown1.Text = "";
		MyProject.Forms.frmEditAllSelected.NumericUpDown2.Text = "";
		MyProject.Forms.frmEditAllSelected.ComboSS.Text = "";
		MyProject.Forms.frmEditAllSelected.ComboASW.Text = "";
		MyProject.Forms.frmEditAllSelected.ComboCPU.Text = "";
		MyProject.Forms.frmEditAllSelected.ComboMethod.Text = "";
		MyProject.Forms.frmEditAllSelected.ComboMirror.Text = "";
		MyProject.Forms.frmEditAllSelected.ComboAGPS.Text = "";
		MyProject.Forms.frmEditAllSelected.TextBoxComment.Text = "";
		MyProject.Forms.frmEditAllSelected.ShowDialog();
	}

	private void ListView1_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
	{
		if (e.ColumnIndex == 0)
		{
			cck = new CheckBox
			{
				Text = "",
				Visible = true
			};
			e.DrawBackground();
			cck.BackColor = Color.Transparent;
			cck.UseVisualStyleBackColor = true;
			cck.SetBounds(e.Bounds.X, e.Bounds.Y, cck.GetPreferredSize(new Size(e.Bounds.Width, e.Bounds.Height)).Width, cck.GetPreferredSize(new Size(e.Bounds.Width, e.Bounds.Height)).Width);
			cck.Size = new Size(checked(cck.GetPreferredSize(new Size(e.Bounds.Width - 1, e.Bounds.Height)).Width + 1), e.Bounds.Height);
			cck.Location = new Point(4, 2);
			ListView1.Controls.Add(cck);
			cck.Show();
			cck.BringToFront();
			e.DrawText(TextFormatFlags.VerticalCenter);
			cck.CheckedChanged += theCheckboxInHeader_CheckChanged;
		}
		else
		{
			e.DrawDefault = true;
		}
	}

	private void ListView1_DrawItem(object sender, DrawListViewItemEventArgs e)
	{
		e.DrawDefault = true;
	}

	private void ListView1_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
	{
		e.DrawDefault = true;
	}

	private void theCheckboxInHeader_CheckChanged(object sender, EventArgs e)
	{
		if (ListView1.Items.Count <= 0)
		{
			return;
		}
		if (cck.Checked)
		{
			foreach (ListViewItem item in ListView1.Items)
			{
				item.Checked = true;
			}
			return;
		}
		if (cck.Checked)
		{
			return;
		}
		foreach (ListViewItem item2 in ListView1.Items)
		{
			item2.Checked = false;
		}
	}

	private void ComboResolution_SelectedIndexChanged(object sender, EventArgs e)
	{
		MySettingsProperty.Settings.DesktopResolution = Conversions.ToString(ComboResolution.SelectedItem);
		MySettingsProperty.Settings.Save();
	}

	private void ListView1_MouseHover(object sender, EventArgs e)
	{
		ListView1.Refresh();
	}

	private void ListView1_Click(object sender, EventArgs e)
	{
		if (ListView1.SelectedItems.Count > 0)
		{
			string[] array = Strings.Split(Conversions.ToString(ListView1.SelectedItems[0].Tag), ",");
			Label16.Text = array[0];
			Label17.Text = array[1];
			Label18.Text = array[2];
			Label19.Text = array[3];
			Label20.Text = array[4];
			TextBox1.Text = array[5];
			Label22.Text = array[6] + " seconds";
			Label23.Text = array[7] + " seconds";
			Label24.Text = array[8];
			Label25.Text = array[9];
			Label26.Text = array[10];
			string[] array2 = Strings.Split(array[11]);
			Label27.Text = "Horizontal: " + array2[0] + " Vertical: " + array2[1];
			Label28.Text = array[12];
			Label30.Text = array[13];
			Label31.Text = array[14];
			Label16.Visible = true;
			Label17.Visible = true;
			Label18.Visible = true;
			Label19.Visible = true;
			Label20.Visible = true;
			TextBox1.Visible = true;
			Label22.Visible = true;
			Label23.Visible = true;
			Label24.Visible = true;
			Label25.Visible = true;
			Label26.Visible = true;
			Label27.Visible = true;
			Label28.Visible = true;
			Label30.Visible = true;
			Label31.Visible = true;
			Button3.Enabled = true;
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		if (ListView1.CheckedItems.Count == 1)
		{
			ShowEdit();
		}
		else if ((ListView1.SelectedItems.Count == 1) & (ListView1.CheckedItems.Count < 2))
		{
			ShowEdit();
		}
		else if (ListView1.CheckedItems.Count > 1)
		{
			MyProject.Forms.frmEditAllSelected.NumericUpDown1.Text = "";
			MyProject.Forms.frmEditAllSelected.NumericUpDown2.Text = "";
			MyProject.Forms.frmEditAllSelected.ComboSS.Text = "";
			MyProject.Forms.frmEditAllSelected.ComboASW.Text = "";
			MyProject.Forms.frmEditAllSelected.ComboCPU.Text = "";
			MyProject.Forms.frmEditAllSelected.ComboMethod.Text = "";
			MyProject.Forms.frmEditAllSelected.ComboMirror.Text = "";
			MyProject.Forms.frmEditAllSelected.ComboAGPS.Text = "";
			MyProject.Forms.frmEditAllSelected.TextBoxComment.Text = "";
			MyProject.Forms.frmEditAllSelected.ShowDialog();
		}
	}
}
