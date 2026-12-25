using Game.Core.Common;
using Game.Player.Backpack;

namespace Game.Player.Trigger.Condition
{
	public sealed class CheckItemCondition : ITriggerCondition
	{
		public int BpType { get; set; }

		public int ItemId { get; set; }

		public CompareFunc Cmp { get; set; }

		public int Val { get; set; }

		public bool Check()
		{
			int num = 0;
			num = ((BpType != 0) ? SingletonBase<PlayerBackpack>.Instance.GetItemCount((BackpackType)BpType, ItemId) : SingletonBase<PlayerBackpack>.Instance.GetItemCount(ItemId));
			return Cmp(num, Val);
		}

		public int GetConditionId()
		{
			return 4128;
		}
	}
}
