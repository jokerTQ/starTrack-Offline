using System.Collections.Generic;
using Game.Design;
using Game.Player.Currency;

namespace Game.Player.Role
{
	public class DropSepithData : CloneableBase
	{
		private static Dictionary<CurrencyType, int> EmptyPool = new Dictionary<CurrencyType, int>(CurrencyTypeComparer.CommInst);

		private Dictionary<CurrencyType, int> _pool;

		internal DropSepithData(int id)
		{
			if (RTDesignUtil.GiftboxForm.HasRow(id))
			{
				_pool = RTDesignUtil.GiftboxForm.GetRow(id).Currency;
			}
			else
			{
				_pool = EmptyPool;
			}
		}

		internal static DropSepithData Create(R_DesignRoleRow rRow)
		{
			if (!rRow.IsAvailable())
			{
				return null;
			}
			return new DropSepithData(rRow.GiftGroup);
		}

		public int GetSepith(CurrencyType type)
		{
			if (_pool.ContainsKey(type))
			{
				return _pool[type];
			}
			return 0;
		}
	}
}
