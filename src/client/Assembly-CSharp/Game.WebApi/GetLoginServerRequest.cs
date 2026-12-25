using System.Collections.Generic;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Newtonsoft.Json.Linq;

namespace Game.WebApi
{
	public sealed class GetLoginServerRequest : WebApiRequest
	{
		private const string _REQUEST_JSONKEY_LOGINNAME = "loginName";

		private const string _REQUEST_JSONKEY_PATCHNAME = "patchName";

		private const string _RESPONSE_JSONKEY_LOGINSERVER = "loginServer";

		private const string _RESPONSE_JSONKEY_PATCHSERVER = "patchServer";

		private const string _RESPONSE_JSONKEY_ANDROID_GOOGLE_ADS_ID = "androidGoogleAdsId";

		private const string _RESPONSE_JSONKEY_IOS_GOOGLE_ADS_ID = "iosGoogleAdsId";

		private const string _RESPONSE_JSONKEY_ID = "id";

		private const string _RESPONSE_JSONKEY_GATES = "gates";

		public GameServer Server;

		public string MaintainUrl;

		public string AndroidGoogleAdsId;

		public string IosGoogleAdsId;

		public string PatchServer;

		public GetLoginServerRequest(ulong id, float timeout)
			: base(id, timeout)
		{
		}

		protected override void OnExecute(params object[] args)
		{
			string text = (string)args[0];
			string text2 = (string)args[1];
			JObject jObject = new JObject();
			jObject["loginName"] = text;
			jObject["patchName"] = text2;
			Server = new GameServer();
			Server.Name = text;
			ConfigWebApis config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigWebApis>();
			string[] apiUri = config.GetApiUri(ConfigWebApis.WebModule.Game);
			string apiChecksumKey = config.GetApiChecksumKey(ConfigWebApis.WebModule.Game, ConfigWebApis.WebApiID.GameGetLoginServer);
			Send(WebApiMethod.GET, apiUri, 102, apiChecksumKey, jObject);
		}

		protected override WebApiException OnApiOk(JObject data)
		{
			AndroidGoogleAdsId = (string)data["androidGoogleAdsId"];
			IosGoogleAdsId = (string)data["iosGoogleAdsId"];
			PatchServer = data["patchServer"].ToString();
			JObject jObject = (JObject)data["loginServer"];
			Server.Id = (int)jObject["id"];
			JArray jArray = (JArray)jObject["gates"];
			List<ServerAddress> list = new List<ServerAddress>();
			for (int i = 0; i < jArray.Count; i++)
			{
				ServerAddress serverAddress = new ServerAddress();
				serverAddress.Host = (string)jArray[i][0];
				serverAddress.Port = (int)jArray[i][1];
				list.Add(serverAddress);
			}
			Server.Addresses = list.ToArray();
			return null;
		}

		protected override WebApiException OnApiError(int errno, JArray data)
		{
			MaintainUrl = (string)data[1];
			return null;
		}
	}
}
