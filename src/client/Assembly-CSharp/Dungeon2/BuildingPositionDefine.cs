using System.Collections.Generic;
using Game.Common;
using Game.Core.Util;
using UnityEngine;

namespace Dungeon2
{
	public class BuildingPositionDefine
	{
		public const int ROOM_ID_START = 0;

		public const int ROOM_ID_END = 15;

		public const int VERTICAL_CORRIDOR_ID_START = 16;

		public const int VERTICAL_CORRIDOR_ID_END = 35;

		public const int HORIZONTAL_CORRIDOR_ID_START = 36;

		public const int HORIZONTAL_CORRIDOR_ID_END = 55;

		public const int FLOOR_LIMIT_SIZE = 4;

		private static BuildingPositionDefine[] _buildingList;

		private static readonly BuildingPositionDefine _emptyBuildingDefine = new BuildingPositionDefine(-1, DungeonBuildType.None, new Point(-1, -1));

		public static readonly BuildingPositionDefine BUILDING_0 = new BuildingPositionDefine(0, DungeonBuildType.Room, new Point(4, 4));

		public static readonly BuildingPositionDefine BUILDING_1 = new BuildingPositionDefine(1, DungeonBuildType.Room, new Point(24, 4));

		public static readonly BuildingPositionDefine BUILDING_2 = new BuildingPositionDefine(2, DungeonBuildType.Room, new Point(44, 4));

		public static readonly BuildingPositionDefine BUILDING_3 = new BuildingPositionDefine(3, DungeonBuildType.Room, new Point(64, 4));

		public static readonly BuildingPositionDefine BUILDING_4 = new BuildingPositionDefine(4, DungeonBuildType.Room, new Point(4, 24));

		public static readonly BuildingPositionDefine BUILDING_5 = new BuildingPositionDefine(5, DungeonBuildType.Room, new Point(24, 24));

		public static readonly BuildingPositionDefine BUILDING_6 = new BuildingPositionDefine(6, DungeonBuildType.Room, new Point(44, 24));

		public static readonly BuildingPositionDefine BUILDING_7 = new BuildingPositionDefine(7, DungeonBuildType.Room, new Point(64, 24));

		public static readonly BuildingPositionDefine BUILDING_8 = new BuildingPositionDefine(8, DungeonBuildType.Room, new Point(4, 44));

		public static readonly BuildingPositionDefine BUILDING_9 = new BuildingPositionDefine(9, DungeonBuildType.Room, new Point(24, 44));

		public static readonly BuildingPositionDefine BUILDING_10 = new BuildingPositionDefine(10, DungeonBuildType.Room, new Point(44, 44));

		public static readonly BuildingPositionDefine BUILDING_11 = new BuildingPositionDefine(11, DungeonBuildType.Room, new Point(64, 44));

		public static readonly BuildingPositionDefine BUILDING_12 = new BuildingPositionDefine(12, DungeonBuildType.Room, new Point(4, 64));

		public static readonly BuildingPositionDefine BUILDING_13 = new BuildingPositionDefine(13, DungeonBuildType.Room, new Point(24, 64));

		public static readonly BuildingPositionDefine BUILDING_14 = new BuildingPositionDefine(14, DungeonBuildType.Room, new Point(44, 64));

		public static readonly BuildingPositionDefine BUILDING_15 = new BuildingPositionDefine(15, DungeonBuildType.Room, new Point(64, 64));

		public static readonly BuildingPositionDefine BUILDING_16 = new BuildingPositionDefine(16, DungeonBuildType.Corridor, new Point(10, 0));

		public static readonly BuildingPositionDefine BUILDING_17 = new BuildingPositionDefine(17, DungeonBuildType.Corridor, new Point(30, 0));

		public static readonly BuildingPositionDefine BUILDING_18 = new BuildingPositionDefine(18, DungeonBuildType.Corridor, new Point(50, 0));

		public static readonly BuildingPositionDefine BUILDING_19 = new BuildingPositionDefine(19, DungeonBuildType.Corridor, new Point(70, 0));

		public static readonly BuildingPositionDefine BUILDING_20 = new BuildingPositionDefine(20, DungeonBuildType.Corridor, new Point(10, 20));

		public static readonly BuildingPositionDefine BUILDING_21 = new BuildingPositionDefine(21, DungeonBuildType.Corridor, new Point(30, 20));

		public static readonly BuildingPositionDefine BUILDING_22 = new BuildingPositionDefine(22, DungeonBuildType.Corridor, new Point(50, 20));

		public static readonly BuildingPositionDefine BUILDING_23 = new BuildingPositionDefine(23, DungeonBuildType.Corridor, new Point(70, 20));

		public static readonly BuildingPositionDefine BUILDING_24 = new BuildingPositionDefine(24, DungeonBuildType.Corridor, new Point(10, 40));

		public static readonly BuildingPositionDefine BUILDING_25 = new BuildingPositionDefine(25, DungeonBuildType.Corridor, new Point(30, 40));

		public static readonly BuildingPositionDefine BUILDING_26 = new BuildingPositionDefine(26, DungeonBuildType.Corridor, new Point(50, 40));

		public static readonly BuildingPositionDefine BUILDING_27 = new BuildingPositionDefine(27, DungeonBuildType.Corridor, new Point(70, 40));

		public static readonly BuildingPositionDefine BUILDING_28 = new BuildingPositionDefine(28, DungeonBuildType.Corridor, new Point(10, 60));

		public static readonly BuildingPositionDefine BUILDING_29 = new BuildingPositionDefine(29, DungeonBuildType.Corridor, new Point(30, 60));

		public static readonly BuildingPositionDefine BUILDING_30 = new BuildingPositionDefine(30, DungeonBuildType.Corridor, new Point(50, 60));

		public static readonly BuildingPositionDefine BUILDING_31 = new BuildingPositionDefine(31, DungeonBuildType.Corridor, new Point(70, 60));

		public static readonly BuildingPositionDefine BUILDING_32 = new BuildingPositionDefine(32, DungeonBuildType.Corridor, new Point(10, 80));

		public static readonly BuildingPositionDefine BUILDING_33 = new BuildingPositionDefine(33, DungeonBuildType.Corridor, new Point(30, 80));

		public static readonly BuildingPositionDefine BUILDING_34 = new BuildingPositionDefine(34, DungeonBuildType.Corridor, new Point(50, 80));

		public static readonly BuildingPositionDefine BUILDING_35 = new BuildingPositionDefine(35, DungeonBuildType.Corridor, new Point(70, 80));

		public static readonly BuildingPositionDefine BUILDING_36 = new BuildingPositionDefine(36, DungeonBuildType.Corridor, new Point(0, 10));

		public static readonly BuildingPositionDefine BUILDING_37 = new BuildingPositionDefine(37, DungeonBuildType.Corridor, new Point(20, 10));

		public static readonly BuildingPositionDefine BUILDING_38 = new BuildingPositionDefine(38, DungeonBuildType.Corridor, new Point(40, 10));

		public static readonly BuildingPositionDefine BUILDING_39 = new BuildingPositionDefine(39, DungeonBuildType.Corridor, new Point(60, 10));

		public static readonly BuildingPositionDefine BUILDING_40 = new BuildingPositionDefine(40, DungeonBuildType.Corridor, new Point(80, 10));

		public static readonly BuildingPositionDefine BUILDING_41 = new BuildingPositionDefine(41, DungeonBuildType.Corridor, new Point(0, 30));

		public static readonly BuildingPositionDefine BUILDING_42 = new BuildingPositionDefine(42, DungeonBuildType.Corridor, new Point(20, 30));

		public static readonly BuildingPositionDefine BUILDING_43 = new BuildingPositionDefine(43, DungeonBuildType.Corridor, new Point(40, 30));

		public static readonly BuildingPositionDefine BUILDING_44 = new BuildingPositionDefine(44, DungeonBuildType.Corridor, new Point(60, 30));

		public static readonly BuildingPositionDefine BUILDING_45 = new BuildingPositionDefine(45, DungeonBuildType.Corridor, new Point(80, 30));

		public static readonly BuildingPositionDefine BUILDING_46 = new BuildingPositionDefine(46, DungeonBuildType.Corridor, new Point(0, 50));

		public static readonly BuildingPositionDefine BUILDING_47 = new BuildingPositionDefine(47, DungeonBuildType.Corridor, new Point(20, 50));

		public static readonly BuildingPositionDefine BUILDING_48 = new BuildingPositionDefine(48, DungeonBuildType.Corridor, new Point(40, 50));

		public static readonly BuildingPositionDefine BUILDING_49 = new BuildingPositionDefine(49, DungeonBuildType.Corridor, new Point(60, 50));

		public static readonly BuildingPositionDefine BUILDING_50 = new BuildingPositionDefine(50, DungeonBuildType.Corridor, new Point(80, 50));

		public static readonly BuildingPositionDefine BUILDING_51 = new BuildingPositionDefine(51, DungeonBuildType.Corridor, new Point(0, 70));

		public static readonly BuildingPositionDefine BUILDING_52 = new BuildingPositionDefine(52, DungeonBuildType.Corridor, new Point(20, 70));

		public static readonly BuildingPositionDefine BUILDING_53 = new BuildingPositionDefine(53, DungeonBuildType.Corridor, new Point(40, 70));

		public static readonly BuildingPositionDefine BUILDING_54 = new BuildingPositionDefine(54, DungeonBuildType.Corridor, new Point(60, 70));

		public static readonly BuildingPositionDefine BUILDING_55 = new BuildingPositionDefine(55, DungeonBuildType.Corridor, new Point(80, 70));

		private Dictionary<BuildingEntrance, Point> _entrance;

		public static BuildingPositionDefine[] BuildingList
		{
			get
			{
				if (_buildingList == null)
				{
					_buildingList = ReflectionUtil.GetPublicConstOrStaticReadOnlyFieldValues<BuildingPositionDefine>(typeof(BuildingPositionDefine));
				}
				return _buildingList;
			}
		}

		public static BuildingPositionDefine BUILDING_EMPTY => _emptyBuildingDefine;

		public int BuildingId { get; private set; }

		public DungeonBuildType BuildType { get; private set; }

		public Point BeginPoint { get; private set; }

		public Point EndPoint { get; private set; }

		public BuildingPositionDefine(int buildId, DungeonBuildType buildType, Point begin)
		{
			_entrance = new Dictionary<BuildingEntrance, Point>();
			BuildingId = buildId;
			BuildType = buildType;
			BeginPoint = begin;
			EndPoint = new Point((int)(begin.x + buildType - 1), (int)(begin.y + buildType - 1));
		}

		public static BuildingPositionDefine GetBuilding(int idx)
		{
			if (idx < 0 || idx >= BuildingList.Length)
			{
				return BUILDING_EMPTY;
			}
			return BuildingList[idx];
		}

		public static BuildingPositionDefine GetPositionInSpace(Point pos)
		{
			for (int i = 0; i < BuildingList.Length; i++)
			{
				if (BuildingList[i].Contains(pos))
				{
					return BuildingList[i];
				}
			}
			return _emptyBuildingDefine;
		}

		public static BuildingPositionDefine GetPositionInSpace(int x, int y)
		{
			return GetPositionInSpace(new Point(x, y));
		}

		public static int ConvertPointToRoomId(Point point)
		{
			int num = point.x + point.y * 4;
			if (!IsRoomId(num))
			{
				num = -1;
			}
			return num;
		}

		public static Point ConvertRoomIdToPoint(int spaceId)
		{
			Point point = new Point();
			if (IsRoomId(spaceId))
			{
				point.x = spaceId % 4;
				point.y = spaceId / 4;
			}
			else
			{
				point.x = -1;
				point.y = -1;
			}
			return point;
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

		public bool Contains(Point pos)
		{
			if (pos.x >= BeginPoint.x && pos.x <= EndPoint.x && pos.y >= BeginPoint.y && pos.y <= EndPoint.y)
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
