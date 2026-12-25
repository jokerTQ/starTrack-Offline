namespace Dungeon2
{
	public class RoomDataParser
	{
		private RoomData _roomData;

		public RoomDataParser()
		{
			_roomData = new RoomData();
			_roomData.Init();
		}

		public RoomData Get()
		{
			return _roomData;
		}

		public void ParseKeyValue(string key, string value)
		{
			if (key == "ModelName")
			{
				_roomData.ModelName = value;
			}
			else if (key == "BuildType")
			{
				_roomData.BuildType = (DungeonBuildType)int.Parse(value);
			}
			else if (key.Contains("$C"))
			{
				IStringValueParser<NodeData> stringValueParser = new NodeDataParser();
				NodeData nodeData = stringValueParser.Parse(value);
				nodeData.KeyName = key;
				_roomData.SetNodeData(key, nodeData);
			}
		}
	}
}
