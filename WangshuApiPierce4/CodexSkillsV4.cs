using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;

namespace WangshuApiPierce4;

internal static class CodexSkillsV4
{
	private const string ResourceName = "codex.skills-v4.zip";

	private static string SkillsRoot => Path.Combine(PierceEngine.CodexDir, "skills");

	private static string BackupRoot => Path.Combine(Backup.StateRoot, "skills-v4-originals");

	private static void CopyDirectory(string source, string target)
	{
		Directory.CreateDirectory(target);
		string[] files = Directory.GetFiles(source);
		foreach (string text in files)
		{
			File.Copy(text, Path.Combine(target, Path.GetFileName(text)), overwrite: true);
		}
		files = Directory.GetDirectories(source);
		foreach (string text2 in files)
		{
			CopyDirectory(text2, Path.Combine(target, Path.GetFileName(text2)));
		}
	}

	private static string[] SkillNames(ZipArchive archive)
	{
		SortedSet<string> sortedSet = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (ZipArchiveEntry entry in archive.Entries)
		{
			string text = entry.FullName.Replace('\\', '/');
			string[] array = text.Split(new char[1] { '/' });
			if (array.Length < 2 || array[0].Length == 0 || text.StartsWith("/") || text.Contains(":") || Array.Exists(array, (string p) => p == ".." || p == "."))
			{
				throw new InvalidDataException("无效的技能资源路径: " + text);
			}
			sortedSet.Add(array[0]);
		}
		return new List<string>(sortedSet).ToArray();
	}

	public static void Install(Action<string> log)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("codex.skills-v4.zip");
		if (stream == null)
		{
			throw new InvalidDataException("缺少 V4 技能资源");
		}
		using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
		string[] array = SkillNames(zipArchive);
		Directory.CreateDirectory(SkillsRoot);
		Directory.CreateDirectory(BackupRoot);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string text2 = Path.Combine(SkillsRoot, text);
			string text3 = Path.Combine(BackupRoot, text);
			string path = text3 + ".missing";
			if (!Directory.Exists(text3) && !File.Exists(path))
			{
				if (Directory.Exists(text2))
				{
					CopyDirectory(text2, text3);
				}
				else
				{
					Fs.WriteText(path, "missing");
				}
			}
			string text4 = Path.Combine(SkillsRoot, ".wangshu-v4-" + text + ".tmp");
			if (Directory.Exists(text4))
			{
				Directory.Delete(text4, recursive: true);
			}
			Directory.CreateDirectory(text4);
			string text5 = text + "/";
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				string text6 = entry.FullName.Replace('\\', '/');
				if (!text6.StartsWith(text5, StringComparison.OrdinalIgnoreCase) || text6.EndsWith("/"))
				{
					continue;
				}
				string text7 = text6.Substring(text5.Length);
				string path2 = Path.Combine(text4, text7.Replace('/', Path.DirectorySeparatorChar));
				Directory.CreateDirectory(Path.GetDirectoryName(path2));
				using Stream stream2 = entry.Open();
				using FileStream destination = File.Create(path2);
				stream2.CopyTo(destination);
			}
			if (Directory.Exists(text2))
			{
				Directory.Delete(text2, recursive: true);
			}
			Directory.Move(text4, text2);
		}
		log?.Invoke("写入 Codex V4 技能: " + array.Length + " 个");
	}

	public static void Restore(Action<string> log)
	{
		if (!Directory.Exists(BackupRoot))
		{
			return;
		}
		string[] directories = Directory.GetDirectories(BackupRoot);
		foreach (string text in directories)
		{
			string text2 = Path.Combine(SkillsRoot, Path.GetFileName(text));
			if (Directory.Exists(text2))
			{
				Directory.Delete(text2, recursive: true);
			}
			CopyDirectory(text, text2);
		}
		directories = Directory.GetFiles(BackupRoot, "*.missing");
		for (int i = 0; i < directories.Length; i++)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(directories[i]);
			string path = Path.Combine(SkillsRoot, fileNameWithoutExtension);
			if (Directory.Exists(path))
			{
				Directory.Delete(path, recursive: true);
			}
		}
		log?.Invoke("已恢复更新前的 Codex 技能目录");
	}
}
