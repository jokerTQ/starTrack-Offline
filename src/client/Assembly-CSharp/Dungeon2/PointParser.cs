using Game.Common;

namespace Dungeon2
{
	public class PointParser : IStringValueParser<Point>
	{
		private string[] _replaces;

		private char _seperator;

		public PointParser(char seperator = '_', params string[] replaces)
		{
			_seperator = seperator;
			_replaces = replaces;
		}

		public Point Parse(string value)
		{
			string str = value;
			if (_replaces != null)
			{
				for (int i = 0; i < _replaces.Length; i++)
				{
					if (!string.IsNullOrEmpty(_replaces[i]))
					{
						str = value.Replace(_replaces[i], string.Empty);
					}
				}
			}
			return new Point(str, _seperator);
		}
	}
}
