using System;
using TitanUtil;
using rpc;

namespace TitanStack
{
	public class ClientRpcBase
	{
		public void dispatch(Rpc r)
		{
			ClientRpcRTBase clientRpcRTBase = lookup(r.index);
			if (clientRpcRTBase != null)
			{
				Action action = clientRpcRTBase.build(r);
				action();
			}
		}

		protected virtual ClientRpcRTBase lookup(int index)
		{
			Log.Error("generated lookup code not found");
			return null;
		}
	}
}
