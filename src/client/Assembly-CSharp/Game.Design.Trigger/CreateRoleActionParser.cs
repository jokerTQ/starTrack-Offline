using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(CreateRoleActionParser))]
	public class CreateRoleActionParser : BaseTriggerInfoParser
	{
		public override void Parse(IDesignTriggerDataRow dataRow, IDesignTriggerRow rtRow)
		{
			if (!dataRow.RoleEnabled)
			{
				return;
			}
			for (int i = 0; i < dataRow.RoleID.Length; i++)
			{
				if (dataRow.RoleID[i] != 0)
				{
					CreateRoleAction createRoleAction = new CreateRoleAction();
					createRoleAction.ID = dataRow.RoleID[i];
					createRoleAction.Amount = dataRow.RoleAmount[i];
					createRoleAction.Type = dataRow.RoleType[i];
					rtRow.AddAction(createRoleAction);
				}
			}
		}
	}
}
