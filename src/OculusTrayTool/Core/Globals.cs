using System.Reflection;

namespace OculusTrayTool;

public class Globals
{
	public static Steam steam = null;

	public static Oculus oculus = null;

	public static bool dbg = false;

	public static string AppVersion => Assembly.GetExecutingAssembly().GetName().Version.ToString(3);
}
