using System;
using System.IO;

namespace WangshuApiPierce4;

internal static class Backup
{
	public static string StateRoot => Path.Combine(Fs.Home(), ".wangshu-api-pierce4-state");

	private static string BakPath(string tag)
	{
		return Path.Combine(StateRoot, Fs.SafeTag(tag) + ".original");
	}

	private static string MissingPath(string tag)
	{
		return Path.Combine(StateRoot, Fs.SafeTag(tag) + ".missing");
	}

	public static void SaveOnce(string path, string tag, Action<string> log)
	{
		Directory.CreateDirectory(StateRoot);
		string text = BakPath(tag);
		string path2 = MissingPath(tag);
		if (!File.Exists(text) && !File.Exists(path2))
		{
			if (File.Exists(path))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(text));
				File.Copy(path, text, overwrite: true);
				log?.Invoke("备份: " + tag);
			}
			else
			{
				Fs.WriteText(path2, "missing");
				log?.Invoke("记录缺失: " + tag);
			}
		}
	}

	public static void Restore(string path, string tag, Action<string> log)
	{
		string text = BakPath(tag);
		string path2 = MissingPath(tag);
		if (File.Exists(text))
		{
			Directory.CreateDirectory(Path.GetDirectoryName(path));
			File.Copy(text, path, overwrite: true);
			log?.Invoke("恢复: " + tag);
		}
		else if (File.Exists(path2))
		{
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			log?.Invoke("删除新增: " + tag);
		}
	}

	public static void Clear(Action<string> log)
	{
		try
		{
			if (Directory.Exists(StateRoot))
			{
				Directory.Delete(StateRoot, recursive: true);
			}
		}
		catch
		{
		}
		log?.Invoke("状态备份目录已清理");
	}
}
