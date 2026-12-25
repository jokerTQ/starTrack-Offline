namespace Dungeon2.Edit
{
	public class RoomSourceEditData
	{
		private RoomEditData _editData;

		public RoomEditData RoomData => _editData;

		public string RoomMaterialName { get; private set; }

		public string RoomMaterialPath { get; private set; }

		public RoomSourceEditData(string name, string path, RoomEditData roomData)
		{
			_editData = roomData;
			RoomMaterialName = name;
			RoomMaterialPath = path;
		}

		public override string ToString()
		{
			return $"[RoomSourceData: RoomData={RoomData.ToString()}, RoomMaterialName={RoomMaterialName}, RoomMaterialPath={RoomMaterialPath}]";
		}
	}
}
