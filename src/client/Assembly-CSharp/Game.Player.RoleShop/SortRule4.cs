using System.Collections.Generic;

namespace Game.Player.RoleShop
{
	public class SortRule4 : IComparer<RoleShopData>
	{
		public int Compare(RoleShopData x, RoleShopData y)
		{
			int num = y.HaveCount.CompareTo(x.HaveCount);
			if (num == 0)
			{
				return PlayerRoleShop.Ascend * x.Sort.CompareTo(y.Sort);
			}
			return PlayerRoleShop.Ascend * num;
		}
	}
}
