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
using OculusTrayTool.My.Resources;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmVoiceSettings : Form
{
	private delegate void UpdateLabelDelegate(string text);

	private delegate void UpdateListeningButtonDelegate(int index);

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LabelConfidencePercent")]
	private Label _LabelConfidencePercent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TrackBar1")]
	private TrackBar _TrackBar1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("DotNetBarTabcontrol1")]
	private DotNetBarTabcontrol _DotNetBarTabcontrol1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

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
	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ListView2")]
	private ListView _ListView2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader4")]
	private ColumnHeader _ColumnHeader4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ColumnHeader5")]
	private ColumnHeader _ColumnHeader5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LabelExplain")]
	private Label _LabelExplain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox4")]
	private CheckBox _CheckBox4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox3")]
	private CheckBox _CheckBox3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboDevice")]
	private ComboBox _ComboDevice;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ButtonListen")]
	private Button _ButtonListen;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LabelKey")]
	private Label _LabelKey;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox5")]
	private CheckBox _CheckBox5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox6")]
	private CheckBox _CheckBox6;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox7")]
	private CheckBox _CheckBox7;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	public bool VoicechangeMade;

	private int iRow;

	private int iCol;

	private string setting;

	private bool isEditing;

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

	internal virtual Label LabelConfidencePercent
	{
		[CompilerGenerated]
		get
		{
			return _LabelConfidencePercent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LabelConfidencePercent = value;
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

	internal virtual TrackBar TrackBar1
	{
		[CompilerGenerated]
		get
		{
			return _TrackBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = TrackBar1_Scroll;
			MouseEventHandler value3 = TrackBar1_MouseUp;
			TrackBar trackBar = _TrackBar1;
			if (trackBar != null)
			{
				trackBar.Scroll -= value2;
				trackBar.MouseUp -= value3;
			}
			_TrackBar1 = value;
			trackBar = _TrackBar1;
			if (trackBar != null)
			{
				trackBar.Scroll += value2;
				trackBar.MouseUp += value3;
			}
		}
	}

	internal virtual DotNetBarTabcontrol DotNetBarTabcontrol1
	{
		[CompilerGenerated]
		get
		{
			return _DotNetBarTabcontrol1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DotNetBarTabcontrol1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[CompilerGenerated]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TabPage1 = value;
		}
	}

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
			MouseEventHandler value2 = ListView1_MouseClick;
			ListView listView = _ListView1;
			if (listView != null)
			{
				listView.MouseClick -= value2;
			}
			_ListView1 = value;
			listView = _ListView1;
			if (listView != null)
			{
				listView.MouseClick += value2;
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

	internal virtual TabPage TabPage2
	{
		[CompilerGenerated]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual ListView ListView2
	{
		[CompilerGenerated]
		get
		{
			return _ListView2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ListView2 = value;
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

	internal virtual TabPage TabPage3
	{
		[CompilerGenerated]
		get
		{
			return _TabPage3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TabPage3 = value;
		}
	}

	internal virtual Label LabelExplain
	{
		[CompilerGenerated]
		get
		{
			return _LabelExplain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LabelExplain = value;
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
			EventHandler value3 = CheckBox1_MouseHover;
			CheckBox checkBox = _CheckBox1;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
				checkBox.MouseHover -= value3;
			}
			_CheckBox1 = value;
			checkBox = _CheckBox1;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
				checkBox.MouseHover += value3;
			}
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

	internal virtual CheckBox CheckBox2
	{
		[CompilerGenerated]
		get
		{
			return _CheckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CheckBox2_CheckedChanged;
			EventHandler value3 = CheckBox2_MouseHover;
			CheckBox checkBox = _CheckBox2;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
				checkBox.MouseHover -= value3;
			}
			_CheckBox2 = value;
			checkBox = _CheckBox2;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
				checkBox.MouseHover += value3;
			}
		}
	}

	internal virtual CheckBox CheckBox4
	{
		[CompilerGenerated]
		get
		{
			return _CheckBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CheckBox4_CheckedChanged;
			EventHandler value3 = CheckBox4_MouseHover;
			CheckBox checkBox = _CheckBox4;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
				checkBox.MouseHover -= value3;
			}
			_CheckBox4 = value;
			checkBox = _CheckBox4;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
				checkBox.MouseHover += value3;
			}
		}
	}

	internal virtual CheckBox CheckBox3
	{
		[CompilerGenerated]
		get
		{
			return _CheckBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CheckBox3_CheckedChanged;
			EventHandler value3 = CheckBox3_MouseHover;
			CheckBox checkBox = _CheckBox3;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
				checkBox.MouseHover -= value3;
			}
			_CheckBox3 = value;
			checkBox = _CheckBox3;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
				checkBox.MouseHover += value3;
			}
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

	internal virtual ComboBox ComboDevice
	{
		[CompilerGenerated]
		get
		{
			return _ComboDevice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ComboDevice_SelectedIndexChanged;
			KeyPressEventHandler value3 = ComboDevice_KeyPress;
			ComboBox comboBox = _ComboDevice;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
				comboBox.KeyPress -= value3;
			}
			_ComboDevice = value;
			comboBox = _ComboDevice;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
				comboBox.KeyPress += value3;
			}
		}
	}

	internal virtual Button ButtonListen
	{
		[CompilerGenerated]
		get
		{
			return _ButtonListen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ButtonListen_Click;
			Button button = _ButtonListen;
			if (button != null)
			{
				button.Click -= value2;
			}
			_ButtonListen = value;
			button = _ButtonListen;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[CompilerGenerated]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual Label LabelKey
	{
		[CompilerGenerated]
		get
		{
			return _LabelKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_LabelKey = value;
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

	internal virtual CheckBox CheckBox5
	{
		[CompilerGenerated]
		get
		{
			return _CheckBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CheckBox5_CheckedChanged;
			EventHandler value3 = CheckBox5_MouseHover;
			CheckBox checkBox = _CheckBox5;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
				checkBox.MouseHover -= value3;
			}
			_CheckBox5 = value;
			checkBox = _CheckBox5;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
				checkBox.MouseHover += value3;
			}
		}
	}

	internal virtual CheckBox CheckBox6
	{
		[CompilerGenerated]
		get
		{
			return _CheckBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CheckBox6_CheckedChanged;
			EventHandler value3 = CheckBox6_MouseHover;
			CheckBox checkBox = _CheckBox6;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
				checkBox.MouseHover -= value3;
			}
			_CheckBox6 = value;
			checkBox = _CheckBox6;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
				checkBox.MouseHover += value3;
			}
		}
	}

	internal virtual CheckBox CheckBox7
	{
		[CompilerGenerated]
		get
		{
			return _CheckBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CheckBox7_CheckedChanged;
			CheckBox checkBox = _CheckBox7;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_CheckBox7 = value;
			checkBox = _CheckBox7;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual ComboBox ComboBox1
	{
		[CompilerGenerated]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ComboBox1_SelectedIndexChanged;
			EventHandler value3 = ComboBox1_TextChanged;
			ComboBox comboBox = _ComboBox1;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged -= value2;
				comboBox.TextChanged -= value3;
			}
			_ComboBox1 = value;
			comboBox = _ComboBox1;
			if (comboBox != null)
			{
				comboBox.SelectedIndexChanged += value2;
				comboBox.TextChanged += value3;
			}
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

	public frmVoiceSettings()
	{
		FormClosing += voiceSettings_FormClosing;
		Load += voiceSettings_Load;
		KeyDown += frmVoiceSettings_KeyDown;
		VoicechangeMade = false;
		isEditing = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmVoiceSettings));
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._Label2 = new System.Windows.Forms.Label();
		this._Button1 = new System.Windows.Forms.Button();
		this._ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this._Button3 = new System.Windows.Forms.Button();
		this._LabelConfidencePercent = new System.Windows.Forms.Label();
		this._Label1 = new System.Windows.Forms.Label();
		this._TrackBar1 = new System.Windows.Forms.TrackBar();
		this._ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this._DotNetBarTabcontrol1 = new OculusTrayTool.DotNetBarTabcontrol();
		this._TabPage3 = new System.Windows.Forms.TabPage();
		this._GroupBox2 = new System.Windows.Forms.GroupBox();
		this._CheckBox7 = new System.Windows.Forms.CheckBox();
		this._CheckBox5 = new System.Windows.Forms.CheckBox();
		this._CheckBox6 = new System.Windows.Forms.CheckBox();
		this._Label3 = new System.Windows.Forms.Label();
		this._LabelExplain = new System.Windows.Forms.Label();
		this._LabelKey = new System.Windows.Forms.Label();
		this._CheckBox1 = new System.Windows.Forms.CheckBox();
		this._ButtonListen = new System.Windows.Forms.Button();
		this._CheckBox2 = new System.Windows.Forms.CheckBox();
		this._Label4 = new System.Windows.Forms.Label();
		this._CheckBox3 = new System.Windows.Forms.CheckBox();
		this._ComboDevice = new System.Windows.Forms.ComboBox();
		this._CheckBox4 = new System.Windows.Forms.CheckBox();
		this._TabPage1 = new System.Windows.Forms.TabPage();
		this._ListView1 = new System.Windows.Forms.ListView();
		this._ColumnHeader1 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader2 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader3 = new System.Windows.Forms.ColumnHeader();
		this._TabPage2 = new System.Windows.Forms.TabPage();
		this._Button4 = new System.Windows.Forms.Button();
		this._Button2 = new System.Windows.Forms.Button();
		this._ComboBox1 = new System.Windows.Forms.ComboBox();
		this._Label5 = new System.Windows.Forms.Label();
		this._ListView2 = new System.Windows.Forms.ListView();
		this._ColumnHeader4 = new System.Windows.Forms.ColumnHeader();
		this._ColumnHeader5 = new System.Windows.Forms.ColumnHeader();
		this._GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._TrackBar1).BeginInit();
		this._DotNetBarTabcontrol1.SuspendLayout();
		this._TabPage3.SuspendLayout();
		this._GroupBox2.SuspendLayout();
		this._TabPage1.SuspendLayout();
		this._TabPage2.SuspendLayout();
		base.SuspendLayout();
		this._GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._GroupBox1.Controls.Add(this._Label2);
		this._GroupBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._GroupBox1.Location = new System.Drawing.Point(12, 12);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(601, 47);
		this._GroupBox1.TabIndex = 0;
		this._GroupBox1.TabStop = false;
		this._Label2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label2.Location = new System.Drawing.Point(5, 10);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(585, 35);
		this._Label2.TabIndex = 0;
		this._Label2.Text = "Click on the Voice Command you want to edit and add/remove phrases to control that function. Commands are separated with a semicolon ( ; ).\r\n";
		this._Button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(538, 474);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(75, 25);
		this._Button1.TabIndex = 5;
		this._Button1.Text = "OK";
		this._Button1.UseVisualStyleBackColor = true;
		this._Button3.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Button3.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button3.Location = new System.Drawing.Point(12, 474);
		this._Button3.Name = "Button3";
		this._Button3.Size = new System.Drawing.Size(83, 25);
		this._Button3.TabIndex = 10;
		this._Button3.Text = "Set Defaults";
		this._Button3.UseVisualStyleBackColor = true;
		this._LabelConfidencePercent.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._LabelConfidencePercent.AutoSize = true;
		this._LabelConfidencePercent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LabelConfidencePercent.ForeColor = System.Drawing.Color.DodgerBlue;
		this._LabelConfidencePercent.Location = new System.Drawing.Point(308, 479);
		this._LabelConfidencePercent.Name = "LabelConfidencePercent";
		this._LabelConfidencePercent.Size = new System.Drawing.Size(0, 15);
		this._LabelConfidencePercent.TabIndex = 40;
		this._Label1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label1.Location = new System.Drawing.Point(126, 479);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(72, 15);
		this._Label1.TabIndex = 39;
		this._Label1.Text = "Confidence:";
		this._TrackBar1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this._TrackBar1.AutoSize = false;
		this._TrackBar1.Location = new System.Drawing.Point(201, 479);
		this._TrackBar1.Maximum = 100;
		this._TrackBar1.Minimum = 1;
		this._TrackBar1.Name = "TrackBar1";
		this._TrackBar1.Size = new System.Drawing.Size(107, 20);
		this._TrackBar1.TabIndex = 38;
		this._TrackBar1.TickStyle = System.Windows.Forms.TickStyle.None;
		this._TrackBar1.Value = 1;
		this._ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this._ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this._ImageList1.Images.SetKeyName(0, "Very-Basic-Listen-icon.png");
		this._ImageList1.Images.SetKeyName(1, "Very-Basic-Not-Listen-icon.png");
		this._DotNetBarTabcontrol1.Alignment = System.Windows.Forms.TabAlignment.Left;
		this._DotNetBarTabcontrol1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._DotNetBarTabcontrol1.Controls.Add(this._TabPage3);
		this._DotNetBarTabcontrol1.Controls.Add(this._TabPage1);
		this._DotNetBarTabcontrol1.Controls.Add(this._TabPage2);
		this._DotNetBarTabcontrol1.ItemSize = new System.Drawing.Size(43, 80);
		this._DotNetBarTabcontrol1.Location = new System.Drawing.Point(12, 65);
		this._DotNetBarTabcontrol1.Multiline = true;
		this._DotNetBarTabcontrol1.Name = "DotNetBarTabcontrol1";
		this._DotNetBarTabcontrol1.SelectedIndex = 0;
		this._DotNetBarTabcontrol1.Size = new System.Drawing.Size(601, 403);
		this._DotNetBarTabcontrol1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
		this._DotNetBarTabcontrol1.TabIndex = 41;
		this._ToolTip1.SetToolTip(this._DotNetBarTabcontrol1, "Click to add command");
		this._TabPage3.BackColor = System.Drawing.Color.White;
		this._TabPage3.Controls.Add(this._GroupBox2);
		this._TabPage3.Location = new System.Drawing.Point(84, 4);
		this._TabPage3.Name = "TabPage3";
		this._TabPage3.Padding = new System.Windows.Forms.Padding(3);
		this._TabPage3.Size = new System.Drawing.Size(513, 395);
		this._TabPage3.TabIndex = 2;
		this._TabPage3.Text = "Activation";
		this._GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._GroupBox2.Controls.Add(this._CheckBox7);
		this._GroupBox2.Controls.Add(this._CheckBox5);
		this._GroupBox2.Controls.Add(this._CheckBox6);
		this._GroupBox2.Controls.Add(this._Label3);
		this._GroupBox2.Controls.Add(this._LabelExplain);
		this._GroupBox2.Controls.Add(this._LabelKey);
		this._GroupBox2.Controls.Add(this._CheckBox1);
		this._GroupBox2.Controls.Add(this._ButtonListen);
		this._GroupBox2.Controls.Add(this._CheckBox2);
		this._GroupBox2.Controls.Add(this._Label4);
		this._GroupBox2.Controls.Add(this._CheckBox3);
		this._GroupBox2.Controls.Add(this._ComboDevice);
		this._GroupBox2.Controls.Add(this._CheckBox4);
		this._GroupBox2.Location = new System.Drawing.Point(6, 0);
		this._GroupBox2.Name = "GroupBox2";
		this._GroupBox2.Size = new System.Drawing.Size(501, 389);
		this._GroupBox2.TabIndex = 10;
		this._GroupBox2.TabStop = false;
		this._CheckBox7.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this._CheckBox7.AutoSize = true;
		this._CheckBox7.ForeColor = System.Drawing.Color.DodgerBlue;
		this._CheckBox7.Location = new System.Drawing.Point(355, 366);
		this._CheckBox7.Name = "CheckBox7";
		this._CheckBox7.Size = new System.Drawing.Size(138, 17);
		this._CheckBox7.TabIndex = 12;
		this._CheckBox7.Text = "Disable audio feedback";
		this._CheckBox7.UseVisualStyleBackColor = true;
		this._CheckBox5.AutoSize = true;
		this._CheckBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CheckBox5.ForeColor = System.Drawing.Color.DodgerBlue;
		this._CheckBox5.Location = new System.Drawing.Point(20, 162);
		this._CheckBox5.Name = "CheckBox5";
		this._CheckBox5.Size = new System.Drawing.Size(178, 19);
		this._CheckBox5.TabIndex = 10;
		this._CheckBox5.Text = "Joystick activated, continous";
		this._CheckBox5.UseVisualStyleBackColor = true;
		this._CheckBox6.AutoSize = true;
		this._CheckBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CheckBox6.ForeColor = System.Drawing.Color.DodgerBlue;
		this._CheckBox6.Location = new System.Drawing.Point(20, 187);
		this._CheckBox6.Name = "CheckBox6";
		this._CheckBox6.Size = new System.Drawing.Size(198, 19);
		this._CheckBox6.TabIndex = 11;
		this._CheckBox6.Text = "Joystick activated, Push-To-Talk";
		this._CheckBox6.UseVisualStyleBackColor = true;
		this._Label3.AutoSize = true;
		this._Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label3.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label3.Location = new System.Drawing.Point(6, 30);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(446, 15);
		this._Label3.TabIndex = 0;
		this._Label3.Text = "Select how voice commands should be enabled. You can select multiple options.";
		this._LabelExplain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._LabelExplain.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LabelExplain.ForeColor = System.Drawing.Color.DodgerBlue;
		this._LabelExplain.Location = new System.Drawing.Point(256, 70);
		this._LabelExplain.Name = "LabelExplain";
		this._LabelExplain.Size = new System.Drawing.Size(239, 178);
		this._LabelExplain.TabIndex = 2;
		this._LabelKey.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._LabelKey.ForeColor = System.Drawing.Color.DodgerBlue;
		this._LabelKey.Location = new System.Drawing.Point(19, 324);
		this._LabelKey.Name = "LabelKey";
		this._LabelKey.Size = new System.Drawing.Size(205, 25);
		this._LabelKey.TabIndex = 9;
		this._LabelKey.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this._CheckBox1.AutoSize = true;
		this._CheckBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CheckBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._CheckBox1.Location = new System.Drawing.Point(20, 70);
		this._CheckBox1.Name = "CheckBox1";
		this._CheckBox1.Size = new System.Drawing.Size(166, 19);
		this._CheckBox1.TabIndex = 1;
		this._CheckBox1.Text = "Voice activated, continous";
		this._CheckBox1.UseVisualStyleBackColor = true;
		this._ButtonListen.Enabled = false;
		this._ButtonListen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._ButtonListen.Image = OculusTrayTool.My.Resources.Resources.Very_Basic_Not_Listen_icon;
		this._ButtonListen.Location = new System.Drawing.Point(242, 313);
		this._ButtonListen.Name = "ButtonListen";
		this._ButtonListen.Size = new System.Drawing.Size(56, 53);
		this._ButtonListen.TabIndex = 8;
		this._ToolTip1.SetToolTip(this._ButtonListen, "Click to capture button or key");
		this._ButtonListen.UseVisualStyleBackColor = true;
		this._CheckBox2.AutoSize = true;
		this._CheckBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CheckBox2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._CheckBox2.Location = new System.Drawing.Point(20, 93);
		this._CheckBox2.Name = "CheckBox2";
		this._CheckBox2.Size = new System.Drawing.Size(162, 19);
		this._CheckBox2.TabIndex = 3;
		this._CheckBox2.Text = "Voice activated, repeated";
		this._CheckBox2.UseVisualStyleBackColor = true;
		this._Label4.AutoSize = true;
		this._Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label4.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label4.Location = new System.Drawing.Point(16, 247);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(208, 15);
		this._Label4.TabIndex = 7;
		this._Label4.Text = "Select device for button/key activation";
		this._CheckBox3.AutoSize = true;
		this._CheckBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CheckBox3.ForeColor = System.Drawing.Color.DodgerBlue;
		this._CheckBox3.Location = new System.Drawing.Point(20, 116);
		this._CheckBox3.Name = "CheckBox3";
		this._CheckBox3.Size = new System.Drawing.Size(188, 19);
		this._CheckBox3.TabIndex = 4;
		this._CheckBox3.Text = "Keyboard activated, continous";
		this._CheckBox3.UseVisualStyleBackColor = true;
		this._ComboDevice.Enabled = false;
		this._ComboDevice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboDevice.ForeColor = System.Drawing.Color.DodgerBlue;
		this._ComboDevice.FormattingEnabled = true;
		this._ComboDevice.Location = new System.Drawing.Point(19, 265);
		this._ComboDevice.Name = "ComboDevice";
		this._ComboDevice.Size = new System.Drawing.Size(205, 23);
		this._ComboDevice.TabIndex = 6;
		this._CheckBox4.AutoSize = true;
		this._CheckBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CheckBox4.ForeColor = System.Drawing.Color.DodgerBlue;
		this._CheckBox4.Location = new System.Drawing.Point(20, 139);
		this._CheckBox4.Name = "CheckBox4";
		this._CheckBox4.Size = new System.Drawing.Size(208, 19);
		this._CheckBox4.TabIndex = 5;
		this._CheckBox4.Text = "Keyboard activated, Push-To-Talk";
		this._CheckBox4.UseVisualStyleBackColor = true;
		this._TabPage1.BackColor = System.Drawing.Color.White;
		this._TabPage1.Controls.Add(this._ListView1);
		this._TabPage1.Location = new System.Drawing.Point(84, 4);
		this._TabPage1.Name = "TabPage1";
		this._TabPage1.Padding = new System.Windows.Forms.Padding(3);
		this._TabPage1.Size = new System.Drawing.Size(513, 395);
		this._TabPage1.TabIndex = 0;
		this._TabPage1.Text = "System";
		this._ListView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[3] { this._ColumnHeader1, this._ColumnHeader2, this._ColumnHeader3 });
		this._ListView1.Dock = System.Windows.Forms.DockStyle.Fill;
		this._ListView1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ListView1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._ListView1.FullRowSelect = true;
		this._ListView1.GridLines = true;
		this._ListView1.Location = new System.Drawing.Point(3, 3);
		this._ListView1.Name = "ListView1";
		this._ListView1.Size = new System.Drawing.Size(507, 389);
		this._ListView1.TabIndex = 1;
		this._ListView1.UseCompatibleStateImageBehavior = false;
		this._ListView1.View = System.Windows.Forms.View.Details;
		this._ColumnHeader1.Text = "Action";
		this._ColumnHeader1.Width = 134;
		this._ColumnHeader2.Text = "Voice Command";
		this._ColumnHeader2.Width = 187;
		this._ColumnHeader3.Text = "Enabled";
		this._TabPage2.BackColor = System.Drawing.Color.White;
		this._TabPage2.Controls.Add(this._Button4);
		this._TabPage2.Controls.Add(this._Button2);
		this._TabPage2.Controls.Add(this._ComboBox1);
		this._TabPage2.Controls.Add(this._Label5);
		this._TabPage2.Controls.Add(this._ListView2);
		this._TabPage2.Location = new System.Drawing.Point(84, 4);
		this._TabPage2.Name = "TabPage2";
		this._TabPage2.Padding = new System.Windows.Forms.Padding(3);
		this._TabPage2.Size = new System.Drawing.Size(513, 395);
		this._TabPage2.TabIndex = 1;
		this._TabPage2.Text = "User";
		this._Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button4.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button4.Location = new System.Drawing.Point(299, 7);
		this._Button4.Name = "Button4";
		this._Button4.Size = new System.Drawing.Size(75, 23);
		this._Button4.TabIndex = 4;
		this._Button4.Text = "Add Profile";
		this._Button4.UseVisualStyleBackColor = true;
		this._Button2.Enabled = false;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button2.Location = new System.Drawing.Point(218, 7);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(75, 23);
		this._Button2.TabIndex = 3;
		this._Button2.Text = "Edit Profile";
		this._Button2.UseVisualStyleBackColor = true;
		this._ComboBox1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._ComboBox1.FormattingEnabled = true;
		this._ComboBox1.Location = new System.Drawing.Point(48, 9);
		this._ComboBox1.Name = "ComboBox1";
		this._ComboBox1.Size = new System.Drawing.Size(164, 21);
		this._ComboBox1.TabIndex = 2;
		this._Label5.AutoSize = true;
		this._Label5.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label5.Location = new System.Drawing.Point(6, 12);
		this._Label5.Name = "Label5";
		this._Label5.Size = new System.Drawing.Size(36, 13);
		this._Label5.TabIndex = 1;
		this._Label5.Text = "Profile";
		this._ListView2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._ListView2.Columns.AddRange(new System.Windows.Forms.ColumnHeader[2] { this._ColumnHeader4, this._ColumnHeader5 });
		this._ListView2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ListView2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._ListView2.FullRowSelect = true;
		this._ListView2.GridLines = true;
		this._ListView2.Location = new System.Drawing.Point(3, 38);
		this._ListView2.Name = "ListView2";
		this._ListView2.Size = new System.Drawing.Size(507, 354);
		this._ListView2.TabIndex = 0;
		this._ListView2.UseCompatibleStateImageBehavior = false;
		this._ListView2.View = System.Windows.Forms.View.Details;
		this._ColumnHeader4.Text = "Spoken Command";
		this._ColumnHeader4.Width = 264;
		this._ColumnHeader5.Text = "Actions";
		this._ColumnHeader5.Width = 227;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(625, 508);
		base.Controls.Add(this._DotNetBarTabcontrol1);
		base.Controls.Add(this._LabelConfidencePercent);
		base.Controls.Add(this._Label1);
		base.Controls.Add(this._TrackBar1);
		base.Controls.Add(this._Button3);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._GroupBox1);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "frmVoiceSettings";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Configure Voice Commands";
		this._GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._TrackBar1).EndInit();
		this._DotNetBarTabcontrol1.ResumeLayout(false);
		this._TabPage3.ResumeLayout(false);
		this._GroupBox2.ResumeLayout(false);
		this._GroupBox2.PerformLayout();
		this._TabPage1.ResumeLayout(false);
		this._TabPage2.ResumeLayout(false);
		this._TabPage2.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (VoicechangeMade)
		{
			VoicechangeMade = false;
			MyProject.Forms.FrmMain.AddToListboxAndScroll("Restarting voice recognition");
			VoiceCommands.StopListening();
			VoiceCommands.DisableVoice();
			VoiceCommands.StartStopBuilder();
		}
		Close();
	}

	private void voiceSettings_FormClosing(object sender, FormClosingEventArgs e)
	{
		MySettingsProperty.Settings.VoiceDialogSize = Size;
		MySettings.Default.VoiceWindowLocation = Location;
		MySettingsProperty.Settings.Save();
		MySettings.Default.Save();
	}

	private void voiceSettings_Load(object sender, EventArgs e)
	{
		if (DotNetBarTabcontrol1.TabPages.Count > 2)
		{
			DotNetBarTabcontrol1.TabPages.Remove(DotNetBarTabcontrol1.TabPages[2]);
		}
		if (MySettings.Default.VoiceWindowLocation != default(Point))
		{
			Location = MySettings.Default.VoiceWindowLocation;
		}
		else
		{
			StartPosition = FormStartPosition.CenterParent;
		}
		if (!GetControllers.ControllersFound)
		{
			GetControllers.GetAllControllers();
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		MySettingsProperty.Settings.StartVoice = "computer, start listening;speech on";
		MySettingsProperty.Settings.StartVoiceEnabled = true;
		MySettingsProperty.Settings.StopVoice = "computer, stop listening;speech off";
		MySettingsProperty.Settings.StopVoiceEnabled = true;
		MySettingsProperty.Settings.EnableASW = "enable spacewarp";
		MySettingsProperty.Settings.EnableASWEnabled = true;
		MySettingsProperty.Settings.DisableASW = "disable spacewarp";
		MySettingsProperty.Settings.DisableASWEnabled = true;
		MySettingsProperty.Settings.ShowPD = "show pixel density; show super sampling";
		MySettingsProperty.Settings.ShowPDEnabled = true;
		MySettingsProperty.Settings.ShowPerf = "show performance";
		MySettingsProperty.Settings.ShowPerfEnabled = true;
		MySettingsProperty.Settings.Close = "close overlay";
		MySettingsProperty.Settings.CloseEnabled = true;
		MySettingsProperty.Settings.SetPD = "set pixel density;set super sampling";
		MySettingsProperty.Settings.SetPDEnabled = true;
		MySettingsProperty.Settings.ShowASW = "show spacewarp";
		MySettingsProperty.Settings.ShowASWEnabled = true;
		MySettingsProperty.Settings.LockASWOn = "lock framerate";
		MySettingsProperty.Settings.LockASWOnEnabled = true;
		MySettingsProperty.Settings.ShowLatency = "show latency timing";
		MySettingsProperty.Settings.ShowLatencyEnabled = true;
		MySettingsProperty.Settings.ShowApplicationRender = "show application timing";
		MySettingsProperty.Settings.ShowApplicationRenderEnabled = true;
		MySettingsProperty.Settings.ShowCompositorRender = "show compositor timing";
		MySettingsProperty.Settings.ShowCompositorRenderEnabled = true;
		MySettingsProperty.Settings.ShowVersion = "show version";
		MySettingsProperty.Settings.ShowVersionEnabled = true;
		MySettingsProperty.Settings.LaunchSteam = "start steam;launch steam";
		MySettingsProperty.Settings.LaunchSteamEnabled = true;
		MySettingsProperty.Settings.Save();
		MyProject.Forms.FrmMain.LoadVoiceSettings();
		VoicechangeMade = true;
	}

	private void TrackBar1_Scroll(object sender, EventArgs e)
	{
		LabelConfidencePercent.Text = Conversions.ToString(TrackBar1.Value) + "%";
		LabelConfidencePercent.Refresh();
		VoicechangeMade = true;
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		if (!GetConfig.IsReading)
		{
			if (CheckBox1.Checked)
			{
				CheckBox2.Checked = false;
				LabelExplain.Text = "Oculus Tray Tool will start listening on startup, but it will only recognize the phrase set for 'Enable Voice Control'. After that phrase is spoken and understood, the rest of the voice commands become active and will remain so until the prhase set for 'Disable Voice Control' is spoken.";
				MySettingsProperty.Settings.VoiceActivationVoiceContinous = true;
			}
			else
			{
				MySettingsProperty.Settings.VoiceActivationVoiceContinous = false;
			}
			MySettingsProperty.Settings.Save();
		}
	}

	private void CheckBox2_CheckedChanged(object sender, EventArgs e)
	{
		if (!GetConfig.IsReading)
		{
			if (CheckBox2.Checked)
			{
				CheckBox1.Checked = false;
				LabelExplain.Text = "Oculus Tray Tool will start listening on startup, but it will only recognize the phrase set for 'Enable Voice Control'. After that phrase is spoken and understood, the rest of the voice commands become active. After a voice command has been spoken, Oculus Tray Tool will stop listening for more commands, and the prhase set for 'Enable Voice Control' must once again be spoken to activate commands.";
				MySettingsProperty.Settings.VoiceActivationVoiceRepeated = true;
			}
			else
			{
				MySettingsProperty.Settings.VoiceActivationVoiceRepeated = false;
			}
			MySettingsProperty.Settings.Save();
		}
	}

	private void CheckBox3_CheckedChanged(object sender, EventArgs e)
	{
		if (GetConfig.IsReading)
		{
			return;
		}
		if (CheckBox3.Checked)
		{
			ComboDevice.Enabled = true;
			CheckBox4.Checked = false;
			LabelExplain.Text = "Oculus Tray Tool will start listening for commands when a key is pressed. It will keep listening until the same key is pressed again";
			MySettingsProperty.Settings.VoiceActivationKeyContinous = true;
		}
		else
		{
			MySettingsProperty.Settings.VoiceActivationKeyContinous = false;
			if (!CheckBox3.Checked & !CheckBox4.Checked & !CheckBox5.Checked & !CheckBox5.Checked & !CheckBox6.Checked)
			{
				ComboDevice.Enabled = false;
				ButtonListen.Enabled = false;
			}
		}
		MySettingsProperty.Settings.Save();
		AddItemsToDeviceList();
	}

	private void CheckBox4_CheckedChanged(object sender, EventArgs e)
	{
		if (GetConfig.IsReading)
		{
			return;
		}
		if (CheckBox4.Checked)
		{
			ComboDevice.Enabled = true;
			CheckBox3.Checked = false;
			LabelExplain.Text = "Oculus Tray Tool will start listening for commands while a key is pressed, and stop listening when it is released.";
			MySettingsProperty.Settings.VoiceActivationKeyPush = true;
		}
		else
		{
			MySettingsProperty.Settings.VoiceActivationKeyPush = false;
			if (!CheckBox3.Checked & !CheckBox4.Checked & !CheckBox5.Checked & !CheckBox5.Checked & !CheckBox6.Checked)
			{
				ComboDevice.Enabled = false;
				ButtonListen.Enabled = false;
			}
		}
		MySettingsProperty.Settings.Save();
		AddItemsToDeviceList();
	}

	private void ButtonListen_Click(object sender, EventArgs e)
	{
		ButtonListen.Image = ImageList1.Images[0];
		ButtonListen.Refresh();
		if ((Operators.CompareString(ComboDevice.SelectedItem.ToString(), "Keyboard", TextCompare: false) != 0) & (Operators.CompareString(ComboDevice.SelectedItem.ToString(), "", TextCompare: false) != 0))
		{
			UpdateButtonLabel("Push button");
			GetControllers.CaptureSelectedButton();
		}
		if ((Operators.CompareString(ComboDevice.SelectedItem.ToString(), "Keyboard", TextCompare: false) == 0) & (Operators.CompareString(ComboDevice.SelectedItem.ToString(), "", TextCompare: false) != 0))
		{
			LabelKey.Text = "Press key";
		}
	}

	private void ComboDevice_SelectedIndexChanged(object sender, EventArgs e)
	{
		GetControllers.selectedDevice = ComboDevice.SelectedItem.ToString();
		if (Operators.CompareString(ComboDevice.SelectedItem.ToString(), "Keyboard", TextCompare: false) != 0)
		{
			GetControllers.SelectController();
			if (Operators.CompareString(MySettingsProperty.Settings.JoystickDeviceName, ComboDevice.SelectedItem.ToString(), TextCompare: false) == 0)
			{
				LabelKey.Text = MySettingsProperty.Settings.JoystickVoiceActivationButton.Replace("Buttons", "");
			}
		}
		else
		{
			LabelKey.Text = MySettingsProperty.Settings.KeyboardVoiceActivationKey;
		}
		ButtonListen.Enabled = true;
	}

	private void TrackBar1_MouseUp(object sender, MouseEventArgs e)
	{
		if (!GetConfig.IsReading)
		{
			MySettingsProperty.Settings.Confidence = TrackBar1.Value;
			MySettingsProperty.Settings.Save();
		}
	}

	public static void UpdateButtonLabel(string text)
	{
		if (MyProject.Forms.frmVoiceSettings.InvokeRequired)
		{
			UpdateLabelDelegate method = UpdateButtonLabel;
			MyProject.Forms.frmVoiceSettings.Invoke(method, text);
		}
		else
		{
			MyProject.Forms.frmVoiceSettings.LabelKey.Text = text;
			MyProject.Forms.frmVoiceSettings.LabelKey.Refresh();
		}
	}

	public static void UpdateListeningButton(int index)
	{
		if (MyProject.Forms.frmVoiceSettings.InvokeRequired)
		{
			UpdateListeningButtonDelegate method = UpdateListeningButton;
			MyProject.Forms.frmVoiceSettings.Invoke(method, index);
		}
		else
		{
			MyProject.Forms.frmVoiceSettings.ButtonListen.Image = MyProject.Forms.frmVoiceSettings.ImageList1.Images[index];
			MyProject.Forms.frmVoiceSettings.ButtonListen.Refresh();
		}
	}

	private void CheckBox5_CheckedChanged(object sender, EventArgs e)
	{
		if (GetConfig.IsReading)
		{
			return;
		}
		if (CheckBox5.Checked)
		{
			ComboDevice.Enabled = true;
			CheckBox6.Checked = false;
			LabelExplain.Text = "Oculus Tray Tool will start listening for commands when a joystick button is pressed. It will keep listening until the same joystick button is pressed again";
			MySettingsProperty.Settings.JoystickActivationKeyContinous = true;
		}
		else
		{
			MySettingsProperty.Settings.JoystickActivationKeyContinous = false;
			if (!CheckBox3.Checked & !CheckBox4.Checked & !CheckBox5.Checked & !CheckBox5.Checked & !CheckBox6.Checked)
			{
				ComboDevice.Enabled = false;
				ButtonListen.Enabled = false;
			}
		}
		MySettingsProperty.Settings.Save();
		AddItemsToDeviceList();
	}

	private void CheckBox6_CheckedChanged(object sender, EventArgs e)
	{
		if (GetConfig.IsReading)
		{
			return;
		}
		if (CheckBox6.Checked)
		{
			ComboDevice.Enabled = true;
			CheckBox5.Checked = false;
			LabelExplain.Text = "Oculus Tray Tool will start listening for commands while a joystick button is pressed, and stop listening when it is released.";
			MySettingsProperty.Settings.JoystickActivationKeyPush = true;
		}
		else
		{
			MySettingsProperty.Settings.JoystickActivationKeyPush = false;
			if (!CheckBox3.Checked & !CheckBox4.Checked & !CheckBox5.Checked & !CheckBox5.Checked & !CheckBox6.Checked)
			{
				ComboDevice.Enabled = false;
				ButtonListen.Enabled = false;
			}
		}
		MySettingsProperty.Settings.Save();
		AddItemsToDeviceList();
	}

	private void frmVoiceSettings_KeyDown(object sender, KeyEventArgs e)
	{
		if (Operators.CompareString(LabelKey.Text, "Press key", TextCompare: false) == 0)
		{
			UpdateButtonLabel(e.KeyCode.ToString().ToUpper());
			ButtonListen.Image = ImageList1.Images[1];
			ButtonListen.Refresh();
			MySettingsProperty.Settings.KeyboardVoiceActivationKey = e.KeyCode.ToString().ToUpper();
			MySettingsProperty.Settings.Save();
			Log.WriteToLog("Registered '" + e.KeyCode.ToString().ToUpper() + "' as key for activating voice commands");
		}
	}

	private void CheckBox1_MouseHover(object sender, EventArgs e)
	{
		LabelExplain.Text = "Oculus Tray Tool will start listening on startup, but it will only recognize the phrase set for 'Enable Voice Control'. After that phrase is spoken and understood, the rest of the voice commands become active and will remain so until the phrase set for 'Disable Voice Control' is spoken.";
		LabelExplain.Refresh();
	}

	private void CheckBox2_MouseHover(object sender, EventArgs e)
	{
		LabelExplain.Text = "Oculus Tray Tool will start listening on startup, but it will only recognize the phrase set for 'Enable Voice Control'. After that phrase is spoken and understood, the rest of the voice commands become active. After a voice command has been spoken, Oculus Tray Tool will stop listening for more commands, and the phrase set for 'Enable Voice Control' must once again be spoken.";
		LabelExplain.Refresh();
	}

	private void CheckBox3_MouseHover(object sender, EventArgs e)
	{
		LabelExplain.Text = "Oculus Tray Tool will start listening for commands when a key is pressed. It will keep listening until the same key is pressed again.";
		LabelExplain.Refresh();
	}

	private void CheckBox4_MouseHover(object sender, EventArgs e)
	{
		LabelExplain.Text = "Oculus Tray Tool will start listening for commands while a key is pressed, and stop listening when it is released.";
		LabelExplain.Refresh();
	}

	private void CheckBox5_MouseHover(object sender, EventArgs e)
	{
		LabelExplain.Text = "Oculus Tray Tool will start listening for commands when a joystick button is pressed. It will keep listening until the same joystick button is pressed again.";
		LabelExplain.Refresh();
	}

	private void CheckBox6_MouseHover(object sender, EventArgs e)
	{
		LabelExplain.Text = "Oculus Tray Tool will start listening for commands while a joystick button is pressed, and stop listening when it is released.";
		LabelExplain.Refresh();
	}

	public void AddItemsToDeviceList()
	{
		ComboDevice.Text = "";
		ComboDevice.Items.Clear();
		LabelKey.Text = "";
		if (CheckBox3.Checked | CheckBox4.Checked)
		{
			ComboDevice.Items.Add("Keyboard");
		}
		if (!(CheckBox5.Checked | CheckBox6.Checked))
		{
			return;
		}
		foreach (KeyValuePair<string, Guid> joystick in GetControllers.joysticks)
		{
			ComboDevice.Items.Add(joystick.Key);
		}
	}

	private void ComboDevice_KeyPress(object sender, KeyPressEventArgs e)
	{
		e.Handled = true;
	}

	private void ListView1_MouseClick(object sender, MouseEventArgs e)
	{
		ListViewHitTestInfo listViewHitTestInfo = ListView1.HitTest(e.X, e.Y);
		if (listViewHitTestInfo.Item != null)
		{
			MyProject.Forms.frmEditVoiceCommand.LabelAction.Text = listViewHitTestInfo.Item.Text;
			MyProject.Forms.frmEditVoiceCommand.TextBoxPhrase.Text = listViewHitTestInfo.Item.SubItems[1].Text + ";";
			if (Operators.CompareString(listViewHitTestInfo.Item.SubItems[2].Text, "True", TextCompare: false) == 0)
			{
				MyProject.Forms.frmEditVoiceCommand.ComboEnabled.SelectedIndex = 0;
			}
			else
			{
				MyProject.Forms.frmEditVoiceCommand.ComboEnabled.SelectedIndex = 1;
			}
			MyProject.Forms.frmEditVoiceCommand.ShowDialog();
		}
	}

	private void CheckBox7_CheckedChanged(object sender, EventArgs e)
	{
		if (!GetConfig.IsReading)
		{
			if (CheckBox7.Checked)
			{
				MySettingsProperty.Settings.DisableVoiceControlAudioFeedback = true;
			}
			else
			{
				MySettingsProperty.Settings.DisableVoiceControlAudioFeedback = false;
			}
			MySettingsProperty.Settings.Save();
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAddCustomVoice.ShowDialog();
	}

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.ConditionalCompareObjectNotEqual(ComboBox1.SelectedItem, null, TextCompare: false))
		{
			Button2.Enabled = true;
			List<string> list = new List<string>();
			list = (List<string>)OTTDB.GetVoiceProfileCommands(ComboBox1.SelectedItem.ToString());
			{
				foreach (string item in list)
				{
					string[] array = Strings.Split(item, "|");
					ListViewItem listViewItem = new ListViewItem();
					listViewItem = ListView2.Items.Add(array[0]);
					string[] array2 = Strings.Split(array[1], ",");
					string[] array3 = array2;
					foreach (string expression in array3)
					{
						string[] array4 = Strings.Split(expression, ":");
						if (Operators.CompareString(array4[0], "wait", TextCompare: false) != 0)
						{
							listViewItem.SubItems.Add(array4[0] + " '" + array4[1] + "'");
						}
					}
				}
				return;
			}
		}
		Button2.Enabled = false;
	}

	private void DotNetBarTabcontrol1_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmAddVoiceProfile.ShowDialog();
	}

	private void ComboBox1_TextChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(ComboBox1.Text, null, TextCompare: false) == 0)
		{
			Button2.Enabled = false;
		}
	}
}
