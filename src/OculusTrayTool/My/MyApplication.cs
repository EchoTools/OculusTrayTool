using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;

namespace OculusTrayTool.My;

internal class MyApplication : WindowsFormsApplicationBase
{
	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	[STAThread]
	internal static void Main(string[] Args)
	{
		try
		{
			Application.SetCompatibleTextRenderingDefault(WindowsFormsApplicationBase.UseCompatibleTextRendering);
		}
		finally
		{
		}
		CheckUpdate.FinishUpdate(Args);
		MyProject.Application.Run(Args);
	}

	public MyApplication()
		: base(AuthenticationMode.Windows)
	{
		IsSingleInstance = true;
		EnableVisualStyles = true;
		SaveMySettingsOnExit = true;
		ShutdownStyle = ShutdownMode.AfterMainFormCloses;
	}

	protected override void OnCreateMainForm()
	{
		MainForm = MyProject.Forms.FrmMain;
	}
}
