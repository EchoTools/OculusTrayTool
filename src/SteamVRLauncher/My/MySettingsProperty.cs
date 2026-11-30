using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace SteamVR.My;

[HideModuleName]
[StandardModule]
internal sealed class MySettingsProperty
{
	internal static MySettings Settings => MySettings.Default;
}
