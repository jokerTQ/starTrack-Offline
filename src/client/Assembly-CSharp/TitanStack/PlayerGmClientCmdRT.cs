using System;
using System.Collections.Generic;
using TitanUtil;
using rpc;

namespace TitanStack
{
	public class PlayerGmClientCmdRT : ClientRpcRTBase
	{
		public override Action build(Rpc r)
		{
			string p1 = RpcUtil.pop_string(r, 0);
			uint p2 = RpcUtil.pop_uint32(r, 0);
			List<string> p3 = RpcUtil.pop_string_array(r, 1);
			List<string> p4 = RpcUtil.pop_string_array(r, 2);
			return delegate
			{
				Invoke(p1, p2, p3, p4);
			};
		}

		protected virtual void Invoke(string p1, uint p2, List<string> p3, List<string> p4)
		{
			Log.Warn("NYI. 'PlayerGmClientCmd'");
		}
	}
}
