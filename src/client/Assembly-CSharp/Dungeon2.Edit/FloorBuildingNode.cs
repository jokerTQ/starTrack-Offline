using System;
using UnityEngine;

namespace Dungeon2.Edit
{
	public class FloorBuildingNode : MonoBehaviour
	{
		public FloorInfoComponent GetFloorInfo(RoomDefine target)
		{
			FloorInfoComponent[] floorInfos = GetFloorInfos();
			return Array.Find(floorInfos, (FloorInfoComponent x) => x.BuildingDefine.BuildingId == target.BuildingId);
		}

		public FloorInfoComponent[] GetFloorInfos()
		{
			return GetComponentsInChildren<FloorInfoComponent>();
		}
	}
}
