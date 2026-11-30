using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;
using OculusTrayTool.My;

namespace OculusTrayTool;

[StandardModule]
internal sealed class CheckUpdate
{
	public const string Repository = "EchoTools/OculusTrayTool";

	private const string OldFileSuffix = ".ott-old";

	private const string UpdatedArg = "--updated";

	private static bool updateFound = false;

	public static string link;

	public static string assetName;

	public static string assetSha256;

	private static bool manualCheck = false;

	public static void CheckForUpdate(bool manual)
	{
		if (updateFound)
		{
			return;
		}
		if (manual)
		{
			manualCheck = true;
			Log.WriteToLog("Manual update started");
		}
		FrmMain.fmain.AddToListboxAndScroll("Checking for updates");
		Log.WriteToLog("Checking for updates");
		try
		{
			JObject release = GetLatestRelease();
			string latest = (release == null) ? null : NormalizeVersion((string)release["tag_name"]);
			JToken asset = release?["assets"]?.FirstOrDefault((JToken a) => ((string)a["name"] ?? "").EndsWith(".zip", StringComparison.OrdinalIgnoreCase));
			if (latest != null && asset != null && latest != Globals.AppVersion)
			{
				link = (string)asset["browser_download_url"];
				assetName = (string)asset["name"];
				assetSha256 = ParseSha256Digest((string)asset["digest"]);
				Log.WriteToLog("Update found! Version " + latest);
				FrmMain.fmain.AddToListboxAndScroll("Update found! Version " + latest);
				FrmMain.fmain.UpdateTabPage();
				FrmMain.fmain.ShowUpdateToast();
				if (manualCheck)
				{
					FrmMain.fmain.DotNetBarTabcontrol1.SelectedIndex = 6;
				}
				FrmMain.fmain.LabelVer.Text = "New version: " + latest;
				updateFound = true;
				Application.UseWaitCursor = false;
			}
			else
			{
				Log.WriteToLog("No update found");
				FrmMain.fmain.AddToListboxAndScroll("No update found");
				updateFound = false;
				if (manual)
				{
					Interaction.MsgBox("No update found", MsgBoxStyle.Information, "Check for updates");
				}
			}
		}
		catch (Exception ex)
		{
			Log.WriteToLog("Checking for updates failed: " + ex.Message);
			FrmMain.fmain.AddToListboxAndScroll("Checking for updates failed: " + ex.Message);
			if (manual)
			{
				Interaction.MsgBox("Checking for updates failed:\r\n" + ex.Message, MsgBoxStyle.Critical, "Update check failed");
			}
			updateFound = false;
		}
	}

	public static void DownloadUpdate(string url, bool install, string dir)
	{
		string appDir = Application.StartupPath;
		string zipPath = install ? Path.Combine(appDir, "OculusTrayTool-update.zip") : Path.Combine(dir, assetName ?? "OculusTrayTool.zip");
		try
		{
			Log.WriteToLog("Downloading " + url + " to " + zipPath);
			Http.DownloadFile(url, zipPath);
			VerifyDownload(zipPath, assetSha256);
			Log.WriteToLog("Download Complete");
			MyProject.Forms.FrmMain.LabelDownloadStatus.Text = "Download Complete!";
			MyProject.Forms.FrmMain.LabelDownloadStatus.Refresh();
			if (!install)
			{
				MyProject.Forms.FrmMain.Cursor = Cursors.Default;
				return;
			}
			MyProject.Forms.FrmMain.LabelDownloadStatus.Text = "Installing..";
			MyProject.Forms.FrmMain.LabelDownloadStatus.Refresh();
			InstallFromZip(zipPath, appDir);
			File.Delete(zipPath);
			Log.WriteToLog("Update installed, restarting");
			Process.Start(new ProcessStartInfo(Path.Combine(appDir, "OculusTrayTool.exe"), UpdatedArg + " " + Process.GetCurrentProcess().Id)
			{
				WorkingDirectory = appDir
			});
			Application.Exit();
		}
		catch (Exception ex)
		{
			Log.WriteToLog("DownloadUpdate: " + ex.Message);
			FrmMain.fmain.AddToListboxAndScroll(ex.Message);
			if (install)
			{
				TryDelete(zipPath);
			}
			MyProject.Forms.FrmMain.LabelDownloadStatus.Text = install ? "Update failed" : "Download failed";
			MyProject.Forms.FrmMain.Cursor = Cursors.Default;
			Interaction.MsgBox((install ? "Update failed!" : "Download failed!") + "\r\n" + ex.Message);
		}
	}

	private static string ParseSha256Digest(string digest)
	{
		if (digest == null || !digest.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}
		return digest.Substring("sha256:".Length).ToLowerInvariant();
	}

	private static void VerifyDownload(string path, string expectedSha256)
	{
		string actual;
		using (FileStream stream = File.OpenRead(path))
		using (SHA256 sha = SHA256.Create())
		{
			actual = string.Concat(sha.ComputeHash(stream).Select((byte b) => b.ToString("x2")));
		}
		if (expectedSha256 != null && actual == expectedSha256)
		{
			Log.WriteToLog("Download verified, SHA-256 " + actual);
			return;
		}
		TryDelete(path);
		throw new InvalidDataException((expectedSha256 == null) ? "The release does not publish a SHA-256 checksum for this file, so the download can't be verified." : ("The download does not match the release's SHA-256 checksum (expected " + expectedSha256 + ", got " + actual + ")."));
	}

	public static void FinishUpdate(string[] args)
	{
		int i = Array.IndexOf(args, UpdatedArg);
		if (i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out var pid))
		{
			try
			{
				using Process previous = Process.GetProcessById(pid);
				previous.WaitForExit(30000);
			}
			catch (ArgumentException)
			{
			}
		}
		try
		{
			foreach (string file in Directory.GetFiles(Application.StartupPath, "*" + OldFileSuffix, SearchOption.AllDirectories))
			{
				TryDelete(file);
			}
		}
		catch (Exception)
		{
		}
	}

	private static JObject GetLatestRelease()
	{
		(HttpStatusCode status, string body) = Http.GetString("https://api.github.com/repos/" + Repository + "/releases/latest", "application/vnd.github+json");
		if (status == HttpStatusCode.NotFound)
		{
			Log.WriteToLog("No releases published for " + Repository);
			return null;
		}
		if ((int)status >= 400)
		{
			throw new HttpRequestException("GitHub returned " + (int)status + " " + status);
		}
		return JObject.Parse(body);
	}

	private static string NormalizeVersion(string tag)
	{
		if (string.IsNullOrWhiteSpace(tag))
		{
			return null;
		}
		string[] parts = tag.Trim().TrimStart('v', 'V').Split('.');
		if (parts.Length != 3)
		{
			return null;
		}
		int[] numbers = new int[3];
		for (int n = 0; n < 3; n++)
		{
			if (!int.TryParse(parts[n], out numbers[n]) || numbers[n] < 0)
			{
				return null;
			}
		}
		return string.Join(".", numbers);
	}

	private static void InstallFromZip(string zipPath, string appDir)
	{
		string root = Path.GetFullPath(appDir).TrimEnd('\\') + "\\";
		List<string> replaced = new List<string>();
		List<string> created = new List<string>();
		try
		{
			using ZipArchive archive = ZipFile.OpenRead(zipPath);
			List<ZipArchiveEntry> files = archive.Entries.Where((ZipArchiveEntry e) => e.Name.Length > 0).ToList();
			string prefix = CommonTopFolder(files.Select((ZipArchiveEntry e) => e.FullName.Replace('\\', '/')).ToList());
			if (!files.Any((ZipArchiveEntry e) => e.FullName.Replace('\\', '/').Substring(prefix.Length).Equals("OculusTrayTool.exe", StringComparison.OrdinalIgnoreCase)))
			{
				throw new InvalidDataException("The update package does not contain OculusTrayTool.exe.");
			}
			foreach (ZipArchiveEntry entry in files)
			{
				string relative = entry.FullName.Replace('\\', '/').Substring(prefix.Length).Replace('/', '\\');
				string target = Path.GetFullPath(Path.Combine(root, relative));
				if (!target.StartsWith(root, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidDataException("Invalid path in update package: " + entry.FullName);
				}
				Directory.CreateDirectory(Path.GetDirectoryName(target));
				if (File.Exists(target))
				{
					MoveAside(target);
					replaced.Add(target);
				}
				else
				{
					created.Add(target);
				}
				entry.ExtractToFile(target);
			}
			Log.WriteToLog("Installed " + files.Count + " files from " + Path.GetFileName(zipPath));
		}
		catch (Exception)
		{
			foreach (string file in created)
			{
				TryDelete(file);
			}
			foreach (string file in replaced)
			{
				TryDelete(file);
				try
				{
					File.Move(OldPath(file), file);
				}
				catch (Exception)
				{
				}
			}
			throw;
		}
	}

	private static string CommonTopFolder(List<string> names)
	{
		if (names.Count == 0 || names.Any((string n) => !n.Contains('/')))
		{
			return "";
		}
		string first = names[0].Substring(0, names[0].IndexOf('/') + 1);
		return names.All((string n) => n.StartsWith(first, StringComparison.OrdinalIgnoreCase)) ? first : "";
	}

	private static readonly Dictionary<string, string> oldPaths = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static void MoveAside(string file)
	{
		string old = file + OldFileSuffix;
		if (File.Exists(old) && !TryDelete(old))
		{
			old = file + "." + Guid.NewGuid().ToString("N").Substring(0, 8) + OldFileSuffix;
		}
		File.Move(file, old);
		oldPaths[file] = old;
	}

	private static string OldPath(string file)
	{
		return oldPaths.TryGetValue(file, out var old) ? old : (file + OldFileSuffix);
	}

	private static bool TryDelete(string file)
	{
		try
		{
			if (File.Exists(file))
			{
				File.Delete(file);
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}
