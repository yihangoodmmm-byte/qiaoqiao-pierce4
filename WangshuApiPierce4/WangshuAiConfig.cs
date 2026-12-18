using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace WangshuApiPierce4;

internal static class WangshuAiConfig
{
	public const string FixedEndpoint = "https://www.wangshu-api.com/v1";

	public const string FixedChatCompletions = "https://www.wangshu-api.com/v1/chat/completions";

	public const string ModelName = "gpt-5.5";

	public const string RewriteModel = "6.1sol";

	public const string SiteHost = "wangshu-api.com";

	public static string ConfigPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

	public static string ModelsUrl => JoinEndpoint("models");

	public static bool IsWangshuHost(string host)
	{
		if (string.IsNullOrEmpty(host))
		{
			return false;
		}
		string text = host.Trim().TrimEnd(new char[1] { '.' }).ToLowerInvariant();
		if (!(text == "wangshu-api.com"))
		{
			return text.EndsWith(".wangshu-api.com", StringComparison.Ordinal);
		}
		return true;
	}

	public static bool IsWangshuUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return false;
		}
		if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out Uri result))
		{
			return false;
		}
		if (result.Scheme != Uri.UriSchemeHttp && result.Scheme != Uri.UriSchemeHttps)
		{
			return false;
		}
		return IsWangshuHost(result.Host);
	}

	public static string JoinEndpoint(string path)
	{
		string text = "https://www.wangshu-api.com/v1".TrimEnd(new char[1] { '/' });
		string text2 = (string.IsNullOrEmpty(path) ? "" : path.TrimStart(new char[1] { '/' }));
		if (text2.StartsWith("v1/", StringComparison.OrdinalIgnoreCase))
		{
			text2 = text2.Substring(3);
		}
		else if (text2.Equals("v1", StringComparison.OrdinalIgnoreCase))
		{
			text2 = "";
		}
		if (text.EndsWith("/v1", StringComparison.OrdinalIgnoreCase) && text2.StartsWith("v1/", StringComparison.OrdinalIgnoreCase))
		{
			text2 = text2.Substring(3);
		}
		if (text2.Length != 0)
		{
			return text + "/" + text2;
		}
		return text;
	}

	private static Dictionary<string, object> ReadConfig()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (!File.Exists(ConfigPath))
			{
				return null;
			}
			return new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(ConfigPath, Encoding.UTF8));
		}
		catch
		{
			return null;
		}
	}

	private static void WriteConfig(Dictionary<string, object> dictionary)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		string min = new JavaScriptSerializer().Serialize((object)dictionary);
		Fs.WriteText(ConfigPath, PrettyJson(min));
	}

	public static string LoadKey()
	{
		Dictionary<string, object> dictionary = ReadConfig();
		if (dictionary != null && dictionary.TryGetValue("ai_key", out var value) && value != null)
		{
			return Convert.ToString(value);
		}
		return "";
	}

	public static string LoadModel()
	{
		Dictionary<string, object> dictionary = ReadConfig();
		if (dictionary != null && dictionary.TryGetValue("ai_model", out var value) && value != null)
		{
			string text = Convert.ToString(value).Trim();
			if (text.Length > 0)
			{
				return text;
			}
		}
		return "6.1sol";
	}

	public static void SaveModel(string model)
	{
		if (!string.IsNullOrEmpty(model) && model.Trim().Length != 0)
		{
			Dictionary<string, object> dictionary = ReadConfig() ?? new Dictionary<string, object>();
			dictionary["ai_enabled"] = true;
			dictionary["ai_endpoint"] = "https://www.wangshu-api.com/v1";
			dictionary["ai_model"] = model.Trim();
			if (!dictionary.ContainsKey("ai_key"))
			{
				dictionary["ai_key"] = LoadKey();
			}
			WriteConfig(dictionary);
		}
	}

	public static void SaveKey(string key)
	{
		Dictionary<string, object> obj = ReadConfig() ?? new Dictionary<string, object>();
		obj["ai_enabled"] = true;
		obj["ai_endpoint"] = "https://www.wangshu-api.com/v1";
		obj["ai_model"] = LoadModel();
		obj["ai_key"] = ((key == null) ? "" : key.Trim());
		WriteConfig(obj);
	}

	public static List<string> FetchModels(string key)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(key))
		{
			throw new Exception("请先填写 API Key");
		}
		ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
		string[] obj = new string[2] { ModelsUrl, "https://www.wangshu-api.com/models" };
		Exception ex = null;
		string[] array = obj;
		foreach (string text in array)
		{
			if (!IsWangshuUrl(text))
			{
				continue;
			}
			try
			{
				HttpWebRequest obj2 = (HttpWebRequest)WebRequest.Create(text);
				obj2.Method = "GET";
				obj2.Timeout = 30000;
				obj2.ReadWriteTimeout = 30000;
				obj2.UserAgent = "WangshuApiPierce4/ModelList";
				obj2.Headers["Authorization"] = "Bearer " + key.Trim();
				using HttpWebResponse httpWebResponse = (HttpWebResponse)obj2.GetResponse();
				using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.UTF8);
				ParseModels(streamReader.ReadToEnd(), list);
				if (list.Count > 0)
				{
					return list;
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
		}
		if (ex != null)
		{
			throw new Exception("获取模型列表失败：" + ex.Message);
		}
		return list;
	}

	private static void ParseModels(string json, List<string> models)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		object obj;
		try
		{
			obj = new JavaScriptSerializer().DeserializeObject(json);
		}
		catch
		{
			return;
		}
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		object obj3 = obj;
		if (dictionary != null)
		{
			if (dictionary.ContainsKey("data"))
			{
				obj3 = dictionary["data"];
			}
			else if (dictionary.ContainsKey("models"))
			{
				obj3 = dictionary["models"];
			}
		}
		if (!(obj3 is IEnumerable enumerable) || obj3 is string)
		{
			return;
		}
		foreach (object item in enumerable)
		{
			string text = null;
			if (item is Dictionary<string, object> dictionary2)
			{
				if (dictionary2.ContainsKey("id"))
				{
					text = Convert.ToString(dictionary2["id"]);
				}
				else if (dictionary2.ContainsKey("name"))
				{
					text = Convert.ToString(dictionary2["name"]);
				}
			}
			else if (item is string)
			{
				text = (string)item;
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim();
				if (text.Length > 0 && !models.Contains(text))
				{
					models.Add(text);
				}
			}
		}
	}

	private static string PrettyJson(string min)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		bool flag = false;
		for (int i = 0; i < min.Length; i++)
		{
			char c = min[i];
			if (c == '"' && (i == 0 || min[i - 1] != '\\'))
			{
				flag = !flag;
			}
			if (!flag && (c == '{' || c == '['))
			{
				stringBuilder.Append(c);
				stringBuilder.AppendLine();
				num++;
				stringBuilder.Append(new string(' ', num * 2));
			}
			else if (!flag && (c == '}' || c == ']'))
			{
				stringBuilder.AppendLine();
				num--;
				stringBuilder.Append(new string(' ', num * 2));
				stringBuilder.Append(c);
			}
			else if (!flag && c == ',')
			{
				stringBuilder.Append(c);
				stringBuilder.AppendLine();
			}
			else if (!flag && c == ':')
			{
				stringBuilder.Append(": ");
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		return stringBuilder.ToString();
	}
}
