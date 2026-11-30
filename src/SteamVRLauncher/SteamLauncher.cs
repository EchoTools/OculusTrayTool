using System.Diagnostics;

namespace SteamVR;

internal static class SteamLauncher
{
	private const string SteamVRUrl = "steam://rungameid/250820";

	public static void LaunchSteamVR()
	{
		ProcessStartInfo startInfo = new ProcessStartInfo("cmd.exe", " /c start " + SteamVRUrl)
		{
			WindowStyle = ProcessWindowStyle.Hidden,
			CreateNoWindow = true,
			UseShellExecute = false
		};
		Process.Start(startInfo);
	}
}
