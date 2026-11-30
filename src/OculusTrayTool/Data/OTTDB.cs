using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using OculusTrayTool.My;

namespace OculusTrayTool;

[StandardModule]
internal sealed class OTTDB
{
	public static SQLiteConnection ott_cnn = new SQLiteConnection();

	public static string updatedProfile = "";

	public static int numWMI = 0;

	public static int numTimer = 0;

	internal static void AddText(SQLiteCommand command, string name, string value)
	{
		command.Parameters.AddWithValue(name, value ?? "");
	}

	public static void OpenOttDB()
	{
		try
		{
			bool flag = false;
			if (File.Exists(Application.StartupPath + "\\ott.db"))
			{
				flag = true;
			}
			if (!flag)
			{
				Log.WriteToLog("ott.db not found, creating..");
				ott_cnn = new SQLiteConnection("Data Source=" + Application.StartupPath + "\\ott.db");
				ott_cnn.Open();
				SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
				sQLiteCommand.CommandText = "CREATE TABLE `profiles` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`DisplayName` TEXT,`PPDP`\tTEXT DEFAULT '0',`ASW` TEXT Default 'Inherit',`Priority` TEXT Default 'Normal',`LaunchFile` TEXT,`Path` TEXT,`Method` TEXT,`ASWDelay`\tTEXT DEFAULT '5',`CPUDelay` TEXT DEFAULT '5',`Mirror` TEXT DEFAULT '0',`GPUScaling` TEXT DEFAULT '1',`Comment` TEXT DEFAULT '',`FOV` TEXT DEFAULT '0.0 0.0',`ForceMipMap` TEXT DEFAULT 'False',`OffsetMipMap` TEXT DEFAULT '0',`Enabled` TEXT DEFAULT 'Yes');";
				sQLiteCommand.ExecuteNonQuery();
				sQLiteCommand = new SQLiteCommand(ott_cnn);
				sQLiteCommand.CommandText = "CREATE TABLE `hiddenApps` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`DisplayName` TEXT,`LaunchFile` TEXT,`Location` TEXT);";
				sQLiteCommand.ExecuteNonQuery();
				sQLiteCommand = new SQLiteCommand(ott_cnn);
				sQLiteCommand.CommandText = "CREATE TABLE `ignoredApps` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`FileName` TEXT);";
				sQLiteCommand.ExecuteNonQuery();
				sQLiteCommand = new SQLiteCommand(ott_cnn);
				sQLiteCommand.CommandText = "CREATE TABLE `knownApps` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`FileName` TEXT,`DisplayName` TEXT,`LaunchFile` TEXT,`CompletePath` TEXT,`AssetFile` TEXT);";
				sQLiteCommand.ExecuteNonQuery();
				sQLiteCommand = new SQLiteCommand(ott_cnn);
				sQLiteCommand.CommandText = "CREATE TABLE `customVoice` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`Type` TEXT,`Action` TEXT,`Command` TEXT,`Enabled` INTEGER);";
				sQLiteCommand.ExecuteNonQuery();
				sQLiteCommand = new SQLiteCommand(ott_cnn);
				sQLiteCommand.CommandText = "CREATE TABLE `includedApps` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`FileName` TEXT);";
				sQLiteCommand.ExecuteNonQuery();
				sQLiteCommand = new SQLiteCommand(ott_cnn);
				sQLiteCommand.CommandText = "CREATE TABLE `LinkPresets` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`Name` TEXT,`Curve` TEXT,`Encoding` TEXT,`Bitrate` TEXT,`Sharpening` TEXT,`DBR` TEXT);";
				sQLiteCommand.ExecuteNonQuery();
			}
			else
			{
				if (ott_cnn.State == ConnectionState.Closed)
				{
					Log.WriteToLog("Opening connection to ott.db");
					ott_cnn = new SQLiteConnection("Data Source=" + Application.StartupPath + "\\ott.db");
					ott_cnn.Open();
				}
				SQLiteCommand sQLiteCommand2 = new SQLiteCommand(ott_cnn);
				sQLiteCommand2.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='ignoredApps'";
				using (SQLiteDataReader sQLiteDataReader = sQLiteCommand2.ExecuteReader())
				{
					if (!sQLiteDataReader.HasRows)
					{
						sQLiteDataReader.Close();
						try
						{
							sQLiteCommand2.CommandText = "CREATE TABLE IF Not EXISTS `ignoredApps` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`FileName` TEXT);";
							sQLiteCommand2.ExecuteNonQuery();
							Log.WriteToLog("Created missing table 'ignoredApps'");
						}
						catch (Exception ex)
						{
							Log.WriteToLog("Error creating table 'ignoredApps': " + ex.Message);
						}
					}
				}
				sQLiteCommand2 = new SQLiteCommand(ott_cnn);
				sQLiteCommand2.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='knownApps'";
				using (SQLiteDataReader sQLiteDataReader2 = sQLiteCommand2.ExecuteReader())
				{
					if (!sQLiteDataReader2.HasRows)
					{
						sQLiteDataReader2.Close();
						try
						{
							sQLiteCommand2.CommandText = "CREATE TABLE IF Not EXISTS `knownApps` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`FileName` TEXT,`DisplayName` TEXT,`LaunchFile` TEXT,`CompletePath` TEXT,`AssetFile` TEXT);";
							sQLiteCommand2.ExecuteNonQuery();
							Log.WriteToLog("Created missing table 'knownApps'");
						}
						catch (Exception ex3)
						{
							Log.WriteToLog("Error creating table 'knownApps': " + ex3.Message);
						}
					}
				}
				sQLiteCommand2 = new SQLiteCommand(ott_cnn);
				sQLiteCommand2.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='profiles'";
				using (SQLiteDataReader sQLiteDataReader3 = sQLiteCommand2.ExecuteReader())
				{
					if (!sQLiteDataReader3.HasRows)
					{
						sQLiteDataReader3.Close();
						try
						{
							sQLiteCommand2.CommandText = "CREATE TABLE IF Not EXISTS `profiles` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`DisplayName` TEXT,`PPDP`\tTEXT DEFAULT '0',`ASW` TEXT Default 'Inherit',`Priority` TEXT Default 'Normal',`LaunchFile` TEXT,`Path` TEXT,`Method` TEXT,`ASWDelay`\tTEXT DEFAULT '5',`CPUDelay` DEFAULT '5',`Mirror` TEXT DEFAULT '0',`GPUScaling` TEXT DEFAULT '1',`Comment` TEXT DEFAULT '',`FOV` TEXT DEFAULT '0.0 0.0',`ForceMipMap` TEXT DEFAULT 'False',`OffsetMipMap` TEXT DEFAULT '0',`Enabled` TEXT DEFAULT 'Yes');";
							sQLiteCommand2.ExecuteNonQuery();
							Log.WriteToLog("Created missing table 'profiles'");
						}
						catch (Exception ex5)
						{
							Log.WriteToLog("Error creating table 'profiles': " + ex5.Message);
						}
					}
					else
					{
						try
						{
							if (!CheckIfColumnExists("profiles", "ASWDelay", ott_cnn))
							{
								sQLiteCommand2 = new SQLiteCommand(ott_cnn);
								sQLiteCommand2.CommandText = "ALTER TABLE profiles ADD COLUMN ASWDelay Default 5";
								sQLiteCommand2.ExecuteNonQuery();
								Log.WriteToLog("Added missing column 'ASWDelay'");
							}
						}
						catch (Exception ex7)
						{
							Log.WriteToLog("Error adding missing column 'ASWDelay': " + ex7.Message);
						}
						try
						{
							if (!CheckIfColumnExists("profiles", "CPUDelay", ott_cnn))
							{
								sQLiteCommand2 = new SQLiteCommand(ott_cnn);
								sQLiteCommand2.CommandText = "ALTER TABLE profiles ADD COLUMN CPUDelay Default 5";
								sQLiteCommand2.ExecuteNonQuery();
								Log.WriteToLog("Added missing column 'CPUDelay'");
							}
						}
						catch (Exception ex9)
						{
							Log.WriteToLog("Error adding missing column 'CPUDelay': " + ex9.Message);
						}
						try
						{
							if (!CheckIfColumnExists("profiles", "Mirror", ott_cnn))
							{
								sQLiteCommand2 = new SQLiteCommand(ott_cnn);
								sQLiteCommand2.CommandText = "ALTER TABLE profiles ADD COLUMN Mirror Default 0";
								sQLiteCommand2.ExecuteNonQuery();
								Log.WriteToLog("Added missing column 'Mirror'");
							}
						}
						catch (Exception ex11)
						{
							Log.WriteToLog("Error adding missing column 'Mirror': " + ex11.Message);
						}
						try
						{
							if (!CheckIfColumnExists("profiles", "GPUScaling", ott_cnn))
							{
								sQLiteCommand2 = new SQLiteCommand(ott_cnn);
								sQLiteCommand2.CommandText = "ALTER TABLE profiles ADD COLUMN GPUScaling Default 1";
								sQLiteCommand2.ExecuteNonQuery();
								Log.WriteToLog("Added missing column 'GPUScaling'");
							}
						}
						catch (Exception ex13)
						{
							Log.WriteToLog("Error adding missing column 'GPUScaling': " + ex13.Message);
						}
						try
						{
							if (!CheckIfColumnExists("profiles", "Comment", ott_cnn))
							{
								sQLiteCommand2 = new SQLiteCommand(ott_cnn);
								sQLiteCommand2.CommandText = "ALTER TABLE profiles ADD COLUMN Comment Default ''";
								sQLiteCommand2.ExecuteNonQuery();
								Log.WriteToLog("Added missing column 'Comment'");
							}
						}
						catch (Exception ex15)
						{
							Log.WriteToLog("Error adding missing column 'Comment': " + ex15.Message);
						}
						try
						{
							if (!CheckIfColumnExists("profiles", "FOV", ott_cnn))
							{
								sQLiteCommand2 = new SQLiteCommand(ott_cnn);
								sQLiteCommand2.CommandText = "ALTER TABLE profiles ADD COLUMN FOV Default '0.0 0.0'";
								sQLiteCommand2.ExecuteNonQuery();
								Log.WriteToLog("Added missing column 'FOV'");
							}
						}
						catch (Exception ex17)
						{
							Log.WriteToLog("Error adding missing column 'FOV': " + ex17.Message);
						}
						try
						{
							if (!CheckIfColumnExists("profiles", "ForceMipMap", ott_cnn))
							{
								sQLiteCommand2 = new SQLiteCommand(ott_cnn);
								sQLiteCommand2.CommandText = "ALTER TABLE profiles ADD COLUMN ForceMipMap Default 'False'";
								sQLiteCommand2.ExecuteNonQuery();
								Log.WriteToLog("Added missing column 'ForceMipMap'");
							}
						}
						catch (Exception ex19)
						{
							Log.WriteToLog("Error adding missing column 'ForceMipMap': " + ex19.Message);
						}
						try
						{
							if (!CheckIfColumnExists("profiles", "OffsetMipMap", ott_cnn))
							{
								sQLiteCommand2 = new SQLiteCommand(ott_cnn);
								sQLiteCommand2.CommandText = "ALTER TABLE profiles ADD COLUMN OffsetMipMap Default '0'";
								sQLiteCommand2.ExecuteNonQuery();
								Log.WriteToLog("Added missing column 'OffsetMipMap'");
							}
						}
						catch (Exception ex21)
						{
							Log.WriteToLog("Error adding missing column 'OffsetMipMap': " + ex21.Message);
						}
						try
						{
							if (!CheckIfColumnExists("profiles", "Enabled", ott_cnn))
							{
								sQLiteCommand2 = new SQLiteCommand(ott_cnn);
								sQLiteCommand2.CommandText = "ALTER TABLE profiles ADD COLUMN Enabled Default 'Yes'";
								sQLiteCommand2.ExecuteNonQuery();
								Log.WriteToLog("Added missing column 'Enabled'");
							}
						}
						catch (Exception ex23)
						{
							Log.WriteToLog("Error adding missing column 'Enabled': " + ex23.Message);
						}
					}
				}
				sQLiteCommand2 = new SQLiteCommand(ott_cnn);
				sQLiteCommand2.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='hiddenApps'";
				using (SQLiteDataReader sQLiteDataReader4 = sQLiteCommand2.ExecuteReader())
				{
					if (!sQLiteDataReader4.HasRows)
					{
						sQLiteDataReader4.Close();
						try
						{
							sQLiteCommand2.CommandText = "CREATE TABLE IF Not EXISTS `hiddenApps` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`DisplayName` TEXT,`LaunchFile` TEXT,`Location` TEXT);";
							sQLiteCommand2.ExecuteNonQuery();
							Log.WriteToLog("Created missing table 'hiddenApps'");
						}
						catch (Exception ex25)
						{
							Log.WriteToLog("Error creating table 'hiddenApps': " + ex25.Message);
						}
					}
				}
				sQLiteCommand2 = new SQLiteCommand(ott_cnn);
				sQLiteCommand2.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='customVoice'";
				using (SQLiteDataReader sQLiteDataReader5 = sQLiteCommand2.ExecuteReader())
				{
					if (!sQLiteDataReader5.HasRows)
					{
						sQLiteDataReader5.Close();
						try
						{
							sQLiteCommand2.CommandText = "CREATE TABLE IF Not EXISTS `customVoice` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`Type` TEXT,`Action` TEXT,`Command` TEXT,`Enabled` TEXT);";
							sQLiteCommand2.ExecuteNonQuery();
							Log.WriteToLog("Created missing table 'customVoice'");
						}
						catch (Exception ex27)
						{
							Log.WriteToLog("Error creating table 'customVoice': " + ex27.Message);
						}
					}
				}
				sQLiteCommand2 = new SQLiteCommand(ott_cnn);
				sQLiteCommand2.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='includedApps'";
				using (SQLiteDataReader sQLiteDataReader6 = sQLiteCommand2.ExecuteReader())
				{
					if (!sQLiteDataReader6.HasRows)
					{
						sQLiteDataReader6.Close();
						try
						{
							sQLiteCommand2.CommandText = "CREATE TABLE IF Not EXISTS `includedApps` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`FileName` TEXT);";
							sQLiteCommand2.ExecuteNonQuery();
							Log.WriteToLog("Created missing table 'includedApps'");
						}
						catch (Exception ex29)
						{
							Log.WriteToLog("Error creating table 'includedApps': " + ex29.Message);
						}
					}
				}
				sQLiteCommand2 = new SQLiteCommand(ott_cnn);
				sQLiteCommand2.CommandText = "SELECT name FROM sqlite_master WHERE type='table' AND name='LinkPresets'";
				using SQLiteDataReader sQLiteDataReader7 = sQLiteCommand2.ExecuteReader();
				if (!sQLiteDataReader7.HasRows)
				{
					sQLiteDataReader7.Close();
					try
					{
						sQLiteCommand2.CommandText = "CREATE TABLE IF Not EXISTS `LinkPresets` (`ID` Integer PRIMARY KEY AUTOINCREMENT,`Name` TEXT,`Curve` TEXT,`Encoding` TEXT,`Bitrate` TEXT,`Sharpening` TEXT,`DBR` TEXT);";
						sQLiteCommand2.ExecuteNonQuery();
						Log.WriteToLog("Created missing table 'LinkPresets'");
					}
					catch (Exception ex31)
					{
						Log.WriteToLog("Error creating table 'LinkPresets': " + ex31.Message);
					}
				}
				try
				{
					if (!CheckIfColumnExists("LinkPresets", "Bitrate", ott_cnn))
					{
						sQLiteCommand2 = new SQLiteCommand(ott_cnn);
						sQLiteCommand2.CommandText = "ALTER TABLE LinkPresets ADD COLUMN Bitrate Default 150";
						sQLiteCommand2.ExecuteNonQuery();
						Log.WriteToLog("Added missing column 'Bitrate'");
					}
				}
				catch (Exception ex33)
				{
					Log.WriteToLog("Error adding missing column 'Bitrate': " + ex33.Message);
				}
				try
				{
					if (!CheckIfColumnExists("LinkPresets", "Sharpening", ott_cnn))
					{
						sQLiteCommand2 = new SQLiteCommand(ott_cnn);
						sQLiteCommand2.CommandText = "ALTER TABLE LinkPresets ADD COLUMN Sharpening Default 0";
						sQLiteCommand2.ExecuteNonQuery();
						Log.WriteToLog("Added missing column 'Sharpening'");
					}
				}
				catch (Exception ex35)
				{
					Log.WriteToLog("Error adding missing column 'Sharpening': " + ex35.Message);
				}
				try
				{
					if (!CheckIfColumnExists("LinkPresets", "DBR", ott_cnn))
					{
						sQLiteCommand2 = new SQLiteCommand(ott_cnn);
						sQLiteCommand2.CommandText = "ALTER TABLE LinkPresets ADD COLUMN DBR Default 0";
						sQLiteCommand2.ExecuteNonQuery();
						Log.WriteToLog("Added missing column 'DBR'");
					}
				}
				catch (Exception ex37)
				{
					Log.WriteToLog("Error adding missing column 'DBR': " + ex37.Message);
				}
			}
			Log.WriteToLog("Database is open for business");
		}
		catch (Exception ex39)
		{
			Log.WriteToLog("OpenOttDb " + ex39.Message);
		}
	}

	private static bool CheckIfColumnExists(string tableName, string columnName, SQLiteConnection cnn)
	{
		SQLiteCommand sQLiteCommand = cnn.CreateCommand();
		sQLiteCommand.CommandText = $"PRAGMA table_info({tableName})";
		SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
		int ordinal = sQLiteDataReader.GetOrdinal("Name");
		while (sQLiteDataReader.Read())
		{
			if (sQLiteDataReader.GetString(ordinal).Equals(columnName))
			{
				return true;
			}
		}
		return false;
	}

	public static void GetVoiceProfileNames()
	{
		Log.WriteToLog("Reading voice profiles");
		MyProject.Forms.FrmMain.voiceProfileNames.Clear();
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		sQLiteCommand.CommandText = "select distinct Name from userVoice";
		using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
		if (sQLiteDataReader.HasRows)
		{
			while (sQLiteDataReader.Read())
			{
				MyProject.Forms.FrmMain.voiceProfileNames.Add(Conversions.ToString(sQLiteDataReader[0]));
			}
		}
	}

	public static object GetVoiceProfileCommands(string profileName)
	{
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		List<string> list = new List<string>();
		sQLiteCommand.CommandText = "select SpokenCommand,Actions,GameProfile from userVoice where Name = @name";
		AddText(sQLiteCommand, "@name", profileName);
		using (SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader())
		{
			if (sQLiteDataReader.HasRows)
			{
				while (sQLiteDataReader.Read())
				{
					list.Add(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(sQLiteDataReader[0], "|"), sQLiteDataReader[1]), "|"), sQLiteDataReader[2])));
				}
			}
		}
		return list;
	}

	public static void AddVoiceProfileCommand(string voiceProfile, string gameProfile, string spoken, string actions)
	{
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		sQLiteCommand.CommandText = "insert Or replace into userVoice (ID, Name, SpokenCommand, Actions, GameProfile) values ((select ID from userVoice where SpokenCommand = @spoken), @name, @spoken, @actions)";
		AddText(sQLiteCommand, "@spoken", spoken);
		AddText(sQLiteCommand, "@name", voiceProfile);
		AddText(sQLiteCommand, "@actions", actions);
		sQLiteCommand.ExecuteNonQuery();
	}

	public static void GetProfiles()
	{
		Log.WriteToLog("Reading profiles");
		MyProject.Forms.FrmMain.profileList.Clear();
		MyProject.Forms.FrmMain.profileTimerList.Clear();
		MyProject.Forms.FrmMain.profileNames.Clear();
		MyProject.Forms.FrmMain.profileASWList.Clear();
		MyProject.Forms.FrmMain.profileDisplayNames.Clear();
		MyProject.Forms.FrmMain.profilePriorityList.Clear();
		MyProject.Forms.FrmMain.profileAswDelay.Clear();
		MyProject.Forms.FrmMain.profileCpuDelay.Clear();
		MyProject.Forms.frmLibrary.ManualStartProfiles.Clear();
		MyProject.Forms.FrmMain.profilePaths.Clear();
		MyProject.Forms.FrmMain.profileMirror.Clear();
		MyProject.Forms.FrmMain.profileAGPS.Clear();
		MyProject.Forms.FrmMain.profileFOV.Clear();
		MyProject.Forms.FrmMain.profileForceMipMap.Clear();
		MyProject.Forms.FrmMain.profileOffsetMipMap.Clear();
		MyProject.Forms.frmProfiles.ListView1.Items.Clear();
		MyProject.Forms.frmLibrary.DisplayNameList.Clear();
		GetConfig.numprofiles = 0;
		int num = 0;
		numWMI = 0;
		numTimer = 0;
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		try
		{
			sQLiteCommand.CommandText = "select * from profiles";
			using (SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader())
			{
				if (sQLiteDataReader.HasRows)
				{
					while (sQLiteDataReader.Read())
					{
						string text = Conversions.ToString(sQLiteDataReader[1]);
						string text2 = Conversions.ToString(sQLiteDataReader[2]);
						string text3 = Conversions.ToString(sQLiteDataReader[3]);
						string text4 = Conversions.ToString(sQLiteDataReader[4]);
						string text5 = Conversions.ToString(sQLiteDataReader[5]);
						string text6 = Conversions.ToString(sQLiteDataReader[6]);
						string text7 = Conversions.ToString(sQLiteDataReader[7]);
						string text8 = Conversions.ToString((sQLiteDataReader.FieldCount > 8) ? sQLiteDataReader[8] : "5");
						string text9 = Conversions.ToString((sQLiteDataReader.FieldCount > 9) ? sQLiteDataReader[9] : "5");
						string text10 = Conversions.ToString(sQLiteDataReader[10]);
						string text11 = Conversions.ToString(sQLiteDataReader[11]);
						string text12 = Conversions.ToString(sQLiteDataReader[12]);
						string text13 = Conversions.ToString(sQLiteDataReader[13]);
						string text14 = Conversions.ToString(sQLiteDataReader[14]);
						string text15 = Conversions.ToString(sQLiteDataReader[15]);
						string text16 = Conversions.ToString(sQLiteDataReader[16]);
						if (text16 == "No")
						{
							num++;
						}
						foreach (KeyValuePair<string, string> game in MyProject.Forms.frmProfiles.GameList)
						{
							if ((game.Value ?? "") == (text6 ?? ""))
							{
								MyProject.Forms.frmProfiles.GameList.Remove(game.Key);
								break;
							}
						}
						MyProject.Forms.frmLibrary.DisplayNameList.Add(text.ToLower());
						ListViewItem listViewItem = new ListViewItem();
						listViewItem = MyProject.Forms.frmProfiles.ListView1.Items.Add(text);
						listViewItem.Tag = text + "," + text2 + "," + text3 + "," + text7 + "," + text4 + "," + text6 + "," + text8 + "," + text9 + "," + text10 + "," + text11 + "," + text12 + "," + text13 + "," + text14 + "," + text15 + "," + text16;
						listViewItem.SubItems.Add(text2);
						listViewItem.SubItems.Add(text3);
						listViewItem.SubItems.Add(text4);
						listViewItem.SubItems.Add(text16);
						if (Globals.dbg)
						{
							Log.WriteToLog(text + "," + text3 + "," + text2 + "," + text4 + "," + text5 + "," + text6 + "," + text7);
						}
						GetConfig.numprofiles++;
						if (text16 == "Yes")
						{
							MyProject.Forms.FrmMain.profileDisplayNames.Add(text6, text);
							if (text7 == "WMI")
							{
								MyProject.Forms.FrmMain.profileList.Add(text6.ToLower(), text2);
								numWMI++;
							}
							if (text7 == "Timer")
							{
								MyProject.Forms.FrmMain.profileTimerList.Add(text6, text2);
								numTimer++;
							}
							MyProject.Forms.frmLibrary.ManualStartProfiles.Add(text6.ToLower(), text2);
							MyProject.Forms.FrmMain.profileASWList.Add(text6.ToLower(), text3);
							if (text4 != "Default")
							{
								MyProject.Forms.FrmMain.profilePriorityList.Add(text6.ToLower(), text4);
								MyProject.Forms.FrmMain.profileCpuDelay.Add(text6.ToLower(), text9);
							}
							MyProject.Forms.FrmMain.profileNames.Add(text6);
							MyProject.Forms.FrmMain.profileAswDelay.Add(text6.ToLower(), text8);
							MyProject.Forms.FrmMain.profilePaths.Add(text6, text5);
							MyProject.Forms.FrmMain.profileMirror.Add(text6.ToLower(), text10);
							MyProject.Forms.FrmMain.profileAGPS.Add(text6.ToLower(), text11);
							MyProject.Forms.FrmMain.profileFOV.Add(text6.ToLower(), text13);
							MyProject.Forms.FrmMain.profileOffsetMipMap.Add(text6.ToLower(), text15);
							MyProject.Forms.FrmMain.profileForceMipMap.Add(text6.ToLower(), text14);
						}
					}
				}
			}
			Log.WriteToLog(Conversions.ToString(GetConfig.numprofiles) + " profiles found");
			Log.WriteToLog(Conversions.ToString(num) + " profiles are disabled");
			Log.WriteToLog("  " + Conversions.ToString(numWMI) + " monitored using WMI");
			Log.WriteToLog("  " + Conversions.ToString(numTimer) + " monitored using Timer");
		}
		catch (Exception ex)
		{
			Log.WriteToLog("GetProfiles(): " + ex.Message);
		}
	}

	public static void AddProfile(string displayname, string asw, string ppdp, string priority, string LaunchFile, string path, string method, string aswdelay, string cpudelay, string mirror, string agps, string comment, string fov, string forcemipmap, string offsetmipmap, string enabled)
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "insert Or replace into profiles (ID, DisplayName, PPDP, ASW, Priority, LaunchFile, Path, Method, ASWDelay, CPUDelay, Mirror, GPUScaling, Comment, FOV, ForceMipMap, OffsetMipMap, Enabled) values ((select ID from Profiles where Path = @path), @displayname, @ppdp, @asw, @priority, @launchfile, @path, @method, @aswdelay, @cpudelay, @mirror, @agps, @comment, @fov, @forcemipmap, @offsetmipmap, @enabled)";
			AddText(sQLiteCommand, "@path", path);
			AddText(sQLiteCommand, "@displayname", displayname);
			AddText(sQLiteCommand, "@ppdp", ppdp);
			AddText(sQLiteCommand, "@asw", asw);
			AddText(sQLiteCommand, "@priority", priority);
			AddText(sQLiteCommand, "@launchfile", LaunchFile);
			AddText(sQLiteCommand, "@method", method);
			AddText(sQLiteCommand, "@aswdelay", aswdelay);
			AddText(sQLiteCommand, "@cpudelay", cpudelay);
			AddText(sQLiteCommand, "@mirror", mirror);
			AddText(sQLiteCommand, "@agps", agps);
			AddText(sQLiteCommand, "@comment", comment);
			AddText(sQLiteCommand, "@fov", fov);
			AddText(sQLiteCommand, "@forcemipmap", forcemipmap);
			AddText(sQLiteCommand, "@offsetmipmap", offsetmipmap);
			AddText(sQLiteCommand, "@enabled", enabled);
			sQLiteCommand.ExecuteNonQuery();
			Log.WriteToLog("Profile updated");
			Log.WriteToLog("  Display Name: " + displayname);
			Log.WriteToLog("  Super Sampling: " + ppdp);
			Log.WriteToLog("  ASW: " + asw);
			Log.WriteToLog("  CPU Priority: " + priority);
			Log.WriteToLog("  Launch File: " + LaunchFile);
			Log.WriteToLog("  Detection Method: " + method);
			Log.WriteToLog("  Path: " + path);
			Log.WriteToLog("  ASW Delay: " + aswdelay);
			Log.WriteToLog("  CPU Delay: " + cpudelay);
			Log.WriteToLog("  Mirror: " + mirror);
			Log.WriteToLog("  GPU Scaling: " + agps);
			Log.WriteToLog("  Comment: " + comment);
			Log.WriteToLog("  FOV: " + fov);
			Log.WriteToLog("  Force MipMap On Layers: " + forcemipmap);
			Log.WriteToLog("  Offset MipMap On Layers: " + offsetmipmap);
			Log.WriteToLog("  Enabled: " + enabled);
		}
		catch (Exception ex)
		{
			Log.WriteToLog("AddProfile: " + ex.Message);
		}
	}

	public static void UpdateProfile(string asw, string ppdp, string path, string name)
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			if (!string.IsNullOrEmpty(asw))
			{
				sQLiteCommand.CommandText = "UPDATE profiles SET ASW = @asw WHERE Path = @path";
				AddText(sQLiteCommand, "@asw", asw);
				AddText(sQLiteCommand, "@path", path);
				sQLiteCommand.ExecuteNonQuery();
				sQLiteCommand.Parameters.Clear();
				Log.WriteToLog("Updated '" + name + "'. New ASW setting is '" + asw + "'");
			}
			if (!string.IsNullOrEmpty(ppdp))
			{
				sQLiteCommand.CommandText = "UPDATE profiles SET PPDP = @ppdp WHERE Path = @path";
				AddText(sQLiteCommand, "@ppdp", ppdp);
				AddText(sQLiteCommand, "@path", path);
				sQLiteCommand.ExecuteNonQuery();
				Log.WriteToLog("Updated '" + name + "'. New Pixel Density setting is '" + ppdp + "'");
			}
		}
		catch (Exception ex)
		{
			Log.WriteToLog("UpdateProfile: " + ex.Message);
		}
	}

	public static void RemoveProfile(string Path)
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			string displayName = GetDisplayName(Path);
			sQLiteCommand.CommandText = "delete from profiles where path = @path";
			AddText(sQLiteCommand, "@path", Path);
			sQLiteCommand.ExecuteNonQuery();
			Log.WriteToLog("Profile for '" + displayName + "' has been removed");
			FrmMain.fmain.AddToListboxAndScroll("Profile for '" + displayName + "' has been removed");
		}
		catch (Exception ex)
		{
			Log.WriteToLog("RemoveProfile: " + ex.Message);
		}
	}

	public static void RemoveAllProfiles()
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "delete from profiles";
			sQLiteCommand.ExecuteNonQuery();
			Log.WriteToLog("All Profiles have been removed");
			FrmMain.fmain.AddToListboxAndScroll("All Profiles have been removed");
			MyProject.Forms.frmProfiles.ListView1.Items.Clear();
			GetProfiles();
		}
		catch (Exception ex)
		{
			Log.WriteToLog("RemoveAllProfiles: " + ex.Message);
		}
	}

	public static void HideApp(string displayname, string launchfile, string location)
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "insert or replace into hiddenApps (ID, DisplayName, LaunchFile, Location) values ((select ID from hiddenApps where LaunchFile = @launchfile AND DisplayName = @displayname), @displayname, @launchfile, @location)";
			AddText(sQLiteCommand, "@launchfile", launchfile);
			AddText(sQLiteCommand, "@displayname", displayname);
			AddText(sQLiteCommand, "@location", location);
			sQLiteCommand.ExecuteNonQuery();
			Log.WriteToLog("App hidden: " + displayname);
		}
		catch (Exception ex)
		{
			Log.WriteToLog("HideApp: " + ex.Message);
		}
	}

	public static void UnHideApp(string displayname)
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "DELETE from hiddenApps where DisplayName = @displayname";
			AddText(sQLiteCommand, "@displayname", displayname);
			sQLiteCommand.ExecuteNonQuery();
			Log.WriteToLog("App Visible: " + displayname);
		}
		catch (Exception ex)
		{
			Log.WriteToLog("UnHideApp: " + ex.Message);
		}
	}

	public static bool CheckHiddenApp(string launchfile, string displayname, string location)
	{
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		sQLiteCommand.CommandText = "select * from hiddenApps where DisplayName = @displayname AND Location = @location AND LaunchFile = @launchfile";
		AddText(sQLiteCommand, "@displayname", displayname);
		AddText(sQLiteCommand, "@location", location);
		AddText(sQLiteCommand, "@launchfile", launchfile);
		if (Operators.ConditionalCompareObjectNotEqual(sQLiteCommand.ExecuteScalar(), 0, TextCompare: false))
		{
			return true;
		}
		return false;
	}

	public static object GetHiddenApps()
	{
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		List<string> list = new List<string>();
		sQLiteCommand.CommandText = "select DisplayName from hiddenApps";
		using (SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader())
		{
			if (sQLiteDataReader.HasRows)
			{
				while (sQLiteDataReader.Read())
				{
					list.Add(Conversions.ToString(sQLiteDataReader[0]));
				}
			}
		}
		return list;
	}

	public static object GetIgnoredApps()
	{
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		List<string> list = new List<string>();
		sQLiteCommand.CommandText = "select FileName from ignoredApps";
		using (SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader())
		{
			if (sQLiteDataReader.HasRows)
			{
				while (sQLiteDataReader.Read())
				{
					list.Add(Conversions.ToString(sQLiteDataReader[0]));
					if (!File.Exists(Conversions.ToString(sQLiteDataReader[0])))
					{
						RemoveIgnoredApp(Conversions.ToString(sQLiteDataReader[0]));
					}
				}
			}
		}
		return list;
	}

	public static object GetIncludedApps()
	{
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		List<string> list = new List<string>();
		sQLiteCommand.CommandText = "select FileName from includedApps";
		using (SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader())
		{
			if (sQLiteDataReader.HasRows)
			{
				while (sQLiteDataReader.Read())
				{
					list.Add(Conversions.ToString(sQLiteDataReader[0]));
					if (!File.Exists(Conversions.ToString(sQLiteDataReader[0])))
					{
						RemoveIncludedApp(Conversions.ToString(sQLiteDataReader[0]));
					}
				}
			}
		}
		return list;
	}

	public static void RemoveIgnoredApp(string name)
	{
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		sQLiteCommand.CommandText = "delete from ignoredApps where FileName = @filename";
		AddText(sQLiteCommand, "@filename", name);
		sQLiteCommand.ExecuteNonQuery();
	}

	public static void RemoveIncludedApp(string name)
	{
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		sQLiteCommand.CommandText = "delete from includedApps where FileName = @filename";
		AddText(sQLiteCommand, "@filename", name);
		sQLiteCommand.ExecuteNonQuery();
	}

	public static object GetknownApps()
	{
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		List<string> list = new List<string>();
		sQLiteCommand.CommandText = "select FileName from knownApps";
		using (SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader())
		{
			if (sQLiteDataReader.HasRows)
			{
				while (sQLiteDataReader.Read())
				{
					list.Add(Conversions.ToString(sQLiteDataReader[0]));
				}
			}
		}
		return list;
	}

	public static object GetknownAppDetails(string filename)
	{
		SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
		sQLiteCommand.CommandText = "select DisplayName, LaunchFile, CompletePath, AssetFile from knownApps where FileName = @filename";
		AddText(sQLiteCommand, "@filename", filename);
		string result = default;
		using (SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader())
		{
			if (sQLiteDataReader.HasRows)
			{
				while (sQLiteDataReader.Read())
				{
					result = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(sQLiteDataReader[0], ","), sQLiteDataReader[1]), ","), sQLiteDataReader[2]), ","), sQLiteDataReader[3]));
				}
			}
		}
		return result;
	}

	public static void AddKnownApp(string filename, string displayname, string launchfile, string completepath, string assetfile)
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "insert into knownApps (FileName, DisplayName, LaunchFile, CompletePath, AssetFile) values (@filename, @displayname, @launchfile, @completepath, @assetfile)";
			AddText(sQLiteCommand, "@filename", filename);
			AddText(sQLiteCommand, "@displayname", displayname);
			AddText(sQLiteCommand, "@launchfile", launchfile);
			AddText(sQLiteCommand, "@completepath", completepath);
			AddText(sQLiteCommand, "@assetfile", assetfile);
			sQLiteCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			Log.WriteToLog("AddKnownApp: " + ex.Message);
		}
	}

	public static void AddIgnoreApp(string filename)
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "insert into ignoredApps (FileName) values (@filename)";
			AddText(sQLiteCommand, "@filename", filename);
			sQLiteCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			Log.WriteToLog("AddIgnoreApp: " + ex.Message);
		}
	}

	public static void AddIncludedApp(string filename)
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "insert into includedApps (FileName) values (@filename)";
			AddText(sQLiteCommand, "@filename", filename);
			sQLiteCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			Log.WriteToLog("AddIncludedApp: " + ex.Message);
		}
	}

	public static string GetDisplayName(string path)
	{
		string result = default;
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "select DisplayName from Profiles where Path = @path COLLATE NOCASE";
			AddText(sQLiteCommand, "@path", path);
			using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
			if (sQLiteDataReader.HasRows && sQLiteDataReader.Read())
			{
				result = Conversions.ToString(sQLiteDataReader[0]);
				return result;
			}
		}
		catch (Exception ex)
		{
			Log.WriteToLog("UpdateProfile: " + ex.Message);
		}
		return result;
	}

	public static void AddLinkPreset(string name, string curve, string encoding, string bitrate, string sharpening, string dbr)
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "insert or replace into LinkPresets (ID, Name, Curve, Encoding, Bitrate, Sharpening, DBR) values ((select ID from LinkPresets where Name = @name), @name, @curve, @encoding, @bitrate, @sharpening, @dbr)";
			AddText(sQLiteCommand, "@name", name);
			AddText(sQLiteCommand, "@curve", curve);
			AddText(sQLiteCommand, "@encoding", encoding);
			AddText(sQLiteCommand, "@bitrate", bitrate);
			AddText(sQLiteCommand, "@sharpening", sharpening);
			AddText(sQLiteCommand, "@dbr", dbr);
			sQLiteCommand.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			Log.WriteToLog("AddLinkPreset: " + ex.Message);
		}
	}

	private static readonly HashSet<string> LinkPresetColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "Curve", "Encoding", "Bitrate", "Sharpening", "DBR" };

	public static string GetLinkPresetValueByName(string name, string value)
	{
		string result = default;
		try
		{
			if (value == null || !LinkPresetColumns.Contains(value))
			{
				throw new ArgumentException("Unknown Link preset column: " + value);
			}
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "select " + value + " from LinkPresets where Name = @name COLLATE NOCASE";
			AddText(sQLiteCommand, "@name", name);
			using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
			if (sQLiteDataReader.HasRows && sQLiteDataReader.Read())
			{
				result = Conversions.ToString(sQLiteDataReader[0]);
				return result;
			}
		}
		catch (Exception ex)
		{
			Log.WriteToLog("GetLinkPresetValueByName: " + ex.Message);
		}
		return result;
	}

	public static string GetLinkPresetValueByValues(string curve, string encoding, string bitrate, string sharpening, string dbr)
	{
		string result = default;
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "select Name from LinkPresets where Curve = @curve AND Encoding = @encoding AND Bitrate = @bitrate AND Sharpening = @sharpening AND DBR = @dbr";
			AddText(sQLiteCommand, "@curve", curve);
			AddText(sQLiteCommand, "@encoding", encoding);
			AddText(sQLiteCommand, "@bitrate", bitrate);
			AddText(sQLiteCommand, "@sharpening", sharpening);
			AddText(sQLiteCommand, "@dbr", dbr);
			using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
			if (sQLiteDataReader.HasRows && sQLiteDataReader.Read())
			{
				result = Conversions.ToString(sQLiteDataReader[0]);
				return result;
			}
		}
		catch (Exception ex)
		{
			Log.WriteToLog("GetLinkPresetValueByValues: " + ex.Message);
		}
		return result;
	}

	public static string RemoveLinkPresetByName(string name)
	{
		try
		{
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "delete from LinkPresets where Name = @name";
			AddText(sQLiteCommand, "@name", name);
			sQLiteCommand.ExecuteNonQuery();
			Log.WriteToLog("Link Preset '" + name + "' has been removed");
			FrmMain.fmain.AddToListboxAndScroll("Link Preset '" + name + "' has been removed");
		}
		catch (Exception ex)
		{
			Log.WriteToLog("RemoveLinkPresetValueByName: " + ex.Message);
		}
		string result = default;
		return result;
	}

	public static List<string> GetLinkPresetNames()
	{
		try
		{
			List<string> list = new List<string>();
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			sQLiteCommand.CommandText = "select Name from LinkPresets";
			using (SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader())
			{
				if (sQLiteDataReader.HasRows)
				{
					while (sQLiteDataReader.Read())
					{
						FrmMain.fmain.ComboBox4.Items.Add(sQLiteDataReader[0]);
						list.Add(Conversions.ToString(sQLiteDataReader[0]));
					}
				}
			}
			if (!list.Contains("GTX 970+"))
			{
				AddLinkPreset("GTX 970+", "Default", "2016", "300", "Auto", "0");
				FrmMain.fmain.ComboBox4.Items.Add("GTX 970+");
			}
			if (!list.Contains("GTX 1070+"))
			{
				AddLinkPreset("GTX 1070+", "High", "2352", "350", "Auto", "0");
				FrmMain.fmain.ComboBox4.Items.Add("GTX 1070+");
			}
			if (!list.Contains("RTX 2070+"))
			{
				AddLinkPreset("RTX 2070+", "Low", "2912", "400", "Auto", "0");
				FrmMain.fmain.ComboBox4.Items.Add("RTX 2070+");
			}
			if (!list.Contains("GTX 1080Ti/RTX 2080+"))
			{
				AddLinkPreset("GTX 1080Ti/RTX 2080+", "Low", "3648", "450", "Auto", "0");
				FrmMain.fmain.ComboBox4.Items.Add("GTX 1080Ti/RTX 2080+");
			}
		}
		catch (Exception ex)
		{
			Log.WriteToLog("GetLinkPresetCurve: " + ex.Message);
		}
		List<string> result = default;
		return result;
	}

	public static void CheckDB()
	{
		Log.WriteToLog("Performing database consistency check...");
		FrmMain.fmain.AddToListboxAndScroll("Performing database consistency check...");
		try
		{
			if (ott_cnn.State == ConnectionState.Closed)
			{
				ott_cnn = new SQLiteConnection("Data Source=" + Application.StartupPath + "\\ott.db");
				ott_cnn.Open();
			}
			SQLiteCommand sQLiteCommand = new SQLiteCommand(ott_cnn);
			List<string> list = new List<string>();
			int num = 0;
			int num2 = 0;
			try
			{
				sQLiteCommand.CommandText = "select ID, DisplayName, CompletePath from knownApps";
				using SQLiteDataReader sQLiteDataReader = sQLiteCommand.ExecuteReader();
				if (sQLiteDataReader.HasRows)
				{
					while (sQLiteDataReader.Read())
					{
						int num3 = Conversions.ToInteger(sQLiteDataReader[0]);
						string text = Conversions.ToString(sQLiteDataReader[1]);
						string text2 = Conversions.ToString(sQLiteDataReader[2]);
						if (text2.Contains("\\\\") | text2.Contains("/"))
						{
							string text3 = text2.Replace("\\\\", "\\").Replace("/", "\\");
							if (File.Exists(text3))
							{
								Log.WriteToLog(text + " has incorrect path in knownApps, correcting it");
								SQLiteCommand sQLiteCommand2 = new SQLiteCommand(ott_cnn);
								sQLiteCommand2.CommandText = "UPDATE knownApps SET CompletePath = @newpath WHERE CompletePath = @oldpath";
								AddText(sQLiteCommand2, "@newpath", text3);
								AddText(sQLiteCommand2, "@oldpath", text2);
								sQLiteCommand2.ExecuteNonQuery();
								sQLiteCommand2.Dispose();
								num++;
							}
						}
					}
				}
			}
			catch (Exception)
			{
				if (Globals.dbg)
				{
					Log.WriteToLog("Table 'knownApps' does not exist yet, ignoring");
				}
			}
			try
			{
				sQLiteCommand.CommandText = "select ID, DisplayName, Path from profiles";
				using SQLiteDataReader sQLiteDataReader2 = sQLiteCommand.ExecuteReader();
				if (sQLiteDataReader2.HasRows)
				{
					while (sQLiteDataReader2.Read())
					{
						int num3 = Conversions.ToInteger(sQLiteDataReader2[0]);
						string text = Conversions.ToString(sQLiteDataReader2[1]);
						string text2 = Conversions.ToString(sQLiteDataReader2[2]);
						if (text2.Contains("\\\\") | text2.Contains("/"))
						{
							string text3 = text2.Replace("\\\\", "\\").Replace("/", "\\");
							if (File.Exists(text3))
							{
								Log.WriteToLog(text + " has incorrect path in profiles, correcting it");
								SQLiteCommand sQLiteCommand3 = new SQLiteCommand(ott_cnn);
								sQLiteCommand3.CommandText = "UPDATE profiles SET Path = @newpath WHERE Path = @oldpath";
								AddText(sQLiteCommand3, "@newpath", text3);
								AddText(sQLiteCommand3, "@oldpath", text2);
								sQLiteCommand3.ExecuteNonQuery();
								sQLiteCommand3.Dispose();
								num++;
							}
							else
							{
								num2++;
								Log.WriteToLog("WARNING: Path for profile '" + text + "' does not exist. Game might have been uninstalled. Recommend removing the profile.");
								MyProject.Forms.FrmMain.AddToListboxAndScroll("WARNING: Path for profile '" + text + "' does not exist. Game might have been uninstalled. Recommend removing the profile.");
							}
						}
						else if (!File.Exists(text2))
						{
							num2++;
							Log.WriteToLog("WARNING: Path for profile '" + text + "' does not exist. Game might have been uninstalled. Recommend removing the profile.");
							MyProject.Forms.FrmMain.AddToListboxAndScroll("WARNING: Path for profile '" + text + "' does not exist. Game might have been uninstalled. Recommend removing the profile.");
						}
					}
				}
			}
			catch (Exception)
			{
				if (Globals.dbg)
				{
					Log.WriteToLog("Table 'profiles' does not exist!");
				}
			}
			try
			{
				sQLiteCommand.CommandText = "select ID, Mirror, DisplayName from profiles";
				using SQLiteDataReader sQLiteDataReader3 = sQLiteCommand.ExecuteReader();
				if (sQLiteDataReader3.HasRows)
				{
					while (sQLiteDataReader3.Read())
					{
						int num3 = Conversions.ToInteger(sQLiteDataReader3[0]);
						string left = Conversions.ToString(sQLiteDataReader3[1]);
						string text = Conversions.ToString(sQLiteDataReader3[2]);
						if ((left != "0") & (left != "1") & (left != "2"))
						{
							Log.WriteToLog(text + " has incorrect value for 'Mirror' in profiles, correcting it");
							MyProject.Forms.FrmMain.AddToListboxAndScroll(text + " has incorrect value for 'Mirror' in profiles, correcting it");
							SQLiteCommand sQLiteCommand4 = new SQLiteCommand(ott_cnn);
							sQLiteCommand4.CommandText = "UPDATE profiles SET Mirror = '0' WHERE ID = @id";
							sQLiteCommand4.Parameters.AddWithValue("@id", num3);
							sQLiteCommand4.ExecuteNonQuery();
							sQLiteCommand4.Dispose();
							num++;
						}
					}
				}
			}
			catch (Exception)
			{
				if (Globals.dbg)
				{
					Log.WriteToLog("Table 'profiles' does not exist!");
				}
			}
			if (num > 0)
			{
				Log.WriteToLog("Fixed " + Conversions.ToString(num) + " problems");
				FrmMain.fmain.AddToListboxAndScroll("Fixed " + Conversions.ToString(num) + " problems");
			}
			if ((num == 0) & (num2 == 0))
			{
				Log.WriteToLog("No issues found");
				FrmMain.fmain.AddToListboxAndScroll("No issues found");
			}
			MySettingsProperty.Settings.DBCheck = false;
			MySettingsProperty.Settings.Save();
			ott_cnn.Close();
		}
		catch (Exception ex7)
		{
			ott_cnn.Close();
			MySettingsProperty.Settings.DBCheck = false;
			MySettingsProperty.Settings.Save();
			Log.WriteToLog("CheckDB: " + ex7.Message);
		}
	}

	public static void AddDefaultLinkPresets()
	{
	}
}
