using Game.Player.Level;
using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(ModifyLevelActionParser))]
	public class ModifyLevelActionParser : BaseTriggerInfoParser
	{
		public override void Parse(IDesignTriggerDataRow dataRow, IDesignTriggerRow rtRow)
		{
			if (dataRow.ALevelLvEnabled)
			{
				ModifyLevelLvAction modifyLevelLvAction = new ModifyLevelLvAction();
				CheckEnum(typeof(LevelType), dataRow.ALevelLvType);
				modifyLevelLvAction.Type = (LevelType)dataRow.ALevelLvType;
				modifyLevelLvAction.Val = dataRow.ALevelLvVal;
				rtRow.AddAction(modifyLevelLvAction);
			}
			if (!dataRow.ALevelXpEnabled)
			{
				return;
			}
			for (int i = 0; i < 3; i++)
			{
				if (dataRow.ALevelXpTypes[i] > 0)
				{
					ModifyLevelXpAction modifyLevelXpAction = new ModifyLevelXpAction();
					CheckEnum(typeof(LevelType), dataRow.ALevelXpTypes[i]);
					modifyLevelXpAction.Type = (LevelType)dataRow.ALevelXpTypes[i];
					modifyLevelXpAction.Val = dataRow.ALevelXpVals[i];
					rtRow.AddAction(modifyLevelXpAction);
				}
			}
		}
	}
}
