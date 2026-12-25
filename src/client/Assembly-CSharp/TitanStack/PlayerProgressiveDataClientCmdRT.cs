using System;
using System.Collections.Generic;
using TitanUtil;
using rpc;

namespace TitanStack
{
	public class PlayerProgressiveDataClientCmdRT : ClientRpcRTBase
	{
		public override Action build(Rpc r)
		{
			uint p1 = RpcUtil.pop_uint32(r, 0);
			List<uint> p2 = RpcUtil.pop_uint32_array(r, 1);
			List<string> p3 = RpcUtil.pop_string_array(r, 0);
			return delegate
			{
				Invoke(p1, p2, p3);
			};
		}

		protected virtual void Invoke(uint p1, List<uint> p2, List<string> p3)
		{
			Log.Warn("NYI. 'PlayerProgressiveDataClientCmd'");
		}
	}
}
