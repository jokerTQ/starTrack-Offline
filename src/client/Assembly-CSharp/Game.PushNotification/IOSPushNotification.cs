namespace Game.PushNotification
{
	public class IOSPushNotification : INotification
	{
		public override void CancelNotification(int requestCode)
		{
		}

		public override void CancelAllNotifications()
		{
		}

		public override void ScheduleNotificationAfter(long secondsFromNow, string title, string subTitle, string tickerText, string extraData, int requestCode)
		{
		}
	}
}
