using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using OculusTrayTool.My;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmCreateEditProfile : Form
{
	public class GameItem
	{
		private string mInfo;

		private string mName;

		public string info
		{
			get
			{
				return mInfo;
			}
			set
			{
				mInfo = value;
			}
		}

		public string Name
		{
			get
			{
				return mName;
			}
			set
			{
				mName = value;
			}
		}

		public GameItem(string name, string info)
		{
			mInfo = info;
			mName = name;
		}
	}

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboCPU")]
	private ComboBox _ComboCPU;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextDisplayName")]
	private TextBox _TextDisplayName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboASW")]
	private ComboBox _ComboASW;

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
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboMethod")]
	private ComboBox _ComboMethod;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox5")]
	private PictureBox _PictureBox5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox4")]
	private PictureBox _PictureBox4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox3")]
	private PictureBox _PictureBox3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox2")]
	private PictureBox _PictureBox2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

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
	[AccessedThroughProperty("NumericUpDown1")]
	private NumericUpDown _NumericUpDown1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox6")]
	private PictureBox _PictureBox6;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("NumericUpDown2")]
	private NumericUpDown _NumericUpDown2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox7")]
	private PictureBox _PictureBox7;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox8")]
	private PictureBox _PictureBox8;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBoxPath")]
	private TextBox _TextBoxPath;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboMirror")]
	private ComboBox _ComboMirror;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox9")]
	private PictureBox _PictureBox9;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox10")]
	private PictureBox _PictureBox10;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboAGPS")]
	private ComboBox _ComboAGPS;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboSS")]
	private ComboBox _ComboSS;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBoxComment")]
	private TextBox _TextBoxComment;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("NumericUpDown3")]
	private NumericUpDown _NumericUpDown3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("NumericUpDown4")]
	private NumericUpDown _NumericUpDown4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox11")]
	private PictureBox _PictureBox11;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboBox8")]
	private ComboBox _ComboBox8;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboBox9")]
	private ComboBox _ComboBox9;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboBoxEnabled")]
	private ComboBox _ComboBoxEnabled;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	public string pLaunchfile;

	public string pPath;

	public bool CreateCancel;

	public bool isEdit;

	private string DSep;

	internal virtual ComboBox ComboCPU
	{
		[CompilerGenerated]
		get
		{
			return _ComboCPU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ComboCPU = value;
		}
	}

	internal virtual TextBox TextDisplayName
	{
		[CompilerGenerated]
		get
		{
			return _TextDisplayName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextDisplayName = value;
		}
	}

	internal virtual ComboBox ComboASW
	{
		[CompilerGenerated]
		get
		{
			return _ComboASW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ComboASW = value;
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

	internal virtual ComboBox ComboMethod
	{
		[CompilerGenerated]
		get
		{
			return _ComboMethod;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ComboMethod = value;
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

	internal virtual PictureBox PictureBox5
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox5 = value;
		}
	}

	internal virtual PictureBox PictureBox4
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox4 = value;
		}
	}

	internal virtual PictureBox PictureBox3
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox3 = value;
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
			_PictureBox1 = value;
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

	internal virtual NumericUpDown NumericUpDown1
	{
		[CompilerGenerated]
		get
		{
			return _NumericUpDown1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_NumericUpDown1 = value;
		}
	}

	internal virtual PictureBox PictureBox6
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox6 = value;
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

	internal virtual NumericUpDown NumericUpDown2
	{
		[CompilerGenerated]
		get
		{
			return _NumericUpDown2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_NumericUpDown2 = value;
		}
	}

	internal virtual PictureBox PictureBox7
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox7 = value;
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

	internal virtual PictureBox PictureBox8
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox8 = value;
		}
	}

	internal virtual TextBox TextBoxPath
	{
		[CompilerGenerated]
		get
		{
			return _TextBoxPath;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBoxPath = value;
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

	internal virtual ComboBox ComboMirror
	{
		[CompilerGenerated]
		get
		{
			return _ComboMirror;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ComboMirror = value;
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

	internal virtual PictureBox PictureBox9
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox9 = value;
		}
	}

	internal virtual PictureBox PictureBox10
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox10 = value;
		}
	}

	internal virtual ComboBox ComboAGPS
	{
		[CompilerGenerated]
		get
		{
			return _ComboAGPS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ComboAGPS = value;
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

	internal virtual ComboBox ComboSS
	{
		[CompilerGenerated]
		get
		{
			return _ComboSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			KeyPressEventHandler value2 = ComboSS_KeyPress;
			ComboBox comboBox = _ComboSS;
			if (comboBox != null)
			{
				comboBox.KeyPress -= value2;
			}
			_ComboSS = value;
			comboBox = _ComboSS;
			if (comboBox != null)
			{
				comboBox.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox TextBoxComment
	{
		[CompilerGenerated]
		get
		{
			return _TextBoxComment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBoxComment = value;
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

	internal virtual NumericUpDown NumericUpDown3
	{
		[CompilerGenerated]
		get
		{
			return _NumericUpDown3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_NumericUpDown3 = value;
		}
	}

	internal virtual NumericUpDown NumericUpDown4
	{
		[CompilerGenerated]
		get
		{
			return _NumericUpDown4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_NumericUpDown4 = value;
		}
	}

	internal virtual PictureBox PictureBox11
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox11 = value;
		}
	}

	internal virtual Label Label33
	{
		[CompilerGenerated]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual ComboBox ComboBox8
	{
		[CompilerGenerated]
		get
		{
			return _ComboBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ComboBox8 = value;
		}
	}

	internal virtual ComboBox ComboBox9
	{
		[CompilerGenerated]
		get
		{
			return _ComboBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ComboBox9 = value;
		}
	}

	internal virtual Label Label37
	{
		[CompilerGenerated]
		get
		{
			return _Label37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label37 = value;
		}
	}

	internal virtual ComboBox ComboBoxEnabled
	{
		[CompilerGenerated]
		get
		{
			return _ComboBoxEnabled;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ComboBoxEnabled = value;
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

	public frmCreateEditProfile()
	{
		Load += CreateEditProfile_Load;
		CreateCancel = false;
		isEdit = false;
		DSep = ".";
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmCreateEditProfile));
		this._ComboCPU = new System.Windows.Forms.ComboBox();
		this._TextDisplayName = new System.Windows.Forms.TextBox();
		this._ComboASW = new System.Windows.Forms.ComboBox();
		this._Label1 = new System.Windows.Forms.Label();
		this._Label2 = new System.Windows.Forms.Label();
		this._Label3 = new System.Windows.Forms.Label();
		this._Label4 = new System.Windows.Forms.Label();
		this._Label5 = new System.Windows.Forms.Label();
		this._ComboMethod = new System.Windows.Forms.ComboBox();
		this._GroupBox1 = new System.Windows.Forms.GroupBox();
		this._ComboBoxEnabled = new System.Windows.Forms.ComboBox();
		this._Label15 = new System.Windows.Forms.Label();
		this._Label33 = new System.Windows.Forms.Label();
		this._ComboBox8 = new System.Windows.Forms.ComboBox();
		this._ComboBox9 = new System.Windows.Forms.ComboBox();
		this._Label37 = new System.Windows.Forms.Label();
		this._PictureBox11 = new System.Windows.Forms.PictureBox();
		this._NumericUpDown3 = new System.Windows.Forms.NumericUpDown();
		this._NumericUpDown4 = new System.Windows.Forms.NumericUpDown();
		this._Label14 = new System.Windows.Forms.Label();
		this._Label13 = new System.Windows.Forms.Label();
		this._Label12 = new System.Windows.Forms.Label();
		this._TextBoxComment = new System.Windows.Forms.TextBox();
		this._Label11 = new System.Windows.Forms.Label();
		this._ComboSS = new System.Windows.Forms.ComboBox();
		this._PictureBox10 = new System.Windows.Forms.PictureBox();
		this._ComboAGPS = new System.Windows.Forms.ComboBox();
		this._Label10 = new System.Windows.Forms.Label();
		this._PictureBox9 = new System.Windows.Forms.PictureBox();
		this._ComboMirror = new System.Windows.Forms.ComboBox();
		this._Label9 = new System.Windows.Forms.Label();
		this._ComboBox1 = new System.Windows.Forms.ComboBox();
		this._Button3 = new System.Windows.Forms.Button();
		this._PictureBox8 = new System.Windows.Forms.PictureBox();
		this._TextBoxPath = new System.Windows.Forms.TextBox();
		this._Label8 = new System.Windows.Forms.Label();
		this._NumericUpDown2 = new System.Windows.Forms.NumericUpDown();
		this._PictureBox7 = new System.Windows.Forms.PictureBox();
		this._Label7 = new System.Windows.Forms.Label();
		this._NumericUpDown1 = new System.Windows.Forms.NumericUpDown();
		this._PictureBox6 = new System.Windows.Forms.PictureBox();
		this._Label6 = new System.Windows.Forms.Label();
		this._PictureBox5 = new System.Windows.Forms.PictureBox();
		this._PictureBox4 = new System.Windows.Forms.PictureBox();
		this._PictureBox3 = new System.Windows.Forms.PictureBox();
		this._PictureBox2 = new System.Windows.Forms.PictureBox();
		this._PictureBox1 = new System.Windows.Forms.PictureBox();
		this._ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this._Button1 = new System.Windows.Forms.Button();
		this._Button2 = new System.Windows.Forms.Button();
		this._GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._PictureBox11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox1).BeginInit();
		base.SuspendLayout();
		this._ComboCPU.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboCPU.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboCPU.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboCPU.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboCPU.FormattingEnabled = true;
		this._ComboCPU.Items.AddRange(new object[4] { "Default", "Normal", "Above Normal", "High" });
		this._ComboCPU.Location = new System.Drawing.Point(103, 149);
		this._ComboCPU.Name = "ComboCPU";
		this._ComboCPU.Size = new System.Drawing.Size(208, 23);
		this._ComboCPU.TabIndex = 18;
		this._TextDisplayName.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._TextDisplayName.Location = new System.Drawing.Point(104, 18);
		this._TextDisplayName.Name = "TextDisplayName";
		this._TextDisplayName.Size = new System.Drawing.Size(208, 21);
		this._TextDisplayName.TabIndex = 17;
		this._ComboASW.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboASW.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboASW.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboASW.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboASW.FormattingEnabled = true;
		this._ComboASW.Items.AddRange(new object[7] { "Auto", "Off", "45 Hz", "30 Hz", "18 Hz", "45 Hz forced", "Adaptive" });
		this._ComboASW.Location = new System.Drawing.Point(103, 89);
		this._ComboASW.Name = "ComboASW";
		this._ComboASW.Size = new System.Drawing.Size(208, 23);
		this._ComboASW.TabIndex = 16;
		this._Label1.AutoSize = true;
		this._Label1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label1.Location = new System.Drawing.Point(14, 24);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(62, 13);
		this._Label1.TabIndex = 19;
		this._Label1.Text = "Game/App:";
		this._Label2.AutoSize = true;
		this._Label2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label2.Location = new System.Drawing.Point(14, 57);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(84, 13);
		this._Label2.TabIndex = 20;
		this._Label2.Text = "Super Sampling:";
		this._Label3.AutoSize = true;
		this._Label3.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label3.Location = new System.Drawing.Point(14, 94);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(65, 13);
		this._Label3.TabIndex = 21;
		this._Label3.Text = "ASW Mode:";
		this._Label4.AutoSize = true;
		this._Label4.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label4.Location = new System.Drawing.Point(14, 154);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(66, 13);
		this._Label4.TabIndex = 22;
		this._Label4.Text = "CPU Priority:";
		this._Label5.AutoSize = true;
		this._Label5.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label5.Location = new System.Drawing.Point(14, 216);
		this._Label5.Name = "Label5";
		this._Label5.Size = new System.Drawing.Size(56, 13);
		this._Label5.TabIndex = 24;
		this._Label5.Text = "Detection:";
		this._ComboMethod.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboMethod.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboMethod.FormattingEnabled = true;
		this._ComboMethod.Items.AddRange(new object[2] { "WMI", "Timer" });
		this._ComboMethod.Location = new System.Drawing.Point(103, 211);
		this._ComboMethod.Name = "ComboMethod";
		this._ComboMethod.Size = new System.Drawing.Size(208, 23);
		this._ComboMethod.TabIndex = 25;
		this._GroupBox1.Controls.Add(this._ComboBoxEnabled);
		this._GroupBox1.Controls.Add(this._Label15);
		this._GroupBox1.Controls.Add(this._Label33);
		this._GroupBox1.Controls.Add(this._ComboBox8);
		this._GroupBox1.Controls.Add(this._ComboBox9);
		this._GroupBox1.Controls.Add(this._Label37);
		this._GroupBox1.Controls.Add(this._PictureBox11);
		this._GroupBox1.Controls.Add(this._NumericUpDown3);
		this._GroupBox1.Controls.Add(this._NumericUpDown4);
		this._GroupBox1.Controls.Add(this._Label14);
		this._GroupBox1.Controls.Add(this._Label13);
		this._GroupBox1.Controls.Add(this._Label12);
		this._GroupBox1.Controls.Add(this._TextBoxComment);
		this._GroupBox1.Controls.Add(this._Label11);
		this._GroupBox1.Controls.Add(this._ComboSS);
		this._GroupBox1.Controls.Add(this._PictureBox10);
		this._GroupBox1.Controls.Add(this._ComboAGPS);
		this._GroupBox1.Controls.Add(this._Label10);
		this._GroupBox1.Controls.Add(this._PictureBox9);
		this._GroupBox1.Controls.Add(this._ComboMirror);
		this._GroupBox1.Controls.Add(this._Label9);
		this._GroupBox1.Controls.Add(this._ComboBox1);
		this._GroupBox1.Controls.Add(this._Button3);
		this._GroupBox1.Controls.Add(this._PictureBox8);
		this._GroupBox1.Controls.Add(this._TextBoxPath);
		this._GroupBox1.Controls.Add(this._Label8);
		this._GroupBox1.Controls.Add(this._NumericUpDown2);
		this._GroupBox1.Controls.Add(this._PictureBox7);
		this._GroupBox1.Controls.Add(this._Label7);
		this._GroupBox1.Controls.Add(this._NumericUpDown1);
		this._GroupBox1.Controls.Add(this._PictureBox6);
		this._GroupBox1.Controls.Add(this._Label6);
		this._GroupBox1.Controls.Add(this._PictureBox5);
		this._GroupBox1.Controls.Add(this._PictureBox4);
		this._GroupBox1.Controls.Add(this._PictureBox3);
		this._GroupBox1.Controls.Add(this._PictureBox2);
		this._GroupBox1.Controls.Add(this._PictureBox1);
		this._GroupBox1.Controls.Add(this._TextDisplayName);
		this._GroupBox1.Controls.Add(this._ComboMethod);
		this._GroupBox1.Controls.Add(this._ComboASW);
		this._GroupBox1.Controls.Add(this._Label5);
		this._GroupBox1.Controls.Add(this._ComboCPU);
		this._GroupBox1.Controls.Add(this._Label4);
		this._GroupBox1.Controls.Add(this._Label3);
		this._GroupBox1.Controls.Add(this._Label1);
		this._GroupBox1.Controls.Add(this._Label2);
		this._GroupBox1.Location = new System.Drawing.Point(12, 2);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(754, 292);
		this._GroupBox1.TabIndex = 26;
		this._GroupBox1.TabStop = false;
		this._ComboBoxEnabled.FormattingEnabled = true;
		this._ComboBoxEnabled.Items.AddRange(new object[2] { "Yes", "No" });
		this._ComboBoxEnabled.Location = new System.Drawing.Point(550, 246);
		this._ComboBoxEnabled.Name = "ComboBoxEnabled";
		this._ComboBoxEnabled.Size = new System.Drawing.Size(162, 21);
		this._ComboBoxEnabled.TabIndex = 66;
		this._Label15.AutoSize = true;
		this._Label15.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label15.Location = new System.Drawing.Point(415, 249);
		this._Label15.Name = "Label15";
		this._Label15.Size = new System.Drawing.Size(49, 13);
		this._Label15.TabIndex = 65;
		this._Label15.Text = "Enabled:";
		this._Label33.AutoSize = true;
		this._Label33.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label33.Location = new System.Drawing.Point(415, 140);
		this._Label33.Name = "Label33";
		this._Label33.Size = new System.Drawing.Size(130, 13);
		this._Label33.TabIndex = 61;
		this._Label33.Text = "Force MipMap Generation";
		this._Label33.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._ComboBox8.BackColor = System.Drawing.Color.AliceBlue;
		this._ComboBox8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboBox8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboBox8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboBox8.FormattingEnabled = true;
		this._ComboBox8.Items.AddRange(new object[2] { "True", "False" });
		this._ComboBox8.Location = new System.Drawing.Point(551, 135);
		this._ComboBox8.Name = "ComboBox8";
		this._ComboBox8.Size = new System.Drawing.Size(162, 24);
		this._ComboBox8.TabIndex = 62;
		this._ComboBox9.BackColor = System.Drawing.Color.AliceBlue;
		this._ComboBox9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboBox9.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboBox9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboBox9.FormattingEnabled = true;
		this._ComboBox9.Items.AddRange(new object[21]
		{
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		this._ComboBox9.Location = new System.Drawing.Point(551, 173);
		this._ComboBox9.Name = "ComboBox9";
		this._ComboBox9.Size = new System.Drawing.Size(162, 24);
		this._ComboBox9.TabIndex = 64;
		this._Label37.AutoSize = true;
		this._Label37.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label37.Location = new System.Drawing.Point(415, 178);
		this._Label37.Name = "Label37";
		this._Label37.Size = new System.Drawing.Size(99, 13);
		this._Label37.TabIndex = 63;
		this._Label37.Text = "Offset MipMap Bias";
		this._Label37.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._PictureBox11.Image = (System.Drawing.Image)resources.GetObject("PictureBox11.Image");
		this._PictureBox11.Location = new System.Drawing.Point(729, 99);
		this._PictureBox11.Name = "PictureBox11";
		this._PictureBox11.Size = new System.Drawing.Size(19, 20);
		this._PictureBox11.TabIndex = 60;
		this._PictureBox11.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox11, resources.GetString("PictureBox11.ToolTip"));
		this._NumericUpDown3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._NumericUpDown3.DecimalPlaces = 2;
		this._NumericUpDown3.Increment = new decimal(new int[4] { 1, 0, 0, 131072 });
		this._NumericUpDown3.Location = new System.Drawing.Point(562, 97);
		this._NumericUpDown3.Maximum = new decimal(new int[4] { 2, 0, 0, 0 });
		this._NumericUpDown3.Name = "NumericUpDown3";
		this._NumericUpDown3.Size = new System.Drawing.Size(45, 20);
		this._NumericUpDown3.TabIndex = 59;
		this._NumericUpDown4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._NumericUpDown4.DecimalPlaces = 2;
		this._NumericUpDown4.Increment = new decimal(new int[4] { 1, 0, 0, 131072 });
		this._NumericUpDown4.Location = new System.Drawing.Point(669, 97);
		this._NumericUpDown4.Maximum = new decimal(new int[4] { 2, 0, 0, 0 });
		this._NumericUpDown4.Name = "NumericUpDown4";
		this._NumericUpDown4.Size = new System.Drawing.Size(45, 20);
		this._NumericUpDown4.TabIndex = 56;
		this._Label14.AutoSize = true;
		this._Label14.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label14.Location = new System.Drawing.Point(621, 99);
		this._Label14.Name = "Label14";
		this._Label14.Size = new System.Drawing.Size(42, 13);
		this._Label14.TabIndex = 55;
		this._Label14.Text = "Vertical";
		this._Label13.AutoSize = true;
		this._Label13.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label13.Location = new System.Drawing.Point(502, 99);
		this._Label13.Name = "Label13";
		this._Label13.Size = new System.Drawing.Size(54, 13);
		this._Label13.TabIndex = 54;
		this._Label13.Text = "Horizontal";
		this._Label12.AutoSize = true;
		this._Label12.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label12.Location = new System.Drawing.Point(415, 99);
		this._Label12.Name = "Label12";
		this._Label12.Size = new System.Drawing.Size(73, 13);
		this._Label12.TabIndex = 53;
		this._Label12.Text = "FoV Multiplier:";
		this._TextBoxComment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._TextBoxComment.Location = new System.Drawing.Point(550, 211);
		this._TextBoxComment.Name = "TextBoxComment";
		this._TextBoxComment.Size = new System.Drawing.Size(162, 21);
		this._TextBoxComment.TabIndex = 51;
		this._Label11.AutoSize = true;
		this._Label11.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label11.Location = new System.Drawing.Point(415, 216);
		this._Label11.Name = "Label11";
		this._Label11.Size = new System.Drawing.Size(54, 13);
		this._Label11.TabIndex = 52;
		this._Label11.Text = "Comment:";
		this._ComboSS.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboSS.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboSS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboSS.FormattingEnabled = true;
		this._ComboSS.Items.AddRange(new object[38]
		{
			"0", "0.7", "0.75", "0.8", "0.85", "0.9", "0.95", "1.0", "1.05", "1.1",
			"1.15", "1.2", "1.25", "1.3", "1.35", "1.4", "1.45", "1.5", "1.55", "1.6",
			"1.65", "1.7", "1.75", "1.8", "1.85", "1.9", "1.95", "2.0", "2.05", "2.1",
			"2.15", "2.2", "2.25", "2.3", "2.35", "2.4", "2.45", "2.5"
		});
		this._ComboSS.Location = new System.Drawing.Point(103, 52);
		this._ComboSS.Name = "ComboSS";
		this._ComboSS.Size = new System.Drawing.Size(208, 23);
		this._ComboSS.Sorted = true;
		this._ComboSS.TabIndex = 29;
		this._ComboSS.TabStop = false;
		this._PictureBox10.Image = (System.Drawing.Image)resources.GetObject("PictureBox10.Image");
		this._PictureBox10.Location = new System.Drawing.Point(729, 55);
		this._PictureBox10.Name = "PictureBox10";
		this._PictureBox10.Size = new System.Drawing.Size(19, 20);
		this._PictureBox10.TabIndex = 46;
		this._PictureBox10.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox10, "Enables or Disables Adaptive GPU Scaling. Setting this to Off might improve the experience in some games.");
		this._ComboAGPS.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboAGPS.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboAGPS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboAGPS.FormattingEnabled = true;
		this._ComboAGPS.Items.AddRange(new object[2] { "Off", "On" });
		this._ComboAGPS.Location = new System.Drawing.Point(505, 51);
		this._ComboAGPS.Name = "ComboAGPS";
		this._ComboAGPS.Size = new System.Drawing.Size(208, 23);
		this._ComboAGPS.TabIndex = 45;
		this._Label10.AutoSize = true;
		this._Label10.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label10.Location = new System.Drawing.Point(415, 56);
		this._Label10.Name = "Label10";
		this._Label10.Size = new System.Drawing.Size(71, 13);
		this._Label10.TabIndex = 44;
		this._Label10.Text = "GPU Scaling:";
		this._PictureBox9.Image = (System.Drawing.Image)resources.GetObject("PictureBox9.Image");
		this._PictureBox9.Location = new System.Drawing.Point(729, 17);
		this._PictureBox9.Name = "PictureBox9";
		this._PictureBox9.Size = new System.Drawing.Size(19, 20);
		this._PictureBox9.TabIndex = 43;
		this._PictureBox9.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox9, "Sets the window state of the app when it is launched.");
		this._ComboMirror.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboMirror.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboMirror.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboMirror.FormattingEnabled = true;
		this._ComboMirror.Items.AddRange(new object[3] { "Default", "Minimized", "Forced" });
		this._ComboMirror.Location = new System.Drawing.Point(505, 16);
		this._ComboMirror.Name = "ComboMirror";
		this._ComboMirror.Size = new System.Drawing.Size(208, 23);
		this._ComboMirror.TabIndex = 42;
		this._Label9.AutoSize = true;
		this._Label9.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label9.Location = new System.Drawing.Point(416, 21);
		this._Label9.Name = "Label9";
		this._Label9.Size = new System.Drawing.Size(73, 13);
		this._Label9.TabIndex = 41;
		this._Label9.Text = "Screen Mirror:";
		this._ComboBox1.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboBox1.FormattingEnabled = true;
		this._ComboBox1.Location = new System.Drawing.Point(104, 17);
		this._ComboBox1.Name = "ComboBox1";
		this._ComboBox1.Size = new System.Drawing.Size(208, 23);
		this._ComboBox1.Sorted = true;
		this._ComboBox1.TabIndex = 29;
		this._ComboBox1.Text = "- Select Game -";
		this._ComboBox1.Visible = false;
		this._Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button3.Location = new System.Drawing.Point(318, 19);
		this._Button3.Name = "Button3";
		this._Button3.Size = new System.Drawing.Size(26, 21);
		this._Button3.TabIndex = 29;
		this._Button3.Text = "..";
		this._ToolTip1.SetToolTip(this._Button3, "Manually browse for a game if it is not found in the list, or change profile .exe, e.g. the process that Oculus TrayTool will monitor.");
		this._Button3.UseVisualStyleBackColor = true;
		this._PictureBox8.Image = (System.Drawing.Image)resources.GetObject("PictureBox8.Image");
		this._PictureBox8.Location = new System.Drawing.Point(349, 249);
		this._PictureBox8.Name = "PictureBox8";
		this._PictureBox8.Size = new System.Drawing.Size(19, 20);
		this._PictureBox8.TabIndex = 40;
		this._PictureBox8.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox8, "The path to the executable that OTT should monitor.");
		this._TextBoxPath.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._TextBoxPath.Location = new System.Drawing.Point(104, 249);
		this._TextBoxPath.Name = "TextBoxPath";
		this._TextBoxPath.Size = new System.Drawing.Size(208, 21);
		this._TextBoxPath.TabIndex = 38;
		this._Label8.AutoSize = true;
		this._Label8.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label8.Location = new System.Drawing.Point(14, 254);
		this._Label8.Name = "Label8";
		this._Label8.Size = new System.Drawing.Size(56, 13);
		this._Label8.TabIndex = 39;
		this._Label8.Text = "EXE Path:";
		this._NumericUpDown2.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._NumericUpDown2.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this._NumericUpDown2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._NumericUpDown2.Location = new System.Drawing.Point(103, 178);
		this._NumericUpDown2.Name = "NumericUpDown2";
		this._NumericUpDown2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this._NumericUpDown2.Size = new System.Drawing.Size(208, 18);
		this._NumericUpDown2.TabIndex = 35;
		this._NumericUpDown2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._NumericUpDown2.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
		this._PictureBox7.Image = (System.Drawing.Image)resources.GetObject("PictureBox7.Image");
		this._PictureBox7.Location = new System.Drawing.Point(349, 176);
		this._PictureBox7.Name = "PictureBox7";
		this._PictureBox7.Size = new System.Drawing.Size(19, 20);
		this._PictureBox7.TabIndex = 37;
		this._PictureBox7.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox7, "Sets the delay before applying CPU Priority. Some games and apps require a bit more time to start up to successfully change PCU Priority.");
		this._Label7.AutoSize = true;
		this._Label7.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label7.Location = new System.Drawing.Point(25, 180);
		this._Label7.Name = "Label7";
		this._Label7.Size = new System.Drawing.Size(56, 13);
		this._Label7.TabIndex = 36;
		this._Label7.Text = "Set Delay:";
		this._NumericUpDown1.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._NumericUpDown1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this._NumericUpDown1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._NumericUpDown1.Location = new System.Drawing.Point(103, 118);
		this._NumericUpDown1.Name = "NumericUpDown1";
		this._NumericUpDown1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this._NumericUpDown1.Size = new System.Drawing.Size(208, 18);
		this._NumericUpDown1.TabIndex = 29;
		this._NumericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._NumericUpDown1.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
		this._PictureBox6.Image = (System.Drawing.Image)resources.GetObject("PictureBox6.Image");
		this._PictureBox6.Location = new System.Drawing.Point(349, 116);
		this._PictureBox6.Name = "PictureBox6";
		this._PictureBox6.Size = new System.Drawing.Size(19, 20);
		this._PictureBox6.TabIndex = 34;
		this._PictureBox6.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox6, "Sets the delay before applying ASW. Some games and apps require a bit more time to start up to successfully change ASW.");
		this._Label6.AutoSize = true;
		this._Label6.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label6.Location = new System.Drawing.Point(20, 119);
		this._Label6.Name = "Label6";
		this._Label6.Size = new System.Drawing.Size(56, 13);
		this._Label6.TabIndex = 33;
		this._Label6.Text = "Set Delay:";
		this._PictureBox5.Image = (System.Drawing.Image)resources.GetObject("PictureBox5.Image");
		this._PictureBox5.Location = new System.Drawing.Point(349, 214);
		this._PictureBox5.Name = "PictureBox5";
		this._PictureBox5.Size = new System.Drawing.Size(19, 20);
		this._PictureBox5.TabIndex = 31;
		this._PictureBox5.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox5, resources.GetString("PictureBox5.ToolTip"));
		this._PictureBox4.Image = (System.Drawing.Image)resources.GetObject("PictureBox4.Image");
		this._PictureBox4.Location = new System.Drawing.Point(349, 147);
		this._PictureBox4.Name = "PictureBox4";
		this._PictureBox4.Size = new System.Drawing.Size(19, 20);
		this._PictureBox4.TabIndex = 30;
		this._PictureBox4.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox4, "Makes Windows give this app a bit higher priority over other system resources. Can improve performance.");
		this._PictureBox3.Image = (System.Drawing.Image)resources.GetObject("PictureBox3.Image");
		this._PictureBox3.Location = new System.Drawing.Point(349, 87);
		this._PictureBox3.Name = "PictureBox3";
		this._PictureBox3.Size = new System.Drawing.Size(19, 20);
		this._PictureBox3.TabIndex = 29;
		this._PictureBox3.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox3, "Sets the mode for Asynchronous Space Warp (ASW). This should usualy be set to Auto unless you experience issues.");
		this._PictureBox2.Image = (System.Drawing.Image)resources.GetObject("PictureBox2.Image");
		this._PictureBox2.Location = new System.Drawing.Point(349, 55);
		this._PictureBox2.Name = "PictureBox2";
		this._PictureBox2.Size = new System.Drawing.Size(19, 20);
		this._PictureBox2.TabIndex = 28;
		this._PictureBox2.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox2, resources.GetString("PictureBox2.ToolTip"));
		this._PictureBox1.Image = (System.Drawing.Image)resources.GetObject("PictureBox1.Image");
		this._PictureBox1.Location = new System.Drawing.Point(349, 20);
		this._PictureBox1.Name = "PictureBox1";
		this._PictureBox1.Size = new System.Drawing.Size(19, 20);
		this._PictureBox1.TabIndex = 27;
		this._PictureBox1.TabStop = false;
		this._ToolTip1.SetToolTip(this._PictureBox1, resources.GetString("PictureBox1.ToolTip"));
		this._ToolTip1.AutoPopDelay = 15000;
		this._ToolTip1.InitialDelay = 200;
		this._ToolTip1.ReshowDelay = 100;
		this._Button1.Enabled = false;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(714, 300);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(52, 23);
		this._Button1.TabIndex = 27;
		this._Button1.Text = "OK";
		this._Button1.UseVisualStyleBackColor = true;
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button2.Location = new System.Drawing.Point(12, 300);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(52, 23);
		this._Button2.TabIndex = 28;
		this._Button2.Text = "Cancel";
		this._Button2.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(774, 329);
		base.ControlBox = false;
		base.Controls.Add(this._Button2);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._GroupBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Name = "frmCreateEditProfile";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Create/Edit Profile";
		base.TopMost = true;
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._PictureBox11).EndInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown3).EndInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown4).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox10).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox9).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox8).EndInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown2).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox7).EndInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown1).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox6).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox5).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox2).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox1).EndInit();
		base.ResumeLayout(false);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TextDisplayName.Text, null, TextCompare: false) == 0)
		{
			return;
		}
		MyProject.Forms.frmProfiles.TopMost = true;
		checked
		{
			if (Operators.CompareString(TextDisplayName.Text, "- All Games & Apps -", TextCompare: false) != 0)
			{
				pLaunchfile = Path.GetFileName(TextBoxPath.Text);
				pPath = TextBoxPath.Text;
				OTTDB.AddProfile(TextDisplayName.Text, ComboASW.Text, ComboSS.Text, ComboCPU.Text, pLaunchfile, pPath, ComboMethod.Text, NumericUpDown1.Value.ToString(), NumericUpDown2.Value.ToString(), ComboMirror.SelectedIndex.ToString(), ComboAGPS.SelectedIndex.ToString(), TextBoxComment.Text, NumericUpDown3.Value + " " + NumericUpDown4.Value, ComboBox8.Text, ComboBox9.Text, ComboBoxEnabled.Text);
			}
			else
			{
				Cursor = Cursors.WaitCursor;
				int num = ComboBox1.Items.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					GameItem gameItem = (GameItem)ComboBox1.Items[i];
					TextBoxPath.Text = gameItem.info;
					TextDisplayName.Text = gameItem.Name;
					pLaunchfile = Path.GetFileName(TextBoxPath.Text);
					pPath = TextBoxPath.Text;
					OTTDB.AddProfile(TextDisplayName.Text, ComboASW.Text, ComboSS.Text, ComboCPU.Text, pLaunchfile, pPath, ComboMethod.Text, NumericUpDown1.Value.ToString(), NumericUpDown2.Value.ToString(), ComboMirror.SelectedIndex.ToString(), ComboAGPS.SelectedIndex.ToString(), TextBoxComment.Text, NumericUpDown3.Value + " " + NumericUpDown4.Value, ComboBox8.Text, ComboBox9.Text, ComboBoxEnabled.Text);
				}
				Cursor = Cursors.Default;
			}
			OTTDB.GetProfiles();
			if (MyProject.Forms.FrmMain.HomeIsRunning | MySettingsProperty.Settings.StartAppwatcherOnStart)
			{
				if (OTTDB.numWMI > 0)
				{
					MyProject.Forms.FrmMain.CreateWatcher();
				}
				if (OTTDB.numTimer > 0)
				{
					MyProject.Forms.FrmMain.pTimer.Start();
				}
			}
			ComboBox1.Items.Remove(RuntimeHelpers.GetObjectValue(ComboBox1.SelectedItem));
			ComboBox1.Text = "- Select Game -";
			ComboSS.SelectedIndex = 0;
			ComboASW.SelectedIndex = 0;
			ComboCPU.SelectedIndex = 0;
			ComboMethod.SelectedIndex = 0;
			NumericUpDown1.Value = 5m;
			NumericUpDown2.Value = 5m;
			TextBoxPath.Text = "";
			TextDisplayName.Text = "";
			ComboMirror.SelectedIndex = 0;
			ComboAGPS.SelectedIndex = 1;
			NumericUpDown3.Value = 0m;
			NumericUpDown4.Value = 0m;
			ComboBoxEnabled.Text = "Yes";
			Close();
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		CreateCancel = true;
		ComboBox1.Text = "- Select Game -";
		ComboSS.SelectedIndex = 0;
		ComboASW.SelectedIndex = 0;
		ComboCPU.SelectedIndex = 0;
		ComboMethod.SelectedIndex = 0;
		NumericUpDown1.Value = 5m;
		NumericUpDown2.Value = 5m;
		TextBoxPath.Text = "";
		TextDisplayName.Text = "";
		ComboAGPS.SelectedIndex = 1;
		NumericUpDown3.Value = 0m;
		NumericUpDown4.Value = 0m;
		ComboBoxEnabled.Text = "Yes";
		Close();
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = "Browse...";
		if (Operators.CompareString(TextBoxPath.Text, "", TextCompare: false) != 0)
		{
			if (Directory.Exists(Path.GetDirectoryName(TextBoxPath.Text)))
			{
				openFileDialog.InitialDirectory = Path.GetDirectoryName(TextBoxPath.Text);
			}
		}
		else
		{
			openFileDialog.InitialDirectory = MyProject.Forms.FrmMain.OculusPath;
		}
		openFileDialog.Filter = "Executable files (*.exe)|*.exe";
		if (openFileDialog.ShowDialog() == DialogResult.OK)
		{
			TextDisplayName.Text = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
			TextDisplayName.Visible = true;
			ComboBox1.Visible = false;
			TextBoxPath.Text = openFileDialog.FileName;
			Button1.Enabled = true;
		}
	}

	private void CreateEditProfile_Load(object sender, EventArgs e)
	{
		ToolTip1.SetToolTip(PictureBox2, "Sets the level of Super Sampling, or Pixel Density, to apply to the app when it is started.\r\nThis value acts as a multiplier, it is not the definitive value the app will get.\r\nThat depends on what the native Pixeld Density the app runs att.\r\nUse the Pixel Density Visual HUD to check what you actually get, and adjust this value to get the desired result.");
		ToolTip1.SetToolTip(PictureBox3, "Sets the mode for Asynchronous Space Warp (ASW).\r\nThis should usualy be set to Auto unless you experience issues.");
		ToolTip1.SetToolTip(PictureBox4, "Makes Windows give this app a bit higher priority over other system resources.\r\n Can improve performance.");
		ToolTip1.SetToolTip(PictureBox5, "Determines how OTT should detect this app. WMI is default and has less impact on CPU performace\r\nbut is less accurate in detecting games starts. Might not work for every game.\r\nThe Timer method consumes more CPU bit is a lot more accurate.\r\nUse Timer for the apps that do not work with WMI.");
		ToolTip1.SetToolTip(PictureBox8, "The path to the executable that OTT should monitor. This is usally correct and should in most\r\ncases not be touched. But in some cases it might be neccessary to modify this\r\nso OTT detects the right process.");
		ToolTip1.SetToolTip(PictureBox11, "Setting this to a value lower than 1, for example 0.8, will cause a lower FOV in the headset which\r\nwill increase the FPS due to less pixels being drawn.\r\nUsing a value higher than 1 will only affect the Mirror view on your desktop.");
	}

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(ComboBox1.SelectedItem.ToString(), "- All Games & Apps -", TextCompare: false) != 0)
		{
			GameItem gameItem = (GameItem)ComboBox1.SelectedItem;
			TextBoxPath.Text = gameItem.info;
			TextDisplayName.Text = gameItem.Name;
		}
		else
		{
			TextDisplayName.Text = "- All Games & Apps -";
		}
		Button1.Enabled = true;
	}

	private void ComboBox1_TextChanged(object sender, EventArgs e)
	{
		TextDisplayName.Text = ComboBox1.Text;
	}

	private void ComboSS_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsNumber(e.KeyChar) & (e.KeyChar != '.') & (Convert.ToInt32(e.KeyChar) != 8))
		{
			if (e.KeyChar == Conversions.ToChar(DSep))
			{
				e.Handled = true;
			}
			else
			{
				e.Handled = true;
			}
		}
	}
}
