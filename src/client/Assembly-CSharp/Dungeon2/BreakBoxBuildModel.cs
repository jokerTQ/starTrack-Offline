using System.Collections.Generic;
using Game.Core.Common;
using Game.Design;
using Game.Res;
using UnityEngine;

namespace Dungeon2
{
	public class BreakBoxBuildModel : BaseBuildModel
	{
		public override IEnumerator<float> Execute()
		{
			List<InteractCollectorData> list = SingletonBase<DungeonManager>.Instance.InteractCollector.GetKindList(InteractiveKind.BreakBox);
			R_DesignDgnBreakBoxForm form = RTDesignUtil.DgnBreakBoxForm;
			for (int i = 0; i < list.Count; i++)
			{
				InteractData interact = list[i].roomNodeData.Interact;
				int breakBoxId = interact.Sid;
				if (breakBoxId != 0)
				{
					R_DesignDgnBreakBoxRow row = form.GetRow(breakBoxId);
					GameObject go = SingletonBase<DungeonManager>.Instance.GetResource(ResType.Item, row.Skin);
					if (go != null)
					{
						DungeonInteract interactGo = go.AddComponent<DungeonInteract>();
						interactGo.SetInfo(new InteractInfo
						{
							sid = row.Id,
							uid = interact.Uid,
							isUnlock = true,
							type = 6,
							interactedType = InteractType.Attack,
							interactedUnlockType = InteractAnimeUnlockType.StatusTrig
						});
						interactGo.SetAnimHandler(new BreakBoxAnimFinishHandler());
						go.transform.parent = host.transform;
						go.transform.localPosition = list[i].roomNodeData.GetCoordinate() + DungeonDefine.MAP_OFFSET;
						go.name = i + "_" + interact.Uid.ToString();
						go.SetGoActive(bActive: true);
						SingletonBase<DungeonManager>.Instance.AddInteract(6, interact.Uid, interactGo, addCollectionIcon: false);
						SingletonBase<DungeonManager>.Instance.UnlockInteract(6, interact.Uid);
						SingletonBase<DungeonManager>.Instance.SetMovable(list[i].roomNodeData.GetCoordinate(), movable: false);
					}
				}
				else
				{
					DebugTool.LogError("Couldn't get break box id:{0}", list[i].roomNodeData.Interact);
				}
			}
			yield break;
		}
	}
}
