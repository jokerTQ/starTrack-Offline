using System.Collections.Generic;
using Game.Common;
using Game.Core.Util;
using UnityEngine;

namespace Dungeon2
{
	public class RoomDefine
	{
		public const int ROOM_ID_START = 0;

		public const int ROOM_ID_END = 15;

		public const int VERTICAL_CORRIDOR_ID_START = 16;

		public const int VERTICAL_CORRIDOR_ID_END = 35;

		public const int HORIZONTAL_CORRIDOR_ID_START = 36;

		public const int HORIZONTAL_CORRIDOR_ID_END = 55;

		private static RoomDefine[] _buildingList;

		private static readonly RoomDefine _emptyBuildingDefine = new RoomDefine(-1, DungeonBuildType.None, new Point(-1, -1));

		public static readonly RoomDefine BUILDING_0 = new RoomDefine(0, DungeonBuildType.Room, new Point(4, 4));

		public static readonly RoomDefine BUILDING_1 = new RoomDefine(1, DungeonBuildType.Room, new Point(24, 4));

		public static readonly RoomDefine BUILDING_2 = new RoomDefine(2, DungeonBuildType.Room, new Point(44, 4));

		public static readonly RoomDefine BUILDING_3 = new RoomDefine(3, DungeonBuildType.Room, new Point(64, 4));

		public static readonly RoomDefine BUILDING_4 = new RoomDefine(4, DungeonBuildType.Room, new Point(4, 24));

		public static readonly RoomDefine BUILDING_5 = new RoomDefine(5, DungeonBuildType.Room, new Point(24, 24));

		public static readonly RoomDefine BUILDING_6 = new RoomDefine(6, DungeonBuildType.Room, new Point(44, 24));

		public static readonly RoomDefine BUILDING_7 = new RoomDefine(7, DungeonBuildType.Room, new Point(64, 24));

		public static readonly RoomDefine BUILDING_8 = new RoomDefine(8, DungeonBuildType.Room, new Point(4, 44));

		public static readonly RoomDefine BUILDING_9 = new RoomDefine(9, DungeonBuildType.Room, new Point(24, 44));

		public static readonly RoomDefine BUILDING_10 = new RoomDefine(10, DungeonBuildType.Room, new Point(44, 44));

		public static readonly RoomDefine BUILDING_11 = new RoomDefine(11, DungeonBuildType.Room, new Point(64, 44));

		public static readonly RoomDefine BUILDING_12 = new RoomDefine(12, DungeonBuildType.Room, new Point(4, 64));

		public static readonly RoomDefine BUILDING_13 = new RoomDefine(13, DungeonBuildType.Room, new Point(24, 64));

		public static readonly RoomDefine BUILDING_14 = new RoomDefine(14, DungeonBuildType.Room, new Point(44, 64));

		public static readonly RoomDefine BUILDING_15 = new RoomDefine(15, DungeonBuildType.Room, new Point(64, 64));

		public static readonly RoomDefine BUILDING_16 = new RoomDefine(16, DungeonBuildType.Corridor, new Point(10, 0));

		public static readonly RoomDefine BUILDING_17 = new RoomDefine(17, DungeonBuildType.Corridor, new Point(30, 0));

		public static readonly RoomDefine BUILDING_18 = new RoomDefine(18, DungeonBuildType.Corridor, new Point(50, 0));

		public static readonly RoomDefine BUILDING_19 = new RoomDefine(19, DungeonBuildType.Corridor, new Point(70, 0));

		public static readonly RoomDefine BUILDING_20 = new RoomDefine(20, DungeonBuildType.Corridor, new Point(10, 20));

		public static readonly RoomDefine BUILDING_21 = new RoomDefine(21, DungeonBuildType.Corridor, new Point(30, 20));

		public static readonly RoomDefine BUILDING_22 = new RoomDefine(22, DungeonBuildType.Corridor, new Point(50, 20));

		public static readonly RoomDefine BUILDING_23 = new RoomDefine(23, DungeonBuildType.Corridor, new Point(70, 20));

		public static readonly RoomDefine BUILDING_24 = new RoomDefine(24, DungeonBuildType.Corridor, new Point(10, 40));

		public static readonly RoomDefine BUILDING_25 = new RoomDefine(25, DungeonBuildType.Corridor, new Point(30, 40));

		public static readonly RoomDefine BUILDING_26 = new RoomDefine(26, DungeonBuildType.Corridor, new Point(50, 40));

		public static readonly RoomDefine BUILDING_27 = new RoomDefine(27, DungeonBuildType.Corridor, new Point(70, 40));

		public static readonly RoomDefine BUILDING_28 = new RoomDefine(28, DungeonBuildType.Corridor, new Point(10, 60));

		public static readonly RoomDefine BUILDING_29 = new RoomDefine(29, DungeonBuildType.Corridor, new Point(30, 60));

		public static readonly RoomDefine BUILDING_30 = new RoomDefine(30, DungeonBuildType.Corridor, new Point(50, 60));

		public static readonly RoomDefine BUILDING_31 = new RoomDefine(31, DungeonBuildType.Corridor, new Point(70, 60));

		public static readonly RoomDefine BUILDING_32 = new RoomDefine(32, DungeonBuildType.Corridor, new Point(10, 80));

		public static readonly RoomDefine BUILDING_33 = new RoomDefine(33, DungeonBuildType.Corridor, new Point(30, 80));

		public static readonly RoomDefine BUILDING_34 = new RoomDefine(34, DungeonBuildType.Corridor, new Point(50, 80));

		public static readonly RoomDefine BUILDING_35 = new RoomDefine(35, DungeonBuildType.Corridor, new Point(70, 80));

		public static readonly RoomDefine BUILDING_36 = new RoomDefine(36, DungeonBuildType.Corridor, new Point(0, 10));

		public static readonly RoomDefine BUILDING_37 = new RoomDefine(37, DungeonBuildType.Corridor, new Point(20, 10));

		public static readonly RoomDefine BUILDING_38 = new RoomDefine(38, DungeonBuildType.Corridor, new Point(40, 10));

		public static readonly RoomDefine BUILDING_39 = new RoomDefine(39, DungeonBuildType.Corridor, new Point(60, 10));

		public static readonly RoomDefine BUILDING_40 = new RoomDefine(40, DungeonBuildType.Corridor, new Point(80, 10));

		public static readonly RoomDefine BUILDING_41 = new RoomDefine(41, DungeonBuildType.Corridor, new Point(0, 30));

		public static readonly RoomDefine BUILDING_42 = new RoomDefine(42, DungeonBuildType.Corridor, new Point(20, 30));

		public static readonly RoomDefine BUILDING_43 = new RoomDefine(43, DungeonBuildType.Corridor, new Point(40, 30));

		public static readonly RoomDefine BUILDING_44 = new RoomDefine(44, DungeonBuildType.Corridor, new Point(60, 30));

		public static readonly RoomDefine BUILDING_45 = new RoomDefine(45, DungeonBuildType.Corridor, new Point(80, 30));

		public static readonly RoomDefine BUILDING_46 = new RoomDefine(46, DungeonBuildType.Corridor, new Point(0, 50));

		public static readonly RoomDefine BUILDING_47 = new RoomDefine(47, DungeonBuildType.Corridor, new Point(20, 50));

		public static readonly RoomDefine BUILDING_48 = new RoomDefine(48, DungeonBuildType.Corridor, new Point(40, 50));

		public static readonly RoomDefine BUILDING_49 = new RoomDefine(49, DungeonBuildType.Corridor, new Point(60, 50));

		public static readonly RoomDefine BUILDING_50 = new RoomDefine(50, DungeonBuildType.Corridor, new Point(80, 50));

		public static readonly RoomDefine BUILDING_51 = new RoomDefine(51, DungeonBuildType.Corridor, new Point(0, 70));

		public static readonly RoomDefine BUILDING_52 = new RoomDefine(52, DungeonBuildType.Corridor, new Point(20, 70));

		public static readonly RoomDefine BUILDING_53 = new RoomDefine(53, DungeonBuildType.Corridor, new Point(40, 70));

		public static readonly RoomDefine BUILDING_54 = new RoomDefine(54, DungeonBuildType.Corridor, new Point(60, 70));

		public static readonly RoomDefine BUILDING_55 = new RoomDefine(55, DungeonBuildType.Corridor, new Point(80, 70));

		private Dictionary<BuildingEntrance, Point> _entrance;

		public static RoomDefine[] BuildingList
		{
			get
			{
				if (_buildingList == null)
				{
					_buildingList = ReflectionUtil.GetPublicConstOrStaticReadOnlyFieldValues<RoomDefine>(typeof(RoomDefine));
				}
				return _buildingList;
			}
		}

		public static RoomDefine BUILDING_EMPTY => _emptyBuildingDefine;

		public int BuildingId { get; private set; }

		public DungeonBuildType BuildType { get; private set; }

		public Point BeginPoint { get; private set; }

		public Point EndPoint { get; private set; }

		public RoomDefine(int buildId, DungeonBuildType buildType, Point begin)
		{
			_entrance = new Dictionary<BuildingEntrance, Point>();
			BuildingId = buildId;
			BuildType = buildType;
			BeginPoint = begin;
			EndPoint = new Point((int)(begin.x + buildType - 1), (int)(begin.y + buildType - 1));
		}

		public static RoomDefine GetRoomDefine(int idx)
		{
			if (idx < 0 || idx >= BuildingList.Length)
			{
				return BUILDING_EMPTY;
			}
			return BuildingList[idx];
		}

		public static RoomDefine FindRoomDefine(Point pos)
		{
			return FindRoomDefine(pos.x, pos.y);
		}

		public static RoomDefine FindRoomDefine(int posX, int posY)
		{
			for (int i = 0; i < BuildingList.Length; i++)
			{
				if (BuildingList[i].Contains(posX, posY))
				{
					return BuildingList[i];
				}
			}
			return _emptyBuildingDefine;
		}

		public static bool IsRoomId(int spaceId)
		{
			return spaceId >= 0 && spaceId <= 15;
		}

		public static bool IsSpaceLegal(int spaceId)
		{
			return spaceId >= 0 && spaceId <= BuildingList.Length;
		}

		public int GetBuildingSize()
		{
			return (int)BuildType;
		}

		public Rect ToRect()
		{
			return new Rect(BeginPoint.x, EndPoint.y, EndPoint.x, BeginPoint.y);
		}

		public bool Contains(int posX, int posY)
		{
			if (posX >= BeginPoint.x && posX <= EndPoint.x && posY >= BeginPoint.y && posY <= EndPoint.y)
			{
				return true;
			}
			return false;
		}

		public Vector3 GetCenterCoordinate()
		{
			return new Vector3((float)((double)(BeginPoint.x + EndPoint.x) * 0.5), 0f, (float)((double)(BeginPoint.y + EndPoint.y) * 0.5));
		}

		public Point GetEntrancePoint(BuildingEntrance entry)
		{
			if (!_entrance.ContainsKey(entry))
			{
				CreateEntranceInfo(entry, BeginPoint, (int)BuildType);
			}
			return _entrance[entry];
		}

		private void CreateEntranceInfo(BuildingEntrance entry, Point begin, int size)
		{
			Point value = begin;
			switch (entry)
			{
			case BuildingEntrance.N0:
				value += new Point(size / 2 - 1, size - 1);
				break;
			case BuildingEntrance.N1:
				value += new Point(size / 2, size - 1);
				break;
			case BuildingEntrance.E0:
				value += new Point(size - 1, size / 2);
				break;
			case BuildingEntrance.E1:
				value += new Point(size - 1, size / 2 - 1);
				break;
			case BuildingEntrance.S0:
				value += new Point(size / 2, 0);
				break;
			case BuildingEntrance.S1:
				value += new Point(size / 2 - 1, 0);
				break;
			case BuildingEntrance.W0:
				value += new Point(0, size / 2 - 1);
				break;
			case BuildingEntrance.W1:
				value += new Point(0, size / 2);
				break;
			}
			_entrance[entry] = value;
		}
	}
}
