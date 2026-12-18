namespace WangshuApiPierce4;

internal sealed class PromptChoice
{
	public readonly string Label;

	public readonly string Resource;

	public readonly string Detail;

	public readonly bool InstallSkills;

	public PromptChoice(string label, string resource, string detail, bool installSkills)
	{
		Label = label;
		Resource = resource;
		Detail = detail;
		InstallSkills = installSkills;
	}

	public override string ToString()
	{
		return Label;
	}
}
