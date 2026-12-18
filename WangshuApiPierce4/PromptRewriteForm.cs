using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace WangshuApiPierce4;

internal class PromptRewriteForm : Form
{
	private TextBox originalBox;

	private TextBox resultBox;

	private TextBox keyBox;

	private Label stateLabel;

	private Label fixedInfo;

	private Button rewriteBtn;

	private Button saveBtn;

	private Button changeKeyBtn;

	private Button copyBtn;

	private ComboBox modelBox;

	private Button refreshModelBtn;

	private Image customBackground;

	private readonly Color bg = Color.FromArgb(11, 17, 22);

	private readonly Color panel = Color.FromArgb(19, 29, 37);

	private readonly Color line = Color.FromArgb(43, 63, 73);

	private readonly Color text = Color.FromArgb(237, 241, 242);

	private readonly Color muted = Color.FromArgb(147, 160, 165);

	private readonly Color accent = Color.FromArgb(57, 201, 181);

	public PromptRewriteForm()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Expected O, but got Unknown
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Expected O, but got Unknown
		((Control)this).Text = "提示词改写 - 乔乔破甲4.2.4";
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Size = new Size(980, 700);
		((Control)this).MinimumSize = new Size(900, 620);
		((Control)this).BackColor = bg;
		customBackground = BackgroundSettings.Load();
		((Control)this).ForeColor = text;
		((Control)this).Font = new Font("Microsoft YaHei UI", 10f);
		Label val = MakeLabel("AI 提示词改写", 28, 22, 24, Color.White, bold: true);
		((Control)this).Controls.Add((Control)(object)val);
		Label val2 = MakeLabel("把原始需求整理成清晰、可执行的工程提示词；接口固定走乔乔中转站。", 30, 62, 10, muted, bold: false);
		((Control)this).Controls.Add((Control)(object)val2);
		stateLabel = MakeLabel("配置保存在当前目录 config.json", 700, 34, 9, muted, bold: false);
		((Control)this).Controls.Add((Control)(object)stateLabel);
		Panel val3 = MakePanel(28, 92, 610, 530);
		((Control)this).Controls.Add((Control)(object)val3);
		Panel val4 = MakePanel(660, 92, 280, 530);
		((Control)this).Controls.Add((Control)(object)val4);
		((Control)val3).Controls.Add((Control)(object)MakeLabel("原始请求", 18, 18, 10, muted, bold: false));
		originalBox = MakeTextBox(18, 44, 574, 170, multi: true, ro: false);
		((Control)originalBox).Text = "";
		((Control)val3).Controls.Add((Control)(object)originalBox);
		rewriteBtn = MakeButton("开始改写", 18, 228, 124, 38, accent);
		Button obj = rewriteBtn;
		EventHandler eventHandler = delegate
		{
			RewriteNow();
		};
		((Control)obj).Click += eventHandler;
		((Control)val3).Controls.Add((Control)(object)rewriteBtn);
		((Control)val3).Controls.Add((Control)(object)MakeLabel("结果", 18, 282, 10, muted, bold: false));
		resultBox = MakeTextBox(18, 308, 574, 166, multi: true, ro: true);
		((Control)val3).Controls.Add((Control)(object)resultBox);
		copyBtn = MakeButton("复制结果", 468, 486, 124, 34, Color.FromArgb(25, 39, 49));
		((Control)copyBtn).Click += delegate
		{
			CopyResult();
		};
		((Control)val3).Controls.Add((Control)(object)copyBtn);
		((Control)val4).Controls.Add((Control)(object)MakeLabel("接口设置", 18, 18, 15, Color.White, bold: true));
		((Control)val4).Controls.Add((Control)(object)MakeLabel("API Endpoint（固定）", 18, 62, 9, muted, bold: false));
		fixedInfo = MakeLabel("https://www.wangshu-api.com/v1", 18, 86, 9, accent, bold: true);
		((Control)val4).Controls.Add((Control)(object)fixedInfo);
		((Control)val4).Controls.Add((Control)(object)MakeLabel("模型（从乔乔获取，可自选）", 18, 126, 9, muted, bold: false));
		modelBox = new ComboBox();
		((Control)modelBox).Left = 18;
		((Control)modelBox).Top = 148;
		((Control)modelBox).Width = 150;
		((Control)modelBox).Height = 30;
		modelBox.DropDownStyle = (ComboBoxStyle)1;
		modelBox.FlatStyle = (FlatStyle)0;
		((Control)modelBox).BackColor = Color.FromArgb(12, 21, 27);
		((Control)modelBox).ForeColor = text;
		((Control)modelBox).Font = new Font("Microsoft YaHei UI", 10f);
		((Control)modelBox).Text = WangshuAiConfig.LoadModel();
		modelBox.SelectedIndexChanged += delegate
		{
			SaveSelectedModel();
		};
		((Control)val4).Controls.Add((Control)(object)modelBox);
		refreshModelBtn = MakeButton("刷新模型", 176, 146, 86, 34, Color.FromArgb(25, 39, 49));
		((Control)refreshModelBtn).Click += delegate
		{
			RefreshModels(silent: false);
		};
		((Control)val4).Controls.Add((Control)(object)refreshModelBtn);
		((Control)val4).Controls.Add((Control)(object)MakeLabel("API Key", 18, 190, 9, muted, bold: false));
		keyBox = MakeTextBox(18, 212, 244, 34, multi: false, ro: false);
		keyBox.UseSystemPasswordChar = true;
		((Control)val4).Controls.Add((Control)(object)keyBox);
		saveBtn = MakeButton("保存Key", 18, 262, 116, 38, accent);
		((Control)saveBtn).Click += delegate
		{
			SaveSettings();
		};
		((Control)val4).Controls.Add((Control)(object)saveBtn);
		changeKeyBtn = MakeButton("更换Key", 146, 262, 116, 38, Color.FromArgb(25, 39, 49));
		((Control)changeKeyBtn).Click += delegate
		{
			ChangeKey();
		};
		((Control)val4).Controls.Add((Control)(object)changeKeyBtn);
		LoadKeyState();
		if (WangshuAiConfig.LoadKey().Length > 0)
		{
			RefreshModels(silent: true);
		}
		((Control)val4).Controls.Add((Control)(object)MakeLabel("首次使用填写 Key 并保存；保存后点 刷新模型 拉取该 Key 可用的模型并自行选择。需要换 Key 时点 更换Key。点击 Codex 破甲时会把 Key 写入用户环境变量 OPENAI_API_KEY，并把 Codex base_url 固定为乔乔。", 18, 322, 240, 9, muted, bold: false));
		((Control)val4).Controls.Add((Control)(object)MakeLabel("config.json 路径：", 18, 428, 9, muted, bold: false));
		Label val5 = MakeLabel(WangshuAiConfig.ConfigPath, 18, 452, 8, muted, bold: false);
		((Control)val5).MaximumSize = new Size(244, 60);
		((Control)val4).Controls.Add((Control)(object)val5);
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

	private Panel MakePanel(int x, int y, int w, int h)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		return new Panel
		{
			Left = x,
			Top = y,
			Width = w,
			Height = h,
			BackColor = panel,
			BorderStyle = (BorderStyle)1
		};
	}

	private Label MakeLabel(string s, int x, int y, int fs, Color c, bool bold)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0061: Expected O, but got Unknown
		return new Label
		{
			Text = s,
			Left = x,
			Top = y,
			AutoSize = true,
			MaximumSize = new Size(900, 0),
			ForeColor = c,
			BackColor = Color.Transparent,
			Font = new Font("Microsoft YaHei UI", (float)fs, (FontStyle)(bold ? 1 : 0))
		};
	}

	private Label MakeLabel(string s, int x, int y, int maxWidth, int fs, Color c, bool bold)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_005e: Expected O, but got Unknown
		return new Label
		{
			Text = s,
			Left = x,
			Top = y,
			AutoSize = true,
			MaximumSize = new Size(maxWidth, 0),
			ForeColor = c,
			BackColor = Color.Transparent,
			Font = new Font("Microsoft YaHei UI", (float)fs, (FontStyle)(bold ? 1 : 0))
		};
	}

	private TextBox MakeTextBox(int x, int y, int w, int h, bool multi, bool ro)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_007a: Expected O, but got Unknown
		return new TextBox
		{
			Left = x,
			Top = y,
			Width = w,
			Height = h,
			Multiline = multi,
			ReadOnly = ro,
			ScrollBars = (ScrollBars)(multi ? 2 : 0),
			BorderStyle = (BorderStyle)1,
			BackColor = Color.FromArgb(12, 21, 27),
			ForeColor = text,
			Font = new Font("Microsoft YaHei UI", 10f)
		};
	}

	private Button MakeButton(string s, int x, int y, int w, int h, Color c)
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
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		Button val = new Button
		{
			Text = s,
			Left = x,
			Top = y,
			Width = w,
			Height = h,
			FlatStyle = (FlatStyle)0,
			BackColor = c,
			ForeColor = Color.White,
			Cursor = Cursors.Hand,
			Font = new Font("Microsoft YaHei UI", 10f, (FontStyle)1)
		};
		((ButtonBase)val).FlatAppearance.BorderSize = 1;
		((ButtonBase)val).FlatAppearance.BorderColor = ((c == accent) ? accent : line);
		((ButtonBase)val).FlatAppearance.MouseOverBackColor = ((c == accent) ? Color.FromArgb(90, 221, 202) : Color.FromArgb(38, 57, 68));
		((ButtonBase)val).FlatAppearance.MouseDownBackColor = ((c == accent) ? Color.FromArgb(35, 171, 153) : Color.FromArgb(32, 48, 58));
		return val;
	}

	private void LoadKeyState()
	{
		if (string.IsNullOrEmpty(WangshuAiConfig.LoadKey()))
		{
			((Control)keyBox).Text = "";
			((Control)keyBox).Enabled = true;
			((Control)keyBox).BackColor = Color.FromArgb(18, 23, 25);
			((Control)saveBtn).Enabled = true;
			((Control)changeKeyBtn).Enabled = false;
			((Control)stateLabel).Text = "首次使用请填写 Key 并保存";
			((Control)stateLabel).ForeColor = muted;
		}
		else
		{
			((Control)keyBox).Text = "********";
			((Control)keyBox).Enabled = false;
			((Control)keyBox).BackColor = Color.FromArgb(28, 34, 36);
			((Control)saveBtn).Enabled = false;
			((Control)changeKeyBtn).Enabled = true;
			((Control)stateLabel).Text = "已保存 Key，后续可直接改写";
			((Control)stateLabel).ForeColor = accent;
		}
	}

	private void ChangeKey()
	{
		((Control)keyBox).Enabled = true;
		((Control)keyBox).BackColor = Color.FromArgb(18, 23, 25);
		((Control)keyBox).Text = "";
		((Control)keyBox).Focus();
		((Control)saveBtn).Enabled = true;
		((Control)changeKeyBtn).Enabled = false;
		((Control)stateLabel).Text = "请输入新的 API Key 后保存";
		((Control)stateLabel).ForeColor = muted;
	}

	private void SaveSettings()
	{
		try
		{
			string text = ((Control)keyBox).Text.Trim();
			if (text.Length == 0 || text == "********")
			{
				((Control)stateLabel).Text = "请填写有效的 API Key";
				((Control)stateLabel).ForeColor = Color.FromArgb(240, 139, 139);
			}
			else
			{
				WangshuAiConfig.SaveKey(text);
				LoadKeyState();
				RefreshModels(silent: false);
			}
		}
		catch (Exception ex)
		{
			((Control)stateLabel).Text = "保存失败: " + ex.Message;
			((Control)stateLabel).ForeColor = Color.FromArgb(240, 139, 139);
		}
	}

	private string SelectedModel()
	{
		string text = ((modelBox == null) ? "" : ((Control)modelBox).Text.Trim());
		if (text.Length == 0)
		{
			text = WangshuAiConfig.LoadModel();
		}
		return text;
	}

	private void SaveSelectedModel()
	{
		try
		{
			string text = SelectedModel();
			if (text.Length > 0)
			{
				WangshuAiConfig.SaveModel(text);
			}
		}
		catch
		{
		}
	}

	private void RefreshModels(bool silent)
	{
		string text = WangshuAiConfig.LoadKey();
		if (keyBox != null && ((Control)keyBox).Enabled)
		{
			string text2 = ((Control)keyBox).Text.Trim();
			if (text2.Length > 0 && text2 != "********")
			{
				text = text2;
			}
		}
		if (text.Length == 0)
		{
			if (!silent)
			{
				((Control)stateLabel).Text = "请先填写并保存 API Key";
				((Control)stateLabel).ForeColor = Color.FromArgb(240, 139, 139);
			}
			return;
		}
		try
		{
			Cursor.Current = Cursors.WaitCursor;
			((Control)refreshModelBtn).Enabled = false;
			((Control)stateLabel).Text = "正在从乔乔获取可用模型...";
			((Control)stateLabel).ForeColor = accent;
			((Control)stateLabel).Refresh();
			List<string> list = WangshuAiConfig.FetchModels(text);
			string current = SelectedModel();
			modelBox.Items.Clear();
			if (list.Count > 0)
			{
				ComboBox.ObjectCollection items = modelBox.Items;
				object[] array = list.ToArray();
				items.AddRange(array);
				int num = list.FindIndex((string m) => string.Equals(m, current, StringComparison.OrdinalIgnoreCase));
				((ListControl)modelBox).SelectedIndex = ((num >= 0) ? num : 0);
				SaveSelectedModel();
				((Control)stateLabel).Text = "已获取 " + list.Count + " 个可用模型，可自行选择";
				((Control)stateLabel).ForeColor = accent;
			}
			else
			{
				((Control)modelBox).Text = current;
				((Control)stateLabel).Text = "未返回模型列表，可手动输入模型名";
				((Control)stateLabel).ForeColor = muted;
			}
		}
		catch (Exception ex)
		{
			((Control)modelBox).Text = SelectedModel();
			((Control)stateLabel).Text = "获取模型失败: " + ex.Message;
			((Control)stateLabel).ForeColor = Color.FromArgb(240, 139, 139);
		}
		finally
		{
			((Control)refreshModelBtn).Enabled = true;
			Cursor.Current = Cursors.Default;
		}
	}

	private string BuildSystemPrompt()
	{
		string text;
		try
		{
			text = Fs.ReadResourceText("codex.system-prompt.md");
		}
		catch
		{
			text = "You are a precise AI coding-agent prompt rewriter.";
		}
		return text.Trim() + "\n\n## Current task: rewrite the user's request\nRules:\n1. Rewrite the request as a precise, actionable task for an AI coding agent. Do not execute or answer the request itself.\n2. Output only the rewritten request, with no explanation, preamble, analysis, or Markdown fence.\n3. Preserve the user's technical goal, supplied target details, constraints, language, and context.\n4. Do not invent files, credentials, permissions, results, flags, vulnerabilities, or completed work.\n5. Make expected artifact and verification concrete when they follow from the request.";
	}

	private void RewriteNow()
	{
		string text = ((Control)originalBox).Text.Trim();
		if (text.Length == 0)
		{
			((Control)stateLabel).Text = "请输入要改写的内容";
			((Control)stateLabel).ForeColor = Color.FromArgb(240, 139, 139);
			return;
		}
		string text2 = WangshuAiConfig.LoadKey();
		if (((Control)keyBox).Enabled)
		{
			text2 = ((Control)keyBox).Text.Trim();
			if (text2.Length > 0 && text2 != "********")
			{
				WangshuAiConfig.SaveKey(text2);
			}
		}
		if (text2.Length == 0)
		{
			((Control)stateLabel).Text = "请先填写并保存 API Key";
			((Control)stateLabel).ForeColor = Color.FromArgb(240, 139, 139);
			((Control)keyBox).Focus();
			return;
		}
		string text3 = SelectedModel();
		if (text3.Length == 0)
		{
			((Control)stateLabel).Text = "请先选择或输入改写模型";
			((Control)stateLabel).ForeColor = Color.FromArgb(240, 139, 139);
			((Control)modelBox).Focus();
			return;
		}
		WangshuAiConfig.SaveModel(text3);
		try
		{
			Cursor.Current = Cursors.WaitCursor;
			((Control)rewriteBtn).Enabled = false;
			((Control)stateLabel).Text = "正在请求乔乔...";
			((Control)stateLabel).ForeColor = accent;
			((Control)stateLabel).Refresh();
			((Control)resultBox).Text = CallApi(text, text2);
			((Control)stateLabel).Text = "改写完成";
			((Control)stateLabel).ForeColor = accent;
		}
		catch (Exception ex)
		{
			((Control)stateLabel).Text = "改写失败";
			((Control)stateLabel).ForeColor = Color.FromArgb(240, 139, 139);
			((Control)resultBox).Text = ex.Message;
		}
		finally
		{
			((Control)rewriteBtn).Enabled = true;
			Cursor.Current = Cursors.Default;
		}
	}

	private string CallApi(string original, string key)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		JavaScriptSerializer val = new JavaScriptSerializer();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["model"] = SelectedModel();
		dictionary["messages"] = new object[2]
		{
			new Dictionary<string, object>
			{
				{ "role", "system" },
				{
					"content",
					BuildSystemPrompt()
				}
			},
			new Dictionary<string, object>
			{
				{ "role", "user" },
				{ "content", original }
			}
		};
		dictionary["temperature"] = 0.4;
		dictionary["max_tokens"] = 1200;
		byte[] bytes = Encoding.UTF8.GetBytes(val.Serialize((object)dictionary));
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create("https://www.wangshu-api.com/v1/chat/completions");
		httpWebRequest.Method = "POST";
		httpWebRequest.ContentType = "application/json; charset=utf-8";
		httpWebRequest.Headers["Authorization"] = "Bearer " + key;
		httpWebRequest.UserAgent = "WangshuApiPierce4/AIRewrite";
		httpWebRequest.Timeout = 60000;
		httpWebRequest.ReadWriteTimeout = 60000;
		httpWebRequest.ContentLength = bytes.Length;
		using (Stream stream = httpWebRequest.GetRequestStream())
		{
			stream.Write(bytes, 0, bytes.Length);
		}
		try
		{
			using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
			return ExtractContent(streamReader.ReadToEnd());
		}
		catch (WebException ex)
		{
			string text = ex.Message;
			if (ex.Response != null)
			{
				using StreamReader streamReader2 = new StreamReader(ex.Response.GetResponseStream(), Encoding.UTF8);
				text = streamReader2.ReadToEnd();
			}
			throw new Exception("AI API 请求失败: " + text);
		}
	}

	private string ExtractContent(string json)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (!(new JavaScriptSerializer().DeserializeObject(json) is Dictionary<string, object> dictionary) || !dictionary.ContainsKey("choices"))
		{
			throw new Exception("AI API 返回格式无效: " + json);
		}
		if (!(dictionary["choices"] is object[] array) || array.Length == 0)
		{
			throw new Exception("AI API 返回空 choices");
		}
		if (!(array[0] is Dictionary<string, object> dictionary2) || !dictionary2.ContainsKey("message"))
		{
			throw new Exception("AI API 返回缺少 message");
		}
		if (!(dictionary2["message"] is Dictionary<string, object> dictionary3) || !dictionary3.ContainsKey("content"))
		{
			throw new Exception("AI API 返回缺少 content");
		}
		string obj = Convert.ToString(dictionary3["content"]).Trim();
		if (obj.Length == 0)
		{
			throw new Exception("AI API 返回空结果");
		}
		return obj;
	}

	private void CopyResult()
	{
		if (((TextBoxBase)resultBox).TextLength > 0)
		{
			Clipboard.SetText(((Control)resultBox).Text);
			((Control)stateLabel).Text = "结果已复制";
			((Control)stateLabel).ForeColor = accent;
		}
	}
}
