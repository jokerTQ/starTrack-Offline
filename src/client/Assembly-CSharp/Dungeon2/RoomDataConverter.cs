namespace Dungeon2
{
	public class RoomDataConverter : BaseDataConverter<RoomData>
	{
		private RoomDataParser _roomDataParser;

		public RoomDataConverter()
		{
			Reset();
		}

		public override void Reset()
		{
			_roomDataParser = new RoomDataParser();
		}

		public override object Get()
		{
			return _roomDataParser.Get();
		}

		protected override void ParseKeyValue(string key, string value)
		{
			_roomDataParser.ParseKeyValue(key, value);
		}

		protected override void PostParse()
		{
		}
	}
}
