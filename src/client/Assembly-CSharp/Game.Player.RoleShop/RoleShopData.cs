using Game.Core.Common;
using Game.Player.Backpack;

namespace Game.Player.RoleShop
{
	public sealed class RoleShopData
	{
		public int ID;

		public int RoleID;

		public int ItemID;

		public int NeedCount;

		public int Sort;

		public int DesriptID;

		public int HaveCount => SingletonBase<PlayerBackpack>.Instance.GetItemCount(ItemID);

		public RoleShopData(int id, int rid, int iid, int nc, int sort, int desriptID)
		{
			ID = id;
			RoleID = rid;
			ItemID = iid;
			NeedCount = nc;
			Sort = sort;
			DesriptID = desriptID;
		}
	}
}
