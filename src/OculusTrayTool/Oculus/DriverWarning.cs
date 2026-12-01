using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace OculusTrayTool;

internal static class DriverWarning
{
	public enum State
	{
		Unavailable,
		Shown,
		Hidden
	}

	private static readonly Encoding Latin1 = Encoding.GetEncoding(28591);

	private static readonly Regex ShownCondition = new Regex(@"if\(([\w$]+)\.graphicsDriverKnownIssue\)");

	private static readonly Regex HiddenCondition = new Regex(@"if\(!1&&([\w$]+)\.graphicsDriverKnownI\)");

	public static State GetState(string oculusPath)
	{
		return GetArchiveState(ArchivePath(oculusPath));
	}

	public static void SetHidden(string oculusPath, bool hidden)
	{
		string archivePath = ArchivePath(oculusPath);
		if (GetArchiveState(archivePath) == (hidden ? State.Hidden : State.Shown))
		{
			return;
		}
		Process[] clients = Process.GetProcessesByName("OculusClient");
		foreach (Process client in clients)
		{
			using (client)
			{
				try
				{
					client.Kill();
					client.WaitForExit(10000);
				}
				catch (Exception)
				{
				}
			}
		}
		SetArchiveHidden(archivePath, hidden);
		if (clients.Length > 0)
		{
			Process.Start(new ProcessStartInfo(oculusPath + "Support\\oculus-client\\OculusClient.exe")
			{
				UseShellExecute = true
			});
		}
	}

	internal static State GetArchiveState(string archivePath)
	{
		return Find(archivePath, out _, out _);
	}

	internal static void SetArchiveHidden(string archivePath, bool hidden)
	{
		State state = Find(archivePath, out long offset, out string identifier);
		if (state == State.Unavailable)
		{
			throw new InvalidDataException("The driver warning check wasn't found in the Meta Horizon app. A Meta Horizon update may have changed it.");
		}
		if (state == (hidden ? State.Hidden : State.Shown))
		{
			return;
		}
		byte[] replacement = Latin1.GetBytes(hidden ? ("if(!1&&" + identifier + ".graphicsDriverKnownI)") : ("if(" + identifier + ".graphicsDriverKnownIssue)"));
		using (FileStream stream = new FileStream(archivePath, FileMode.Open, FileAccess.Write, FileShare.Read))
		{
			stream.Position = offset;
			stream.Write(replacement, 0, replacement.Length);
		}
		if (Find(archivePath, out _, out _) != (hidden ? State.Hidden : State.Shown))
		{
			throw new InvalidDataException("The Meta Horizon app didn't change as expected.");
		}
	}

	private static string ArchivePath(string oculusPath)
	{
		return oculusPath + "Support\\oculus-client\\resources\\app.asar";
	}

	private static State Find(string archivePath, out long offset, out string identifier)
	{
		offset = 0;
		identifier = null;
		State result = State.Unavailable;
		int matches = 0;
		using FileStream stream = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		using BinaryReader reader = new BinaryReader(stream);
		if (reader.ReadUInt32() != 4)
		{
			return State.Unavailable;
		}
		uint headerSize = reader.ReadUInt32();
		reader.ReadUInt32();
		int jsonLength = reader.ReadInt32();
		JObject header = JObject.Parse(Encoding.UTF8.GetString(reader.ReadBytes(jsonLength)));
		long dataStart = 8 + headerSize;
		foreach (KeyValuePair<string, JObject> file in Files(header))
		{
			if (!file.Key.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || file.Value["offset"] == null || (bool?)file.Value["unpacked"] == true)
			{
				continue;
			}
			long entryStart = dataStart + long.Parse((string)file.Value["offset"]);
			stream.Position = entryStart;
			string text = Latin1.GetString(reader.ReadBytes((int)file.Value["size"]));
			foreach (Regex condition in new Regex[2] { ShownCondition, HiddenCondition })
			{
				foreach (Match match in condition.Matches(text))
				{
					if (file.Value["integrity"] != null)
					{
						return State.Unavailable;
					}
					matches++;
					offset = entryStart + match.Index;
					identifier = match.Groups[1].Value;
					result = (condition == ShownCondition) ? State.Shown : State.Hidden;
				}
			}
		}
		return (matches == 1) ? result : State.Unavailable;
	}

	private static IEnumerable<KeyValuePair<string, JObject>> Files(JObject node)
	{
		if (!(node["files"] is JObject children))
		{
			yield break;
		}
		foreach (JProperty child in children.Properties())
		{
			if (!(child.Value is JObject value))
			{
				continue;
			}
			if (value["files"] != null)
			{
				foreach (KeyValuePair<string, JObject> file in Files(value))
				{
					yield return file;
				}
			}
			else
			{
				yield return new KeyValuePair<string, JObject>(child.Name, value);
			}
		}
	}
}
