using System;
using System.Collections.Generic;

namespace Dungeon2.Edit
{
	public static class CorridorBlockUtil
	{
		public const int MAX_ENTRANCE = 4;

		public static CorridorBlock NoEntranceCorridor => CorridorBlock.CORRIDOR_EMPTY;

		public static CorridorBlock FindSuitableCorridor(params EntranceType[] entrances)
		{
			int num = Math.Min(entrances.Length, 4);
			List<Entrance> list = new List<Entrance>();
			for (int i = 0; i < num; i++)
			{
				list.Add(new Entrance(entrances[i], (Direction)i));
			}
			for (int j = 0; j <= 5; j++)
			{
				CorridorBlock corridorBlock = CorridorBlock.CorridorList[j];
				for (int k = 0; k < DirectionUtil.DirectionCount; k++)
				{
					corridorBlock.RotateRoom((Direction)k);
					if (corridorBlock.IsSuitableEntrance(list))
					{
						return corridorBlock;
					}
				}
			}
			return CorridorBlock.CORRIDOR_EMPTY;
		}

		public static CorridorBlock FindSuitableGoalCorridor(params EntranceType[] entrances)
		{
			int num = Math.Min(entrances.Length, 4);
			List<Entrance> list = new List<Entrance>();
			for (int i = 0; i < num; i++)
			{
				list.Add(new Entrance(entrances[i], (Direction)i));
			}
			for (int j = 6; j <= 7; j++)
			{
				CorridorBlock corridorBlock = CorridorBlock.CorridorList[j];
				for (int k = 0; k < DirectionUtil.DirectionCount; k++)
				{
					corridorBlock.RotateRoom((Direction)k);
					if (corridorBlock.IsSuitableEntrance(list))
					{
						return corridorBlock;
					}
				}
			}
			return CorridorBlock.CORRIDOR_EMPTY;
		}

		public static string GetCorridorName(string theme, int corridorId)
		{
			return $"{theme}_{corridorId:000}";
		}
	}
}
