using Game.Common;
using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Game.WebApi
{
	public sealed class GetWebServerUrlRequest : WebApiRequest
	{
		private const string c_request_key_version = "version";

		private const string c_request_key_set_id = "set_id";

		private const string c_response_key_weburl = "weburl";

		private const string c_response_key_ver_chk = "version_check";

		private const string c_response_key_version = "version";

		private const string c_response_key_set_id = "set_id";

		private const string c_response_key_compatibility = "compatibility";

		private const string c_response_key_allow_acc = "allow_acc";

		private const string c_response_key_web_Status = "web_status";

		public string MaintainUrl;

		public string[] WebServerUrl;

		public bool VersionCheckEnable;

		public string ServerVersion = string.Empty;

		public int SetID = -1;

		public string Compatibility = string.Empty;

		public GetWebServerUrlRequest(ulong id, float timeout)
			: base(id, timeout)
		{
		}

		protected override void OnExecute(params object[] args)
		{
			string text = (string)args[0];
			int num = (int)args[1];
			JObject jObject = new JObject();
			jObject["version"] = text;
			jObject["set_id"] = num;
			ConfigWebApis config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigWebApis>();
			string[] apiUri = config.GetApiUri(ConfigWebApis.WebModule.Game);
			string apiChecksumKey = config.GetApiChecksumKey(ConfigWebApis.WebModule.Game, ConfigWebApis.WebApiID.GetWebServerUrl);
			Send(WebApiMethod.GET, apiUri, 103, apiChecksumKey, jObject);
		}

		protected override WebApiException OnApiOk(JObject data)
		{
			WebServerUrl = data["weburl"].ToObject<string[]>();
			VersionCheckEnable = data["version_check"].ToObject<bool>();
			ServerVersion = data["version"].ToString();
			Compatibility = data["compatibility"].ToString();
			JToken jToken = data["set_id"];
			if (jToken != null)
			{
				SetID = data["set_id"].ToObject<int>();
			}
			else
			{
				SetID = -1;
			}
			LoginUtil.InitMaintain();
			bool flag = false;
			if (data["web_status"] != null)
			{
				LoginUtil.maintainStatue = (MaintainStatue)data["web_status"].ToObject<int>();
				if (LoginUtil.maintainStatue == MaintainStatue.checkIpAcc)
				{
					flag = true;
				}
				if (LoginUtil.maintainStatue == MaintainStatue.checkAcc)
				{
					flag = true;
				}
			}
			if (data["web_status"] != null && flag && data["allow_acc"] != null)
			{
				string value = data["allow_acc"].ToString();
				JArray maintainAllowAcc = JsonConvert.DeserializeObject<JArray>(value);
				LoginUtil.SetMaintainAllowAcc(maintainAllowAcc);
			}
			return null;
		}

		protected override WebApiException OnApiError(int errno, JArray data)
		{
			LoginUtil.maintainStatue = MaintainStatue.checkIp;
			MaintainUrl = (string)data[1];
			return null;
		}
	}
}
