namespace Dungeon2
{
	public class RoomEditDataConverter : BaseDataConverter<RoomEditData>
	{
		private RoomEditData _editData;

		private RoomDataParser _roomDataParser;

		private RoomEditDataParser _roomEditDataParser;

		public RoomEditDataConverter()
		{
			Reset();
		}

		public override void Reset()
		{
			_roomDataParser = new RoomDataParser();
			_roomEditDataParser = new RoomEditDataParser();
		}

		public override object Get()
		{
			return _editData;
		}

		protected override void ParseKeyValue(string key, string value)
		{
			_roomEditDataParser.ParseKeyValue(key, value);
			_roomDataParser.ParseKeyValue(key, value);
		}

		protected override void PostParse()
		{
			_editData = _roomEditDataParser.Get();
			_editData.Room = _roomDataParser.Get();
		}
	}
}
