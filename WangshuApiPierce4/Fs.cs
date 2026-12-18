using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

namespace WangshuApiPierce4;

internal static class Fs
{
	public static readonly Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	public static string Home()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
		if (!string.IsNullOrEmpty(folderPath))
		{
			return folderPath;
		}
		return "C:\\Users\\Administrator";
	}

	public static string Desktop()
	{
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
		if (!string.IsNullOrEmpty(folderPath))
		{
			return folderPath;
		}
		return Path.Combine(Home(), "Desktop");
	}

	public static string SafeTag(string s)
	{
		if (s == null)
		{
			return "null";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in s)
		{
			if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '_' || c == '-')
			{
				stringBuilder.Append(c);
			}
			else
			{
				stringBuilder.Append('_');
			}
		}
		return stringBuilder.ToString();
	}

	public static void WriteResource(string res, string path)
	{
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(res);
		if (stream == null)
		{
			throw new Exception("内嵌资源缺失: " + res);
		}
		using FileStream destination = File.Create(path);
		stream.CopyTo(destination);
	}

	public static string ReadResourceText(string res)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(res);
		if (stream == null)
		{
			throw new Exception("内嵌资源缺失: " + res);
		}
		using StreamReader streamReader = new StreamReader(stream, Utf8, detectEncodingFromByteOrderMarks: true);
		return streamReader.ReadToEnd();
	}

	public static void WriteText(string path, string text)
	{
		string directoryName = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		File.WriteAllText(path, text, Utf8);
	}

	public static string Sha256(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				return "";
			}
			using SHA256 sHA = SHA256.Create();
			using FileStream inputStream = File.OpenRead(path);
			byte[] array = sHA.ComputeHash(inputStream);
			StringBuilder stringBuilder = new StringBuilder();
			byte[] array2 = array;
			foreach (byte b in array2)
			{
				stringBuilder.Append(b.ToString("x2"));
			}
			return stringBuilder.ToString();
		}
		catch
		{
			return "";
		}
	}
}
