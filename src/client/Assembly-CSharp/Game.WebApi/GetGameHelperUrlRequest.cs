using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Newtonsoft.Json.Linq;

namespace Game.WebApi
{
	public class GetGameHelperUrlRequest : WebApiRequest
	{
		private const string _RESPONSE_KEY_GAMEHELPER_URL = "url";

		private string _gameHelperUrl = string.Empty;

		public string GameHelperUrl => _gameHelperUrl;

		public GetGameHelperUrlRequest(ulong id, float timeout)
			: base(id, timeout)
		{
		}

		protected override void OnExecute(params object[] args)
		{
			JObject data = new JObject();
			ConfigWebApis config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigWebApis>();
			string[] apiUri = config.GetApiUri(ConfigWebApis.WebModule.Game);
			string apiChecksumKey = config.GetApiChecksumKey(ConfigWebApis.WebModule.Game, ConfigWebApis.WebApiID.GameGetGameHelperUrl);
			Send(WebApiMethod.GET, apiUri, 107, apiChecksumKey, data);
		}

		protected override WebApiException OnApiOk(JObject data)
		{
			_gameHelperUrl = (string)data["url"];
			return null;
		}
	}
}
