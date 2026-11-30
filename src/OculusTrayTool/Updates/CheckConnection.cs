using System;
using Microsoft.VisualBasic.CompilerServices;

namespace OculusTrayTool;

[StandardModule]
internal sealed class CheckConnection
{
	public static bool HaveiConnection;

	public static bool CheckForInternetConnection()
	{
		bool result;
		try
		{
			result = (int)Http.GetStatus("https://www.google.com") < 400;
		}
		catch (Exception)
		{
			result = false;
		}
		HaveiConnection = result;
		return result;
	}
}
