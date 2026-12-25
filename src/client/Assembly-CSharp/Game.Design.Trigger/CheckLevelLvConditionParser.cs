using Game.Player.Level;
using Game.Player.Trigger.Condition;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(CheckLevelLvConditionParser))]
	public class CheckLevelLvConditionParser : BaseTriggerInfoParser
	{
		public override void Parse(IDesignTriggerDataRow dataRow, IDesignTriggerRow rtRow)
		{
			if (dataRow.CLevelLvEnabled)
			{
				AddLevelLvCondition(rtRow, dataRow.CLevelLv1Type, dataRow.CLevelLv1Cmp, dataRow.CLevelLv1Val);
				AddLevelLvCondition(rtRow, dataRow.CLevelLv2Type, dataRow.CLevelLv2Cmp, dataRow.CLevelLv2Val);
			}
			if (dataRow.CLevelXpEnabled)
			{
				CheckLevelXpCondition checkLevelXpCondition = new CheckLevelXpCondition();
				CheckEnum(typeof(LevelType), dataRow.CLevelXpType);
				checkLevelXpCondition.Type = (LevelType)dataRow.CLevelXpType;
				checkLevelXpCondition.Cmp = GetCompareFunc(dataRow.CLevelXpCmp);
				checkLevelXpCondition.Val = dataRow.CLevelXpVal;
				rtRow.AddCondition(checkLevelXpCondition);
			}
		}

		private void AddLevelLvCondition(IDesignTriggerRow row, int type, int cmp, int val)
		{
			if (type > 0)
			{
				CheckLevelLvCondition checkLevelLvCondition = new CheckLevelLvCondition();
				CheckEnum(typeof(LevelType), type);
				checkLevelLvCondition.Type = (LevelType)type;
				checkLevelLvCondition.Cmp = GetCompareFunc(cmp);
				checkLevelLvCondition.Val = val;
				row.AddCondition(checkLevelLvCondition);
			}
		}
	}
}
