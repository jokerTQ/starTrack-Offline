using System;
using System.Collections.Generic;

namespace Game.Avg
{
	[Serializable]
	public class Ending
	{
		public EndingType type;

		public List<Option> options = new List<Option>();
	}
}
