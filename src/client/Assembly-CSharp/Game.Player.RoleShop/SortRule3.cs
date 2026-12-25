using System.Collections.Generic;

namespace Game.Player.RoleShop
{
	public class SortRule3 : IComparer<RoleShopData>
	{
		public int Compare(RoleShopData x, RoleShopData y)
		{
			int num = y.NeedCount.CompareTo(x.NeedCount);
			if (num == 0)
			{
				return PlayerRoleShop.Ascend * x.Sort.CompareTo(y.Sort);
			}
			return PlayerRoleShop.Ascend * num;
		}
	}
}
