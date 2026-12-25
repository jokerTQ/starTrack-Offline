using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Currency;

namespace TitanStack
{
	public sealed class PlayerCurrencyClientCmd : PlayerCurrencyClientCmdRT
	{
		protected override void Invoke(uint p1, List<int> p2, List<string> p3)
		{
			SingletonBase<PlayerCurrency>.Instance.OnClientCmdReceived((CurrencyRpcClientCmd)p1, p2, p3);
		}
	}
}
