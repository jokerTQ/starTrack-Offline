namespace Dungeon2
{
	public class StageNodeParser
	{
		private FloorNodeData _stageNodeData;

		private RoomDataParser _roomDataParser;

		public StageNodeParser()
		{
			_stageNodeData = new FloorNodeData();
			_roomDataParser = new RoomDataParser();
		}

		public FloorNodeData Get()
		{
			return _stageNodeData;
		}

		public void ParseKeyValue(string key, string value)
		{
			if (key == "Room")
			{
				_stageNodeData.Name = value;
			}
			else if (key == "Rotate")
			{
				_stageNodeData.Rotate = (RotateDegree)int.Parse(value);
			}
			else
			{
				_roomDataParser.ParseKeyValue(key, value);
			}
		}

		public void PostParse()
		{
			_stageNodeData.Room = _roomDataParser.Get();
		}
	}
}
