using System.Collections.Generic;
using Game.Core.Event;

namespace Game.Player.Gacha
{
	public sealed class GachaEvent : EventBase
	{
		public object EventArgs { get; private set; }

		public List<int> RoleIds { get; private set; }

		public List<string> RoleUids { get; private set; }

		public GachaGift BatchBonus { get; private set; }

		public GachaGift RoleBonus { get; private set; }

		public GachaErrno Errno { get; private set; }

		public GachaEvent(object eventArgs = null)
		{
			Errno = GachaErrno.Success;
			EventArgs = eventArgs;
		}

		public GachaEvent(GachaErrno errno, object eventArgs = null)
		{
			Errno = errno;
			EventArgs = eventArgs;
		}

		public GachaEvent(GachaErrno errno, List<int> roleIds, List<string> roleUids, GachaGift roleBonus, GachaGift batchBonus)
		{
			Errno = errno;
			RoleIds = roleIds;
			RoleUids = roleUids;
			RoleBonus = roleBonus;
			BatchBonus = batchBonus;
		}
	}
}
