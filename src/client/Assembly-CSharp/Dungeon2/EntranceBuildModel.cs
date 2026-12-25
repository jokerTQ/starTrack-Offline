using System.Collections.Generic;
using Game.Core.Common;
using Game.Res;
using UnityEngine;

namespace Dungeon2
{
	public class EntranceBuildModel : BaseBuildModel
	{
		public override IEnumerator<float> Execute()
		{
			List<InteractCollectorData> list = SingletonBase<DungeonManager>.Instance.InteractCollector.GetKindList(InteractiveKind.Entrance);
			for (int i = 0; i < list.Count; i++)
			{
				InteractCollectorData collectorData = list[i];
				InteractData interact = collectorData.roomNodeData.Interact;
				int iid = 0;
				int launchId = 0;
				bool canInteract = true;
				iid = interact.Sid;
				interact.GetIntParam(0, out launchId);
				interact.GetBoolParam(1, out canInteract);
				GameObject go = SingletonBase<DungeonManager>.Instance.GetResource(ResType.Item, interact.ModelName);
				if (go != null)
				{
					DungeonInteract interactGo = go.AddComponent<DungeonInteract>();
					interactGo.SetInfo(new InteractInfo
					{
						sid = iid,
						uid = interact.Uid,
						isUnlock = canInteract,
						type = 4,
						interactedType = InteractType.Interact,
						interactedUnlockType = InteractAnimeUnlockType.AnimeFinish
					});
					interactGo.SetAnimHandler(new EntranceAnimFinishHandler());
					go.transform.parent = host.transform;
					go.transform.localPosition = list[i].roomNodeData.GetCoordinate() + DungeonDefine.MAP_OFFSET;
					go.transform.localRotation = Quaternion.Euler(new Vector3(0f, (float)(interact.Dir + collectorData.rotate), 0f));
					go.name = i + "_" + interact.Uid.ToString();
					go.SetGoActive(bActive: true);
					SingletonBase<DungeonManager>.Instance.AddInteract(4, interact.Uid, interactGo);
					SingletonBase<DungeonManager>.Instance.SetInteractLock(4, interact.Uid, !canInteract);
					SingletonBase<DungeonManager>.Instance.SetMovable(list[i].roomNodeData.GetCoordinate(), movable: false);
				}
			}
			yield break;
		}
	}
}
