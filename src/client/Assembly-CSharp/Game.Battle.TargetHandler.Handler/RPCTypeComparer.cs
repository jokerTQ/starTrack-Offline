using System.Collections.Generic;

namespace Game.Battle.TargetHandler.Handler
{
	public class RPCTypeComparer : IEqualityComparer<RPCType>
	{
		private static RPCTypeComparer _inst;

		public static RPCTypeComparer CommInst
		{
			get
			{
				if (_inst == null)
				{
					_inst = new RPCTypeComparer();
				}
				return _inst;
			}
		}

		public bool Equals(RPCType x, RPCType y)
		{
			return x == y;
		}

		public int GetHashCode(RPCType x)
		{
			return (int)x;
		}
	}
}
