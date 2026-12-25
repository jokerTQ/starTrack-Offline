using System.Collections.Generic;
using Dungeon2;
using Game.Player.Role;

namespace Game.Player.Dungeon
{
	public class SectionFloorInfo
	{
		public static readonly SectionFloorInfo Empty = new SectionFloorInfo(-1, -1, string.Empty, -1, null);

		public bool InvokeByInteract { get; set; }

		public int SectionId { get; set; }

		public int FloorId { get; set; }

		public string FloorName { get; set; }

		public int BattleGroup { get; set; }

		public string BornPlaceUid { get; set; }

		public bool IsFinalFloor { get; set; }

		public Dictionary<string, InteractData> DynamicObjs { get; set; }

		public Dictionary<string, InteractData> BreakBoxMobs { get; set; }

		public ReconnectInfo ReconnectInfo { get; set; }

		public SectionFloorInfo()
		{
		}

		public SectionFloorInfo(int stageId, int floorId, string floorName, int battleGroup, RoleData helper)
		{
			SectionId = stageId;
			FloorId = floorId;
			FloorName = floorName;
			BattleGroup = battleGroup;
		}
	}
}
