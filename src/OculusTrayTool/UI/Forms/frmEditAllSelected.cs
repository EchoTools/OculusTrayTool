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
public class frmEditAllSelected : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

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
	[AccessedThroughProperty("PictureBox9")]
	private PictureBox _PictureBox9;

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
	[AccessedThroughProperty("ComboMethod")]
	private ComboBox _ComboMethod;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboASW")]
	private ComboBox _ComboASW;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboCPU")]
	private ComboBox _ComboCPU;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ComboSS")]
	private ComboBox _ComboSS;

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
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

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
	[AccessedThroughProperty("PictureBox11")]
	private PictureBox _PictureBox11;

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
	[AccessedThroughProperty("Label14")]
	private Label _Label14;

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

	public frmEditAllSelected()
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmEditAllSelected));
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
		this._PictureBox10 = new System.Windows.Forms.PictureBox();
		this._ComboAGPS = new System.Windows.Forms.ComboBox();
		this._Label10 = new System.Windows.Forms.Label();
		this._PictureBox9 = new System.Windows.Forms.PictureBox();
		this._ComboMirror = new System.Windows.Forms.ComboBox();
		this._Label9 = new System.Windows.Forms.Label();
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
		this._ComboMethod = new System.Windows.Forms.ComboBox();
		this._ComboASW = new System.Windows.Forms.ComboBox();
		this._Label5 = new System.Windows.Forms.Label();
		this._ComboCPU = new System.Windows.Forms.ComboBox();
		this._Label4 = new System.Windows.Forms.Label();
		this._ComboSS = new System.Windows.Forms.ComboBox();
		this._Label3 = new System.Windows.Forms.Label();
		this._Label2 = new System.Windows.Forms.Label();
		this._Button2 = new System.Windows.Forms.Button();
		this._Button1 = new System.Windows.Forms.Button();
		this._Label1 = new System.Windows.Forms.Label();
		this._GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._PictureBox11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox2).BeginInit();
		base.SuspendLayout();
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
		this._GroupBox1.Controls.Add(this._PictureBox10);
		this._GroupBox1.Controls.Add(this._ComboAGPS);
		this._GroupBox1.Controls.Add(this._Label10);
		this._GroupBox1.Controls.Add(this._PictureBox9);
		this._GroupBox1.Controls.Add(this._ComboMirror);
		this._GroupBox1.Controls.Add(this._Label9);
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
		this._GroupBox1.Controls.Add(this._ComboMethod);
		this._GroupBox1.Controls.Add(this._ComboASW);
		this._GroupBox1.Controls.Add(this._Label5);
		this._GroupBox1.Controls.Add(this._ComboCPU);
		this._GroupBox1.Controls.Add(this._Label4);
		this._GroupBox1.Controls.Add(this._ComboSS);
		this._GroupBox1.Controls.Add(this._Label3);
		this._GroupBox1.Controls.Add(this._Label2);
		this._GroupBox1.Location = new System.Drawing.Point(15, 36);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(738, 238);
		this._GroupBox1.TabIndex = 27;
		this._GroupBox1.TabStop = false;
		this._ComboBoxEnabled.FormattingEnabled = true;
		this._ComboBoxEnabled.Items.AddRange(new object[2] { "Yes", "No" });
		this._ComboBoxEnabled.Location = new System.Drawing.Point(517, 202);
		this._ComboBoxEnabled.Name = "ComboBoxEnabled";
		this._ComboBoxEnabled.Size = new System.Drawing.Size(172, 21);
		this._ComboBoxEnabled.TabIndex = 73;
		this._Label15.AutoSize = true;
		this._Label15.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label15.Location = new System.Drawing.Point(382, 205);
		this._Label15.Name = "Label15";
		this._Label15.Size = new System.Drawing.Size(49, 13);
		this._Label15.TabIndex = 72;
		this._Label15.Text = "Enabled:";
		this._Label33.AutoSize = true;
		this._Label33.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label33.Location = new System.Drawing.Point(382, 99);
		this._Label33.Name = "Label33";
		this._Label33.Size = new System.Drawing.Size(129, 13);
		this._Label33.TabIndex = 68;
		this._Label33.Text = "Force MipMap On Layers:";
		this._Label33.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._ComboBox8.BackColor = System.Drawing.Color.AliceBlue;
		this._ComboBox8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboBox8.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboBox8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboBox8.FormattingEnabled = true;
		this._ComboBox8.Items.AddRange(new object[2] { "True", "False" });
		this._ComboBox8.Location = new System.Drawing.Point(517, 94);
		this._ComboBox8.Name = "ComboBox8";
		this._ComboBox8.Size = new System.Drawing.Size(173, 24);
		this._ComboBox8.TabIndex = 69;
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
		this._ComboBox9.Location = new System.Drawing.Point(517, 127);
		this._ComboBox9.Name = "ComboBox9";
		this._ComboBox9.Size = new System.Drawing.Size(173, 24);
		this._ComboBox9.TabIndex = 71;
		this._Label37.AutoSize = true;
		this._Label37.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label37.Location = new System.Drawing.Point(381, 132);
		this._Label37.Name = "Label37";
		this._Label37.Size = new System.Drawing.Size(130, 13);
		this._Label37.TabIndex = 70;
		this._Label37.Text = "Offset MipMap On Layers:";
		this._Label37.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this._PictureBox11.Image = (System.Drawing.Image)resources.GetObject("PictureBox11.Image");
		this._PictureBox11.Location = new System.Drawing.Point(702, 60);
		this._PictureBox11.Name = "PictureBox11";
		this._PictureBox11.Size = new System.Drawing.Size(19, 20);
		this._PictureBox11.TabIndex = 67;
		this._PictureBox11.TabStop = false;
		this._NumericUpDown3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._NumericUpDown3.DecimalPlaces = 2;
		this._NumericUpDown3.Increment = new decimal(new int[4] { 1, 0, 0, 131072 });
		this._NumericUpDown3.Location = new System.Drawing.Point(528, 60);
		this._NumericUpDown3.Maximum = new decimal(new int[4] { 2, 0, 0, 0 });
		this._NumericUpDown3.Name = "NumericUpDown3";
		this._NumericUpDown3.Size = new System.Drawing.Size(45, 20);
		this._NumericUpDown3.TabIndex = 66;
		this._NumericUpDown4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._NumericUpDown4.DecimalPlaces = 2;
		this._NumericUpDown4.Increment = new decimal(new int[4] { 1, 0, 0, 131072 });
		this._NumericUpDown4.Location = new System.Drawing.Point(645, 60);
		this._NumericUpDown4.Maximum = new decimal(new int[4] { 2, 0, 0, 0 });
		this._NumericUpDown4.Name = "NumericUpDown4";
		this._NumericUpDown4.Size = new System.Drawing.Size(45, 20);
		this._NumericUpDown4.TabIndex = 65;
		this._Label14.AutoSize = true;
		this._Label14.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label14.Location = new System.Drawing.Point(597, 62);
		this._Label14.Name = "Label14";
		this._Label14.Size = new System.Drawing.Size(42, 13);
		this._Label14.TabIndex = 64;
		this._Label14.Text = "Vertical";
		this._Label13.AutoSize = true;
		this._Label13.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label13.Location = new System.Drawing.Point(469, 62);
		this._Label13.Name = "Label13";
		this._Label13.Size = new System.Drawing.Size(54, 13);
		this._Label13.TabIndex = 63;
		this._Label13.Text = "Horizontal";
		this._Label12.AutoSize = true;
		this._Label12.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label12.Location = new System.Drawing.Point(382, 62);
		this._Label12.Name = "Label12";
		this._Label12.Size = new System.Drawing.Size(73, 13);
		this._Label12.TabIndex = 62;
		this._Label12.Text = "FoV Multiplier:";
		this._TextBoxComment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._TextBoxComment.Location = new System.Drawing.Point(517, 166);
		this._TextBoxComment.Name = "TextBoxComment";
		this._TextBoxComment.Size = new System.Drawing.Size(172, 21);
		this._TextBoxComment.TabIndex = 54;
		this._Label11.AutoSize = true;
		this._Label11.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label11.Location = new System.Drawing.Point(381, 171);
		this._Label11.Name = "Label11";
		this._Label11.Size = new System.Drawing.Size(54, 13);
		this._Label11.TabIndex = 55;
		this._Label11.Text = "Comment:";
		this._PictureBox10.Image = (System.Drawing.Image)resources.GetObject("PictureBox10.Image");
		this._PictureBox10.Location = new System.Drawing.Point(702, 22);
		this._PictureBox10.Name = "PictureBox10";
		this._PictureBox10.Size = new System.Drawing.Size(19, 20);
		this._PictureBox10.TabIndex = 46;
		this._PictureBox10.TabStop = false;
		this._ComboAGPS.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboAGPS.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboAGPS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboAGPS.FormattingEnabled = true;
		this._ComboAGPS.Items.AddRange(new object[2] { "Off", "On" });
		this._ComboAGPS.Location = new System.Drawing.Point(472, 19);
		this._ComboAGPS.Name = "ComboAGPS";
		this._ComboAGPS.Size = new System.Drawing.Size(218, 23);
		this._ComboAGPS.TabIndex = 45;
		this._Label10.AutoSize = true;
		this._Label10.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label10.Location = new System.Drawing.Point(382, 24);
		this._Label10.Name = "Label10";
		this._Label10.Size = new System.Drawing.Size(71, 13);
		this._Label10.TabIndex = 44;
		this._Label10.Text = "GPU Scaling:";
		this._PictureBox9.Image = (System.Drawing.Image)resources.GetObject("PictureBox9.Image");
		this._PictureBox9.Location = new System.Drawing.Point(334, 208);
		this._PictureBox9.Name = "PictureBox9";
		this._PictureBox9.Size = new System.Drawing.Size(19, 20);
		this._PictureBox9.TabIndex = 43;
		this._PictureBox9.TabStop = false;
		this._ComboMirror.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboMirror.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboMirror.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboMirror.FormattingEnabled = true;
		this._ComboMirror.Items.AddRange(new object[3] { "Default", "Minimized", "Forced" });
		this._ComboMirror.Location = new System.Drawing.Point(104, 205);
		this._ComboMirror.Name = "ComboMirror";
		this._ComboMirror.Size = new System.Drawing.Size(218, 23);
		this._ComboMirror.TabIndex = 42;
		this._Label9.AutoSize = true;
		this._Label9.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label9.Location = new System.Drawing.Point(14, 210);
		this._Label9.Name = "Label9";
		this._Label9.Size = new System.Drawing.Size(73, 13);
		this._Label9.TabIndex = 41;
		this._Label9.Text = "Screen Mirror:";
		this._NumericUpDown2.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._NumericUpDown2.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this._NumericUpDown2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._NumericUpDown2.Location = new System.Drawing.Point(104, 140);
		this._NumericUpDown2.Minimum = new decimal(new int[4] { 1, 0, 0, -2147483648 });
		this._NumericUpDown2.Name = "NumericUpDown2";
		this._NumericUpDown2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this._NumericUpDown2.Size = new System.Drawing.Size(219, 18);
		this._NumericUpDown2.TabIndex = 35;
		this._NumericUpDown2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._NumericUpDown2.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
		this._PictureBox7.Image = (System.Drawing.Image)resources.GetObject("PictureBox7.Image");
		this._PictureBox7.Location = new System.Drawing.Point(334, 138);
		this._PictureBox7.Name = "PictureBox7";
		this._PictureBox7.Size = new System.Drawing.Size(19, 20);
		this._PictureBox7.TabIndex = 37;
		this._PictureBox7.TabStop = false;
		this._Label7.AutoSize = true;
		this._Label7.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label7.Location = new System.Drawing.Point(24, 141);
		this._Label7.Name = "Label7";
		this._Label7.Size = new System.Drawing.Size(56, 13);
		this._Label7.TabIndex = 36;
		this._Label7.Text = "Set Delay:";
		this._NumericUpDown1.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._NumericUpDown1.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this._NumericUpDown1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._NumericUpDown1.Location = new System.Drawing.Point(104, 77);
		this._NumericUpDown1.Minimum = new decimal(new int[4] { 1, 0, 0, -2147483648 });
		this._NumericUpDown1.Name = "NumericUpDown1";
		this._NumericUpDown1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		this._NumericUpDown1.Size = new System.Drawing.Size(219, 18);
		this._NumericUpDown1.TabIndex = 29;
		this._NumericUpDown1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this._NumericUpDown1.UpDownAlign = System.Windows.Forms.LeftRightAlignment.Left;
		this._PictureBox6.Image = (System.Drawing.Image)resources.GetObject("PictureBox6.Image");
		this._PictureBox6.Location = new System.Drawing.Point(334, 78);
		this._PictureBox6.Name = "PictureBox6";
		this._PictureBox6.Size = new System.Drawing.Size(19, 20);
		this._PictureBox6.TabIndex = 34;
		this._PictureBox6.TabStop = false;
		this._Label6.AutoSize = true;
		this._Label6.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label6.Location = new System.Drawing.Point(24, 78);
		this._Label6.Name = "Label6";
		this._Label6.Size = new System.Drawing.Size(56, 13);
		this._Label6.TabIndex = 33;
		this._Label6.Text = "Set Delay:";
		this._PictureBox5.Image = (System.Drawing.Image)resources.GetObject("PictureBox5.Image");
		this._PictureBox5.Location = new System.Drawing.Point(334, 176);
		this._PictureBox5.Name = "PictureBox5";
		this._PictureBox5.Size = new System.Drawing.Size(19, 20);
		this._PictureBox5.TabIndex = 31;
		this._PictureBox5.TabStop = false;
		this._PictureBox4.Image = (System.Drawing.Image)resources.GetObject("PictureBox4.Image");
		this._PictureBox4.Location = new System.Drawing.Point(334, 111);
		this._PictureBox4.Name = "PictureBox4";
		this._PictureBox4.Size = new System.Drawing.Size(19, 20);
		this._PictureBox4.TabIndex = 30;
		this._PictureBox4.TabStop = false;
		this._PictureBox3.Image = (System.Drawing.Image)resources.GetObject("PictureBox3.Image");
		this._PictureBox3.Location = new System.Drawing.Point(334, 51);
		this._PictureBox3.Name = "PictureBox3";
		this._PictureBox3.Size = new System.Drawing.Size(19, 20);
		this._PictureBox3.TabIndex = 29;
		this._PictureBox3.TabStop = false;
		this._PictureBox2.Image = (System.Drawing.Image)resources.GetObject("PictureBox2.Image");
		this._PictureBox2.Location = new System.Drawing.Point(334, 19);
		this._PictureBox2.Name = "PictureBox2";
		this._PictureBox2.Size = new System.Drawing.Size(19, 20);
		this._PictureBox2.TabIndex = 28;
		this._PictureBox2.TabStop = false;
		this._ComboMethod.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboMethod.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboMethod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboMethod.FormattingEnabled = true;
		this._ComboMethod.Items.AddRange(new object[2] { "WMI", "Timer" });
		this._ComboMethod.Location = new System.Drawing.Point(104, 171);
		this._ComboMethod.Name = "ComboMethod";
		this._ComboMethod.Size = new System.Drawing.Size(218, 23);
		this._ComboMethod.TabIndex = 25;
		this._ComboASW.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboASW.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboASW.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboASW.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboASW.FormattingEnabled = true;
		this._ComboASW.Items.AddRange(new object[7] { "Auto", "Off", "45 Hz", "30 Hz", "18 Hz", "45 Hz forced", "Adaptive" });
		this._ComboASW.Location = new System.Drawing.Point(104, 48);
		this._ComboASW.Name = "ComboASW";
		this._ComboASW.Size = new System.Drawing.Size(218, 23);
		this._ComboASW.TabIndex = 16;
		this._Label5.AutoSize = true;
		this._Label5.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label5.Location = new System.Drawing.Point(15, 181);
		this._Label5.Name = "Label5";
		this._Label5.Size = new System.Drawing.Size(56, 13);
		this._Label5.TabIndex = 24;
		this._Label5.Text = "Detection:";
		this._ComboCPU.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboCPU.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._ComboCPU.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboCPU.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboCPU.FormattingEnabled = true;
		this._ComboCPU.Items.AddRange(new object[4] { "Default", "Normal", "Above Normal", "High" });
		this._ComboCPU.Location = new System.Drawing.Point(104, 111);
		this._ComboCPU.Name = "ComboCPU";
		this._ComboCPU.Size = new System.Drawing.Size(218, 23);
		this._ComboCPU.TabIndex = 18;
		this._Label4.AutoSize = true;
		this._Label4.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label4.Location = new System.Drawing.Point(14, 116);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(66, 13);
		this._Label4.TabIndex = 22;
		this._Label4.Text = "CPU Priority:";
		this._ComboSS.BackColor = System.Drawing.SystemColors.InactiveBorder;
		this._ComboSS.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._ComboSS.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._ComboSS.FormattingEnabled = true;
		this._ComboSS.Items.AddRange(new object[20]
		{
			"0.7", "0.8", "0.9", "0", "1.0", "1.1", "1.2", "1.3", "1.4", "1.5",
			"1.6", "1.7", "1.8", "1.9", "2.0", "2.1", "2.2", "2.3", "2.4", "2.5"
		});
		this._ComboSS.Location = new System.Drawing.Point(104, 19);
		this._ComboSS.Name = "ComboSS";
		this._ComboSS.Size = new System.Drawing.Size(218, 23);
		this._ComboSS.TabIndex = 15;
		this._Label3.AutoSize = true;
		this._Label3.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label3.Location = new System.Drawing.Point(15, 53);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(65, 13);
		this._Label3.TabIndex = 21;
		this._Label3.Text = "ASW Mode:";
		this._Label2.AutoSize = true;
		this._Label2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label2.Location = new System.Drawing.Point(14, 25);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(84, 13);
		this._Label2.TabIndex = 20;
		this._Label2.Text = "Super Sampling:";
		this._Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button2.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button2.Location = new System.Drawing.Point(15, 280);
		this._Button2.Name = "Button2";
		this._Button2.Size = new System.Drawing.Size(52, 23);
		this._Button2.TabIndex = 30;
		this._Button2.Text = "Cancel";
		this._Button2.UseVisualStyleBackColor = true;
		this._Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Button1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Button1.Location = new System.Drawing.Point(698, 280);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(55, 23);
		this._Button1.TabIndex = 29;
		this._Button1.Text = "Update";
		this._Button1.UseVisualStyleBackColor = true;
		this._Label1.AutoSize = true;
		this._Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._Label1.ForeColor = System.Drawing.Color.DodgerBlue;
		this._Label1.Location = new System.Drawing.Point(12, 9);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(295, 15);
		this._Label1.TabIndex = 31;
		this._Label1.Text = "Leave any value that you do not want to update blank.";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(765, 312);
		base.ControlBox = false;
		base.Controls.Add(this._Label1);
		base.Controls.Add(this._Button2);
		base.Controls.Add(this._Button1);
		base.Controls.Add(this._GroupBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Name = "frmEditAllSelected";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Edit All Selected";
		base.TopMost = true;
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._PictureBox11).EndInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown3).EndInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown4).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox10).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox9).EndInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown2).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox7).EndInit();
		((System.ComponentModel.ISupportInitialize)this._NumericUpDown1).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox6).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox5).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox4).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox3).EndInit();
		((System.ComponentModel.ISupportInitialize)this._PictureBox2).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		try
		{
			foreach (ListViewItem checkedItem in MyProject.Forms.frmProfiles.ListView1.CheckedItems)
			{
				string[] array = Strings.Split(Conversions.ToString(checkedItem.Tag), ",");
				string displayname = array[0];
				string ppdp = array[1];
				string asw = array[2];
				string priority = array[4];
				string method = array[3];
				string path = array[5];
				string aswdelay = array[6];
				string cpudelay = array[7];
				string text = array[8];
				if (Operators.CompareString(text, "Default", TextCompare: false) == 0)
				{
					text = "0";
				}
				if (Operators.CompareString(text, "Minimized", TextCompare: false) == 0)
				{
					text = "1";
				}
				if (Operators.CompareString(text, "Forced", TextCompare: false) == 0)
				{
					text = "2";
				}
				string text2 = array[9];
				if (Operators.CompareString(text2, "On", TextCompare: false) == 0)
				{
					text2 = Conversions.ToString(1);
				}
				if (Operators.CompareString(text2, "Off", TextCompare: false) == 0)
				{
					text2 = Conversions.ToString(0);
				}
				string comment = array[10];
				string text3 = array[11];
				string text4 = array[12];
				string text5 = array[13];
				string text6 = array[14];
				if (Operators.CompareString(ComboSS.Text, "", TextCompare: false) != 0)
				{
					ppdp = ComboSS.Text;
				}
				if (Operators.CompareString(ComboASW.Text, "", TextCompare: false) != 0)
				{
					asw = ComboASW.Text;
				}
				if (Operators.CompareString(NumericUpDown1.Text, "", TextCompare: false) != 0)
				{
					aswdelay = NumericUpDown1.Value.ToString();
				}
				if (Operators.CompareString(ComboCPU.Text, "", TextCompare: false) != 0)
				{
					priority = ComboCPU.Text;
				}
				if (Operators.CompareString(NumericUpDown2.Text, "", TextCompare: false) != 0)
				{
					cpudelay = NumericUpDown2.Value.ToString();
				}
				if (Operators.CompareString(ComboMethod.Text, "", TextCompare: false) != 0)
				{
					method = ComboMethod.Text;
				}
				if (Operators.CompareString(ComboMirror.Text, "", TextCompare: false) != 0)
				{
					text = ComboMirror.SelectedIndex.ToString();
				}
				if (Operators.CompareString(ComboAGPS.Text, "", TextCompare: false) != 0)
				{
					text2 = ComboAGPS.SelectedIndex.ToString();
				}
				if (Operators.CompareString(TextBoxComment.Text, "", TextCompare: false) != 0)
				{
					comment = TextBoxComment.Text;
				}
				OTTDB.AddProfile(displayname, asw, ppdp, priority, Path.GetFileName(path), path, method, aswdelay, cpudelay, text, text2, comment, NumericUpDown3.Value + " " + NumericUpDown4.Value, ComboBox8.Text, ComboBox9.Text, ComboBoxEnabled.Text);
			}
			OTTDB.GetProfiles();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("Update all selected profiles: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
		Cursor = Cursors.Default;
		Close();
	}

	private void ComboSS_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsNumber(e.KeyChar) & (e.KeyChar != '.') & (Convert.ToInt32(e.KeyChar) != 8))
		{
			object value = default;
			if (e.KeyChar == Conversions.ToChar(value))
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
