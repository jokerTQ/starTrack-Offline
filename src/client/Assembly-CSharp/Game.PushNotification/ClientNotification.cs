#define LOG_DEBUG
using Game.Common;
using Game.Core.Common;
using TitanUtil;

namespace Game.PushNotification
{
	public class ClientNotification : SingletonBase<ClientNotification>
	{
		public const int NOTI_DAY_THREE = 3;

		public const int NOTI_DAY_SEVEN = 7;

		public const int NOTI_DAY_FOURTEEN = 14;

		public const int NOTI_AIR_PRODUCE_ID_BEGIN = 1000000;

		public const int NOTI_AIR_PRODUCE_INDEX_BEGIN = 10000;

		public void SendLoginRemind()
		{
			SendLoginRemind(3);
			SendLoginRemind(7);
			SendLoginRemind(14);
		}

		private void SendLoginRemind(int day)
		{
			int num = day * 24 * 60 * 60;
			string subTitle = string.Format(CommonUtil.GetText(6304), day);
			int requestCode = 63040 + day;
			SimpleNotifyAfter(num, CommonUtil.GetText(6300), subTitle, requestCode);
		}

		public void SendEnergyFillUp(int waitTime)
		{
			SimpleNotifyAfter(waitTime, CommonUtil.GetText(6300), CommonUtil.GetText(6301), 6301);
		}

		public void SendMarketRefresh(uint waitTime)
		{
			SimpleNotifyAfter(waitTime, CommonUtil.GetText(6300), CommonUtil.GetText(6305), 6305);
		}

		public void SendProduceFinish(int productIndex, int recipeRowID, int leftTimeSec)
		{
			int requestCode = recipeRowID + productIndex * 10000 + 1000000;
			SimpleNotifyAfter(leftTimeSec, CommonUtil.GetText(6300), CommonUtil.GetText(6302), requestCode);
		}

		public void GMTestNoti(int sec)
		{
			Log.Debug("測試推播 {0} 秒後發送!!", sec);
			SimpleNotifyAfter(sec, "GM_title", "GM_subtitle", -1);
		}

		private void SimpleNotifyAfter(long secondsFromNow, string title, string subTitle, int requestCode)
		{
			SingletonBase<PushNotificationManager>.Instance.NotifyAfter(secondsFromNow, title, subTitle, string.Empty, string.Empty, requestCode);
		}
	}
}
