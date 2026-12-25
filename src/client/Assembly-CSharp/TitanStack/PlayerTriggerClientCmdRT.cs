using System;
using System.Collections.Generic;
using TitanUtil;
using rpc;

namespace TitanStack
{
	public class PlayerTriggerClientCmdRT : ClientRpcRTBase
	{
		public override Action build(Rpc r)
		{
			uint p1 = RpcUtil.pop_uint32(r, 0);
			List<uint> p2 = RpcUtil.pop_uint32_array(r, 1);
			return delegate
			{
				Invoke(p1, p2);
			};
		}

		protected virtual void Invoke(uint p1, List<uint> p2)
		{
			Log.Warn("NYI. 'PlayerTriggerClientCmd'");
		}
	}
}
