using UnityEngine;

namespace Game.PushNotification
{
	public abstract class INotification : MonoBehaviour
	{
		public abstract void CancelNotification(int requestCode);

		public abstract void CancelAllNotifications();

		public abstract void ScheduleNotificationAfter(long secondsFromNow, string title, string subTitle, string tickerText, string extraData, int requestCode);
	}
}
