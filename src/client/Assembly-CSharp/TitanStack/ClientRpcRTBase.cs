using System;
using rpc;

namespace TitanStack
{
	public abstract class ClientRpcRTBase
	{
		public abstract Action build(Rpc r);
	}
}
