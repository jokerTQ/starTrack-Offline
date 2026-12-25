using System;
using System.Collections.Generic;
using TitanUtil;
using rpc;

namespace TitanStack
{
	public class PlayerArenaClientCmdRT : ClientRpcRTBase
	{
		public override Action build(Rpc r)
		{
			uint p1 = RpcUtil.pop_uint32(r, 0);
			uint p2 = RpcUtil.pop_uint32(r, 1);
			List<int> p3 = RpcUtil.pop_sint32_array(r, 0);
			List<string> p4 = RpcUtil.pop_string_array(r, 0);
			return delegate
			{
				Invoke(p1, p2, p3, p4);
			};
		}

		protected virtual void Invoke(uint p1, uint p2, List<int> p3, List<string> p4)
		{
			Log.Warn("NYI. 'PlayerArenaClientCmd'");
		}
	}
}
