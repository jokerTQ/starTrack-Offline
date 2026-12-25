using System;
using Game.Player.Trigger.Action;

namespace Game.Design.Trigger
{
	[TriggerInfoParser(typeof(ShowPanelActionParser))]
	public class ShowPanelActionParser : BaseTriggerActionParser<ShowPanelAction>
	{
		protected override bool CheckEnable(IDesignTriggerDataRow row)
		{
			return row.PanelEnabled;
		}

		protected override void OnParse(ShowPanelAction action, IDesignTriggerDataRow row)
		{
			action.Name = row.PanelName.Trim();
			action.Params = new object[row.PanelParams.Length];
			Array.Copy(row.PanelParams, action.Params, action.Params.Length);
		}
	}
}
