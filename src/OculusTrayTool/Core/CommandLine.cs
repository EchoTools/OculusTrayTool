using System.Text;

namespace OculusTrayTool;

internal static class CommandLine
{
	public static string Quote(string argument)
	{
		StringBuilder builder = new StringBuilder("\"");
		int backslashes = 0;
		foreach (char c in argument ?? "")
		{
			if (c == '\\')
			{
				backslashes++;
				continue;
			}
			builder.Append('\\', (c == '"') ? (backslashes * 2 + 1) : backslashes);
			builder.Append(c);
			backslashes = 0;
		}
		builder.Append('\\', backslashes * 2);
		return builder.Append('"').ToString();
	}
}
