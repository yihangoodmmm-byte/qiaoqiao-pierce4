using System;
using System.Windows.Forms;

namespace WangshuApiPierce4;

internal static class Program
{
	public const string Site = "https://www.wangshu-api.com/";

	public const string ToolName = "乔乔破甲4.2.4";

	[STAThread]
	private static void Main()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);
		Application.Run(new MainForm());
	}
}
