using System.Collections.Generic;
using Game.Battle.Role;
using Game.Common.StatusFx;
using Game.Core.Common;
using Game.Player.Status;

namespace Game.Battle
{
	public static class BattleUtil
	{
		public static List<Status> GetLimitStatuses(string uid, int max = 0)
		{
			List<Status> statuses = SingletonBase<PlayerStatus>.Instance.GetStatuses(uid, StatusContextFlag.ShowOnBattle);
			if (max == 0 || statuses.Count <= max)
			{
				return statuses;
			}
			List<Status> list = new List<Status>();
			for (int i = 0; i < max; i++)
			{
				list.Add(statuses[i]);
			}
			return list;
		}

		public static void SyncUnitStatusFx(BattleUnit unit)
		{
			unit.Doll.RemoveAllStatusFx();
			List<Status> statuses = SingletonBase<PlayerStatus>.Instance.GetStatuses(unit.Property.UId, StatusContextFlag.ShowOnBattle);
			for (int i = 0; i < statuses.Count; i++)
			{
				if (statuses[i].HasFx())
				{
					StatusFxData statusFx = StatusFxUtil.StatusFxConf.GetStatusFx(statuses[i].Fx);
					if (!statusFx.IsOneShot)
					{
						unit.Doll.AddStatusFx(statusFx);
					}
				}
			}
		}

		public static bool HasCase(string uid, StatusCase statusCase)
		{
			List<Status> statuses = SingletonBase<PlayerStatus>.Instance.GetStatuses(uid, StatusContextFlag.Any);
			for (int i = 0; i < statuses.Count; i++)
			{
				if (statuses[i].Case == statusCase)
				{
					return true;
				}
			}
			return false;
		}
	}
}
