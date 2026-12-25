using System.Text;

namespace Dungeon2
{
	public class FloorNodeData
	{
		public string Name;

		public RoomData Room;

		public RotateDegree Rotate;

		public void Init()
		{
			Room = new RoomData();
			Room.Init();
		}

		public bool HasData()
		{
			return Room != null && Room.HasData();
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (HasData())
			{
				stringBuilder.AppendLine("Room=" + Name);
				int rotate = (int)Rotate;
				stringBuilder.AppendLine("Rotate=" + rotate);
				stringBuilder.AppendLine(Room.ToString());
			}
			return stringBuilder.ToString();
		}
	}
}
