using System.ComponentModel;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace SteamVR.My;

[CompilerGenerated]
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance = (MySettings)SettingsBase.Synchronized(new MySettings());

	public static MySettings Default => defaultInstance;

	public MySettings()
	{
	}
}
