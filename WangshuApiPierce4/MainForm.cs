using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

namespace WangshuApiPierce4;

internal sealed class MainForm : Form
{
	private static readonly Color Background = Color.FromArgb(11, 17, 22);

	private static readonly Color Surface = Color.FromArgb(19, 29, 37);

	private static readonly Color Field = Color.FromArgb(25, 39, 49);

	private static readonly Color Border = Color.FromArgb(43, 63, 73);

	private static readonly Color TextMain = Color.FromArgb(235, 244, 246);

	private static readonly Color Muted = Color.FromArgb(163, 183, 193);

	private static readonly Color Accent = Color.FromArgb(57, 201, 181);

	private static readonly Color Warn = Color.FromArgb(239, 177, 105);

	private ComboBox codexVersion;

	private ComboBox targetList;

	private ComboBox targetVersion;

	private Label codexDetail;

	private Label targetDetail;

	private Label status;

	private TextBox log;

	private Button[] actionButtons;

	private bool busy;

	private Image customBackground;

	public MainForm()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0568: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Unknown result type (might be due to invalid IL or missing references)
		//IL_0591: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b1: Expected O, but got Unknown
		//IL_05b3: Expected O, but got Unknown
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0902: Unknown result type (might be due to invalid IL or missing references)
		//IL_090c: Expected O, but got Unknown
		//IL_090c: Unknown result type (might be due to invalid IL or missing references)
		//IL_091c: Expected O, but got Unknown
		//IL_09b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bd: Expected O, but got Unknown
		//IL_09d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Expected O, but got Unknown
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ff: Expected O, but got Unknown
		((Control)this).Text = "乔乔破甲4.2.4";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).FormBorderStyle = (FormBorderStyle)0;
		((Form)this).ClientSize = new Size(1120, 720);
		((Control)this).MinimumSize = new Size(1120, 720);
		((Control)this).BackColor = Background;
		((Control)this).Font = new Font("Microsoft YaHei UI", 10f);
		DoubleBuffered = true;
		customBackground = BackgroundSettings.Load();
		AddLabel("乔乔破甲", 30, 23, 21, TextMain, bold: true, 310, 38);
		AddLabel("Windows 4.2.4  ·  仅限乔乔使用", 350, 29, 10, Muted, bold: false, 360, 25);
		Button val = MakeButton("选择背景图片", 765, 20, 123, 31, Field, TextMain);
		((Control)val).Font = new Font("Microsoft YaHei UI", 9f);
		((Control)val).Click += delegate
		{
			PickBackground();
		};
		((Control)this).Controls.Add((Control)(object)val);
		Button val2 = MakeButton("恢复默认", 895, 20, 112, 31, Field, TextMain);
		((Control)val2).Font = new Font("Microsoft YaHei UI", 9f);
		((Control)val2).Click += delegate
		{
			ResetBackground();
		};
		((Control)this).Controls.Add((Control)(object)val2);
		Button val3 = MakeButton("—", 1031, 19, 34, 32, Field, TextMain);
		((Control)val3).Font = new Font("Segoe UI", 13f);
		((Control)val3).Click += delegate
		{
			((Form)this).WindowState = (FormWindowState)1;
		};
		((Control)this).Controls.Add((Control)(object)val3);
		Button val4 = MakeButton("×", 1072, 19, 34, 32, Field, TextMain);
		((Control)val4).Font = new Font("Segoe UI", 16f);
		((Control)val4).Click += delegate
		{
			((Form)this).Close();
		};
		((Control)this).Controls.Add((Control)(object)val4);
		AddLabel("Codex", 55, 119, 22, TextMain, bold: true, 245, 42);
		AddLabel("乔乔网关 · 系统提示词与技能", 55, 160, 10, Muted, bold: false, 430, 24);
		status = AddLabel(PierceEngine.IsCodexEnabled() ? "●  当前状态：已开启" : "●  当前状态：未开启", 55, 190, 10, PierceEngine.IsCodexEnabled() ? Accent : Muted, bold: true, 444, 28);
		AddLabel("选择提示词版本", 55, 238, 10, Muted, bold: true, 240, 24);
		object[] codex = VersionCatalog.Codex;
		codexVersion = MakeCombo(55, 268, 450, codex);
		((ListControl)codexVersion).SelectedIndex = 0;
		codexVersion.SelectedIndexChanged += delegate
		{
			UpdateCodexDetail();
		};
		((Control)this).Controls.Add((Control)(object)codexVersion);
		codexDetail = AddLabel("", 55, 319, 10, Muted, bold: false, 450, 50);
		UpdateCodexDetail();
		Button val5 = MakeButton("安装所选版本", 55, 390, 214, 48, Accent, Background);
		((Control)val5).Click += async delegate
		{
			await InstallCodex();
		};
		((Control)this).Controls.Add((Control)(object)val5);
		Button val6 = MakeButton("提示词改写", 281, 390, 224, 48, Field, TextMain);
		((Control)val6).Click += delegate
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			PromptRewriteForm promptRewriteForm = new PromptRewriteForm();
			try
			{
				((Form)promptRewriteForm).ShowDialog((IWin32Window)(object)this);
			}
			finally
			{
				((IDisposable)promptRewriteForm)?.Dispose();
			}
		};
		((Control)this).Controls.Add((Control)(object)val6);
		Button val7 = MakeButton("恢复 Codex 配置", 55, 452, 214, 44, Field, TextMain);
		((Control)val7).Click += async delegate
		{
			await RestoreCodex();
		};
		((Control)this).Controls.Add((Control)(object)val7);
		Button val8 = MakeButton("预览提示词残留", 281, 452, 224, 44, Field, TextMain);
		((Control)val8).Click += async delegate
		{
			await CleanCodex(apply: false);
		};
		((Control)this).Controls.Add((Control)(object)val8);
		Button val9 = MakeButton("清理 Codex 提示词残留", 55, 509, 450, 43, Color.FromArgb(58, 47, 43), Warn);
		((Control)val9).Click += async delegate
		{
			await CleanCodex(apply: true);
		};
		((Control)this).Controls.Add((Control)(object)val9);
		Button val10 = MakeButton("拦截云审（乔乔用户专用）", 55, 562, 220, 40, Field, TextMain);
		((Control)val10).Click += delegate
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			RiskGuardForm riskGuardForm = new RiskGuardForm();
			try
			{
				((Form)riskGuardForm).ShowDialog((IWin32Window)(object)this);
			}
			finally
			{
				((IDisposable)(object)riskGuardForm)?.Dispose();
			}
		};
		((Control)this).Controls.Add((Control)(object)val10);
		Button val11 = MakeButton("需求拆分", 285, 562, 220, 40, Field, TextMain);
		((Control)val11).Click += delegate
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			PromptSplitForm promptSplitForm = new PromptSplitForm();
			try
			{
				((Form)promptSplitForm).ShowDialog((IWin32Window)(object)this);
			}
			finally
			{
				((IDisposable)promptSplitForm)?.Dispose();
			}
		};
		((Control)this).Controls.Add((Control)(object)val11);
		AddLabel("官网", 55, 619, 9, Muted, bold: false, 50, 25);
		LinkLabel val12 = new LinkLabel
		{
			Text = "www.wangshu-api.com",
			Left = 104,
			Top = 619,
			Width = 260,
			Height = 26,
			LinkColor = Accent,
			ActiveLinkColor = TextMain,
			BackColor = Color.Transparent,
			Font = new Font("Microsoft YaHei UI", 9f)
		};
		((Control)val12).Click += delegate
		{
			try
			{
				Process.Start("https://www.wangshu-api.com/");
			}
			catch
			{
			}
		};
		((Control)this).Controls.Add((Control)(object)val12);
		AddLabel("其他目标", 576, 119, 22, TextMain, bold: true, 330, 42);
		AddLabel("目标与版本分别选择，安装和恢复只作用于当前目标", 576, 159, 10, Muted, bold: false, 482, 25);
		AddLabel("目标", 576, 200, 10, Muted, bold: true, 100, 22);
		codex = TargetInstaller.Names;
		targetList = MakeCombo(576, 225, 486, codex);
		((ListControl)targetList).SelectedIndex = 0;
		targetList.SelectedIndexChanged += delegate
		{
			FillTargetVersions();
		};
		((Control)this).Controls.Add((Control)(object)targetList);
		AddLabel("乔乔gpt 版本", 576, 277, 10, Muted, bold: true, 200, 22);
		targetVersion = MakeCombo(576, 302, 486, new object[0]);
		targetVersion.SelectedIndexChanged += delegate
		{
			UpdateTargetDetail();
		};
		((Control)this).Controls.Add((Control)(object)targetVersion);
		targetDetail = AddLabel("", 576, 350, 10, Muted, bold: false, 486, 36);
		FillTargetVersions();
		Button val13 = MakeButton("安装所选版本", 576, 395, 154, 43, Accent, Background);
		((Control)val13).Click += async delegate
		{
			await RunTarget(uninstall: false);
		};
		((Control)this).Controls.Add((Control)(object)val13);
		Button val14 = MakeButton("恢复所选目标", 742, 395, 154, 43, Field, TextMain);
		((Control)val14).Click += async delegate
		{
			await RunTarget(uninstall: true);
		};
		((Control)this).Controls.Add((Control)(object)val14);
		Button val15 = MakeButton("预览残留", 908, 395, 154, 43, Field, TextMain);
		((Control)val15).Click += async delegate
		{
			await CleanTarget(apply: false);
		};
		((Control)this).Controls.Add((Control)(object)val15);
		Button val16 = MakeButton("清理所选目标提示词残留", 576, 449, 486, 40, Color.FromArgb(58, 47, 43), Warn);
		((Control)val16).Click += async delegate
		{
			await CleanTarget(apply: true);
		};
		((Control)this).Controls.Add((Control)(object)val16);
		AddLabel("操作记录", 576, 508, 10, Muted, bold: true, 200, 24);
		log = new TextBox
		{
			Left = 576,
			Top = 538,
			Width = 486,
			Height = 105,
			Multiline = true,
			ReadOnly = true,
			ScrollBars = (ScrollBars)2,
			BorderStyle = (BorderStyle)1,
			BackColor = Color.FromArgb(12, 21, 27),
			ForeColor = TextMain,
			Font = new Font("Consolas", 9.5f),
			Text = "选择目标与版本后开始操作。"
		};
		((Control)this).Controls.Add((Control)(object)log);
		actionButtons = (Button[])(object)new Button[13]
		{
			val5, val6, val7, val8, val9, val10, val11, val13, val14, val15,
			val16, val, val2
		};
		AddLabel("乔乔官方q群 897093375  ·  此工具为乔乔专用", 30, 688, 9, Color.FromArgb(113, 137, 149), bold: false, 600, 22);
		((Control)this).MouseDown += new MouseEventHandler(Drag);
		foreach (Control item in (ArrangedElementCollection)((Control)this).Controls)
		{
			Control val17 = item;
			if (val17 is Label && !(val17 is LinkLabel))
			{
				val17.MouseDown += new MouseEventHandler(Drag);
			}
		}
	}

	private Label AddLabel(string text, int x, int y, int size, Color color, bool bold, int width, int height)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0059: Expected O, but got Unknown
		Label val = new Label
		{
			Text = text,
			Left = x,
			Top = y,
			Width = width,
			Height = height,
			ForeColor = color,
			BackColor = Color.Transparent,
			Font = new Font("Microsoft YaHei UI", (float)size, (FontStyle)(bold ? 1 : 0))
		};
		((Control)this).Controls.Add((Control)(object)val);
		return val;
	}

	private ComboBox MakeCombo(int x, int y, int width, object[] items)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		ComboBox combo = new ComboBox
		{
			Left = x,
			Top = y,
			Width = width,
			Height = 38,
			DropDownStyle = (ComboBoxStyle)2,
			FlatStyle = (FlatStyle)0,
			DrawMode = (DrawMode)1,
			ItemHeight = 27,
			BackColor = Field,
			ForeColor = TextMain,
			Font = new Font("Microsoft YaHei UI", 10f),
			IntegralHeight = false,
			DropDownHeight = 240
		};
		combo.Items.AddRange(items);
		combo.DrawItem += (DrawItemEventHandler)delegate(object sender, DrawItemEventArgs e)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Invalid comparison between Unknown and I4
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected O, but got Unknown
			if (e.Index >= 0)
			{
				SolidBrush val = new SolidBrush(((e.State & DrawItemState.Selected) != 0) ? Color.FromArgb(38, 83, 84) : Field);
				try
				{
					e.Graphics.FillRectangle((Brush)(object)val, e.Bounds);
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				TextRenderer.DrawText((IDeviceContext)(object)e.Graphics, combo.Items[e.Index].ToString(), ((Control)combo).Font, new Rectangle(e.Bounds.Left + 10, e.Bounds.Top, e.Bounds.Width - 16, e.Bounds.Height), TextMain, (TextFormatFlags)32772);
				e.DrawFocusRectangle();
			}
		};
		return combo;
	}

	private Button MakeButton(string text, int x, int y, int width, int height, Color background, Color foreground)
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
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		Button val = new Button
		{
			Text = text,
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
		((ButtonBase)val).FlatAppearance.BorderColor = ((background == Accent) ? Accent : Border);
		((ButtonBase)val).FlatAppearance.MouseOverBackColor = ((background == Accent) ? Color.FromArgb(90, 221, 202) : Color.FromArgb(38, 57, 68));
		((ButtonBase)val).FlatAppearance.MouseDownBackColor = ((background == Accent) ? Color.FromArgb(35, 171, 153) : Color.FromArgb(32, 48, 58));
		return val;
	}

	private void UpdateCodexDetail()
	{
		if (codexDetail != null && codexVersion.SelectedItem is PromptChoice promptChoice)
		{
			((Control)codexDetail).Text = promptChoice.Detail;
		}
	}

	private void FillTargetVersions()
	{
		if (targetVersion != null && ((ListControl)targetList).SelectedIndex >= 0)
		{
			targetVersion.Items.Clear();
			ComboBox.ObjectCollection items = targetVersion.Items;
			object[] array = VersionCatalog.ForTarget(((ListControl)targetList).SelectedIndex);
			items.AddRange(array);
			if (targetVersion.Items.Count > 0)
			{
				((ListControl)targetVersion).SelectedIndex = 0;
			}
			UpdateTargetDetail();
		}
	}

	private void UpdateTargetDetail()
	{
		if (targetDetail != null && targetVersion.SelectedItem is PromptChoice promptChoice)
		{
			((Control)targetDetail).Text = promptChoice.Detail;
		}
	}

	private void SetBusy(bool value, string message)
	{
		busy = value;
		Button[] array = actionButtons;
		for (int i = 0; i < array.Length; i++)
		{
			((Control)array[i]).Enabled = !value;
		}
		((Control)codexVersion).Enabled = !value;
		((Control)targetList).Enabled = !value;
		((Control)targetVersion).Enabled = !value;
		if (message != null)
		{
			SetStatus(message, Accent);
		}
		((Control)this).UseWaitCursor = value;
	}

	private void SetStatus(string message, Color color)
	{
		((Control)status).Text = "●  " + message;
		((Control)status).ForeColor = color;
	}

	private void PickBackground()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Invalid comparison between Unknown and I4
		if (busy)
		{
			return;
		}
		OpenFileDialog val = new OpenFileDialog
		{
			Title = "选择软件背景图片",
			Filter = "图片文件 (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp",
			CheckFileExists = true,
			RestoreDirectory = true,
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
		};
		try
		{
			if ((int)((CommonDialog)val).ShowDialog((IWin32Window)(object)this) != 1)
			{
				return;
			}
			try
			{
				BackgroundSettings.Set(((FileDialog)val).FileName);
				ReloadBackground();
				SetStatus("背景图片已更新", Accent);
			}
			catch (Exception ex)
			{
				MessageBox.Show((IWin32Window)(object)this, "无法使用所选图片：" + ex.Message, "背景图片", (MessageBoxButtons)0, (MessageBoxIcon)16);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ResetBackground()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (busy)
		{
			return;
		}
		try
		{
			BackgroundSettings.Reset();
			ReloadBackground();
			SetStatus("已恢复默认背景", Accent);
		}
		catch (Exception ex)
		{
			MessageBox.Show((IWin32Window)(object)this, "恢复默认背景失败：" + ex.Message, "背景图片", (MessageBoxButtons)0, (MessageBoxIcon)16);
		}
	}

	private void ReloadBackground()
	{
		Image obj = customBackground;
		if (obj != null)
		{
			obj.Dispose();
		}
		customBackground = BackgroundSettings.Load();
		((Control)this).Invalidate(true);
	}

	private async Task InstallCodex()
	{
		if (busy)
		{
			return;
		}
		object selectedItem = codexVersion.SelectedItem;
		PromptChoice choice = selectedItem as PromptChoice;
		if (choice == null)
		{
			return;
		}
		SetBusy(value: true, "正在安装 " + choice.Label + "...");
		try
		{
			await Task.Run(delegate
			{
				PierceEngine.DeployCodex(null, choice);
			});
			((Control)log).Text = "Codex 已安装：" + choice.Label + Environment.NewLine + "已写入乔乔 API 固定网关与模型配置。";
			SetStatus(PierceEngine.IsCodexEnabled() ? "安装成功" : "安装完成，请检查 Codex 配置", Accent);
		}
		catch (Exception ex)
		{
			((Control)log).Text = ex.ToString();
			SetStatus("Codex 安装失败", Warn);
		}
		finally
		{
			SetBusy(value: false, null);
		}
	}

	private async Task RestoreCodex()
	{
		if (busy)
		{
			return;
		}
		SetBusy(value: true, "正在恢复 Codex...");
		try
		{
			await Task.Run(delegate
			{
				PierceEngine.RestoreAll(null);
			});
			TargetResult targetResult = await Task.Run(() => TargetInstaller.Cleanup(-1, apply: true));
			((Control)log).Text = "Codex 配置已恢复。" + Environment.NewLine + targetResult.Output;
			SetStatus(targetResult.Success ? "Codex 已恢复并清理" : "Codex 已恢复，残留清理需检查", targetResult.Success ? Accent : Warn);
		}
		catch (Exception ex)
		{
			((Control)log).Text = ex.ToString();
			SetStatus("Codex 恢复失败", Warn);
		}
		finally
		{
			SetBusy(value: false, null);
		}
	}

	private async Task CleanCodex(bool apply)
	{
		if (busy)
		{
			return;
		}
		if (!apply)
		{
			SetBusy(value: true, "正在预览 Codex 残留...");
			try
			{
				TargetResult targetResult = await Task.Run(() => TargetInstaller.Cleanup(-1, apply: false));
				((Control)log).Text = (PierceEngine.IsCodexEnabled() ? ("当前 Codex 配置仍由本工具管理；执行清理会先恢复原配置。" + Environment.NewLine) : "") + targetResult.Output;
				SetStatus(targetResult.Success ? "Codex 残留预览完成" : "Codex 预览失败", targetResult.Success ? Accent : Warn);
				return;
			}
			catch (Exception ex)
			{
				((Control)log).Text = ex.ToString();
				SetStatus("Codex 预览失败", Warn);
				return;
			}
			finally
			{
				SetBusy(value: false, null);
			}
		}
		await RestoreCodex();
	}

	private async Task RunTarget(bool uninstall)
	{
		if (busy || ((ListControl)targetList).SelectedIndex < 0)
		{
			return;
		}
		object selectedItem = targetVersion.SelectedItem;
		PromptChoice choice = selectedItem as PromptChoice;
		if (choice == null)
		{
			return;
		}
		int index = ((ListControl)targetList).SelectedIndex;
		string target = TargetInstaller.Names[index];
		SetBusy(value: true, (uninstall ? "正在恢复 " : "正在安装 ") + target + "...");
		try
		{
			TargetResult result = await Task.Run(() => TargetInstaller.Run(index, choice, uninstall));
			if (uninstall && result.Success)
			{
				TargetResult targetResult = await Task.Run(() => TargetInstaller.Cleanup(index, apply: true));
				result.Output = result.Output + Environment.NewLine + targetResult.Output;
				result.Success = targetResult.Success;
			}
			((Control)log).Text = result.Output;
			SetStatus(target + ((!result.Success) ? " 操作失败" : (uninstall ? " 已恢复并清理" : (" 已安装 " + choice.Label))), result.Success ? Accent : Warn);
		}
		catch (Exception ex)
		{
			((Control)log).Text = ex.ToString();
			SetStatus(target + " 操作失败", Warn);
		}
		finally
		{
			SetBusy(value: false, null);
		}
	}

	private async Task CleanTarget(bool apply)
	{
		if (busy || ((ListControl)targetList).SelectedIndex < 0)
		{
			return;
		}
		if (!apply)
		{
			int index = ((ListControl)targetList).SelectedIndex;
			SetBusy(value: true, "正在预览 " + TargetInstaller.Names[index] + " 残留...");
			try
			{
				TargetResult targetResult = await Task.Run(() => TargetInstaller.Cleanup(index, apply: false));
				((Control)log).Text = targetResult.Output;
				SetStatus(targetResult.Success ? "残留预览完成" : "残留预览失败", targetResult.Success ? Accent : Warn);
				return;
			}
			catch (Exception ex)
			{
				((Control)log).Text = ex.ToString();
				SetStatus("残留预览失败", Warn);
				return;
			}
			finally
			{
				SetBusy(value: false, null);
			}
		}
		await RunTarget(uninstall: true);
	}

	protected override void OnPaintBackground(PaintEventArgs e)
	{
		if (customBackground == null)
		{
			base.OnPaintBackground(e);
		}
		else
		{
			BackgroundSettings.Draw(e.Graphics, ((Control)this).ClientRectangle, customBackground);
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		base.OnPaint(e);
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = (SmoothingMode)4;
		Pen val = new Pen(Border, 1f);
		try
		{
			graphics.DrawLine(val, 30, 76, 1090, 76);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		DrawPanel(graphics, new Rectangle(29, 96, 504, 577));
		DrawPanel(graphics, new Rectangle(550, 96, 541, 577));
		Pen val2 = new Pen(Accent, 2f);
		try
		{
			graphics.DrawLine(val2, 54, 105, 116, 105);
			graphics.DrawLine(val2, 576, 105, 638, 105);
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private void DrawPanel(Graphics g, Rectangle rect)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected O, but got Unknown
		GraphicsPath val = new GraphicsPath();
		try
		{
			int num = 18;
			val.AddArc(rect.X, rect.Y, num * 2, num * 2, 180f, 90f);
			val.AddArc(rect.Right - num * 2, rect.Y, num * 2, num * 2, 270f, 90f);
			val.AddArc(rect.Right - num * 2, rect.Bottom - num * 2, num * 2, num * 2, 0f, 90f);
			val.AddArc(rect.X, rect.Bottom - num * 2, num * 2, num * 2, 90f, 90f);
			val.CloseFigure();
			SolidBrush val2 = new SolidBrush((customBackground == null) ? Surface : Color.FromArgb(218, Surface));
			try
			{
				g.FillPath((Brush)(object)val2, val);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			Pen val3 = new Pen(Border, 1f);
			try
			{
				g.DrawPath(val3, val);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnFormClosed(FormClosedEventArgs e)
	{
		Image obj = customBackground;
		if (obj != null)
		{
			obj.Dispose();
		}
		customBackground = null;
		base.OnFormClosed(e);
	}

	[DllImport("user32.dll")]
	private static extern bool ReleaseCapture();

	[DllImport("user32.dll")]
	private static extern IntPtr SendMessage(IntPtr h, int m, int w, int l);

	private void Drag(object sender, MouseEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if ((int)e.Button == 1048576)
		{
			ReleaseCapture();
			SendMessage(((Control)this).Handle, 161, 2, 0);
		}
	}
}
