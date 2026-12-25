using System.Collections.Generic;
using System.Linq;
using Game.Core.Extension;

namespace Dungeon2.Edit
{
	public abstract class BlockBase
	{
		public const int MAX_ENTRANCE = 4;

		protected List<Entrance> _entrances;

		public Direction Direction { get; protected set; }

		public string RoomName { get; set; }

		public BlockBase()
			: this(EntranceType.None, EntranceType.None, EntranceType.None, EntranceType.None)
		{
		}

		public BlockBase(EntranceType up, EntranceType right, EntranceType down, EntranceType left)
		{
			RoomName = string.Empty;
			_entrances = new List<Entrance>();
			_entrances.Add(new Entrance(up, Direction.Up));
			_entrances.Add(new Entrance(right, Direction.Right));
			_entrances.Add(new Entrance(down, Direction.Down));
			_entrances.Add(new Entrance(left, Direction.Left));
			CreateDeadEnd();
		}

		public BlockBase(Dictionary<Direction, EntranceType> entrances)
		{
		}

		private void CreateDeadEnd()
		{
			for (int i = 0; i < DirectionUtil.DirectionCount; i++)
			{
				GetEntrance((Direction)i);
			}
		}

		public void RotateRoom(int quadrantCount)
		{
			Direction = DirectionUtil.Plus(Direction, DirectionUtil.GetRealDirection(quadrantCount));
			for (int i = 0; i < _entrances.Count; i++)
			{
				_entrances[i].Rotate(quadrantCount);
			}
		}

		public void RotateRoom(Direction direction)
		{
			Direction quadrantCount = DirectionUtil.Minus(direction, Direction);
			RotateRoom((int)quadrantCount);
		}

		public Entrance GetEntrance(Direction direction)
		{
			for (int i = 0; i < _entrances.Count; i++)
			{
				Entrance entrance = _entrances[i];
				if (entrance.Direction == direction)
				{
					return entrance;
				}
			}
			Entrance entrance2 = new Entrance(EntranceType.None, direction);
			_entrances.Add(entrance2);
			return entrance2;
		}

		public bool CanThrough(Direction direction)
		{
			return GetEntrance(direction).CanThrough();
		}

		public bool CanEnter()
		{
			return CanThroughEntrancesCount() > 0;
		}

		public int CanThroughEntrancesCount()
		{
			int num = 0;
			for (int i = 0; i < _entrances.Count; i++)
			{
				if (_entrances[i].CanThrough())
				{
					num++;
				}
			}
			return num;
		}

		public List<Direction> GetCanThroughDirection()
		{
			List<Direction> list = new List<Direction>();
			for (int i = 0; i < _entrances.Count; i++)
			{
				if (_entrances[i].CanThrough())
				{
					list.Add(_entrances[i].Direction);
				}
			}
			return list;
		}

		public bool IsSuitableEntrance(List<Entrance> suitableEntrances)
		{
			List<Entrance> list = new List<Entrance>(_entrances.Except(suitableEntrances));
			return list.Count == 0;
		}

		public string ListEntrances()
		{
			return IListExtension.ToString(_entrances);
		}
	}
}
