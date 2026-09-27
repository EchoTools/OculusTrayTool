using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using OculusTrayTool.My;

namespace OculusTrayTool;

[DesignerGenerated]
public class frmImportSteamApps : Form
{
	private delegate T Func<T>();

	private delegate void Func();

	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lvwAppList")]
	private ListView _lvwAppList;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colAppId")]
	private ColumnHeader _colAppId;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colName")]
	private ColumnHeader _colName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colType")]
	private ColumnHeader _colType;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colGenre")]
	private ColumnHeader _colGenre;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colPublisher")]
	private ColumnHeader _colPublisher;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colDeveloper")]
	private ColumnHeader _colDeveloper;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colExecutable")]
	private ColumnHeader _colExecutable;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colArguments")]
	private ColumnHeader _colArguments;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colOSList")]
	private ColumnHeader _colOSList;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colReleaseDate")]
	private ColumnHeader _colReleaseDate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colDescription")]
	private ColumnHeader _colDescription;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsApps")]
	private ToolStrip _tsApps;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ssApps")]
	private StatusStrip _ssApps;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsbImportApps")]
	private ToolStripButton _tsbImportApps;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsbDownloadAssets")]
	private ToolStripButton _tsbDownloadAssets;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colLibraryFolder")]
	private ColumnHeader _colLibraryFolder;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colInstallDir")]
	private ColumnHeader _colInstallDir;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cmsApps")]
	private ContextMenuStrip _cmsApps;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsmiOpenFileLocation")]
	private ToolStripMenuItem _tsmiOpenFileLocation;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsmiLaunchApp")]
	private ToolStripMenuItem _tsmiLaunchApp;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsbRemoveApps")]
	private ToolStripButton _tsbRemoveApps;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("colInstalled")]
	private ColumnHeader _colInstalled;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("imApps")]
	private ImageList _imApps;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsbRefresh")]
	private ToolStripButton _tsbRefresh;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("toolStripSeparator3")]
	private ToolStripSeparator _toolStripSeparator3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsbSelectAll")]
	private ToolStripButton _tsbSelectAll;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsbClear")]
	private ToolStripButton _tsbClear;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("toolStripSeparator1")]
	private ToolStripSeparator _toolStripSeparator1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("toolStripSeparator2")]
	private ToolStripSeparator _toolStripSeparator2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsbStartService")]
	private ToolStripButton _tsbStartService;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsbStopService")]
	private ToolStripButton _tsbStopService;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("toolStripSeparator4")]
	private ToolStripSeparator _toolStripSeparator4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tscbVrManifest")]
	private ToolStripCheckBox _tscbVrManifest;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tstbSearch")]
	private ToolStripSpringTextBox _tstbSearch;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsbSearch")]
	private ToolStripButton _tsbSearch;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsbRestartService")]
	private ToolStripButton _tsbRestartService;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tslSearch")]
	private ToolStripLabel _tslSearch;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("toolStripSeparator5")]
	private ToolStripSeparator _toolStripSeparator5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("panel1")]
	private Panel _panel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pictureBox1")]
	private PictureBox _pictureBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("tsslHeadsoftLogo")]
	private ToolStripStatusLabel _tsslHeadsoftLogo;

	private ListViewColumnSorter m_lvwColumnSorter;

	internal virtual ListView lvwAppList
	{
		[CompilerGenerated]
		get
		{
			return _lvwAppList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			ColumnClickEventHandler value2 = lvwAppList_ColumnClick;
			ListView listView = _lvwAppList;
			if (listView != null)
			{
				listView.ColumnClick -= value2;
			}
			_lvwAppList = value;
			listView = _lvwAppList;
			if (listView != null)
			{
				listView.ColumnClick += value2;
			}
		}
	}

	internal virtual ColumnHeader colAppId
	{
		[CompilerGenerated]
		get
		{
			return _colAppId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colAppId = value;
		}
	}

	internal virtual ColumnHeader colName
	{
		[CompilerGenerated]
		get
		{
			return _colName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colName = value;
		}
	}

	internal virtual ColumnHeader colType
	{
		[CompilerGenerated]
		get
		{
			return _colType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colType = value;
		}
	}

	internal virtual ColumnHeader colGenre
	{
		[CompilerGenerated]
		get
		{
			return _colGenre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colGenre = value;
		}
	}

	internal virtual ColumnHeader colPublisher
	{
		[CompilerGenerated]
		get
		{
			return _colPublisher;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colPublisher = value;
		}
	}

	internal virtual ColumnHeader colDeveloper
	{
		[CompilerGenerated]
		get
		{
			return _colDeveloper;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDeveloper = value;
		}
	}

	internal virtual ColumnHeader colExecutable
	{
		[CompilerGenerated]
		get
		{
			return _colExecutable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colExecutable = value;
		}
	}

	internal virtual ColumnHeader colArguments
	{
		[CompilerGenerated]
		get
		{
			return _colArguments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colArguments = value;
		}
	}

	internal virtual ColumnHeader colOSList
	{
		[CompilerGenerated]
		get
		{
			return _colOSList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colOSList = value;
		}
	}

	internal virtual ColumnHeader colReleaseDate
	{
		[CompilerGenerated]
		get
		{
			return _colReleaseDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colReleaseDate = value;
		}
	}

	internal virtual ColumnHeader colDescription
	{
		[CompilerGenerated]
		get
		{
			return _colDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colDescription = value;
		}
	}

	internal virtual ToolStrip tsApps
	{
		[CompilerGenerated]
		get
		{
			return _tsApps;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tsApps = value;
		}
	}

	internal virtual StatusStrip ssApps
	{
		[CompilerGenerated]
		get
		{
			return _ssApps;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ssApps = value;
		}
	}

	internal virtual ToolStripButton tsbImportApps
	{
		[CompilerGenerated]
		get
		{
			return _tsbImportApps;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsbImportApps_Click;
			ToolStripButton toolStripButton = _tsbImportApps;
			if (toolStripButton != null)
			{
				toolStripButton.Click -= value2;
			}
			_tsbImportApps = value;
			toolStripButton = _tsbImportApps;
			if (toolStripButton != null)
			{
				toolStripButton.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton tsbDownloadAssets
	{
		[CompilerGenerated]
		get
		{
			return _tsbDownloadAssets;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsbDownloadAssets_Click;
			ToolStripButton toolStripButton = _tsbDownloadAssets;
			if (toolStripButton != null)
			{
				toolStripButton.Click -= value2;
			}
			_tsbDownloadAssets = value;
			toolStripButton = _tsbDownloadAssets;
			if (toolStripButton != null)
			{
				toolStripButton.Click += value2;
			}
		}
	}

	internal virtual ColumnHeader colLibraryFolder
	{
		[CompilerGenerated]
		get
		{
			return _colLibraryFolder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colLibraryFolder = value;
		}
	}

	internal virtual ColumnHeader colInstallDir
	{
		[CompilerGenerated]
		get
		{
			return _colInstallDir;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colInstallDir = value;
		}
	}

	internal virtual ContextMenuStrip cmsApps
	{
		[CompilerGenerated]
		get
		{
			return _cmsApps;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cmsApps = value;
		}
	}

	internal virtual ToolStripMenuItem tsmiOpenFileLocation
	{
		[CompilerGenerated]
		get
		{
			return _tsmiOpenFileLocation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsmiOpenFileLocation_Click;
			ToolStripMenuItem toolStripMenuItem = _tsmiOpenFileLocation;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_tsmiOpenFileLocation = value;
			toolStripMenuItem = _tsmiOpenFileLocation;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem tsmiLaunchApp
	{
		[CompilerGenerated]
		get
		{
			return _tsmiLaunchApp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsmiLaunchApp_Click;
			ToolStripMenuItem toolStripMenuItem = _tsmiLaunchApp;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click -= value2;
			}
			_tsmiLaunchApp = value;
			toolStripMenuItem = _tsmiLaunchApp;
			if (toolStripMenuItem != null)
			{
				toolStripMenuItem.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton tsbRemoveApps
	{
		[CompilerGenerated]
		get
		{
			return _tsbRemoveApps;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsbRemoveApps_Click;
			ToolStripButton toolStripButton = _tsbRemoveApps;
			if (toolStripButton != null)
			{
				toolStripButton.Click -= value2;
			}
			_tsbRemoveApps = value;
			toolStripButton = _tsbRemoveApps;
			if (toolStripButton != null)
			{
				toolStripButton.Click += value2;
			}
		}
	}

	internal virtual ColumnHeader colInstalled
	{
		[CompilerGenerated]
		get
		{
			return _colInstalled;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_colInstalled = value;
		}
	}

	internal virtual ImageList imApps
	{
		[CompilerGenerated]
		get
		{
			return _imApps;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_imApps = value;
		}
	}

	internal virtual ToolStripButton tsbRefresh
	{
		[CompilerGenerated]
		get
		{
			return _tsbRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsbRefresh_Click;
			ToolStripButton toolStripButton = _tsbRefresh;
			if (toolStripButton != null)
			{
				toolStripButton.Click -= value2;
			}
			_tsbRefresh = value;
			toolStripButton = _tsbRefresh;
			if (toolStripButton != null)
			{
				toolStripButton.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator toolStripSeparator3
	{
		[CompilerGenerated]
		get
		{
			return _toolStripSeparator3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_toolStripSeparator3 = value;
		}
	}

	internal virtual ToolStripButton tsbSelectAll
	{
		[CompilerGenerated]
		get
		{
			return _tsbSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsbSelectAll_Click;
			ToolStripButton toolStripButton = _tsbSelectAll;
			if (toolStripButton != null)
			{
				toolStripButton.Click -= value2;
			}
			_tsbSelectAll = value;
			toolStripButton = _tsbSelectAll;
			if (toolStripButton != null)
			{
				toolStripButton.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton tsbClear
	{
		[CompilerGenerated]
		get
		{
			return _tsbClear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsbClear_Click;
			ToolStripButton toolStripButton = _tsbClear;
			if (toolStripButton != null)
			{
				toolStripButton.Click -= value2;
			}
			_tsbClear = value;
			toolStripButton = _tsbClear;
			if (toolStripButton != null)
			{
				toolStripButton.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator toolStripSeparator1
	{
		[CompilerGenerated]
		get
		{
			return _toolStripSeparator1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_toolStripSeparator1 = value;
		}
	}

	internal virtual ToolStripSeparator toolStripSeparator2
	{
		[CompilerGenerated]
		get
		{
			return _toolStripSeparator2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_toolStripSeparator2 = value;
		}
	}

	internal virtual ToolStripButton tsbStartService
	{
		[CompilerGenerated]
		get
		{
			return _tsbStartService;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsbStartService_Click;
			ToolStripButton toolStripButton = _tsbStartService;
			if (toolStripButton != null)
			{
				toolStripButton.Click -= value2;
			}
			_tsbStartService = value;
			toolStripButton = _tsbStartService;
			if (toolStripButton != null)
			{
				toolStripButton.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton tsbStopService
	{
		[CompilerGenerated]
		get
		{
			return _tsbStopService;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsbStopService_Click;
			ToolStripButton toolStripButton = _tsbStopService;
			if (toolStripButton != null)
			{
				toolStripButton.Click -= value2;
			}
			_tsbStopService = value;
			toolStripButton = _tsbStopService;
			if (toolStripButton != null)
			{
				toolStripButton.Click += value2;
			}
		}
	}

	internal virtual ToolStripSeparator toolStripSeparator4
	{
		[CompilerGenerated]
		get
		{
			return _toolStripSeparator4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_toolStripSeparator4 = value;
		}
	}

	internal virtual ToolStripCheckBox tscbVrManifest
	{
		[CompilerGenerated]
		get
		{
			return _tscbVrManifest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler obj = tscbVrManifest_CheckedChanged;
			ToolStripCheckBox toolStripCheckBox = _tscbVrManifest;
			if (toolStripCheckBox != null)
			{
				toolStripCheckBox.CheckedChanged -= obj;
			}
			_tscbVrManifest = value;
			toolStripCheckBox = _tscbVrManifest;
			if (toolStripCheckBox != null)
			{
				toolStripCheckBox.CheckedChanged += obj;
			}
		}
	}

	internal virtual ToolStripSpringTextBox tstbSearch
	{
		[CompilerGenerated]
		get
		{
			return _tstbSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tstbSearch = value;
		}
	}

	internal virtual ToolStripButton tsbSearch
	{
		[CompilerGenerated]
		get
		{
			return _tsbSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsbSearch_Click;
			ToolStripButton toolStripButton = _tsbSearch;
			if (toolStripButton != null)
			{
				toolStripButton.Click -= value2;
			}
			_tsbSearch = value;
			toolStripButton = _tsbSearch;
			if (toolStripButton != null)
			{
				toolStripButton.Click += value2;
			}
		}
	}

	internal virtual ToolStripButton tsbRestartService
	{
		[CompilerGenerated]
		get
		{
			return _tsbRestartService;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsbRestartService_Click;
			ToolStripButton toolStripButton = _tsbRestartService;
			if (toolStripButton != null)
			{
				toolStripButton.Click -= value2;
			}
			_tsbRestartService = value;
			toolStripButton = _tsbRestartService;
			if (toolStripButton != null)
			{
				toolStripButton.Click += value2;
			}
		}
	}

	internal virtual ToolStripLabel tslSearch
	{
		[CompilerGenerated]
		get
		{
			return _tslSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_tslSearch = value;
		}
	}

	internal virtual ToolStripSeparator toolStripSeparator5
	{
		[CompilerGenerated]
		get
		{
			return _toolStripSeparator5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_toolStripSeparator5 = value;
		}
	}

	internal virtual Panel panel1
	{
		[CompilerGenerated]
		get
		{
			return _panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_panel1 = value;
		}
	}

	internal virtual PictureBox pictureBox1
	{
		[CompilerGenerated]
		get
		{
			return _pictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = pictureBox1_Click;
			PictureBox pictureBox = _pictureBox1;
			if (pictureBox != null)
			{
				pictureBox.Click -= value2;
			}
			_pictureBox1 = value;
			pictureBox = _pictureBox1;
			if (pictureBox != null)
			{
				pictureBox.Click += value2;
			}
		}
	}

	internal virtual ToolStripStatusLabel tsslHeadsoftLogo
	{
		[CompilerGenerated]
		get
		{
			return _tsslHeadsoftLogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = tsslHeadsoftLogo_Click;
			ToolStripStatusLabel toolStripStatusLabel = _tsslHeadsoftLogo;
			if (toolStripStatusLabel != null)
			{
				toolStripStatusLabel.Click -= value2;
			}
			_tsslHeadsoftLogo = value;
			toolStripStatusLabel = _tsslHeadsoftLogo;
			if (toolStripStatusLabel != null)
			{
				toolStripStatusLabel.Click += value2;
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OculusTrayTool.frmImportSteamApps));
		this._lvwAppList = new System.Windows.Forms.ListView();
		this._colInstalled = new System.Windows.Forms.ColumnHeader();
		this._colAppId = new System.Windows.Forms.ColumnHeader();
		this._colName = new System.Windows.Forms.ColumnHeader();
		this._colType = new System.Windows.Forms.ColumnHeader();
		this._colGenre = new System.Windows.Forms.ColumnHeader();
		this._colPublisher = new System.Windows.Forms.ColumnHeader();
		this._colDeveloper = new System.Windows.Forms.ColumnHeader();
		this._colExecutable = new System.Windows.Forms.ColumnHeader();
		this._colArguments = new System.Windows.Forms.ColumnHeader();
		this._colOSList = new System.Windows.Forms.ColumnHeader();
		this._colReleaseDate = new System.Windows.Forms.ColumnHeader();
		this._colDescription = new System.Windows.Forms.ColumnHeader();
		this._colLibraryFolder = new System.Windows.Forms.ColumnHeader();
		this._colInstallDir = new System.Windows.Forms.ColumnHeader();
		this._cmsApps = new System.Windows.Forms.ContextMenuStrip(this.components);
		this._tsmiLaunchApp = new System.Windows.Forms.ToolStripMenuItem();
		this._tsmiOpenFileLocation = new System.Windows.Forms.ToolStripMenuItem();
		this._imApps = new System.Windows.Forms.ImageList(this.components);
		this._tsApps = new System.Windows.Forms.ToolStrip();
		this._tsbRefresh = new System.Windows.Forms.ToolStripButton();
		this._tsbImportApps = new System.Windows.Forms.ToolStripButton();
		this._tsbRemoveApps = new System.Windows.Forms.ToolStripButton();
		this._toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
		this._tsbSelectAll = new System.Windows.Forms.ToolStripButton();
		this._tsbClear = new System.Windows.Forms.ToolStripButton();
		this._toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
		this._tsbDownloadAssets = new System.Windows.Forms.ToolStripButton();
		this._toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
		this._tsbStartService = new System.Windows.Forms.ToolStripButton();
		this._tsbStopService = new System.Windows.Forms.ToolStripButton();
		this._tsbRestartService = new System.Windows.Forms.ToolStripButton();
		this._toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
		this._tscbVrManifest = new OculusTrayTool.ToolStripCheckBox();
		this._toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
		this._tslSearch = new System.Windows.Forms.ToolStripLabel();
		this._tstbSearch = new OculusTrayTool.ToolStripSpringTextBox();
		this._tsbSearch = new System.Windows.Forms.ToolStripButton();
		this._ssApps = new System.Windows.Forms.StatusStrip();
		this._tsslHeadsoftLogo = new System.Windows.Forms.ToolStripStatusLabel();
		this._panel1 = new System.Windows.Forms.Panel();
		this._pictureBox1 = new System.Windows.Forms.PictureBox();
		this._cmsApps.SuspendLayout();
		this._tsApps.SuspendLayout();
		this._ssApps.SuspendLayout();
		this._panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._pictureBox1).BeginInit();
		base.SuspendLayout();
		this._lvwAppList.CheckBoxes = true;
		this._lvwAppList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[14]
		{
			this._colInstalled, this._colAppId, this._colName, this._colType, this._colGenre, this._colPublisher, this._colDeveloper, this._colExecutable, this._colArguments, this._colOSList,
			this._colReleaseDate, this._colDescription, this._colLibraryFolder, this._colInstallDir
		});
		this._lvwAppList.ContextMenuStrip = this._cmsApps;
		this._lvwAppList.Dock = System.Windows.Forms.DockStyle.Fill;
		this._lvwAppList.FullRowSelect = true;
		this._lvwAppList.GridLines = true;
		this._lvwAppList.HideSelection = false;
		this._lvwAppList.Location = new System.Drawing.Point(0, 39);
		this._lvwAppList.MultiSelect = false;
		this._lvwAppList.Name = "lvwAppList";
		this._lvwAppList.Size = new System.Drawing.Size(636, 283);
		this._lvwAppList.SmallImageList = this._imApps;
		this._lvwAppList.TabIndex = 3;
		this._lvwAppList.UseCompatibleStateImageBehavior = false;
		this._lvwAppList.View = System.Windows.Forms.View.Details;
		this._colInstalled.Text = "Installed";
		this._colAppId.Text = "AppId";
		this._colName.Text = "Name";
		this._colType.Text = "Type";
		this._colGenre.Text = "Genre";
		this._colPublisher.Text = "Publisher";
		this._colDeveloper.Text = "Developer";
		this._colExecutable.Text = "Executable";
		this._colArguments.Text = "Arguments";
		this._colOSList.Text = "OSList";
		this._colReleaseDate.Text = "ReleaseDate";
		this._colDescription.Text = "Description";
		this._colLibraryFolder.Text = "LibraryFolder";
		this._colInstallDir.Text = "InstallDir";
		this._cmsApps.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._tsmiLaunchApp, this._tsmiOpenFileLocation });
		this._cmsApps.Name = "cmsApps";
		this._cmsApps.Size = new System.Drawing.Size(174, 48);
		this._tsmiLaunchApp.Name = "tsmiLaunchApp";
		this._tsmiLaunchApp.Size = new System.Drawing.Size(173, 22);
		this._tsmiLaunchApp.Text = "Launch App";
		this._tsmiOpenFileLocation.Name = "tsmiOpenFileLocation";
		this._tsmiOpenFileLocation.Size = new System.Drawing.Size(173, 22);
		this._tsmiOpenFileLocation.Text = "Open File Location";
		this._imApps.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("imApps.ImageStream");
		this._imApps.TransparentColor = System.Drawing.Color.Transparent;
		this._imApps.Images.SetKeyName(0, "installed.png");
		this._imApps.Images.SetKeyName(1, "not_installed.png");
		this._tsApps.ImageScalingSize = new System.Drawing.Size(32, 32);
		this._tsApps.Items.AddRange(new System.Windows.Forms.ToolStripItem[18]
		{
			this._tsbRefresh, this._tsbImportApps, this._tsbRemoveApps, this._toolStripSeparator3, this._tsbSelectAll, this._tsbClear, this._toolStripSeparator1, this._tsbDownloadAssets, this._toolStripSeparator2, this._tsbStartService,
			this._tsbStopService, this._tsbRestartService, this._toolStripSeparator4, this._tscbVrManifest, this._toolStripSeparator5, this._tslSearch, this._tstbSearch, this._tsbSearch
		});
		this._tsApps.Location = new System.Drawing.Point(0, 0);
		this._tsApps.Name = "tsApps";
		this._tsApps.Size = new System.Drawing.Size(636, 39);
		this._tsApps.TabIndex = 4;
		this._tsApps.Text = "toolStrip1";
		this._tsbRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsbRefresh.Image = (System.Drawing.Image)resources.GetObject("tsbRefresh.Image");
		this._tsbRefresh.ImageTransparentColor = System.Drawing.Color.Magenta;
		this._tsbRefresh.Name = "tsbRefresh";
		this._tsbRefresh.Size = new System.Drawing.Size(36, 36);
		this._tsbRefresh.Text = "Refresh App List";
		this._tsbImportApps.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsbImportApps.Image = (System.Drawing.Image)resources.GetObject("tsbImportApps.Image");
		this._tsbImportApps.ImageTransparentColor = System.Drawing.Color.Magenta;
		this._tsbImportApps.Name = "tsbImportApps";
		this._tsbImportApps.Size = new System.Drawing.Size(36, 36);
		this._tsbImportApps.Text = "Import Selected Apps";
		this._tsbRemoveApps.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsbRemoveApps.Image = (System.Drawing.Image)resources.GetObject("tsbRemoveApps.Image");
		this._tsbRemoveApps.ImageTransparentColor = System.Drawing.Color.Magenta;
		this._tsbRemoveApps.Name = "tsbRemoveApps";
		this._tsbRemoveApps.Size = new System.Drawing.Size(36, 36);
		this._tsbRemoveApps.Text = "Remove Selected Apps";
		this._toolStripSeparator3.Name = "toolStripSeparator3";
		this._toolStripSeparator3.Size = new System.Drawing.Size(6, 39);
		this._tsbSelectAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsbSelectAll.Image = (System.Drawing.Image)resources.GetObject("tsbSelectAll.Image");
		this._tsbSelectAll.ImageTransparentColor = System.Drawing.Color.Magenta;
		this._tsbSelectAll.Name = "tsbSelectAll";
		this._tsbSelectAll.Size = new System.Drawing.Size(36, 36);
		this._tsbSelectAll.Text = "Select All Apps";
		this._tsbClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsbClear.Image = (System.Drawing.Image)resources.GetObject("tsbClear.Image");
		this._tsbClear.ImageTransparentColor = System.Drawing.Color.Magenta;
		this._tsbClear.Name = "tsbClear";
		this._tsbClear.Size = new System.Drawing.Size(36, 36);
		this._tsbClear.Text = "Clear All Selections";
		this._toolStripSeparator1.Name = "toolStripSeparator1";
		this._toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
		this._tsbDownloadAssets.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsbDownloadAssets.Image = (System.Drawing.Image)resources.GetObject("tsbDownloadAssets.Image");
		this._tsbDownloadAssets.ImageTransparentColor = System.Drawing.Color.Magenta;
		this._tsbDownloadAssets.Name = "tsbDownloadAssets";
		this._tsbDownloadAssets.Size = new System.Drawing.Size(36, 36);
		this._tsbDownloadAssets.Text = "Download Selected Assets";
		this._toolStripSeparator2.Name = "toolStripSeparator2";
		this._toolStripSeparator2.Size = new System.Drawing.Size(6, 39);
		this._tsbStartService.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsbStartService.Image = (System.Drawing.Image)resources.GetObject("tsbStartService.Image");
		this._tsbStartService.ImageTransparentColor = System.Drawing.Color.Magenta;
		this._tsbStartService.Name = "tsbStartService";
		this._tsbStartService.Size = new System.Drawing.Size(36, 36);
		this._tsbStartService.Text = "Start Oculus Service";
		this._tsbStopService.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsbStopService.Image = (System.Drawing.Image)resources.GetObject("tsbStopService.Image");
		this._tsbStopService.ImageTransparentColor = System.Drawing.Color.Magenta;
		this._tsbStopService.Name = "tsbStopService";
		this._tsbStopService.Size = new System.Drawing.Size(36, 36);
		this._tsbStopService.Text = "Stop Oculus Service";
		this._tsbRestartService.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsbRestartService.Image = (System.Drawing.Image)resources.GetObject("tsbRestartService.Image");
		this._tsbRestartService.ImageTransparentColor = System.Drawing.Color.Magenta;
		this._tsbRestartService.Name = "tsbRestartService";
		this._tsbRestartService.Size = new System.Drawing.Size(36, 36);
		this._tsbRestartService.Text = "Restart Oculus Service";
		this._toolStripSeparator4.Name = "toolStripSeparator4";
		this._toolStripSeparator4.Size = new System.Drawing.Size(6, 39);
		this._tscbVrManifest.BackColor = System.Drawing.Color.Transparent;
		this._tscbVrManifest.Checked = false;
		this._tscbVrManifest.Name = "tscbVrManifest";
		this._tscbVrManifest.Size = new System.Drawing.Size(86, 36);
		this._tscbVrManifest.Text = "Vr Manifest";
		this._toolStripSeparator5.Name = "toolStripSeparator5";
		this._toolStripSeparator5.Size = new System.Drawing.Size(6, 39);
		this._tslSearch.Name = "tslSearch";
		this._tslSearch.Size = new System.Drawing.Size(45, 36);
		this._tslSearch.Text = "Search:";
		this._tstbSearch.Name = "tstbSearch";
		this._tstbSearch.Size = new System.Drawing.Size(92, 39);
		this._tsbSearch.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsbSearch.Image = (System.Drawing.Image)resources.GetObject("tsbSearch.Image");
		this._tsbSearch.ImageTransparentColor = System.Drawing.Color.Magenta;
		this._tsbSearch.Name = "tsbSearch";
		this._tsbSearch.Size = new System.Drawing.Size(36, 36);
		this._tsbSearch.Text = "Search";
		this._ssApps.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this._tsslHeadsoftLogo });
		this._ssApps.Location = new System.Drawing.Point(0, 412);
		this._ssApps.Name = "ssApps";
		this._ssApps.Size = new System.Drawing.Size(636, 22);
		this._ssApps.TabIndex = 5;
		this._ssApps.Text = "statusStrip1";
		this._tsslHeadsoftLogo.AutoSize = false;
		this._tsslHeadsoftLogo.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this._tsslHeadsoftLogo.Image = (System.Drawing.Image)resources.GetObject("tsslHeadsoftLogo.Image");
		this._tsslHeadsoftLogo.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this._tsslHeadsoftLogo.IsLink = true;
		this._tsslHeadsoftLogo.Name = "tsslHeadsoftLogo";
		this._tsslHeadsoftLogo.Size = new System.Drawing.Size(148, 17);
		this._panel1.Controls.Add(this._pictureBox1);
		this._panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		this._panel1.Location = new System.Drawing.Point(0, 322);
		this._panel1.Name = "panel1";
		this._panel1.Size = new System.Drawing.Size(636, 90);
		this._panel1.TabIndex = 6;
		this._pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
		this._pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
		this._pictureBox1.Location = new System.Drawing.Point(66, 0);
		this._pictureBox1.Name = "pictureBox1";
		this._pictureBox1.Size = new System.Drawing.Size(500, 90);
		this._pictureBox1.TabIndex = 0;
		this._pictureBox1.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(636, 434);
		base.Controls.Add(this._lvwAppList);
		base.Controls.Add(this._panel1);
		base.Controls.Add(this._ssApps);
		base.Controls.Add(this._tsApps);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.MinimumSize = new System.Drawing.Size(652, 473);
		base.Name = "frmImportSteamApps";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Import Steam Apps";
		this._cmsApps.ResumeLayout(false);
		this._tsApps.ResumeLayout(false);
		this._tsApps.PerformLayout();
		this._ssApps.ResumeLayout(false);
		this._ssApps.PerformLayout();
		this._panel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this._pictureBox1).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	public frmImportSteamApps()
	{
		Load += frmImportSteamApps_Load;
		Resize += frmImportSteamApps_Resize;
		FormClosing += frmImportSteamApps_FormClosing;
		components = null;
		m_lvwColumnSorter = null;
		InitializeComponent();
	}

	private void frmImportSteamApps_Load(object sender, EventArgs e)
	{
		tscbVrManifest.Checked = true;
		if (MySettingsProperty.Settings.SteamWindowLocation != default(Point))
		{
			Location = MySettingsProperty.Settings.SteamWindowLocation;
		}
		else
		{
			if (Globals.dbg)
			{
				Log.WriteToLog("Setting Steam GUI location to Center Screen");
			}
			CenterToScreen();
			MySettingsProperty.Settings.SteamWindowLocation = Location;
			MySettingsProperty.Settings.Save();
		}
		if ((Location.X < 0) | (Location.Y < 0))
		{
			if (Globals.dbg)
			{
				Log.WriteToLog("Steam GUI location has negative number, adjusting");
			}
			CenterToScreen();
			MySettingsProperty.Settings.SteamWindowLocation = Location;
			MySettingsProperty.Settings.Save();
		}
		if (MySettingsProperty.Settings.SteamWindowSize != default(Size))
		{
			Size = MySettingsProperty.Settings.SteamWindowSize;
		}
	}

	private void UpdateAppListView()
	{
		try
		{
			if (Globals.dbg)
			{
				Log.WriteToLog("Updating list of Steam games");
			}
			if (!Globals.oculus.TryRefresh() || !Globals.steam.TryRefresh())
			{
				return;
			}
			List<SteamNode> appInfoList = null;
			if (tscbVrManifest.Checked)
			{
				if (!Globals.steam.TryGetVRManifest(ref appInfoList) || !Globals.steam.TryGetAppInfo(appInfoList, windowsOnly: true, vrOnly: true))
				{
					return;
				}
			}
			else
			{
				Dictionary<ulong, SteamNode> appInfoDictionary = null;
				if (!Globals.steam.TryGetAppInfo(windowsOnly: true, vrOnly: true, ref appInfoDictionary, ref appInfoList))
				{
					return;
				}
			}
			m_lvwColumnSorter = new ListViewColumnSorter();
			m_lvwColumnSorter.SortColumn = 2;
			m_lvwColumnSorter.Order = SortOrder.Ascending;
			lvwAppList.Items.Clear();
			lvwAppList.ListViewItemSorter = m_lvwColumnSorter;
			List<ListViewItem> list = new List<ListViewItem>();
			foreach (SteamNode item in appInfoList)
			{
				bool flag = Globals.oculus.IsAppInstalled(item);
				if (string.IsNullOrEmpty(tstbSearch.Text) || item.Name.IndexOf(tstbSearch.Text, StringComparison.CurrentCultureIgnoreCase) != -1)
				{
					ListViewItem listViewItem = new ListViewItem(new string[14]
					{
						"",
						item.AppId.ToString(),
						item.Name,
						item.Type,
						item.Genre,
						item.Publisher,
						item.Developer,
						item.Executable,
						item.Parameters,
						item.OSList,
						item.ReleaseDateString,
						item.Description,
						item.LibraryFolder,
						item.InstallDir
					});
					listViewItem.ImageIndex = ((!flag) ? 1 : 0);
					listViewItem.Tag = item;
					list.Add(listViewItem);
				}
			}
			lvwAppList.Items.AddRange(list.ToArray());
			foreach (ColumnHeader column in lvwAppList.Columns)
			{
				if (Operators.CompareString(column.Text, "Description", TextCompare: false) != 0)
				{
					column.Width = -2;
				}
			}
			lvwAppList.Sort();
			if (Globals.dbg)
			{
				Log.WriteToLog("Update complete");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lvwAppList_ColumnClick(object sender, ColumnClickEventArgs e)
	{
		if (e.Column == m_lvwColumnSorter.SortColumn)
		{
			m_lvwColumnSorter.Order = ((m_lvwColumnSorter.Order != SortOrder.Ascending) ? SortOrder.Ascending : SortOrder.Descending);
		}
		else
		{
			m_lvwColumnSorter.SortColumn = e.Column;
			m_lvwColumnSorter.Order = SortOrder.Ascending;
		}
		lvwAppList.Sort();
	}

	private void tsbRefresh_Click(object sender, EventArgs e)
	{
		UpdateAppListView();
	}

	private void tsbImportApps_Click(object sender, EventArgs e)
	{
		ImportSelectedApps();
	}

	private void tsbRemoveApps_Click(object sender, EventArgs e)
	{
		RemoveSelectedApps();
	}

	private void tsbSelectAll_Click(object sender, EventArgs e)
	{
		foreach (ListViewItem item in lvwAppList.Items)
		{
			item.Checked = true;
		}
	}

	private void tsbClear_Click(object sender, EventArgs e)
	{
		foreach (ListViewItem item in lvwAppList.Items)
		{
			item.Checked = false;
		}
	}

	private void tsbDownloadAssets_Click(object sender, EventArgs e)
	{
		DownloadSelectedAssets();
	}

	private void tsbStartService_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		Globals.oculus.TryStartOculusService();
		Cursor = Cursors.Default;
	}

	private void tsbStopService_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		Globals.oculus.TryStopOculusService();
		Cursor = Cursors.Default;
	}

	private void tsbRestartService_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.WaitCursor;
		Globals.oculus.TryRestartOculusService();
		Cursor = Cursors.Default;
	}

	private void tscbVrManifest_CheckedChanged(object sender, EventArgs e)
	{
		UpdateAppListView();
	}

	private void tsbSearch_Click(object sender, EventArgs e)
	{
		UpdateAppListView();
	}

	private void ImportSelectedApps()
	{
		try
		{
			if (MyProject.Forms.FrmMain.debug)
			{
				Log.WriteToLog("Importing selected apps");
			}
			List<SteamNode> steamList = null;
			if (!TryGetSelectedSteamList(ref steamList))
			{
				return;
			}
			frmProcessing frmProcessing2 = new frmProcessing();
			BackgroundWorker backgroundWorker = new BackgroundWorker();
			backgroundWorker.WorkerReportsProgress = false;
			backgroundWorker.DoWork += [SpecialName] (object sender, DoWorkEventArgs e) =>
			{
				foreach (SteamNode item in steamList)
				{
					if (TryRemoveApp(frmProcessing2, item))
					{
						Log.WriteToLog("Importing '" + item.Name + "'");
						Globals.oculus.TryCreateManifest(item, SteamLaunchType.App);
						Globals.oculus.TryDownloadAppHeader(item, [SpecialName] (object _sender, DownloadProgressChangedEventArgs _e) =>
						{
							object[] array = (object[])_e.UserState;
							Uri uri = (Uri)array[0];
							object objectValue = RuntimeHelpers.GetObjectValue(array[1]);
							object objectValue2 = RuntimeHelpers.GetObjectValue(array[2]);
							frmProcessing2.UpdateProgressBar(_e.ProgressPercentage, $"Downloading '{RuntimeHelpers.GetObjectValue(objectValue2)}'...");
						});
					}
				}
				Globals.oculus.TryRestartOculusService();
			};
			backgroundWorker.RunWorkerCompleted += [SpecialName] (object sender, RunWorkerCompletedEventArgs e) =>
			{
				backgroundWorker.Dispose();
				frmProcessing2.Close();
				UpdateAppListView();
			};
			backgroundWorker.RunWorkerAsync();
			frmProcessing2.ShowDialog(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("ImportSelectedApps: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void RemoveSelectedApps()
	{
		try
		{
			List<SteamNode> steamList = null;
			if (!TryGetSelectedSteamList(ref steamList))
			{
				return;
			}
			foreach (SteamNode item in steamList)
			{
				TryRemoveApp(this, item);
				Log.WriteToLog("'" + item.Name + "' has been removed");
			}
			UpdateAppListView();
			Globals.oculus.TryRestartOculusService();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("RemoveSelectedApps: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void DownloadSelectedAssets()
	{
		try
		{
			List<SteamNode> steamList = null;
			if (!TryGetSelectedSteamList(ref steamList))
			{
				return;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(new object());
			frmProcessing frmProcessing2 = new frmProcessing();
			BackgroundWorker backgroundWorker = new BackgroundWorker();
			backgroundWorker.WorkerReportsProgress = false;
			backgroundWorker.DoWork += [SpecialName] (object sender, DoWorkEventArgs e) =>
			{
				string path = Path.Combine(Application.StartupPath, "Assets");
				List<DownloadFileNode> list = new List<DownloadFileNode>();
				foreach (SteamNode item2 in steamList)
				{
					string tempPath = Path.GetTempPath();
					string text = Path.Combine(tempPath, $"{item2.AppId}.json");
					if (Globals.steam.TryDownloadAppDetails(item2.AppId, text))
					{
						string appDetailsText = File.ReadAllText(text);
						if (item2.TryParseAppDetails(appDetailsText))
						{
							foreach (SteamScreenshotNode screenshot in item2.ScreenshotList)
							{
								Uri uri = new Uri(screenshot.FullPath);
								string destinationFolder = Path.Combine(path, item2.AppId.ToString());
								DownloadFileNode item = new DownloadFileNode(screenshot.FullPath, destinationFolder);
								if (MyProject.Forms.FrmMain.debug)
								{
									Log.WriteToLog(screenshot.FullPath.ToString() + " added to download list");
								}
								list.Add(item);
							}
						}
					}
				}
				FileDownloader fileDownloader = new FileDownloader(list);
				fileDownloader.FileDownloadProgressChanged += [SpecialName] (object _sender, FileDownloadProgressChangedEventArgs _e) =>
				{
					frmProcessing2.UpdateProgressBar(_e.TotalProgressPercentage, "Downloading Assets...");
				};
				fileDownloader.AllFilesDownloadCompleted += [SpecialName] (object _sender, EventArgs _e) =>
				{
					object obj2 = objectValue;
					ObjectFlowControl.CheckForSyncLockOnValueType(obj2);
					bool lockTaken2 = false;
					try
					{
						Monitor.Enter(obj2, ref lockTaken2);
						Monitor.Pulse(RuntimeHelpers.GetObjectValue(objectValue));
					}
					finally
					{
						if (lockTaken2)
						{
							Monitor.Exit(obj2);
						}
					}
				};
				object obj = objectValue;
				ObjectFlowControl.CheckForSyncLockOnValueType(obj);
				bool lockTaken = false;
				try
				{
					Monitor.Enter(obj, ref lockTaken);
					fileDownloader.Start();
					Monitor.Wait(RuntimeHelpers.GetObjectValue(objectValue));
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			};
			backgroundWorker.RunWorkerCompleted += [SpecialName] (object sender, RunWorkerCompletedEventArgs e) =>
			{
				backgroundWorker.Dispose();
				frmProcessing2.Close();
				UpdateAppListView();
			};
			backgroundWorker.RunWorkerAsync();
			frmProcessing2.ShowDialog(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("DownloadSelectedAssets: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool TryGetSelectedSteamList(ref List<SteamNode> steamList)
	{
		bool result;
		try
		{
			steamList = null;
			if (lvwAppList.CheckedItems.Count <= 0)
			{
				result = false;
			}
			else
			{
				steamList = new List<SteamNode>();
				foreach (ListViewItem checkedItem in lvwAppList.CheckedItems)
				{
					SteamNode item = (SteamNode)checkedItem.Tag;
					steamList.Add(item);
				}
				result = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("TryGetSelectedSteamList: " + ex2.Message);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void tsmiLaunchApp_Click(object sender, EventArgs e)
	{
		try
		{
			if (lvwAppList.SelectedItems.Count > 0)
			{
				ListViewItem listViewItem = lvwAppList.SelectedItems[0];
				SteamNode steamNode = (SteamNode)listViewItem.Tag;
				Globals.steam.TryLaunchApp(steamNode.AppId, steamNode.Parameters);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("Could not launch app: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void tsmiOpenFileLocation_Click(object sender, EventArgs e)
	{
		if (lvwAppList.SelectedItems.Count > 0)
		{
			ListViewItem listViewItem = lvwAppList.SelectedItems[0];
			SteamNode steamNode = (SteamNode)listViewItem.Tag;
			string fullPath = steamNode.FullPath;
			if (!string.IsNullOrEmpty(fullPath) && File.Exists(fullPath))
			{
				Process.Start("explorer.exe", $"/select,\"{fullPath}\"");
			}
		}
	}

	private bool TryRemoveApp(Control control, SteamNode steamNode)
	{
		bool result = default;
		try
		{
			List<string> manifestFileList = null;
			List<string> assetDirectoryList = null;
			if (Globals.oculus.TryGetManifestFileNameAndAssetFolderList(steamNode, ref manifestFileList, ref assetDirectoryList))
			{
				if (Conversions.ToInteger(control.Invoke((Func<DialogResult>)([SpecialName] () => MessageBox.Show(control, $"'{steamNode.Name}' Is In Your Library.\r\nDo You Want To Delete It?", "Delete App?", MessageBoxButtons.YesNo)))) != 6)
				{
					result = false;
					return result;
				}
				foreach (string item in manifestFileList)
				{
					if (File.Exists(item))
					{
						File.Delete(item);
						if (Globals.dbg)
						{
							Log.WriteToLog(item + " deleted");
						}
					}
				}
				foreach (string item2 in assetDirectoryList)
				{
					if (Directory.Exists(item2))
					{
						Directory.Delete(item2, recursive: true);
						if (Globals.dbg)
						{
							Log.WriteToLog(item2 + " deleted");
						}
					}
				}
			}
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Log.WriteToLog("TryRemoveApp: " + ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void frmImportSteamApps_Resize(object sender, EventArgs e)
	{
		pictureBox1.Location = new Point(checked((int)Math.Round((double)ClientSize.Width / 2.0 - (double)pictureBox1.Width / 2.0)), 0);
	}

	private void pictureBox1_Click(object sender, EventArgs e)
	{
		Process.Start("http://headsoft.com.au/redirect.php?url=https://www.mechatech.co.uk/");
	}

	private void tsslHeadsoftLogo_Click(object sender, EventArgs e)
	{
		Process.Start("http://headsoft.com.au/");
	}

	private void frmImportSteamApps_FormClosing(object sender, FormClosingEventArgs e)
	{
		MySettingsProperty.Settings.SteamWindowLocation = Location;
		MySettingsProperty.Settings.SteamWindowSize = Size;
		MySettingsProperty.Settings.Save();
	}
}
