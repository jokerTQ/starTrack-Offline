using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.Player.Acc;
using Newtonsoft.Json.Linq;

namespace Game.WebApi
{
	public sealed class GetVersionRequest : WebApiRequest
	{
		private const string _REQUEST_JSONKEY_RELOGIN = "relogin";

		private const string _RESPONSE_JSONKEY_VERSIONCHECK = "versionCheck";

		private const string _RESPONSE_JSONKEY_VERSION = "version";

		private const string _RESPONSE_JSONKEY_COMPATIBILITY = "compatibility";

		public string MaintainUrl;

		public string Version;

		public string Compatibility;

		public bool VersionCheck;

		public GetVersionRequest(ulong id, float timeout)
			: base(id, timeout)
		{
		}

		protected override void OnExecute(params object[] args)
		{
			JObject jObject = new JObject();
			ConfigWebApis config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigWebApis>();
			string[] apiUri = config.GetApiUri(ConfigWebApis.WebModule.Game);
			string apiChecksumKey = config.GetApiChecksumKey(ConfigWebApis.WebModule.Game, ConfigWebApis.WebApiID.GameGetVersionReq);
			jObject["relogin"] = (SingletonBase<PlayerAcc>.FInstanced.Relogin ? 1 : 0);
			Send(WebApiMethod.GET, apiUri, 101, apiChecksumKey, jObject);
		}

		protected override WebApiException OnApiOk(JObject data)
		{
			VersionCheck = (bool)data["versionCheck"];
			Version = (string)data["version"];
			Compatibility = (string)data["compatibility"];
			return null;
		}

		protected override WebApiException OnApiError(int errno, JArray data)
		{
			MaintainUrl = (string)data[1];
			if (errno == 21)
			{
				return new WebApiException(errno);
			}
			return null;
		}
	}
}
