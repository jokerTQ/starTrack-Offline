namespace Dungeon2.Edit
{
	public class RoomSourceData
	{
		public RoomData RoomData { get; private set; }

		public string RoomMaterialName { get; private set; }

		public string RoomMaterialPath { get; private set; }

		public RoomSourceData(string name, string path)
		{
			RoomMaterialName = name;
			RoomMaterialPath = path;
		}

		public RoomSourceData(string name, string path, RoomData roomData)
		{
			RoomData = roomData;
			RoomMaterialName = name;
			RoomMaterialPath = path;
		}
	}
}
