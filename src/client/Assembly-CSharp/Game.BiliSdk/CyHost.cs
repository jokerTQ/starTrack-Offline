using System;
using System.Collections.Generic;
using Game.Common;
using Game.Conf;
using Newtonsoft.Json;
using TitanUtil;

namespace Game.BiliSdk
{
	[Serializable]
	public class CyHost
	{
		[JsonProperty("host")]
		public string host = string.Empty;

		[JsonProperty("port")]
		public string port = string.Empty;

		[JsonProperty("status")]
		public int status;

		[JsonProperty("desp")]
		public string desp = string.Empty;

		[JsonProperty("resource_url")]
		public string resourceUrl = string.Empty;

		[JsonProperty("serverlist_url")]
		public string serverlistUrl = string.Empty;

		public ServerAddress ServerAddress;

		public string WebServerUrl = string.Empty;

		public string[] ResourceUrls;

		public string[] PatchUrlUrl;

		public string[] FirstPatchUrl;

		public bool Maintain;

		public void SetServerAddress()
		{
			if (string.IsNullOrEmpty(host))
			{
				Log.Error("set host is error, status:{0}", status);
				return;
			}
			if (ServerAddress == null)
			{
				ServerAddress = new ServerAddress();
			}
			string[] array = host.Split(new string[1] { ";" }, StringSplitOptions.None);
			ServerAddress.Host = array[0];
			ServerAddress.Port = Convert.ToInt32(port);
			WebServerUrl = array[1];
		}

		public void SetResourceUrl()
		{
			if (string.IsNullOrEmpty(resourceUrl))
			{
				Log.Error("set resourceUrl is error, status:{0}", status);
				return;
			}
			ResourceUrls = resourceUrl.Split(new string[1] { ";" }, StringSplitOptions.None);
			string platformText = CommonUtil.GetPlatformText();
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			for (int i = 0; i < ResourceUrls.Length; i++)
			{
				list.Add($"{ResourceUrls[i]}Pack/{platformText}/");
				list2.Add($"{ResourceUrls[i]}AssetBundles/{platformText}/");
			}
			FirstPatchUrl = list.ToArray();
			PatchUrlUrl = list2.ToArray();
		}
	}
}
