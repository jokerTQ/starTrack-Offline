using System;
using TitanUtil;
using rpc;

namespace TitanStack
{
	public class PlayerAchievementClientCmdRT : ClientRpcRTBase
	{
		public override Action build(Rpc r)
		{
			uint p1 = RpcUtil.pop_uint32(r, 0);
			ulong p2 = RpcUtil.pop_uint64(r, 0);
			uint p3 = RpcUtil.pop_uint32(r, 1);
			string p4 = RpcUtil.pop_string(r, 0);
			return delegate
			{
				Invoke(p1, p2, p3, p4);
			};
		}

		protected virtual void Invoke(uint p1, ulong p2, uint p3, string p4)
		{
			Log.Warn("NYI. 'PlayerAchievementClientCmd'");
		}
	}
}
