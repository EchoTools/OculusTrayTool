using System;

namespace SteamVR;

internal static class Program
{
	[STAThread]
	public static void Main()
	{
		SteamLauncher.LaunchSteamVR();
	}
}
