namespace WangshuApiPierce4;

internal sealed class RiskGuardSettings
{
	public bool Sanitize = true;

	public bool Mutate = true;

	public bool Replay = true;

	public bool CacheFallback = true;

	public int MutateLevel = 3;

	public int Attempts = 3;

	public int LastPort;

	public string OriginalBase = "";
}
