using System.Collections.Generic;
using Game.Common;

namespace Dungeon2.Edit
{
	public class Entrance
	{
		private static Dictionary<Direction, Point> _directionDic;

		public static Dictionary<Direction, Point> DirectionDic
		{
			get
			{
				if (_directionDic == null)
				{
					InitializeDirectionDic();
				}
				return _directionDic;
			}
		}

		public EntranceType Type { get; private set; }

		public Direction Direction { get; private set; }

		public Entrance(EntranceType type, Direction direction)
		{
			Type = type;
			Direction = direction;
		}

		public static Point GetRelativePosition(Direction direction)
		{
			return DirectionDic[direction];
		}

		private static void InitializeDirectionDic()
		{
			_directionDic = new Dictionary<Direction, Point>();
			_directionDic.Add(Direction.Up, new Point(0, 1));
			_directionDic.Add(Direction.Right, new Point(1, 0));
			_directionDic.Add(Direction.Down, new Point(0, -1));
			_directionDic.Add(Direction.Left, new Point(-1, 0));
		}

		public override string ToString()
		{
			return $"[Entrance: Type={Type}, Direction={Direction}]";
		}

		public void Rotate(int quadrantCount)
		{
			Direction = DirectionUtil.Plus(Direction, DirectionUtil.GetRealDirection(quadrantCount));
		}

		public bool CanThrough()
		{
			return Type != EntranceType.None;
		}

		public override bool Equals(object obj)
		{
			if (obj == null || !GetType().Equals(obj.GetType()))
			{
				return false;
			}
			Entrance entrance = (Entrance)obj;
			return Type == entrance.Type && Direction == entrance.Direction;
		}

		public override int GetHashCode()
		{
			return Type.GetHashCode() + Direction.GetHashCode();
		}
	}
}
