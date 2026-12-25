using Game.Player.Quest;
using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(ModifyQuestActionParser))]
	public class ModifyQuestActionParser : BaseTriggerActionParser<ModifyQuestAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.QuestEnabled;
		}

		protected override void OnParse(ModifyQuestAction action, IDesignTriggerDataRow row)
		{
			CheckEnum(typeof(QuestTriggerAtype), row.QuestAtype);
			action.Atype = (QuestTriggerAtype)row.QuestAtype;
			action.Id = row.QuestId;
			action.Step = row.QuestStep;
		}
	}
}
