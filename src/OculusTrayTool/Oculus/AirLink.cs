using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using OculusTrayTool.My;

namespace OculusTrayTool;

internal static class AirLink
{
	private const string PatchUrl = "https://raw.githubusercontent.com/paolodellepiane/oculus-airlink-enabler/f0def395ca03caeeb280925dbe1cb1165df85922/airlink.js";

	private const string PatchSha256 = "a39c1bf6a9fca72cb9feaf9e77ce46d99722a68f7810171181a2248a94928cd6";

	private const string PatchMarker = "setTimeout(function enable() {";

	private const string MainScript = "output/main.js";

	public static void EnableAirLink()
	{
		string archive = MyProject.Forms.FrmMain.OculusPath + "Support\\oculus-client\\resources\\app.asar";
		string temp = archive + ".tmp";
		try
		{
			byte[] mainScript = Asar.ReadEntry(archive, MainScript);
			if (Encoding.UTF8.GetString(mainScript).Contains(PatchMarker))
			{
				Report("AirLink is already patched, aborting");
				return;
			}
			Report("Downloading the AirLink patch");
			byte[] patch = Http.GetBytes(PatchUrl);
			if (Sha256(patch) != PatchSha256)
			{
				Report("The downloaded AirLink patch does not match the expected checksum, aborting");
				return;
			}
			Report("Killing OculusClient if it's running");
			foreach (Process process in Process.GetProcessesByName("OculusClient"))
			{
				using (process)
				{
					process.Kill();
					process.WaitForExit(10000);
				}
			}
			string backup = archive + "." + DateTime.Now.ToString("yyyyMMddHHmmss");
			Report("Backing up current app.asar to " + Path.GetFileName(backup));
			File.Copy(archive, backup);
			Report("Patching app.asar");
			byte[] separator = (mainScript.Length > 0 && mainScript[mainScript.Length - 1] == (byte)'\n') ? new byte[0] : new byte[1] { (byte)'\n' };
			Asar.WriteWithReplacedEntry(archive, MainScript, mainScript.Concat(separator).Concat(patch).ToArray(), temp);
			File.Replace(temp, archive, null);
			if (Encoding.UTF8.GetString(Asar.ReadEntry(archive, MainScript)).Contains(PatchMarker))
			{
				Report("AirLink is patched!");
			}
			else
			{
				Report("AirLink patch could not be verified; restore " + Path.GetFileName(backup) + " if the Oculus app misbehaves");
			}
		}
		catch (Exception ex)
		{
			Report("AirLink patch failed: " + ex.Message);
			if (File.Exists(temp))
			{
				File.Delete(temp);
			}
		}
	}

	private static string Sha256(byte[] data)
	{
		using SHA256 sha = SHA256.Create();
		return string.Concat(sha.ComputeHash(data).Select((byte b) => b.ToString("x2")));
	}

	private static void Report(string message)
	{
		MyProject.Forms.FrmMain.AddToListboxAndScroll(message);
		Log.WriteToLinkLog(message);
	}
}
