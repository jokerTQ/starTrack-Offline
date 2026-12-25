using System.Collections.Generic;

namespace Game.Player.RoleShop
{
	public class SortRule2 : IComparer<RoleShopData>
	{
		public int Compare(RoleShopData x, RoleShopData y)
		{
			return PlayerRoleShop.Ascend * x.Sort.CompareTo(y.Sort);
		}
	}
}
