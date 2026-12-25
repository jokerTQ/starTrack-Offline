using Game.Conf;
using Game.Core.Common;
using Game.Core.Conf;
using Game.WebApi;
using Newtonsoft.Json.Linq;

namespace Game.Player.Acc
{
	public abstract class FrontendWebRequest : WebApiRequest
	{
		public FrontendWebRequest(ulong id, float timeout)
			: base(id, timeout)
		{
		}

		protected void Send(ConfigWebApis.WebApiID apiID, ConfigWebApis.WebModule webMod, JObject data)
		{
			ConfigWebApis config = SingletonBase<ConfigManager>.Instance.GetConfig<ConfigWebApis>();
			Send(WebApiMethod.GET, config.GetApiUri(webMod), (int)apiID, config.GetApiChecksumKey(webMod, apiID), data);
		}
	}
}
