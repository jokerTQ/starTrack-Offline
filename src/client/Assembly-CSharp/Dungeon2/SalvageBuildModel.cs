using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Player.Dungeon;
using Game.Res;
using UnityEngine;

namespace Dungeon2
{
	public class SalvageBuildModel : BaseBuildModel
	{
		public override IEnumerator<float> Execute()
		{
			List<InteractCollectorData> list = SingletonBase<DungeonManager>.Instance.InteractCollector.GetKindList(InteractiveKind.Salvage);
			R_DesignSalvageGroupForm form = RTDesignUtil.SalvageGroupForm;
			for (int i = 0; i < list.Count; i++)
			{
				InteractData interact = list[i].roomNodeData.Interact;
				int rotate = list[i].rotate;
				int salvageId = interact.Sid;
				if (salvageId != 0)
				{
					R_DesignSalvageGroupRow row = form.GetRow(salvageId);
					GameObject go = SingletonBase<DungeonManager>.Instance.GetResource(ResType.Item, row.Skin);
					if (go != null)
					{
						DungeonInteract interactGo = go.AddComponent<DungeonSalvage>();
						interactGo.SetInfo(new InteractInfo
						{
							sid = row.Id,
							uid = interact.Uid,
							isUnlock = true,
							type = 2,
							interactedType = InteractType.Interact,
							interactedUnlockType = InteractAnimeUnlockType.StatusTrig
						});
						interactGo.SetAnimHandler(new SalvageAnimFinishHandler());
						go.transform.parent = host.transform;
						go.transform.localPosition = list[i].roomNodeData.GetCoordinate() + DungeonDefine.MAP_OFFSET;
						Vector3 objRotate = go.transform.eulerAngles;
						objRotate.y = (float)interact.Dir + (float)rotate;
						go.transform.eulerAngles = objRotate;
						go.name = i + "_" + interact.Uid;
						go.SetGoActive(bActive: true);
						SingletonBase<DungeonManager>.Instance.AddInteract(2, interact.Uid, interactGo);
						SingletonBase<DungeonManager>.Instance.UnlockInteract(2, interact.Uid);
						SingletonBase<DungeonManager>.Instance.SetMovable(list[i].roomNodeData.GetCoordinate(), movable: false);
						SingletonBase<PlayerDungeon>.Instance.SalvageHolder.TotalSalvageCount++;
					}
					else
					{
						DebugTool.LogError("找不到採集物模型:{0}  ID:{1}", row.Skin, salvageId);
					}
				}
				else
				{
					DebugTool.LogError("Couldn't get salvage id:{0}", list[i].roomNodeData.Interact);
				}
			}
			yield break;
		}
	}
}
