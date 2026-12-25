using System.Collections.Generic;
using Game.Core.Common;
using Game.Player.Battle;
using Game.Player.Dungeon;
using Game.Player.Role;
using Game.Res;
using UnityEngine;

namespace Dungeon2
{
	public class RoleBuildModel : BaseBuildModel
	{
		public override IEnumerator<float> Execute()
		{
			string bornUid = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.BornPlaceUid;
			Vector3 playerPos = SingletonBase<DungeonManager>.Instance.InteractCollector.GetData(InteractiveKind.Player, bornUid).roomNodeData.GetCoordinate() + DungeonDefine.MAP_OFFSET;
			List<RoleData> starters = SingletonBase<PlayerBattle>.Instance.TeamRoles[0];
			SingletonBase<DungeonManager>.Instance.InitTeam(starters.Count);
			Vector3 dollScale = new Vector3(0.8f, 0.8f, 0.8f);
			for (int i = 0; i < starters.Count; i++)
			{
				string fullName = starters[i].BattleModel;
				GameObject go = SingletonBase<DungeonManager>.Instance.GetResource(ResType.Char, fullName);
				if (go != null)
				{
					DungeonDoll doll = go.AddComponent<DungeonDoll>();
					doll.SetUnitType(100);
					doll.AddInteractRangeSetting(InteractType.Attack, new InteractRangeSetting(1.7f, 90f));
					doll.AddInteractRangeSetting(InteractType.Interact, new InteractRangeSetting(1f, 360f));
					doll.SetUId(starters[i].uid);
					Vector3 newPosition = playerPos - i * doll.GetForward() / 2f;
					go.transform.parent = host.transform;
					go.transform.localPosition = newPosition;
					go.transform.localScale = dollScale;
					go.name = i + "_" + fullName;
					go.SetGoActive(bActive: true);
					SingletonBase<DungeonManager>.Instance.SetMemberDoll(i, doll);
					if (i == 0)
					{
						SingletonBase<DungeonManager>.Instance.CameraCtrl.SetTarget(go);
					}
				}
				else
				{
					DebugTool.LogError("Couldn't get role gameobject:{0}", fullName);
				}
			}
			yield break;
		}
	}
}
