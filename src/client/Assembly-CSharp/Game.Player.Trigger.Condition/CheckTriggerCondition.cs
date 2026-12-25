using System.Collections.Generic;

namespace Game.Player.Trigger.Condition
{
	public sealed class CheckTriggerCondition : ITriggerCondition
	{
		public TriggerCtype Ctype { get; set; }

		public List<int> Ids { get; set; }

		public bool Check()
		{
			switch (Ctype)
			{
			case TriggerCtype.AllPassed:
			{
				for (int k = 0; k < Ids.Count; k++)
				{
					if (!TriggerUtil.CheckAllConditions(Ids[k]))
					{
						return false;
					}
				}
				return true;
			}
			case TriggerCtype.AllNonePassed:
			{
				for (int j = 0; j < Ids.Count; j++)
				{
					if (TriggerUtil.CheckAllConditions(Ids[j]))
					{
						return false;
					}
				}
				return true;
			}
			case TriggerCtype.AnyPassed:
			{
				for (int l = 0; l < Ids.Count; l++)
				{
					if (TriggerUtil.CheckAllConditions(Ids[l]))
					{
						return true;
					}
				}
				return false;
			}
			case TriggerCtype.AnyNonePassed:
			{
				for (int i = 0; i < Ids.Count; i++)
				{
					if (!TriggerUtil.CheckAllConditions(Ids[i]))
					{
						return true;
					}
				}
				return false;
			}
			default:
				return false;
			}
		}

		public int GetConditionId()
		{
			return 4160;
		}
	}
}
