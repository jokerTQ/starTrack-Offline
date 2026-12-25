using Game.Core.Common.FSM;

namespace Game.Battle.TargetHandler.Conditions
{
	public class ValidSelectionCond : HandlerConditionBase
	{
		public override bool IsPassed
		{
			get
			{
				if (base.NowSkill == null || !base.NowSkill.TargetInfo.SelectMap)
				{
					return base.Request.Answer.IsValidSelection(base.Request.CurrTile);
				}
				return true;
			}
		}

		public ValidSelectionCond(StateUserData userData)
			: base(userData)
		{
		}
	}
}
