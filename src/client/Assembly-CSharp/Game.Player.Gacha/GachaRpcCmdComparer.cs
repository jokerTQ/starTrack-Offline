using System.Collections.Generic;

namespace Game.Player.Gacha
{
	public class GachaRpcCmdComparer : IEqualityComparer<GachaRpcCmd>
	{
		public bool Equals(GachaRpcCmd x, GachaRpcCmd y)
		{
			return x == y;
		}

		public int GetHashCode(GachaRpcCmd x)
		{
			return (int)x;
		}
	}
}
