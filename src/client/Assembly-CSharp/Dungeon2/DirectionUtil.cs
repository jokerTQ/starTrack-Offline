using Game.Core.Extension;

namespace Dungeon2
{
	public static class DirectionUtil
	{
		public static readonly int DirectionCount = 4;

		public static readonly Direction[] Directions = new Direction[4]
		{
			Direction.Up,
			Direction.Right,
			Direction.Down,
			Direction.Left
		};

		public static Direction Plus(Direction d1, Direction d2)
		{
			return GetRealDirection((int)d1 + (int)d2);
		}

		public static Direction Minus(Direction minuend, Direction Subtrahend)
		{
			return GetRealDirection(DirectionCount + minuend - Subtrahend);
		}

		public static Direction GetRealDirection(int quadrantCount)
		{
			return (Direction)(quadrantCount % DirectionCount);
		}

		public static Direction GetRandomDirection()
		{
			return Directions.RandomChoice();
		}

		public static Direction GetReverseDirection(Direction direction)
		{
			return GetRealDirection((int)(direction + DirectionCount / 2));
		}
	}
}
