using Game.Core.Common;
using Game.Player.Level;

namespace Game.Player.Trigger.Condition
{
	public sealed class CheckLevelXpCondition : ITriggerCondition
	{
		public LevelType Type { get; set; }

		public CompareFunc Cmp { get; set; }

		public int Val { get; set; }

		public bool Check()
		{
			bool result = false;
			if (SingletonBase<PlayerLevel>.Instance.HasUniqueLevel(Type))
			{
				return Cmp(SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(Type).Xp, Val);
			}
			return result;
		}

		public int GetConditionId()
		{
			return 4099;
		}
	}
}
