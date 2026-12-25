using Game.Conf;
using Game.WebApi;
using Newtonsoft.Json.Linq;
using TitanUtil;

namespace Game.Player.Acc
{
	public sealed class GenerateOrderInfoRequest : FrontendWebRequest
	{
		private const string _REQUEST_JSONKEY_ACC = "acc";

		private const string _REQUEST_JSONKEY_ORDER_SIGN_ORIGINAL = "order_sign_original";

		private const string _REQUEST_JSONKEY_SDK_TYPE = "sdk_type";

		private const string _REQUEST_JSONKEY_SDK_VERSION = "sdk_version";

		private const string _RESPONSE_JSONKEY_ORDER_SIGN = "order_sign";

		private const string _RESPONSE_JSONKEY_TRADE_NO = "trade_no";

		private const string _RESPONSE_JSONKEY_NOTIFY_URL = "notify_url";

		private const string _RESPONSE_JSONKEY_TOTAL_FEE = "total_fee";

		public string OrderSign { get; set; }

		public string TradeNo { get; set; }

		public string NotifyUrl { get; set; }

		public int TotalFee { get; set; }

		public GenerateOrderInfoRequest(ulong id, float timeout)
			: base(id, timeout)
		{
			OrderSign = string.Empty;
			TradeNo = string.Empty;
			NotifyUrl = string.Empty;
			TotalFee = 0;
		}

		protected override void OnExecute(params object[] args)
		{
			JObject jObject = new JObject();
			jObject["order_sign_original"] = (string)args[0] + '_' + (string)args[1];
			jObject["sdk_type"] = (int)args[2];
			jObject["acc"] = (string)args[3];
			jObject["sdk_version"] = (string)args[4];
			Send(ConfigWebApis.WebApiID.BillingGetOrderInfo, ConfigWebApis.WebModule.Billing, jObject);
		}

		protected override WebApiException OnApiOk(JObject data)
		{
			if (data.Property("order_sign") == null || data.Property("trade_no") == null || data.Property("notify_url") == null || data.Property("total_fee") == null)
			{
				return new AccException(19);
			}
			OrderSign = data["order_sign"].ToString();
			TradeNo = data["trade_no"].ToString();
			NotifyUrl = data["notify_url"].ToString();
			TotalFee = int.Parse(data["total_fee"].ToString());
			Log.Info("收到web server pay order sign:{0}, no:{1}, url:{2} fee:{3}", OrderSign, TradeNo, NotifyUrl, TotalFee);
			return null;
		}

		protected override WebApiException OnApiError(int errno, JObject data)
		{
			return new AccException(16, errno);
		}
	}
}
