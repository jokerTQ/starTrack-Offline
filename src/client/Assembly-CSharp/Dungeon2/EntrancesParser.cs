using System.Collections.Generic;

namespace Dungeon2
{
	public class EntrancesParser : IStringValueParser<Dictionary<Direction, EntranceType>>
	{
		public Dictionary<Direction, EntranceType> Parse(string value)
		{
			Dictionary<Direction, EntranceType> dictionary = new Dictionary<Direction, EntranceType>();
			string[] array = value.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(':');
				if (array2.Length == 2)
				{
					dictionary[(Direction)int.Parse(array2[0])] = (EntranceType)int.Parse(array2[1]);
				}
			}
			return dictionary;
		}
	}
}
