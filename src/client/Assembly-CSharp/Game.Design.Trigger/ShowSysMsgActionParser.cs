using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(ShowSysMsgActionParser))]
	public class ShowSysMsgActionParser : BaseTriggerActionParser<SysMsgAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.SysMsgEnabled;
		}

		protected override void OnParse(SysMsgAction action, IDesignTriggerDataRow row)
		{
			action.Type = row.SysMsgType;
			action.MsgId = row.SysMsgId;
			action.ConfirmActId = row.SysMsgConfirmAct;
			action.CancelActId = row.SysMsgCancelAct;
		}
	}
}
