using System.Collections.Generic;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Newtonsoft.Json.Linq;

namespace Game.WebApi
{
	public sealed class GetAllLoginServersRequest : WebApiRequest
	{
		private const string _REQUEST_JSONKEY_PATCHNAME = "patchName";

		private const string _RESPONSE_JSONKEY_LOGINSERVERS = "loginServers";

		private const string _RESPONSE_JSONKEY_PATCHSERVER = "patchServer";

		private const string _RESPONSE_JSONKEY_NAME = "name";

		private const string _RESPONSE_JSONKEY_ID = "id";

		private const string _RESPONSE_JSONKEY_GATES = "gates";

		private const string _RESPONSE_JSONKEY_ANDROID_GOOGLE_ADS_ID = "androidGoogleAdsId";

		private const string _RESPONSE_JSONKEY_IOS_GOOGLE_ADS_ID = "iosGoogleAdsId";

		private const string _RESPONSE_JSONKEY_IOS_SANDBOX_KEY = "iosSandBoxKey";

		public GameServer[] Servers;

		public string MaintainUrl;

		public string AndroidGoogleAdsId;

		public string IosGoogleAdsId;

		public string IosSandBoxKey;

		public string PatchServer;

		public GetAllLoginServersRequest(ulong id, float timeout)
			: base(id, timeout)
		{
		}

		protected override void OnExecute(params object[] args)
		{
			string text = (string)args[0];
			JObject jObject = new JObject();
			jObject["patchName"] = text;
			ConfigWebApis config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigWebApis>();
			string[] apiUri = config.GetApiUri(ConfigWebApis.WebModule.Game);
			string apiChecksumKey = config.GetApiChecksumKey(ConfigWebApis.WebModule.Game, ConfigWebApis.WebApiID.GameGetAllLoginServers);
			Send(WebApiMethod.GET, apiUri, 105, apiChecksumKey, jObject);
		}

		protected override WebApiException OnApiOk(JObject data)
		{
			PatchServer = data["patchServer"].ToString();
			AndroidGoogleAdsId = (string)data["androidGoogleAdsId"];
			IosGoogleAdsId = (string)data["iosGoogleAdsId"];
			IosSandBoxKey = (string)data["iosSandBoxKey"];
			JObject jObject = (JObject)data["loginServers"];
			Servers = new GameServer[jObject.Count];
			int num = 0;
			foreach (JProperty item in jObject.Properties())
			{
				JObject jObject2 = (JObject)item.Value;
				GameServer gameServer = new GameServer();
				gameServer.Name = item.Name;
				gameServer.Id = (int)jObject2["id"];
				JArray jArray = (JArray)jObject2["gates"];
				List<ServerAddress> list = new List<ServerAddress>();
				for (int i = 0; i < jArray.Count; i++)
				{
					ServerAddress serverAddress = new ServerAddress();
					serverAddress.Host = (string)jArray[i][0];
					serverAddress.Port = (int)jArray[i][1];
					list.Add(serverAddress);
				}
				gameServer.Addresses = list.ToArray();
				Servers[num] = gameServer;
				num++;
			}
			return null;
		}

		protected override WebApiException OnApiError(int errno, JArray data)
		{
			MaintainUrl = (string)data[1];
			return null;
		}
	}
}
