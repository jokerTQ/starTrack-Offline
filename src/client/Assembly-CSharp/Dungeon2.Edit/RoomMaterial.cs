namespace Dungeon2.Edit
{
	public class RoomMaterial
	{
		public string RoomMaterialName { get; private set; }

		public string RoomMaterialPath { get; private set; }

		public RoomMaterial(string name, string path)
		{
			RoomMaterialName = name;
			RoomMaterialPath = path;
		}
	}
}
