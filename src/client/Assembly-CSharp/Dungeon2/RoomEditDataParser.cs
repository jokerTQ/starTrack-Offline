using System.Collections.Generic;

namespace Dungeon2
{
	public class RoomEditDataParser
	{
		private RoomEditData _editData;

		public RoomEditDataParser()
		{
			_editData = new RoomEditData();
			_editData.Init();
		}

		public RoomEditData Get()
		{
			return _editData;
		}

		public void ParseKeyValue(string key, string value)
		{
			if (key == "Score")
			{
				_editData.Score = int.Parse(value);
			}
			else if (key == "Entrances")
			{
				IStringValueParser<Dictionary<Direction, EntranceType>> stringValueParser = new EntrancesParser();
				_editData.Entrances = stringValueParser.Parse(value);
			}
		}
	}
}
