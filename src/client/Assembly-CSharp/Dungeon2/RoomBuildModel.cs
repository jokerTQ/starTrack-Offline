using System.Collections.Generic;
using Game.Core.Common;
using Game.Res;
using UnityEngine;

namespace Dungeon2
{
	public class RoomBuildModel : BaseBuildModel
	{
		public override IEnumerator<float> Execute()
		{
			FloorData floorData = SingletonBase<DungeonManager>.Instance.FloorData;
			using (Dictionary<int, FloorNodeData>.Enumerator tEnu = floorData.Rooms.GetEnumerator())
			{
				while (tEnu.MoveNext())
				{
					int spaceId = tEnu.Current.Key;
					FloorNodeData node = tEnu.Current.Value;
					GameObject go = SingletonBase<DungeonManager>.Instance.GetResource(ResType.DungeonRoom, node.Room.ModelName);
					if (go != null)
					{
						go.transform.parent = host.transform;
						RoomDefine roomDef = RoomDefine.GetRoomDefine(spaceId);
						go.transform.localPosition = roomDef.GetCenterCoordinate() + DungeonDefine.MAP_OFFSET;
						go.transform.localRotation = Quaternion.Euler(new Vector3(0f, (float)node.Rotate, 0f));
						go.name = $"{spaceId}_{node.Name}";
						go.SetGoActive(bActive: true);
						SingletonBase<DungeonManager>.Instance.SetRoom(spaceId, go);
					}
					else
					{
						DebugTool.LogError("Couldn't get gameobject:{0} in space:{1}", node.Name, spaceId.ToString());
					}
				}
			}
			yield break;
		}
	}
}
