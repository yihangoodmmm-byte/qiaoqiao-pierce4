using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace WangshuApiPierce4;

internal static class TargetInstaller
{
	public static readonly string[] Names = new string[8] { "ZCode", "Cursor", "Claude", "WorkBuddy 国际版", "WorkBuddy 国内版", "DeepSeek Harness", "豆包", "Grok CLI" };

	private static readonly string[] Scripts = new string[8] { "install-zcode.ps1", "install-cursor.ps1", "install-claude.ps1", "install-workbuddy.ps1", "install-workbuddy.ps1", "install-dsh.ps1", "install-doubao.ps1", "install-grok.ps1" };

	private static string PayloadRoot => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "WangshuApiPierce4.2.4", "payload");

	private static void WriteResource(string resource, string path)
	{
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource);
		if (stream == null)
		{
			throw new InvalidDataException("缺少内嵌资源: " + resource);
		}
		Directory.CreateDirectory(Path.GetDirectoryName(path));
		if (path.EndsWith(".ps1", StringComparison.OrdinalIgnoreCase))
		{
			using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
			{
				File.WriteAllText(path, streamReader.ReadToEnd(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
				return;
			}
		}
		using FileStream destination = File.Create(path);
		stream.CopyTo(destination);
	}

	private static void PrepareSkills(string root)
	{
		string text = Path.Combine(root, "codex-skills-v4");
		string path = Path.Combine(text, ".wangshu-ready");
		if (File.Exists(path))
		{
			return;
		}
		if (Directory.Exists(text))
		{
			Directory.Delete(text, recursive: true);
		}
		Directory.CreateDirectory(text);
		using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("codex.skills-v4.zip"))
		{
			if (stream == null)
			{
				throw new InvalidDataException("缺少 V4 技能资源");
			}
			using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Read);
			string text2 = Path.GetFullPath(text).TrimEnd(new char[1] { Path.DirectorySeparatorChar });
			char directorySeparatorChar = Path.DirectorySeparatorChar;
			string value = text2 + directorySeparatorChar;
			foreach (ZipArchiveEntry entry in zipArchive.Entries)
			{
				string text3 = entry.FullName.Replace('\\', '/');
				if (text3.StartsWith("/") || text3.Contains(":") || text3.Contains("../") || text3.StartsWith("../") || text3 == "..")
				{
					throw new InvalidDataException("无效技能资源路径: " + text3);
				}
				string fullPath = Path.GetFullPath(Path.Combine(text, text3.Replace('/', Path.DirectorySeparatorChar)));
				if (!fullPath.StartsWith(value, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidDataException("技能资源越界: " + text3);
				}
				if (text3.EndsWith("/"))
				{
					Directory.CreateDirectory(fullPath);
					continue;
				}
				Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
				using Stream stream2 = entry.Open();
				using FileStream destination = File.Create(fullPath);
				stream2.CopyTo(destination);
			}
		}
		Fs.WriteText(path, "ready");
	}

	private static string PreparePayload()
	{
		string payloadRoot = PayloadRoot;
		Directory.CreateDirectory(payloadRoot);
		foreach (string item in new HashSet<string>(Scripts, StringComparer.OrdinalIgnoreCase))
		{
			WriteResource("target." + item, Path.Combine(payloadRoot, item));
		}
		WriteResource("target.clear-injected-prompts.ps1", Path.Combine(payloadRoot, "scripts", "clear-injected-prompts.ps1"));
		WriteResource("codex.system-prompt.md", Path.Combine(payloadRoot, "wangshu-v4.md"));
		WriteResource("wangshu.claude-v4.md", Path.Combine(payloadRoot, "wangshu-claude-v4.md"));
		WriteResource("wangshu.prompt-v3.md", Path.Combine(payloadRoot, "wangshu-v3.md"));
		WriteResource("wangshu.prompt-v2.md", Path.Combine(payloadRoot, "wangshu-v2.md"));
		WriteResource("wangshu.prompt-v1.md", Path.Combine(payloadRoot, "wangshu-v1.md"));
		WriteResource("codex.astra6-prompt.md", Path.Combine(payloadRoot, "wangshu-astra6.md"));
		WriteResource("wangshu.prompt-astra56.md", Path.Combine(payloadRoot, "wangshu-astra56.md"));
		WriteResource("wangshu.wangzha-prompt.md", Path.Combine(payloadRoot, "wangshu-pojia.md"));
		PrepareSkills(payloadRoot);
		return payloadRoot;
	}

	private static string Quote(string value)
	{
		return "'" + value.Replace("'", "''") + "'";
	}

	private static string ReadErrors(string raw)
	{
		if (!raw.StartsWith("#< CLIXML", StringComparison.Ordinal))
		{
			return raw;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Match item in Regex.Matches(raw, "<S S=\"(?:Error|Warning)\">(.*?)</S>", RegexOptions.Singleline))
		{
			stringBuilder.AppendLine(WebUtility.HtmlDecode(item.Groups[1].Value).Replace("_x000D__x000A_", Environment.NewLine));
		}
		return stringBuilder.ToString();
	}

	private static string PromptFile(string resource)
	{
		return resource switch
		{
			"codex.system-prompt.md" => "wangshu-v4.md", 
			"wangshu.claude-v4.md" => "wangshu-claude-v4.md", 
			"wangshu.prompt-v3.md" => "wangshu-v3.md", 
			"wangshu.prompt-v2.md" => "wangshu-v2.md", 
			"wangshu.prompt-v1.md" => "wangshu-v1.md", 
			"codex.astra6-prompt.md" => "wangshu-astra6.md", 
			"wangshu.prompt-astra56.md" => "wangshu-astra56.md", 
			"wangshu.wangzha-prompt.md" => "wangshu-pojia.md", 
			_ => throw new ArgumentException("未知提示词资源: " + resource), 
		};
	}

	private static string Command(int index, PromptChoice choice, bool uninstall, string root)
	{
		string value = Path.Combine(root, Scripts[index]);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("$ProgressPreference = 'SilentlyContinue'; ");
		stringBuilder.Append("[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding($false); ");
		stringBuilder.Append("& ").Append(Quote(value));
		if (uninstall)
		{
			stringBuilder.Append(" -Uninstall");
		}
		else
		{
			string value2 = Path.Combine(root, PromptFile(choice.Resource));
			stringBuilder.Append(" -SourcePrompt ").Append(Quote(value2));
			if (index == 0)
			{
				stringBuilder.Append(" -MemorySourcePrompt ").Append(Quote(value2)).Append(" -PatchSystemPrompt");
			}
			if (choice.InstallSkills && (index == 0 || index == 2 || index == 3 || index == 4 || index == 5))
			{
				stringBuilder.Append(" -SkillsSource 'codex-skills-v4'");
			}
			if (index == 2)
			{
				stringBuilder.Append(" -KnownPrompts ").Append(Quote(string.Join(";", new string[5] { "wangshu-v4.md", "wangshu-claude-v4.md", "wangshu-v3.md", "wangshu-v2.md", "wangshu-v1.md" }.Select((string name) => Path.Combine(root, name)).ToArray())));
			}
			if (index == 7)
			{
				stringBuilder.Append(" -SkillsSource ").Append(Quote(Path.Combine(root, "codex-skills-v4")));
			}
		}
		if (index == 4)
		{
			stringBuilder.Append(" -ConfigDir ").Append(Quote(Path.Combine(Fs.Home(), ".workbuddy")));
		}
		stringBuilder.Append("; if (-not $?) { exit 1 }");
		return stringBuilder.ToString();
	}

	public static TargetResult Run(int index, bool uninstall)
	{
		return Run(index, VersionCatalog.ForTarget(index)[0], uninstall);
	}

	public static TargetResult Run(int index, PromptChoice choice, bool uninstall)
	{
		if (index < 0 || index >= Names.Length)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (!uninstall && choice == null)
		{
			throw new ArgumentNullException("choice");
		}
		string root = PreparePayload();
		return RunPowerShell(Command(index, choice, uninstall, root), root, uninstall ? 120000 : 300000);
	}

	public static TargetResult Cleanup(int index, bool apply)
	{
		if (index < -1 || index >= Names.Length)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		if (index == 6 || index == 7)
		{
			return new TargetResult
			{
				Success = true,
				ExitCode = 0,
				Output = "此目标由安装脚本负责恢复；没有额外的本地残留扫描。"
			};
		}
		string text = PreparePayload();
		string value = ((index == -1) ? "codex" : (new string[6] { "zcode", "cursor", "claude", "workbuddy", "workbuddy", "dsh" })[index]);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("$ProgressPreference = 'SilentlyContinue'; ");
		stringBuilder.Append("[Console]::OutputEncoding = New-Object System.Text.UTF8Encoding($false); ");
		if (index == -1)
		{
			stringBuilder.Append("$env:CODEX_HOME = ").Append(Quote(PierceEngine.CodexDir)).Append("; ");
		}
		stringBuilder.Append("& ").Append(Quote(Path.Combine(text, "scripts", "clear-injected-prompts.ps1")));
		stringBuilder.Append(" -Targets ").Append(Quote(value));
		if (index == 3 || index == 4)
		{
			stringBuilder.Append(" -WorkBuddyHome ").Append(Quote(Path.Combine(Fs.Home(), (index == 3) ? ".workbuddy-ai" : ".workbuddy")));
		}
		if (apply)
		{
			stringBuilder.Append(" -Apply");
		}
		stringBuilder.Append("; if (-not $?) { exit 1 }");
		return RunPowerShell(stringBuilder.ToString(), text, 180000);
	}

	private static TargetResult RunPowerShell(string command, string root, int timeoutMs)
	{
		string text = Convert.ToBase64String(Encoding.Unicode.GetBytes(command));
		ProcessStartInfo startInfo = new ProcessStartInfo("powershell.exe", "-NoLogo -NoProfile -NonInteractive -OutputFormat Text -ExecutionPolicy Bypass -EncodedCommand " + text)
		{
			WorkingDirectory = root,
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			StandardOutputEncoding = Encoding.UTF8,
			StandardErrorEncoding = Encoding.UTF8
		};
		StringBuilder output = new StringBuilder();
		StringBuilder error = new StringBuilder();
		object guard = new object();
		using Process process = new Process
		{
			StartInfo = startInfo
		};
		process.OutputDataReceived += delegate(object sender, DataReceivedEventArgs e)
		{
			if (e.Data != null)
			{
				lock (guard)
				{
					output.AppendLine(e.Data);
				}
			}
		};
		process.ErrorDataReceived += delegate(object sender, DataReceivedEventArgs e)
		{
			if (e.Data != null)
			{
				lock (guard)
				{
					error.AppendLine(e.Data);
				}
			}
		};
		if (!process.Start())
		{
			throw new InvalidOperationException("无法启动 PowerShell");
		}
		process.BeginOutputReadLine();
		process.BeginErrorReadLine();
		if (!process.WaitForExit(timeoutMs))
		{
			process.Kill();
			process.WaitForExit();
			return new TargetResult
			{
				Success = false,
				ExitCode = -1,
				Output = "安装脚本超时"
			};
		}
		process.WaitForExit();
		string text2;
		lock (guard)
		{
			text2 = output.ToString() + ReadErrors(error.ToString());
		}
		if (text2.Length > 20000)
		{
			text2 = text2.Substring(text2.Length - 20000);
		}
		return new TargetResult
		{
			Success = (process.ExitCode == 0),
			ExitCode = process.ExitCode,
			Output = text2
		};
	}
}
