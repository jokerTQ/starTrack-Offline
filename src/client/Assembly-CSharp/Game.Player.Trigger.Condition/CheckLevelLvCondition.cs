using Game.Core.Common;
using Game.Player.Level;

namespace Game.Player.Trigger.Condition
{
	public sealed class CheckLevelLvCondition : ITriggerCondition
	{
		public LevelType Type { get; set; }

		public CompareFunc Cmp { get; set; }

		public int Val { get; set; }

		public bool Check()
		{
			bool result = false;
			if (SingletonBase<PlayerLevel>.Instance.HasUniqueLevel(Type))
			{
				result = Cmp(SingletonBase<PlayerLevel>.Instance.GetUniqueLevel(Type).Lv, Val);
			}
			return result;
		}

		public int GetConditionId()
		{
			return 4098;
		}
	}
}
