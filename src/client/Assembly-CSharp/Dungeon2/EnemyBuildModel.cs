using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Dungeon;
using Game.Res;
using UnityEngine;

namespace Dungeon2
{
	public class EnemyBuildModel : BaseBuildModel
	{
		public override IEnumerator<float> Execute()
		{
			List<InteractCollectorData> list = SingletonBase<DungeonManager>.Instance.InteractCollector.GetKindList(InteractiveKind.Mob);
			Dictionary<string, InteractData> breakBoxMobs = SingletonBase<PlayerDungeon>.Instance.SectionFloorInfo.BreakBoxMobs;
			int breakBoxMobCnt = breakBoxMobs?.Count ?? 0;
			SingletonBase<DungeonManager>.Instance.InitEnemy(list.Count + breakBoxMobCnt);
			if (SingletonBase<PlayerDungeon>.Instance.IsReconnect)
			{
				SingletonBase<DungeonManager>.Instance.ReadLastEnemyPos();
			}
			else
			{
				SingletonBase<DungeonManager>.Instance.ClearEnemyPosRecord();
			}
			for (int i = 0; i < list.Count; i++)
			{
				InteractData interact2 = list[i].roomNodeData.Interact;
				CreateMob(i, interact2.Uid, interact2.Sid, list[i].roomNodeData.GetCoordinate());
			}
			if (breakBoxMobCnt == 0)
			{
				yield break;
			}
			int startId = list.Count;
			list = SingletonBase<DungeonManager>.Instance.InteractCollector.GetKindList(InteractiveKind.BreakBox);
			for (int j = 0; j < list.Count; j++)
			{
				NodeData nodeData = list[j].roomNodeData;
				if (breakBoxMobs.ContainsKey(nodeData.Interact.Uid))
				{
					InteractData interact2 = breakBoxMobs[nodeData.Interact.Uid];
					CreateMob(startId, interact2.Uid, interact2.Sid, nodeData.GetCoordinate(), show: false);
					startId++;
				}
			}
		}

		private void CreateMob(int id, string uid, int sid, Vector3 pos, bool show = true)
		{
			Vector3 localScale = new Vector3(0.8f, 0.8f, 0.8f);
			R_DesignMobGroupForm mobGroupForm = RTDesignUtil.MobGroupForm;
			R_DesignDgnMobAIForm dgnMobAIForm = RTDesignUtil.DgnMobAIForm;
			DebugTool.Log("mob uid:{0}", uid);
			if (sid != 0)
			{
				R_DesignMobGroupRow row = mobGroupForm.GetRow(sid);
				R_DesignDgnMobAIRow row2 = dgnMobAIForm.GetRow(row.ActionId);
				string skin = row.Skin;
				GameObject resource = SingletonBase<DungeonManager>.Instance.GetResource(ResType.Char, skin);
				if (resource != null)
				{
					DungeonDoll dungeonDoll = resource.AddComponent<DungeonDoll>();
					dungeonDoll.ForceInit();
					dungeonDoll.bodySize = ((row.BodySize == 0) ? 1 : row.BodySize);
					dungeonDoll.SetUnitType(1);
					dungeonDoll.SetUId(uid);
					dungeonDoll.SetHurtAnimHandler(new DollHurtAnimHandler());
					dungeonDoll.SetStatus(!show);
					resource.transform.parent = host.transform;
					resource.transform.localScale = localScale;
					resource.name = uid + "_" + skin;
					resource.SetGoActive(show);
					float result = 1.7f;
					float result2 = 5f;
					float.TryParse(row2.AlertRange, out result2);
					float.TryParse(row2.AttackRange, out result);
					result2 = ((!result2.Equals(0f)) ? result2 : 5f);
					Vector3 vector = pos + DungeonDefine.MAP_OFFSET;
					Vector3 bornPosition = vector;
					Vector3 enemyLastPos = SingletonBase<DungeonManager>.Instance.GetEnemyLastPos(uid, vector);
					dungeonDoll.SetPosition(enemyLastPos);
					dungeonDoll.SetBornPosition(bornPosition);
					dungeonDoll.AddInteractRangeSetting(InteractType.Attack, new InteractRangeSetting(result, row2.AttackAngle));
					dungeonDoll.AddInteractRangeSetting(InteractType.Alert, new InteractRangeSetting(result2, row2.AlertAngle));
					SingletonBase<DungeonManager>.Instance.SetEnemyDoll(id, sid, dungeonDoll);
				}
				else
				{
					DebugTool.LogError("Couldn't get enemy skin:{0}, uid:{1}, sid:{2}", skin, uid, sid);
				}
			}
			else
			{
				DebugTool.LogError("sid is 0, uid:{0}", uid);
			}
		}
	}
}
