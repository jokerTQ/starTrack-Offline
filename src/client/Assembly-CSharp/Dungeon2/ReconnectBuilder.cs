using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Dungeon;
using UnityEngine;

namespace Dungeon2
{
	public class ReconnectBuilder
	{
		private ReconnectInfo _reconnectInfo;

		~ReconnectBuilder()
		{
			_reconnectInfo = null;
		}

		public void Build()
		{
			if (SingletonBase<PlayerDungeon>.Instance.IsReconnect)
			{
				_reconnectInfo = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.ReconnectInfo;
				SetPlayerPosition();
				UpdateInteracts();
			}
		}

		private void SetPlayerPosition()
		{
			int teamCount = SingletonBase<DungeonManager>.Instance.GetTeamCount(0);
			Vector3 vector = Vector3.zero;
			List<IGridNode> neighborNodes = new List<IGridNode>();
			List<IGridNode> list = new List<IGridNode>();
			SingletonBase<DungeonManager>.Instance.MapCtrl.GetNeighboringNodes(_reconnectInfo.LastPosition, 3, ref neighborNodes);
			for (int i = 0; i < neighborNodes.Count; i++)
			{
				IGridNode gridNode = neighborNodes[i];
				if (gridNode != null && gridNode.IsMovable)
				{
					list.Add(gridNode);
				}
			}
			if (list.Count > 0)
			{
				int index = Random.Range(0, list.Count - 1);
				vector = list[index].WorldPosition;
			}
			Vector3 vector2 = vector - _reconnectInfo.LastPosition;
			for (int j = 0; j < teamCount; j++)
			{
				Vector3 pos = _reconnectInfo.LastPosition + j * vector2 / 2f;
				SingletonBase<DungeonManager>.Instance.SetDollForward(0, j, vector2 * -1f);
				SingletonBase<DungeonManager>.Instance.SetDollPosition(0, j, pos);
			}
		}

		private void UpdateInteracts()
		{
			List<InteractArgument> interacts = _reconnectInfo.Interacts;
			int count = interacts.Count;
			for (int i = 0; i < count; i++)
			{
				InteractArgument interactArgument = interacts[i];
				DebugTool.Log("reconnect info interact uid:{0}, status:{1}, isLock:{2}", interactArgument.Uid, interactArgument.Status, interactArgument.IsLcok);
				if (interactArgument.UnitType != 1)
				{
					SingletonBase<DungeonManager>.Instance.UpdateInteract(interactArgument.UnitType, interactArgument.Uid, interactArgument.Status, interactArgument.IsLcok);
					if (interactArgument.UnitType == 2 && interactArgument.IsLcok)
					{
						SingletonBase<PlayerDungeon>.Instance.SalvageHolder.OpenSalvageCount++;
					}
					continue;
				}
				DebugTool.LogWarn("------mob uid {0} ,mob show state:{1} , mob lock state:{2}", interactArgument.Uid, interactArgument.Status, interactArgument.IsLcok);
				SingletonBase<DungeonManager>.Instance.SetDollShow(interactArgument.UnitType, interactArgument.Uid, !interactArgument.IsLcok);
				DungeonDoll dungeonDoll = (DungeonDoll)SingletonBase<DungeonManager>.Instance.GetEnemyDoll(interactArgument.Uid);
				if (dungeonDoll != null)
				{
					dungeonDoll.SetStatus(interactArgument.IsLcok);
					dungeonDoll.SetEnable(interactArgument.Status);
				}
				if (!interactArgument.Uid.StartsWith("4") && interactArgument.IsLcok)
				{
					SingletonBase<DungeonManager>.Instance.AddEnemyKilledCount();
				}
			}
		}
	}
}
