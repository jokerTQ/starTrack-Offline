using Game.Core.Common;
using Game.Player.Currency;

namespace Game.Player.Trigger.Condition
{
	public sealed class CheckCurrencyCondition : ITriggerCondition
	{
		public CurrencyType Type { get; set; }

		public CompareFunc Cmp { get; set; }

		public long Val { get; set; }

		public bool Check()
		{
			long num = SingletonBase<PlayerCurrency>.Instance.Balance(Type);
			return Cmp(num, Val);
		}

		public int GetConditionId()
		{
			return 4096;
		}
	}
}
