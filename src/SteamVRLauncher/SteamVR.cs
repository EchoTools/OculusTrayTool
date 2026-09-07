using System;
using System.Diagnostics;
using Microsoft.VisualBasic.CompilerServices;

namespace SteamVR;

[StandardModule]
internal sealed class SteamVR
{
	[STAThread]
	public static void Main()
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo("cmd.exe", " /c start steam://rungameid/250820");
		processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
		processStartInfo.CreateNoWindow = true;
		processStartInfo.UseShellExecute = false;
		Process.Start(processStartInfo);
	}
}
