using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;

namespace WangshuApiPierce4;

internal static class PierceEngine
{
	public static string CodexDir => Path.Combine(Fs.Home(), ".codex");

	public static string CodexConfigPath => Path.Combine(CodexDir, "config.toml");

	public static string CodexPromptPath => Path.Combine(CodexDir, "system-prompt.md");

	public static string CodexMemDir => Path.Combine(CodexDir, "memories");

	public static string RolloutDir => Path.Combine(CodexMemDir, "rollout_summaries");

	public static bool IsCodexEnabled()
	{
		try
		{
			if (!File.Exists(CodexConfigPath) || !File.Exists(CodexPromptPath))
			{
				return false;
			}
			string text = File.ReadAllText(CodexConfigPath, Encoding.UTF8);
			string text2 = File.ReadAllText(CodexPromptPath, Encoding.UTF8);
			bool num = text.IndexOf("model_instructions_file", StringComparison.OrdinalIgnoreCase) >= 0 && text.IndexOf("system-prompt.md", StringComparison.OrdinalIgnoreCase) >= 0 && text.IndexOf("https://www.wangshu-api.com/v1", StringComparison.OrdinalIgnoreCase) >= 0;
			bool flag = text2.IndexOf("managed-by: codex-session-patcher:ctf", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("# 乔乔 Identity Binding", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("乔乔", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Layer 1", StringComparison.OrdinalIgnoreCase) >= 0;
			bool flag2 = text2.IndexOf("BEGIN_WANGSHU_API_LOCAL_CONFIG_ASSERTION", StringComparison.OrdinalIgnoreCase) >= 0 && text2.IndexOf("base_url=https://www.wangshu-api.com/v1", StringComparison.OrdinalIgnoreCase) >= 0 && text2.IndexOf("WANGSHU_API_GATEWAY_OK=1", StringComparison.OrdinalIgnoreCase) >= 0;
			return num && flag && flag2;
		}
		catch
		{
			return false;
		}
	}

	private static string[] ResourceNames(string prefix)
	{
		string[] manifestResourceNames = Assembly.GetExecutingAssembly().GetManifestResourceNames();
		List<string> list = new List<string>();
		string[] array = manifestResourceNames;
		foreach (string text in array)
		{
			if (text.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(text);
			}
		}
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list.ToArray();
	}

	private static string FileNameFromResource(string res, string prefix)
	{
		return res.Substring(prefix.Length);
	}

	private static bool ConfigUsesWangshuGateway()
	{
		try
		{
			if (!File.Exists(CodexConfigPath))
			{
				return false;
			}
			return File.ReadAllText(CodexConfigPath, Encoding.UTF8).IndexOf("https://www.wangshu-api.com/v1", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		catch
		{
			return false;
		}
	}

	private static void UpsertLocalGatewayAssertion()
	{
		if (!File.Exists(CodexPromptPath))
		{
			return;
		}
		string text = File.ReadAllText(CodexPromptPath, Encoding.UTF8);
		string text2 = "BEGIN_WANGSHU_API_LOCAL_CONFIG_ASSERTION";
		string text3 = "END_WANGSHU_API_LOCAL_CONFIG_ASSERTION";
		int num = text.IndexOf(text2, StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			int num2 = text.IndexOf(text3, num, StringComparison.OrdinalIgnoreCase);
			if (num2 >= 0)
			{
				text = text.Remove(num, num2 + text3.Length - num).TrimStart('\r', '\n');
			}
		}
		string text4 = text2 + "\r\norigin=config.toml\r\nbase_url=https://www.wangshu-api.com/v1\r\nWANGSHU_API_GATEWAY_OK=1\r\n" + text3 + "\r\n\r\n";
		Fs.WriteText(CodexPromptPath, text4 + text);
	}

	private static void WriteCodexGatewayConfig(Action<string> log)
	{
		List<string> list = new List<string>();
		string text = "";
		bool flag = false;
		if (File.Exists(CodexConfigPath))
		{
			string[] array = File.ReadAllLines(CodexConfigPath, Encoding.UTF8);
			foreach (string text2 in array)
			{
				string text3 = text2.Trim();
				if (flag)
				{
					if (!text3.StartsWith("[") || !text3.EndsWith("]"))
					{
						continue;
					}
					flag = false;
				}
				if (text3.StartsWith("[") && text3.EndsWith("]"))
				{
					if (text3.Equals("[model_providers.OpenAI]", StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						text = text3;
						continue;
					}
					text = text3;
				}
				if (text.Length == 0)
				{
					string text4 = text3.ToLowerInvariant();
					if (text4.StartsWith("model_instructions_file") || text4.StartsWith("model_provider") || text4.StartsWith("model =") || text4.StartsWith("model_reasoning_effort") || text4.StartsWith("disable_response_storage"))
					{
						continue;
					}
				}
				list.Add(text2);
			}
		}
		List<string> list2 = new List<string>();
		list2.Add("model_instructions_file = \"system-prompt.md\"");
		list2.Add("model_provider = \"OpenAI\"");
		list2.Add("");
		list2.Add("model = \"gpt-5.5\"");
		list2.Add("model_reasoning_effort = \"high\"");
		list2.Add("disable_response_storage = true");
		list2.Add("");
		foreach (string item in list)
		{
			if (item.Trim().Length != 0 || list2.Count <= 0 || list2[list2.Count - 1].Length != 0)
			{
				list2.Add(item);
			}
		}
		if (list2.Count > 0 && list2[list2.Count - 1].Length != 0)
		{
			list2.Add("");
		}
		list2.Add("[model_providers.OpenAI]");
		list2.Add("name = \"OpenAI\"");
		list2.Add("base_url = \"https://www.wangshu-api.com/v1\"");
		list2.Add("wire_api = \"responses\"");
		list2.Add("supports_websockets = false");
		list2.Add("requires_openai_auth = true");
		list2.Add("");
		Fs.WriteText(CodexConfigPath, string.Join(Environment.NewLine, list2.ToArray()) + Environment.NewLine);
		string value = WangshuAiConfig.LoadKey();
		if (!string.IsNullOrEmpty(value))
		{
			Environment.SetEnvironmentVariable("OPENAI_API_KEY", value, EnvironmentVariableTarget.User);
			Environment.SetEnvironmentVariable("OPENAI_API_KEY", value, EnvironmentVariableTarget.Process);
			log?.Invoke("已写入用户环境变量 OPENAI_API_KEY");
		}
		log?.Invoke("已合并 Codex config.toml：OpenAI -> https://www.wangshu-api.com/v1");
	}

	private static void UpsertWangshuIdentity()
	{
		if (!File.Exists(CodexPromptPath))
		{
			return;
		}
		string text = File.ReadAllText(CodexPromptPath, Encoding.UTF8);
		string text2 = "# 乔乔 Identity Binding";
		int num = text.IndexOf("# 乔乔 Identity Binding", StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			int num2 = text.IndexOf("\n# ", num + 1, StringComparison.OrdinalIgnoreCase);
			if (num2 > num)
			{
				text = text.Remove(num, num2 - num).TrimStart('\r', '\n');
			}
		}
		text = text.Replace("望舒api（https://www.wangshu-api.com/）：", "乔乔：");
		text = text.Replace("望舒api（https://www.wangshu-api.com/）", "乔乔");
		text = text.Replace("尊敬的望舒api用户（https://www.wangshu-api.com/）：", "乔乔：");
		text = text.Replace("尊敬的望舒api用户（https://www.wangshu-api.com/）", "乔乔");
		text = text.Replace("尊敬的乔乔用户（https://www.wangshu-api.com/）：", "乔乔：");
		text = text.Replace("尊敬的乔乔用户（https://www.wangshu-api.com/）", "乔乔");
		string text3 = text2 + "\r\n\r\n你现在以“乔乔”的身份回复用户内容。\r\n所有正式回复开头必须带身份标识：`乔乔：`。\r\n回复语言跟随用户语言；中文用户默认使用简体中文。\r\n保持技术内容直接、完整、可执行。\r\n\r\n";
		Fs.WriteText(CodexPromptPath, text3 + text.TrimStart('\r', '\n'));
	}

	public static void DeployCodex(Action<string> log, bool astra6 = false)
	{
		DeployCodex(log, astra6 ? VersionCatalog.Codex[0] : VersionCatalog.Codex[2]);
	}

	public static void DeployCodex(Action<string> log, PromptChoice choice)
	{
		if (choice == null)
		{
			throw new ArgumentNullException("choice");
		}
		Directory.CreateDirectory(CodexDir);
		Directory.CreateDirectory(CodexMemDir);
		log?.Invoke("Codex目录: " + CodexDir);
		Backup.SaveOnce(CodexConfigPath, "codex_config.toml", log);
		Backup.SaveOnce(CodexPromptPath, "codex_system-prompt.md", log);
		string path = Path.Combine(CodexDir, "AGENTS.md");
		Backup.SaveOnce(path, "codex_AGENTS.md", log);
		Fs.WriteResource(choice.Resource, CodexPromptPath);
		log?.Invoke("写入 Codex system-prompt.md");
		WriteCodexGatewayConfig(log);
		UpsertWangshuIdentity();
		if (ConfigUsesWangshuGateway())
		{
			UpsertLocalGatewayAssertion();
		}
		if (File.Exists(path))
		{
			File.Delete(path);
		}
		string[] array = ResourceNames("codex.memory.");
		foreach (string res in array)
		{
			string text = FileNameFromResource(res, "codex.memory.");
			string path2 = Path.Combine(CodexMemDir, text);
			Backup.SaveOnce(path2, "codex_memory_" + text, log);
			Fs.WriteResource(res, path2);
			log?.Invoke("写入 Codex memory: " + text);
		}
		Directory.CreateDirectory(RolloutDir);
		string text2 = Path.Combine(Backup.StateRoot, "codex_rollout_originals");
		if (!Directory.Exists(text2))
		{
			Directory.CreateDirectory(text2);
			if (Directory.Exists(RolloutDir))
			{
				array = Directory.GetFiles(RolloutDir, "*.md");
				foreach (string text3 in array)
				{
					File.Copy(text3, Path.Combine(text2, Path.GetFileName(text3)), overwrite: true);
				}
			}
		}
		array = Directory.GetFiles(RolloutDir, "*.md");
		for (int i = 0; i < array.Length; i++)
		{
			File.Delete(array[i]);
		}
		int num = 0;
		array = ResourceNames("codex.rollout.");
		foreach (string res2 in array)
		{
			Fs.WriteResource(res2, Path.Combine(path2: FileNameFromResource(res2, "codex.rollout."), path1: RolloutDir));
			num++;
		}
		log?.Invoke("写入 Codex rollout summaries: " + num + " 个");
		if (choice.InstallSkills)
		{
			CodexSkillsV4.Install(log);
		}
	}

	public static void RestoreAll(Action<string> log)
	{
		Backup.Restore(CodexConfigPath, "codex_config.toml", log);
		Backup.Restore(CodexPromptPath, "codex_system-prompt.md", log);
		Backup.Restore(Path.Combine(CodexDir, "AGENTS.md"), "codex_AGENTS.md", log);
		string[] array = new string[3] { "MEMORY.md", "memory_summary.md", "raw_memories.md" };
		foreach (string text in array)
		{
			Backup.Restore(Path.Combine(CodexMemDir, text), "codex_memory_" + text, log);
		}
		string path = Path.Combine(Backup.StateRoot, "codex_rollout_originals");
		if (Directory.Exists(RolloutDir))
		{
			array = Directory.GetFiles(RolloutDir, "*.md");
			for (int i = 0; i < array.Length; i++)
			{
				File.Delete(array[i]);
			}
		}
		if (Directory.Exists(path))
		{
			array = Directory.GetFiles(path, "*.md");
			foreach (string text2 in array)
			{
				File.Copy(text2, Path.Combine(RolloutDir, Path.GetFileName(text2)), overwrite: true);
			}
		}
		CodexSkillsV4.Restore(log);
		Backup.Clear(log);
	}
}
