using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace OculusTrayTool;

internal static class Asar
{
	private const int IntegrityBlockSize = 4 * 1024 * 1024;

	public static byte[] ReadEntry(string archivePath, string entryPath)
	{
		using FileStream stream = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		JObject header = ReadHeader(stream, out long dataStart);
		JObject entry = FindFile(header, entryPath);
		long offset = long.Parse((string)entry["offset"]);
		int size = (int)entry["size"];
		byte[] content = new byte[size];
		stream.Position = dataStart + offset;
		ReadExactly(stream, content);
		return content;
	}

	public static void WriteWithReplacedEntry(string archivePath, string entryPath, byte[] newContent, string outputPath)
	{
		using FileStream source = new FileStream(archivePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		JObject header = ReadHeader(source, out long dataStart);
		JObject entry = FindFile(header, entryPath);
		long oldOffset = long.Parse((string)entry["offset"]);
		long oldSize = (long)entry["size"];
		long delta = newContent.Length - oldSize;
		foreach (JObject file in AllFiles(header))
		{
			if (file != entry && file["offset"] != null && long.Parse((string)file["offset"]) > oldOffset)
			{
				file["offset"] = (long.Parse((string)file["offset"]) + delta).ToString();
			}
		}
		entry["size"] = newContent.Length;
		if (entry["integrity"] != null)
		{
			entry["integrity"] = ComputeIntegrity(newContent);
		}
		byte[] json = Encoding.UTF8.GetBytes(header.ToString(Formatting.None));
		int padding = (4 - json.Length % 4) % 4;
		int headerPayloadSize = 4 + json.Length + padding;
		using FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None);
		using (BinaryWriter writer = new BinaryWriter(output, Encoding.UTF8, leaveOpen: true))
		{
			writer.Write(4u);
			writer.Write((uint)(headerPayloadSize + 4));
			writer.Write((uint)headerPayloadSize);
			writer.Write(json.Length);
			writer.Write(json);
			writer.Write(new byte[padding]);
		}
		source.Position = dataStart;
		CopyBytes(source, output, oldOffset);
		output.Write(newContent, 0, newContent.Length);
		source.Position = dataStart + oldOffset + oldSize;
		source.CopyTo(output);
	}

	private static JObject ReadHeader(Stream stream, out long dataStart)
	{
		using BinaryReader reader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
		stream.Position = 0;
		if (reader.ReadUInt32() != 4)
		{
			throw new InvalidDataException("Not an asar archive.");
		}
		uint headerPickleSize = reader.ReadUInt32();
		reader.ReadUInt32();
		int jsonLength = reader.ReadInt32();
		string json = Encoding.UTF8.GetString(reader.ReadBytes(jsonLength));
		dataStart = 8 + headerPickleSize;
		return JObject.Parse(json);
	}

	private static JObject FindFile(JObject header, string entryPath)
	{
		JObject node = header;
		foreach (string part in entryPath.Split('/'))
		{
			node = node["files"]?[part] as JObject;
			if (node == null)
			{
				throw new FileNotFoundException("'" + entryPath + "' is not in the archive.");
			}
		}
		if (node["files"] != null || node["offset"] == null || (bool?)node["unpacked"] == true)
		{
			throw new InvalidDataException("'" + entryPath + "' is not a file stored inside the archive.");
		}
		return node;
	}

	private static IEnumerable<JObject> AllFiles(JObject node)
	{
		if (!(node["files"] is JObject children))
		{
			yield break;
		}
		foreach (JProperty child in children.Properties())
		{
			JObject value = (JObject)child.Value;
			if (value["files"] != null)
			{
				foreach (JObject file in AllFiles(value))
				{
					yield return file;
				}
			}
			else
			{
				yield return value;
			}
		}
	}

	private static JObject ComputeIntegrity(byte[] content)
	{
		using SHA256 sha = SHA256.Create();
		JArray blocks = new JArray();
		for (int i = 0; i < content.Length || (i == 0 && content.Length == 0); i += IntegrityBlockSize)
		{
			blocks.Add(Hex(sha.ComputeHash(content, i, Math.Min(IntegrityBlockSize, content.Length - i))));
		}
		return new JObject
		{
			["algorithm"] = "SHA256",
			["hash"] = Hex(sha.ComputeHash(content)),
			["blockSize"] = IntegrityBlockSize,
			["blocks"] = blocks
		};
	}

	private static string Hex(byte[] bytes)
	{
		return string.Concat(bytes.Select((byte b) => b.ToString("x2")));
	}

	private static void CopyBytes(Stream source, Stream destination, long count)
	{
		byte[] buffer = new byte[81920];
		while (count > 0)
		{
			int read = source.Read(buffer, 0, (int)Math.Min(buffer.Length, count));
			if (read == 0)
			{
				throw new EndOfStreamException();
			}
			destination.Write(buffer, 0, read);
			count -= read;
		}
	}

	private static void ReadExactly(Stream stream, byte[] buffer)
	{
		int total = 0;
		while (total < buffer.Length)
		{
			int read = stream.Read(buffer, total, buffer.Length - total);
			if (read == 0)
			{
				throw new EndOfStreamException();
			}
			total += read;
		}
	}
}
