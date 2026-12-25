using Dungeon2;
using Game.Core.Common;
using Game.Design;
using Game.Player.Dungeon;
using TitanUtil;
using UnityEngine;

namespace Game.Dungeon.BreakBox
{
	public abstract class BaseGiftBoxRequestHandler : IBreakBoxRequestHandler
	{
		public void ExecuteRequest(BreakBoxRequest request)
		{
			R_DesignGiftboxRow row = RTDesignUtil.GiftboxForm.GetRow(request.sid);
			if (row.Id <= 0)
			{
				Log.Warn("get row is null sid {0}", request.sid);
				return;
			}
			Transform target = GetTarget(request);
			if (target == null)
			{
				Log.Warn("get target is null request {0}", request.uid);
			}
			else
			{
				OnExecuteRequest(row, target, request);
			}
		}

		public abstract void OnExecuteRequest(R_DesignGiftboxRow row, Transform target, BreakBoxRequest request);

		public abstract int GetFxId();

		protected Transform GetTarget(BreakBoxRequest req)
		{
			DungeonInteract anyInteract = SingletonBase<DungeonManager>.Instance.GetAnyInteract(req.uid);
			return (!(anyInteract == null)) ? anyInteract.transform : null;
		}
	}
}
