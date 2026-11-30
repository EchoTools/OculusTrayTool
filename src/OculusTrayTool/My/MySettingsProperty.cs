using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace OculusTrayTool.My;

[StandardModule]
[HideModuleName]
internal sealed class MySettingsProperty
{
	internal static MySettings Settings => MySettings.Default;
}
