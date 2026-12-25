using Game.Core.Common;
using Game.Design;

namespace Game.PushNotification
{
	public class PushNotificationManager : SingletonBase<PushNotificationManager>
	{
		private const string PUSH_NOTI_NAME = "ClientNotification";

		private bool _clearAllFlag = true;

		private INotification _iNotification;

		private void Awake()
		{
			_iNotification = base.gameObject.AddComponent<AndroidPushNotification>();
		}

		public void NotifyAfter(long secondsFromNow, string title, string subTitle, string tickerText, string extraData, int requestCode)
		{
			if (RTDesignUtil.SystemSwitcherForm.LookUp.ContainsKey("ClientNotification"))
			{
				if (_clearAllFlag)
				{
					_clearAllFlag = false;
					_iNotification.CancelAllNotifications();
				}
				if (secondsFromNow > 0)
				{
					_iNotification.CancelNotification(requestCode);
					_iNotification.ScheduleNotificationAfter(secondsFromNow, title, subTitle, tickerText, extraData, requestCode);
				}
			}
		}
	}
}
