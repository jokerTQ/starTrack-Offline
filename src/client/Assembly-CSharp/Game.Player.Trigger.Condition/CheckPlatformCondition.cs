using Game.Core.Common;
using Game.Player.General;

namespace Game.Player.Trigger.Condition
{
	public sealed class CheckPlatformCondition : ITriggerCondition
	{
		public int Type { get; set; }

		public CompareFunc Cmp { get; set; }

		public bool Check()
		{
			int ptype = SingletonBase<PlayerGeneral>.Instance.Ptype;
			if (ptype == 0)
			{
				return true;
			}
			return Cmp(ptype, Type);
		}

		public int GetConditionId()
		{
			return 4161;
		}
	}
}
