namespace Game.PushNotification
{
	public class AndroidPushNotification : INotification
	{
		public override void CancelNotification(int requestCode)
		{
			EtceteraAndroid.cancelNotification(requestCode);
		}

		public override void CancelAllNotifications()
		{
			EtceteraAndroid.cancelAllNotifications();
		}

		public override void ScheduleNotificationAfter(long secondsFromNow, string title, string subTitle, string tickerText, string extraData, int requestCode)
		{
			EtceteraAndroid.scheduleNotification(secondsFromNow, title, subTitle, tickerText, extraData, requestCode);
		}
	}
}
