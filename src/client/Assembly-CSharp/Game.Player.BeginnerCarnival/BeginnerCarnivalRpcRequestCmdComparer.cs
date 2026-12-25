using System.Collections.Generic;

namespace Game.Player.BeginnerCarnival
{
	public class BeginnerCarnivalRpcRequestCmdComparer : IEqualityComparer<BeginnerCarnivalRpcRequestCmd>
	{
		private static BeginnerCarnivalRpcRequestCmdComparer _Inst;

		public static BeginnerCarnivalRpcRequestCmdComparer CommInst
		{
			get
			{
				if (_Inst == null)
				{
					_Inst = new BeginnerCarnivalRpcRequestCmdComparer();
				}
				return _Inst;
			}
		}

		public bool Equals(BeginnerCarnivalRpcRequestCmd x, BeginnerCarnivalRpcRequestCmd y)
		{
			return x == y;
		}

		public int GetHashCode(BeginnerCarnivalRpcRequestCmd x)
		{
			return (int)x;
		}
	}
}
