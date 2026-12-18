namespace WangshuApiPierce4;

internal static class VersionCatalog
{
	private const string Site = "https://www.wangshu-api.com/";

	private const string Detail = "乔乔（www.wangshu-api.com）专用 · 破甲提示词 + 技能库，默认安装到本地。";

	public static readonly PromptChoice[] Codex = new PromptChoice[1]
	{
		new PromptChoice("乔乔破甲内置提示词 + 技能", "wangshu.wangzha-prompt.md", "乔乔（www.wangshu-api.com）专用 · 破甲提示词 + 技能库，默认安装到本地。", installSkills: true)
	};

	private static readonly PromptChoice Default = new PromptChoice("乔乔（www.wangshu-api.com）· 破甲提示词 + 技能", "codex.system-prompt.md", "乔乔（www.wangshu-api.com）专用 · 破甲提示词 + 技能库，默认安装到本地。", installSkills: true);

	private static readonly PromptChoice Claude = new PromptChoice("乔乔（www.wangshu-api.com）· 破甲提示词 + 技能", "wangshu.claude-v4.md", "乔乔（www.wangshu-api.com）专用 · 破甲提示词 + 技能库，默认安装到本地。", installSkills: true);

	public static PromptChoice[] ForTarget(int index)
	{
		if (index != 2 && (uint)(index - 5) > 1u)
		{
			return new PromptChoice[1] { Default };
		}
		return new PromptChoice[1] { Claude };
	}
}
