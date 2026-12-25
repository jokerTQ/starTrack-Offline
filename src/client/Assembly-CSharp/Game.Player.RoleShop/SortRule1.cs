using System;
using System.Collections.Generic;

namespace Game.Player.RoleShop
{
	public class SortRule1 : IComparer<RoleShopData>
	{
		public int Compare(RoleShopData x, RoleShopData y)
		{
			int value = Convert.ToUInt16(x.HaveCount >= x.NeedCount);
			int num = ((int)Convert.ToUInt16(y.HaveCount >= y.NeedCount)).CompareTo(value);
			if (num == 0)
			{
				return PlayerRoleShop.Ascend * x.Sort.CompareTo(y.Sort);
			}
			return PlayerRoleShop.Ascend * num;
		}
	}
}
