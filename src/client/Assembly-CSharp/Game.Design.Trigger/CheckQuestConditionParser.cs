using Game.Player.Quest;
using Game.Player.Trigger.Condition;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(CheckQuestConditionParser))]
	public class CheckQuestConditionParser : BaseTriggerInfoParser
	{
		public override void Parse(IDesignTriggerDataRow dataRow, IDesignTriggerRow rtRow)
		{
			if (dataRow.CQuestEnabled)
			{
				CheckQuestCondition checkQuestCondition = new CheckQuestCondition();
				CheckEnum(typeof(QuestTriggerCtype), dataRow.CQuestCtype);
				checkQuestCondition.Ctype = (QuestTriggerCtype)dataRow.CQuestCtype;
				checkQuestCondition.Id = dataRow.CQuestId;
				CheckEnum(typeof(QuestStatus), dataRow.CQuestStatus);
				checkQuestCondition.Status = (QuestStatus)dataRow.CQuestStatus;
				checkQuestCondition.Step = dataRow.CQuestStep;
				rtRow.AddCondition(checkQuestCondition);
			}
			if (dataRow.CQuestMobEnabled)
			{
				AddQuestMobCondition(rtRow, dataRow.CQuestMobQuestId, dataRow.CQuestMob1Id, dataRow.CQuestMob1Count);
				AddQuestMobCondition(rtRow, dataRow.CQuestMobQuestId, dataRow.CQuestMob2Id, dataRow.CQuestMob2Count);
				AddQuestMobCondition(rtRow, dataRow.CQuestMobQuestId, dataRow.CQuestMob3Id, dataRow.CQuestMob3Count);
			}
		}

		private void AddQuestMobCondition(IDesignTriggerRow row, int id, int mobId, int mobCount)
		{
			if (mobId > 0)
			{
				CheckQuestMobCondition checkQuestMobCondition = new CheckQuestMobCondition();
				checkQuestMobCondition.Id = id;
				checkQuestMobCondition.MobId = mobId;
				checkQuestMobCondition.Count = mobCount;
				row.AddCondition(checkQuestMobCondition);
			}
		}
	}
}
