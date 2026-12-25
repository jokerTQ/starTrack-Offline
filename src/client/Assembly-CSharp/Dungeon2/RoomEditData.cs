using System.Collections.Generic;
using System.Text;

namespace Dungeon2
{
	public class RoomEditData
	{
		private Dictionary<Direction, EntranceType> _entrance;

		public int Score;

		public RoomData Room;

		public Dictionary<Direction, EntranceType> Entrances
		{
			get
			{
				return _entrance;
			}
			set
			{
				_entrance = value;
			}
		}

		public void Init()
		{
			Score = 0;
			InitEntrances();
			Room = new RoomData();
			Room.Init();
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Score=" + Score);
			List<string> list = new List<string>();
			using (Dictionary<Direction, EntranceType>.Enumerator enumerator = Entrances.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					list.Add($"{(int)enumerator.Current.Key}:{(int)enumerator.Current.Value}");
				}
			}
			stringBuilder.AppendLine("Entrances=" + string.Join(",", list.ToArray()));
			if (Room.HasData())
			{
				stringBuilder.AppendLine(Room.ToString());
			}
			return stringBuilder.ToString();
		}

		private void InitEntrances()
		{
			Entrances = new Dictionary<Direction, EntranceType>(DirectionComparer.CommInst);
			for (int i = 0; i < DirectionUtil.DirectionCount; i++)
			{
				Entrances[(Direction)i] = EntranceType.None;
			}
		}
	}
}
