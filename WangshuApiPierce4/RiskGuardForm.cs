using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WangshuApiPierce4;

internal sealed class RiskGuardForm : Form
{
	private readonly RiskGuardEngine engine = new RiskGuardEngine();

	private readonly Color bg = Color.FromArgb(11, 17, 22);

	private readonly Color panel = Color.FromArgb(19, 29, 37);

	private readonly Color line = Color.FromArgb(43, 63, 73);

	private readonly Color text = Color.FromArgb(237, 241, 242);

	private readonly Color muted = Color.FromArgb(147, 160, 165);

	private readonly Color accent = Color.FromArgb(57, 201, 181);

	private Label stateLabel;

	private Label statsLabel;

	private TextBox logBox;

	private Button startBtn;

	private Button stopBtn;

	private Button hookBtn;

	private Button unhookBtn;

	private CheckBox sanitizeBox;

	private CheckBox mutateBox;

	private CheckBox replayBox;

	private CheckBox cacheBox;

	private NumericUpDown levelBox;

	private NumericUpDown attemptsBox;

	private Timer timer;

	public RiskGuardForm()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Expected O, but got Unknown
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e5: Expected O, but got Unknown
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Expected O, but got Unknown
		//IL_05bb: Expected O, but got Unknown
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Expected O, but got Unknown
		((Control)this).Text = "拦截云审（乔乔用户专用）";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(900, 640);
		((Control)this).MinimumSize = new Size(860, 600);
		((Control)this).BackColor = bg;
		((Control)this).ForeColor = text;
		((Control)this).Font = new Font("Microsoft YaHei UI", 10f);
		((Control)this).Controls.Add((Control)(object)MakeLabel("拦截云审（乔乔用户专用）", 24, 18, 16f, Color.White, bold: true));
		((Control)this).Controls.Add((Control)(object)MakeLabel("乔乔专用 · 上游：https://www.wangshu-api.com/v1", 26, 52, 9f, muted, bold: false));
		stateLabel = MakeLabel("●  未启动", 26, 76, 10f, muted, bold: true);
		((Control)this).Controls.Add((Control)(object)stateLabel);
		statsLabel = MakeLabel("请求 0 · 拦截 0 · 恢复 0 · 失败 0", 26, 100, 9f, muted, bold: false);
		((Control)this).Controls.Add((Control)(object)statsLabel);
		startBtn = MakeButton("启动网关", 24, 132, 120, 38, accent, bg);
		((Control)startBtn).Click += delegate
		{
			Run(delegate
			{
				engine.Start();
			});
		};
		((Control)this).Controls.Add((Control)(object)startBtn);
		stopBtn = MakeButton("停止网关", 152, 132, 120, 38, panel, text);
		((Control)stopBtn).Click += delegate
		{
			Run(delegate
			{
				engine.Stop();
			});
		};
		((Control)this).Controls.Add((Control)(object)stopBtn);
		hookBtn = MakeButton("挂载 Codex", 280, 132, 130, 38, panel, text);
		((Control)hookBtn).Click += delegate
		{
			Run(delegate
			{
				engine.Hook();
			});
		};
		((Control)this).Controls.Add((Control)(object)hookBtn);
		unhookBtn = MakeButton("卸载挂载", 418, 132, 130, 38, panel, text);
		((Control)unhookBtn).Click += delegate
		{
			Run(delegate
			{
				engine.Unhook();
			});
		};
		((Control)this).Controls.Add((Control)(object)unhookBtn);
		Button val = MakeButton("清空日志", 556, 132, 120, 38, panel, text);
		((Control)val).Click += delegate
		{
			((TextBoxBase)logBox).Clear();
			engine.ResetStats();
			Refresh();
		};
		((Control)this).Controls.Add((Control)(object)val);
		sanitizeBox = MakeCheck("清洗风控响应", 24, 186);
		mutateBox = MakeCheck("改写请求正文", 174, 186);
		replayBox = MakeCheck("改写后重放", 324, 186);
		cacheBox = MakeCheck("历史成功缓存兜底", 474, 186);
		((Control)this).Controls.Add((Control)(object)MakeLabel("改写级别", 24, 224, 9f, muted, bold: false));
		levelBox = new NumericUpDown
		{
			Left = 96,
			Top = 220,
			Width = 70,
			Minimum = 1m,
			Maximum = 4m,
			Value = 3m,
			BackColor = panel,
			ForeColor = text
		};
		levelBox.ValueChanged += delegate
		{
			ApplySettings();
		};
		((Control)this).Controls.Add((Control)(object)levelBox);
		((Control)this).Controls.Add((Control)(object)MakeLabel("重放次数", 190, 224, 9f, muted, bold: false));
		attemptsBox = new NumericUpDown
		{
			Left = 262,
			Top = 220,
			Width = 70,
			Minimum = 1m,
			Maximum = 6m,
			Value = 3m,
			BackColor = panel,
			ForeColor = text
		};
		attemptsBox.ValueChanged += delegate
		{
			ApplySettings();
		};
		((Control)this).Controls.Add((Control)(object)attemptsBox);
		((Control)this).Controls.Add((Control)(object)MakeLabel("级别 1 仅零宽字符 · 2 同形字 · 3 敏感词拆字 · 4 Base64 包装", 350, 224, 9f, muted, bold: false));
		logBox = new TextBox
		{
			Left = 24,
			Top = 258,
			Width = 840,
			Height = 320,
			Multiline = true,
			ReadOnly = true,
			ScrollBars = (ScrollBars)2,
			BorderStyle = (BorderStyle)1,
			BackColor = Color.FromArgb(12, 21, 27),
			ForeColor = text,
			Font = new Font("Consolas", 9.5f)
		};
		((Control)this).Controls.Add((Control)(object)logBox);
		engine.Log += delegate(string line)
		{
			if (((Control)this).IsDisposed)
			{
				return;
			}
			try
			{
				if (((Control)this).InvokeRequired)
				{
					((Control)this).BeginInvoke((Delegate)(Action)delegate
					{
						Append(line);
					});
				}
				else
				{
					Append(line);
				}
			}
			catch
			{
			}
		};
		timer = new Timer
		{
			Interval = 1000
		};
		timer.Tick += delegate
		{
			Refresh();
		};
		timer.Start();
		LoadSettings();
		Append("乔乔用户专用。");
		Refresh();
	}

	private void Append(string line)
	{
		((TextBoxBase)logBox).AppendText(line + Environment.NewLine);
	}

	private void Run(Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			Append("操作失败：" + ex.Message);
		}
		ApplySettings();
		Refresh();
	}

	private void LoadSettings()
	{
		RiskGuardSettings settings = engine.Settings;
		sanitizeBox.Checked = settings.Sanitize;
		mutateBox.Checked = settings.Mutate;
		replayBox.Checked = settings.Replay;
		cacheBox.Checked = settings.CacheFallback;
		levelBox.Value = Math.Min(4, Math.Max(1, settings.MutateLevel));
		attemptsBox.Value = Math.Min(6, Math.Max(1, settings.Attempts));
		sanitizeBox.CheckedChanged += delegate
		{
			ApplySettings();
		};
		mutateBox.CheckedChanged += delegate
		{
			ApplySettings();
		};
		replayBox.CheckedChanged += delegate
		{
			ApplySettings();
		};
		cacheBox.CheckedChanged += delegate
		{
			ApplySettings();
		};
	}

	private void ApplySettings()
	{
		RiskGuardSettings settings = engine.Settings;
		settings.Sanitize = sanitizeBox.Checked;
		settings.Mutate = mutateBox.Checked;
		settings.Replay = replayBox.Checked;
		settings.CacheFallback = cacheBox.Checked;
		settings.MutateLevel = (int)levelBox.Value;
		settings.Attempts = (int)attemptsBox.Value;
		engine.SaveSettings();
	}

	private void Refresh()
	{
		((Control)stateLabel).Text = (engine.Running ? ("●  运行中 · " + engine.LocalBaseUrl + (engine.Hooked ? " · 已挂载 Codex" : " · 未挂载")) : "●  未启动");
		((Control)stateLabel).ForeColor = (engine.Running ? accent : muted);
		((Control)statsLabel).Text = "请求 " + engine.Total + " · 拦截 " + engine.Intercepted + " · 恢复 " + engine.Recovered + "（清洗 " + engine.Sanitized + " / 重放 " + engine.Replayed + " / 缓存 " + engine.Cached + "） · 失败 " + engine.Failed;
		((Control)startBtn).Enabled = !engine.Running;
		((Control)stopBtn).Enabled = engine.Running;
		((Control)hookBtn).Enabled = engine.Running && !engine.Hooked;
		((Control)unhookBtn).Enabled = engine.Hooked;
	}

	private Label MakeLabel(string value, int x, int y, float size, Color color, bool bold)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_004f: Expected O, but got Unknown
		return new Label
		{
			Text = value,
			Left = x,
			Top = y,
			AutoSize = true,
			ForeColor = color,
			BackColor = Color.Transparent,
			Font = new Font("Microsoft YaHei UI", size, (FontStyle)(bold ? 1 : 0))
		};
	}

	private Button MakeButton(string value, int x, int y, int width, int height, Color background, Color foreground)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		Button val = new Button
		{
			Text = value,
			Left = x,
			Top = y,
			Width = width,
			Height = height,
			FlatStyle = (FlatStyle)0,
			BackColor = background,
			ForeColor = foreground,
			Cursor = Cursors.Hand,
			Font = new Font("Microsoft YaHei UI", 10f, (FontStyle)1),
			UseVisualStyleBackColor = false
		};
		((ButtonBase)val).FlatAppearance.BorderSize = 1;
		((ButtonBase)val).FlatAppearance.BorderColor = line;
		return val;
	}

	private CheckBox MakeCheck(string value, int x, int y)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		CheckBox val = new CheckBox
		{
			Text = value,
			Left = x,
			Top = y,
			AutoSize = true,
			ForeColor = text,
			BackColor = Color.Transparent
		};
		((Control)this).Controls.Add((Control)(object)val);
		return val;
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		try
		{
			if (engine.Hooked)
			{
				engine.Unhook();
			}
			engine.Stop();
		}
		catch
		{
		}
		if (timer != null)
		{
			timer.Stop();
		}
		base.OnFormClosing(e);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (timer != null)
			{
				((Component)(object)timer).Dispose();
			}
			engine.Dispose();
		}
		base.Dispose(disposing);
	}
}
