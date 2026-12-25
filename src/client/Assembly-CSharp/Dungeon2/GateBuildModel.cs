using System.Collections.Generic;
using Game.Core.Common;
using Game.Res;
using UnityEngine;

namespace Dungeon2
{
	public class GateBuildModel : BaseBuildModel
	{
		public override IEnumerator<float> Execute()
		{
			List<InteractCollectorData> list = SingletonBase<DungeonManager>.Instance.InteractCollector.GetKindList(InteractiveKind.Gate);
			for (int i = 0; i < list.Count; i++)
			{
				InteractCollectorData collectorData = list[i];
				InteractData interact = collectorData.roomNodeData.Interact;
				int iid = 0;
				int launchId = 0;
				bool canInteract = true;
				bool loop = true;
				bool defaultOn = true;
				iid = interact.Sid;
				interact.GetIntParam(0, out launchId);
				interact.GetBoolParam(1, out loop);
				interact.GetBoolParam(2, out canInteract);
				interact.GetBoolParam(3, out defaultOn);
				GameObject go = SingletonBase<DungeonManager>.Instance.GetResource(ResType.Item, interact.ModelName);
				if (go != null)
				{
					DungeonGate interactGo = go.AddComponent<DungeonGate>();
					interactGo.SetInfo(new InteractInfo
					{
						sid = iid,
						uid = interact.Uid,
						isUnlock = canInteract,
						type = 3,
						interactedType = InteractType.Interact,
						interactedUnlockType = InteractAnimeUnlockType.AnimeFinish
					});
					interactGo.loop = loop;
					interactGo.defaultOn = defaultOn;
					interactGo.SetAnimHandler(new GateAnimFinishHandler());
					go.transform.parent = host.transform;
					go.transform.localPosition = list[i].roomNodeData.GetCoordinate() + DungeonDefine.MAP_OFFSET;
					go.transform.localRotation = Quaternion.Euler(new Vector3(0f, (float)(interact.Dir + collectorData.rotate), 0f));
					go.name = i + "_" + interact.Uid.ToString();
					go.SetGoActive(bActive: true);
					SingletonBase<DungeonManager>.Instance.AddInteract(3, interact.Uid, interactGo);
					SingletonBase<DungeonManager>.Instance.SetInteractLock(4, interact.Uid, !canInteract);
					SingletonBase<DungeonManager>.Instance.SetMovable(list[i].roomNodeData.GetCoordinate(), !defaultOn);
				}
			}
			yield break;
		}
	}
}
