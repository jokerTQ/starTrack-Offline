using Game.Core.Common;
using Game.Design;
using Game.Player.Dungeon;
using Game.Player.Trigger;
using Game.Player.Trigger.Condition;

namespace Dungeon2
{
	public class DungeonSalvage : DungeonInteract
	{
		public override bool CanInteract()
		{
			R_DesignSalvageGroupForm salvageGroupForm = RTDesignUtil.SalvageGroupForm;
			int prepareTrigger = salvageGroupForm.GetRow(_info.sid).PrepareTrigger;
			if (prepareTrigger == 0)
			{
				return true;
			}
			ITriggerCondition[] conditions = RTDesignUtil.TriggerForm.GetConditions(prepareTrigger, 4128);
			if (conditions != null)
			{
				for (int i = 0; i < conditions.Length; i++)
				{
					CheckItemCondition checkItemCondition = conditions[i] as CheckItemCondition;
					if (!checkItemCondition.Check())
					{
						R_DesignItemRow row = RTDesignUtil.ItemForm.GetRow(checkItemCondition.ItemId);
						int val = checkItemCondition.Val;
						DungeonMessageLog log = new DungeonMessageLog(8, 1081, $"{row.ItemName} X{val}");
						SingletonBase<DungeonManager>.Instance.AddInstantLog(log);
					}
				}
			}
			return TriggerUtil.CheckAllConditions(prepareTrigger);
		}
	}
}
