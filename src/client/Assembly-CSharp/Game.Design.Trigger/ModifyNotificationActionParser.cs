using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(ModifyNotificationActionParser))]
	public class ModifyNotificationActionParser : BaseTriggerActionParser<ModifyNotificationAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.NotificationEnabled;
		}

		protected override void OnParse(ModifyNotificationAction action, IDesignTriggerDataRow row)
		{
			string[] array = row.NotificationID.Split(',');
			action.Notifications = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (!string.IsNullOrEmpty(array[i]))
				{
					action.Notifications[i] = int.Parse(array[i].Trim());
				}
			}
		}
	}
}
