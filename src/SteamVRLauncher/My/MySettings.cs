using System.Configuration;

namespace SteamVR.My;

internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());

	public static MySettings Default => defaultInstance;

	public MySettings()
	{
	}
}
