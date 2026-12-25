using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Newtonsoft.Json.Linq;

namespace Game.WebApi
{
	public sealed class GetNewApkUrlRequest : WebApiRequest
	{
		private const string biliUo_chanel = "BILIUO_CHANEL_ID";

		private int _channelId;

		public string dataStr;

		public GetNewApkUrlRequest(ulong id, float timeout)
			: base(id, timeout)
		{
		}

		protected override void OnInit(params object[] args)
		{
			_channelId = (int)args[0];
		}

		protected override void OnExecute(params object[] args)
		{
			JObject jObject = new JObject();
			jObject["BILIUO_CHANEL_ID"] = _channelId.ToString();
			ConfigWebApis config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigWebApis>();
			string[] apiUri = config.GetApiUri(ConfigWebApis.WebModule.Game);
			string apiChecksumKey = config.GetApiChecksumKey(ConfigWebApis.WebModule.Game, ConfigWebApis.WebApiID.GameGetNewApkUrl);
			Send(WebApiMethod.GET, apiUri, 104, apiChecksumKey, jObject);
		}

		protected override WebApiException OnApiOk(JObject data)
		{
			dataStr = data[_channelId.ToString()].ToString();
			return null;
		}
	}
}
