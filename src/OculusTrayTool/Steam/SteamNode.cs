using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json.Linq;

namespace OculusTrayTool;

public class SteamNode : OculusNode
{
	public List<SteamScreenshotNode> ScreenshotList;

	public override string InstallPath
	{
		get
		{
			if (LibraryFolder == null || InstallDir == null)
			{
				return null;
			}
			string path = Path.Combine(LibraryFolder, "steamapps\\common");
			return Path.Combine(path, InstallDir);
		}
	}

	public SteamNode(ulong _appId)
		: base(PlatformType.Steam, _appId)
	{
		ScreenshotList = null;
		ScreenshotList = new List<SteamScreenshotNode>();
	}

	public SteamNode(ulong _appId, string _name)
		: base(PlatformType.Steam, _appId, _name)
	{
		ScreenshotList = null;
		ScreenshotList = new List<SteamScreenshotNode>();
	}

	public SteamNode(ulong _appId, string _name, string _url)
		: base(PlatformType.Steam, _appId, _name)
	{
		ScreenshotList = null;
		Url = _url;
		ScreenshotList = new List<SteamScreenshotNode>();
	}

	public SteamNode(ulong _appId, string _name, string _type, string _publisher, string _developer, string _executable, string _parameters, string _oslist, string _libraryFolder, string _installDir)
		: base(PlatformType.Steam, _appId, _name, _executable, _parameters, _libraryFolder, _installDir)
	{
		ScreenshotList = null;
		Publisher = _publisher;
		Developer = _developer;
		Type = _type;
		OSList = _oslist;
		TryGetCanonicalName(FullPath, ref CanonicalName);
		ScreenshotList = new List<SteamScreenshotNode>();
	}

	public bool TryParseAppDetails(string appDetailsText)
	{
		JObject jObject = JObject.Parse(appDetailsText);
		if (!(bool)jObject[AppId.ToString()]["success"])
		{
			return false;
		}
		JToken jToken = jObject[AppId.ToString()]["data"];
		Name = (string)jToken["name"];
		AppId = ulong.Parse((string)jToken["steam_appid"]);
		Type = (string)jToken["type"];
		Description = (string)jToken["detailed_description"];
		Genre = ((jToken["genres"] != null) ? ((string)jToken["genres"][0]["description"]) : null);
		Developer = ((jToken["developers"] != null) ? ((string)jToken["developers"][0]) : null);
		Publisher = ((jToken["publishers"] != null) ? ((string)jToken["publishers"][0]) : null);
		string s = (string)jToken["release_date"]["date"];
		if (!DateTime.TryParseExact(s, "MMM d, yyyy", null, DateTimeStyles.None, out m_releaseDate))
		{
			DateTime.TryParseExact(s, "MMM yyyy", null, DateTimeStyles.None, out m_releaseDate);
		}
		if ((bool)jToken["platforms"]["windows"])
		{
			OSList = "windows";
		}
		JToken jToken2 = jToken["screenshots"];
		if (jToken2 != null)
		{
			foreach (JToken item2 in (IEnumerable<JToken>)jToken2)
			{
				SteamScreenshotNode item = new SteamScreenshotNode(this, (string)item2["path_full"], (string)item2["path_thumbnail"]);
				ScreenshotList.Add(item);
			}
		}
		return true;
	}
}
