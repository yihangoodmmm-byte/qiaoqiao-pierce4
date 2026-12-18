using System;
using System.Collections.Generic;
using System.Text;

namespace WangshuApiPierce4;

internal sealed class RiskGuardResult
{
	public int Status;

	public string Type = "";

	public byte[] Body = new byte[0];

	public Dictionary<string, string> Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	public string Level = "";

	public string Note = "";

	public List<RiskGuardFrame> Sse;

	public string Text
	{
		get
		{
			if (Body != null)
			{
				return Encoding.UTF8.GetString(Body);
			}
			return "";
		}
	}
}
