using System.Collections.Generic;

namespace Game.Player.LimitedReward
{
	public class LimitedRewardRpcRequestCmdComparer : IEqualityComparer<LimitedRewardRpcRequestCmd>
	{
		private static LimitedRewardRpcRequestCmdComparer _Inst;

		public static LimitedRewardRpcRequestCmdComparer CommInst
		{
			get
			{
				if (_Inst == null)
				{
					_Inst = new LimitedRewardRpcRequestCmdComparer();
				}
				return _Inst;
			}
		}

		public bool Equals(LimitedRewardRpcRequestCmd x, LimitedRewardRpcRequestCmd y)
		{
			return x == y;
		}

		public int GetHashCode(LimitedRewardRpcRequestCmd x)
		{
			return (int)x;
		}
	}
}
