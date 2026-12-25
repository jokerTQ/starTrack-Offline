using Defines;
using Game.Common;
using Game.Conf;
using Game.Design;
using Game.Player.Currency;
using Game.WebApi;
using Newtonsoft.Json.Linq;
using TitanUtil;

namespace Game.Player.Acc
{
	public sealed class AskMarsOrderListRequest : FrontendWebRequest
	{
		private const string _REQUEST_JSONKEY_ACC = "acc";

		private const string _REQUEST_JSONKEY_SDK_TYPE = "sdk_type";

		private const string _REQUEST_JSONKEY_AMOUNT = "amount";

		private const string _RESPONSE_JSONKEY_ORDER_COUNT = "order_count";

		private const string _RESPONSE_JSONKEY_FAILED_ORDER_COUNT = "failed_count";

		private const string _RESPONSE_JSONKEY_PLATFORM_ORDER = "platform_order";

		private const string _RESPONSE_JSONKEY_OFFICIAL_ORDER = "official_order";

		public int OrderCount { get; private set; }

		public AskMarsOrderListRequest(ulong id, float timeout)
			: base(id, timeout)
		{
			OrderCount = 0;
		}

		protected override void OnExecute(params object[] args)
		{
			ConfigWebApis.WebApiID apiID = (ConfigWebApis.WebApiID)(int)args[0];
			JObject jObject = new JObject();
			jObject["sdk_type"] = (int)args[1];
			jObject["acc"] = (string)args[2];
			Send(apiID, ConfigWebApis.WebModule.Billing, jObject);
		}

		protected override WebApiException OnApiOk(JObject data)
		{
			JArray jArray = (JArray)data["platform_order"];
			JArray jArray2 = (JArray)data["official_order"];
			if (data.Property("order_count") == null)
			{
				return new AccException(19);
			}
			int result = 0;
			if (int.TryParse(data["order_count"].ToString(), out result))
			{
				OrderCount = result;
			}
			int result2 = 0;
			if (data.Property("failed_count") != null)
			{
				int.TryParse(data["failed_count"].ToString(), out result2);
			}
			if (jArray != null)
			{
				for (int i = 0; i < jArray.Count; i++)
				{
					int iRowId = (int)jArray[i];
					R_DesignMallFormRow row = RTDesignUtil.MallForm.GetRow(iRowId);
					int costMoney = row.Price / 100;
					if (BR.Edition == E_Edition.ZHTW)
					{
						if (row.Tab == 0)
						{
							GoogleAdsLogEvent.instance.InAppPurchase(row.Id, CurrencyUtil.GetCurrencyName(CurrencyType.Cash), 1, costMoney);
						}
						else
						{
							GoogleAdsLogEvent.instance.InAppPurchase(row.Id, row.Name, 1, costMoney);
						}
					}
					else if (BR.Edition == E_Edition.JAPAN)
					{
						AppsFlyerLogEvent.InAppPurchase(costMoney);
					}
				}
			}
			if (jArray2 != null)
			{
				for (int j = 0; j < jArray2.Count; j++)
				{
					int num = (int)jArray2[j][0];
					int costMoney2 = (int)jArray2[j][2];
					string text = null;
					if (num != 2)
					{
						text = ((num != 1) ? "VIP卡" : CurrencyUtil.GetCurrencyName(CurrencyType.Cash));
						if (BR.Edition == E_Edition.ZHTW)
						{
							GoogleAdsLogEvent.instance.InAppPurchase(num, text, 1, costMoney2);
						}
						else if (BR.Edition == E_Edition.JAPAN)
						{
							AppsFlyerLogEvent.InAppPurchase(costMoney2);
						}
					}
				}
			}
			Log.Info("收到web server pay order count:{0}, failed count:{1}", OrderCount, result2);
			return null;
		}

		protected override WebApiException OnApiError(int errno, JObject data)
		{
			return new AccException(16, errno);
		}
	}
}
