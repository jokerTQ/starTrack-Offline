using System;
using System.Collections.Generic;
using TitanUtil;
using rpc;

namespace TitanStack
{
	public class PlayerRefereeClientCmdRT : ClientRpcRTBase
	{
		public override Action build(Rpc r)
		{
			int p1 = RpcUtil.pop_sint32(r, 0);
			List<int> p2 = RpcUtil.pop_sint32_array(r, 1);
			List<string> p3 = RpcUtil.pop_string_array(r, 0);
			List<string> p4 = RpcUtil.pop_string_array(r, 1);
			return delegate
			{
				Invoke(p1, p2, p3, p4);
			};
		}

		protected virtual void Invoke(int p1, List<int> p2, List<string> p3, List<string> p4)
		{
			Log.Warn("NYI. 'PlayerRefereeClientCmd'");
		}
	}
}
